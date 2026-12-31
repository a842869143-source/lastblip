using System;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using LastBlip.Audio;
using Forms = System.Windows.Forms;

namespace LastBlip
{
    internal sealed class DesktopWindow : Window
    {
        private readonly Dashboard dash = new Dashboard();
        private readonly Session session = new Session();
        private readonly Forms.NotifyIcon tray = new Forms.NotifyIcon();
        private readonly System.Drawing.Icon icon;
        private readonly DispatcherTimer timer = new DispatcherTimer();
        private readonly Viewbox viewport = new Viewbox { Stretch = Stretch.Uniform };
        private Frame visible = new Frame(0, new PointEvent[0]);
        private IntPtr hwnd;
        private Words w;
        private Foreground focus;
        private UsbWatcher usb;
        private AudioWorker audio;
        private bool bound, closing, repeatOpen;
        private readonly Watch examples = Demo.Patterns();
        private Watch scenario;
        private int captureRevision;
        private Watch DisplayWatch { get { return session.Mode == Mode.Demo ? scenario ?? examples : session.Capture; } }
        private int generation;
        private string previousHealth;
        private string T(string en, string zh) { return w.T(en, zh); }
        private Dialogs Popup { get { return new Dialogs(this, dash, w); } }

        public DesktopWindow(bool demo, bool zh, string[] reader = null)
        {
            w = new Words(zh);
            Icon = Art.Logo();
            using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("LastBlip.ico"))
                icon = new System.Drawing.Icon(stream, 32, 32);
            FontFamily = new FontFamily("Segoe UI, Microsoft YaHei UI");
            if (UseDarkApps()) dash.SetTheme(true);
            Background = dash.Colors.Canvas;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            var work = SystemParameters.WorkArea;
            Width = Math.Min(Dashboard.Width + 16, work.Width);
            Height = Math.Min(Dashboard.Height + 39, work.Height);
            MinWidth = Math.Min(710, work.Width);
            MinHeight = Math.Min(500, work.Height);
            dash.Root.Width = Dashboard.Width;
            dash.Root.Height = Dashboard.Height;
            // Measure the available window, not the Viewbox's letterboxed child.
            // A very wide or short resize must reflow the layout before it scales.
            var surface = new Grid { ClipToBounds=true };
            Content = surface;
            surface.Children.Add(viewport);
            viewport.Child = dash.Root;
            surface.SizeChanged += delegate
            {
                double width = surface.ActualWidth, height = surface.ActualHeight;
                if (width < 1 || height < 1) return;
                Size layout = Dashboard.LayoutSize(width,height);
                dash.Root.Width = layout.Width;
                dash.Root.Height = layout.Height;
            };
            Wire();
            SourceInitialized += delegate
            {
                hwnd = new WindowInteropHelper(this).Handle;
                ApplyCaption(this,dash.Colors.Night);
                HwndSource.FromHwnd(hwnd).AddHook(HandleMessage);
                tray.Icon = icon;
                tray.MouseClick += delegate(object s, Forms.MouseEventArgs e)
                {
                    if (e.Button == Forms.MouseButtons.Left) Reveal();
                };
                tray.Visible = true;
                if (reader != null)
                {
                    session.Reset(false);
                    Refresh();
                    Dispatcher.BeginInvoke(new Action(delegate {
                        if (!closing) OpenReports(reader);
                    }),DispatcherPriority.ContextIdle);
                }
                else if (demo) { session.ShowDemo(); Refresh(); }
                else Reset(true);
                timer.Interval = TimeSpan.FromMilliseconds(330);
                timer.Tick += Tick;
                timer.Start();
            };
            Loaded += delegate { Refresh(); };
            StateChanged += delegate
            {
                if (WindowState == WindowState.Minimized) ClearView();
                else Refresh();
            };
            Closed += delegate
            {
                closing = true;
                timer.Stop();
                StopSensors();
                session.Reset(false);
                tray.Visible = false;
                if (tray.ContextMenuStrip != null) tray.ContextMenuStrip.Dispose();
                tray.Dispose();
                icon.Dispose();
            };
        }

        // Respect the Windows app mode on launch. Manual changes are in memory only.
        private static bool UseDarkApps()
        {
            try
            {
                var value = Microsoft.Win32.Registry.GetValue(
                    @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize",
                    "AppsUseLightTheme",1);
                return value is int && (int)value==0;
            }
            catch (System.Security.SecurityException) { return false; }
            catch (UnauthorizedAccessException) { return false; }
            catch (IOException) { return false; }
        }

        private void Wire()
        {
            dash.B("MinuteTab").Click += delegate { repeatOpen = false; Refresh(); };
            dash.B("RepeatTab").Click += delegate
            {
                if (session.Mode == Mode.Replay) session.ClosePreview();
                session.Find("");
                repeatOpen = true;
                Refresh();
            };
            var panel = dash.Repeats;
            panel.RecentApps = delegate { return session.RecentApps(Clock.Now); };
            panel.B("Start").Click += delegate
            {
                if (session.Capture.HasSession || panel.Options == LastBlip.Triggers.None || session.Preview) return;
                if (!session.Running) Reset(true);
                session.Capture.Start(Clock.Now, panel.Options, panel.FocusSource);
                Refresh();
            };
            // Only carry a symptom across the boundary, never a name from a
            // pasted code, the demo, an old pin or the search field.
            dash.B("UsePreset").Click += delegate
            {
                var selected = session.Selection(visible);
                if (selected == null || session.Capture.HasSession) return;
                var preset = Presets.For(selected.Kind);
                session.ClosePreview();
                repeatOpen = true;
                Refresh();
                panel.ApplyPreset(preset);
            };
            panel.B("Examples").Click += delegate
            {
                if (panel.Options == LastBlip.Triggers.None || session.Capture.HasSession) return;
                scenario = Demo.Patterns(panel.Options, panel.FocusSource != null);
                session.ShowDemo();
                Refresh();
            };
            panel.B("Stop").Click += delegate { session.Capture.Stop(Clock.Now); Refresh(); };
            panel.B("ClearClips").Click += delegate { session.Capture.Clear(); Refresh(); };
            panel.B("Leave").Click += delegate { session.ClosePreview(); Refresh(); };
            panel.B("GroupOverview").Click += delegate { panel.OpenOverview(Popup); };
            panel.B("ExportPair").Click += delegate { Popup.Compare(panel.Pair()); };
            panel.B("ExportClip").Click += delegate
            {
                var clip = panel.Selected();
                if (clip != null) Popup.Share(clip);
            };
            dash.Choose += delegate(PointEvent e) { session.Choose(visible, e); Refresh(); };
            // Handle Ctrl+F at window level before any child needs to have focus.
            PreviewKeyDown += dash.SearchKeyDown;
            dash.B("Measure").Click += delegate { Measure(null); };
            dash.MeasureTo += Measure;
            dash.B("ShelfButton").Click += delegate
            {
                var selected=session.Selection(visible);
                var clip=repeatOpen ? panel.Selected() : selected==null ? null : session.Export(visible,selected);
                var choice=Popup.BrowseShelf(session.Shelf,clip);
                if (choice!=null) { repeatOpen=false; session.Open(choice); }
                Refresh();
            };
            PreviewKeyDown += delegate(object sender, KeyEventArgs e)
            {
                if (e.Handled || Keyboard.Modifiers!=ModifierKeys.Control || (e.Key!=Key.M && e.Key!=Key.B)) return;
                var action=dash.B(e.Key==Key.M ? "Measure" : "ShelfButton");
                if (!action.IsVisible || !action.IsEnabled) return;
                e.Handled=true;
                if (!e.IsRepeat) action.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            };
            dash.B("Quick").Click += delegate { ShowQuickActions(); };
            PreviewKeyDown += delegate(object sender, KeyEventArgs e)
            {
                if (e.Handled || !QuickAction.IsShortcut(e.Key, Keyboard.Modifiers)) return;
                e.Handled = true;
                if (!e.IsRepeat) ShowQuickActions();
            };
            dash.Find += delegate(string text)
            {
                session.Find(text);
                Paint(session.View(Clock.Now),Health());
            };
            dash.Filter += delegate(Track? filter) { session.FilterBy(filter); Refresh(); };
            dash.B("Language").Click += delegate { w = new Words(!w.Zh); Refresh(); };
            dash.B("Theme").Click += delegate
            {
                dash.SetTheme(!dash.Colors.Night);
                Background = dash.Colors.Canvas;
                ApplyCaption(this,dash.Colors.Night);
                Refresh();
            };
            dash.B("TrayButton").Click += delegate { Stash(); };
            dash.B("Pin").Click += delegate
            {
                if (session.Preview) session.ClosePreview();
                else if (!session.Running) { Reset(true); return; }
                else if (session.HasPin) session.Unpin();
                else session.Pin(Clock.Now);
                Refresh();
            };
            dash.B("DemoButton").Click += delegate { session.ShowDemo(); Refresh(); };
            dash.B("ReadButton").Click += delegate
            {
                var slice = Popup.Read();
                if (slice != null) { repeatOpen = false; session.Open(slice); Refresh(); }
            };
            dash.B("BookButton").Click += delegate
            {
                var e = session.Selection(visible);
                var excerpt = repeatOpen ? panel.Selected() : e==null ? null : session.Export(visible,e);
                ShowCase(Casebook.Suggest(excerpt));
            };
            dash.B("MatchingCase").Click += delegate
            {
                var mark=session.Selection(visible);
                if (mark!=null) ShowCase(Casebook.Suggest(session.Export(visible,mark)));
            };
            dash.B("Share").Click += delegate
            {
                var e = session.Selection(visible);
                if (e == null) return;
                // Freeze exactly what was visible when the user clicked.
                if (session.Mode == Mode.Live) { session.Choose(visible, e); Refresh(); }
                Popup.Share(session.Export(visible, e));
            };
            dash.B("EmptyAction").Click += delegate
            {
                if (session.Search.Active) session.Find("");
                else if (session.Filter.HasValue) session.FilterBy(null);
                else session.ShowDemo();
                Refresh();
            };
            dash.B("Clear").Click += delegate { Reset(session.Running); };
            dash.B("Pause").Click += delegate { Reset(!session.Running); };
            dash.B("Help").Click += delegate { Popup.Help(Health()); };
        }

        private void Measure(PointEvent second)
        {
            var selected=session.Selection(visible);
            if (repeatOpen || selected==null) return;
            if (session.Mode==Mode.Live) { session.Choose(visible,selected); Refresh(); }
            Popup.Measure(visible,selected,session.Synthetic,session.Mode==Mode.Replay,second);
        }

        private void OpenReports(string[] files)
        {
            ReportSet set;
            ReportProblem problem;
            if (ReportSet.TryOpen(files,out set,out problem)) { Popup.CompareReports(set); return; }
            ReplayFiles replay;
            if (files.Length != 0 && ReplayFiles.TryOpen(files,out replay))
            {
                if (replay.Pair != null) Popup.Compare(new PairSelection(replay.Pair));
                else { session.Open(replay.Single); Refresh(); }
                return;
            }
            var slice = Popup.Read(files.Length != 0,problem);
            if (slice != null) { session.Open(slice); Refresh(); }
        }

        private void ShowCase(CaseFile file)
        {
            Action<Preset> configure = null;
            if (!session.Capture.HasSession) configure = delegate(Preset preset)
            {
                if (session.Capture.HasSession) return;
                session.ClosePreview();
                repeatOpen = true;
                Refresh();
                dash.Repeats.ApplyPreset(preset);
            };
            Popup.BrowseCases(file, delegate(Slice sample) {
                repeatOpen = false; session.Open(sample); Refresh();
            }, configure);
        }

        private UIElement QuickTarget(string id)
        {
            if (id == "Search") return dash.Get<TextBox>(id);
            if (id == "ExportClip" || id == "ExportPair" || id == "GroupOverview")
                return dash.Repeats.B(id);
            return dash.B(id);
        }
        private bool CanOffer(string id)
        {
            if (id == "GroupOverview" && !dash.Repeats.CanOpenOverview) return false;
            if (id == "Zoom" && dash.Zoomed || id == "Overview" && !dash.Zoomed) return false;
            if (id == "AutoBrief" && !dash.ShowingEvidence || id == "EvidenceTab" && dash.ShowingEvidence) return false;
            var target = QuickTarget(id);
            return target.IsVisible && target.IsEnabled;
        }
        private void ShowQuickActions()
        {
            var prior = Keyboard.FocusedElement as UIElement;
            var chosen = Popup.QuickPick(QuickAction.List(session.Mode, repeatOpen, dash.Colors.Night, CanOffer));
            if (closing || !IsVisible) return;
            if (prior == null || !prior.IsVisible || !prior.IsEnabled || !prior.Focus())
                dash.B("Quick").Focus();
            if (chosen == null) return;
            if (chosen.Example != null) { ShowCase(chosen.Example); return; }
            // A global pin or an expiring watch can change the available actions
            // while the picker is open. Never invoke a repurposed or hidden button.
            var available = QuickAction.List(session.Mode, repeatOpen, dash.Colors.Night, CanOffer);
            if (!Array.Exists(available, item => item.Id == chosen.Id)) return;
            var target = QuickTarget(chosen.Id);
            if (target is TextBox)
            {
                target.Focus();
                ((TextBox)target).SelectAll();
            }
            else target.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        }

        [System.Runtime.InteropServices.DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr window, int attribute, ref int value, int bytes);
        internal static void ApplyCaption(Window window, bool dark)
        {
            // Unsupported Windows builds keep the OS caption style.
            const int immersiveDarkMode = 20;
            int useDark = dark ? 1 : 0;
            DwmSetWindowAttribute(new WindowInteropHelper(window).Handle,immersiveDarkMode,ref useDark,sizeof(int));
        }

        private void Reset(bool start)
        {
            // Tray commands remain usable during a modal review. Remove old
            // views too, so they cannot restore an excerpt after Pause & clear.
            foreach (Window dialog in OwnedWindows) dialog.Close();
            StopSensors();
            session.Reset(start);
            if (start)
            {
                int token = generation;
                Action<PointEvent> submit = e =>
                {
                    if (Dispatcher.HasShutdownStarted) return;
                    Action accept = () =>
                    {
                        if (!closing && token == generation) session.Add(e, Clock.Now);
                    };
                    if (Dispatcher.CheckAccess()) accept(); else Dispatcher.BeginInvoke(accept);
                };
                focus = new Foreground(submit);
                usb = new UsbWatcher(submit);
                audio = new AudioWorker(submit);
                bound = Shortcut.Bind(hwnd);
            }
            Refresh();
        }

        private void StopSensors()
        {
            generation++; // ignore delayed notifications from the previous session
            if (bound) Shortcut.Release(hwnd);
            bound = false;
            if (focus != null) focus.Dispose();
            if (usb != null) usb.Dispose();
            if (audio != null) audio.Dispose();
            focus = null; usb = null; audio = null;
        }

        private string Health()
        {
            if (!session.Running)
                return session.Mode == Mode.Demo ? T("Fictional events   ·   Sensors off", "示例数据   ·   未开启观察") :
                    T("Sensors off   ·   Memory only", "未开启观察   ·   仅在内存中保留");
            string focusState = focus.Available ? "" : T("Focus unavailable   ·   ", "焦点不可用   ·   ");
            string usbState = usb.Available ? "" : T("USB unavailable   ·   ", "USB 不可用   ·   ");
            string audioState;
            switch (audio.State)
            {
                case AudioState.Starting: audioState = T("Starting audio meters", "正在连接播放电平"); break;
                case AudioState.NoOutput: audioState = T("No default output", "无默认输出"); break;
                case AudioState.Partial: audioState = T("Some sound meters unavailable", "部分播放电平不可用"); break;
                case AudioState.Offline: audioState = T("Audio unavailable · retrying", "音频不可用，正在重试"); break;
                default: audioState = focus.Available && usb.Available ? T("4 tracks active", "4 条轨道可用") :
                    T("Audio active", "音频可用"); break;
            }
            return focusState + usbState + audioState + T("   ·   Memory only", "   ·   仅在内存中保留");
        }

        private void Tick(object sender, EventArgs args)
        {
            long now = Clock.Now;
            session.Prune(now);
            if (session.Capture.Revision != captureRevision)
            {
                captureRevision = session.Capture.Revision;
                UpdateTrayText();
                if (!repeatOpen && IsVisible && WindowState != WindowState.Minimized)
                    dash.Navigate(DisplayWatch, false, session.Mode == Mode.Demo, session.Running, now);
            }
            if (!IsVisible || WindowState == WindowState.Minimized) return;
            string health = Health();
            if (repeatOpen)
            {
                if (health != previousHealth) Paint(session.View(now), health);
                else dash.Navigate(DisplayWatch, true, session.Mode == Mode.Demo, session.Running, now);
                return;
            }
            if (session.Mode == Mode.Live)
            {
                var next = session.View(Clock.Now);
                if (next.Events.Length != 0 || visible.Events.Length != 0 || health != previousHealth)
                    Paint(next, health);
            }
            else if (health != previousHealth) Paint(visible, health);
        }

        private void Paint(Frame frame, string health)
        {
            if (session.Mode != Mode.Demo) scenario = null;
            visible = repeatOpen ? new Frame(0, new PointEvent[0]) : frame;
            previousHealth = health;
            dash.Show(w, visible, session.Selection(visible), session.Filter,
                session.Mode, session.Running, bound, health, session.Synthetic,
                session.Received, DisplayWatch, repeatOpen, Clock.Now, session.Search, !session.Capture.HasSession, session.Shelf.Count);
        }

        private void Refresh()
        {
            if (closing) return;
            Title = T("LastBlip  ·  What just happened?", "LastBlip  ·  刚才发生了什么？");
            if ((IsVisible || !IsLoaded) && WindowState != WindowState.Minimized)
                Paint(session.View(Clock.Now), Health());
            UpdateTray();
        }

        private void UpdateTrayText()
        {
            tray.Text = "LastBlip · " + (!session.Running ? T("Paused", "已暂停") :
                session.HasPin ? T("Minute pinned", "已固定一分钟") : T("Watching", "正在观察")) +
                (session.Capture.HasSession ? T(" · Clips ", " · 片段 ") + session.Capture.Count : "");
        }
        private void UpdateTray()
        {
            UpdateTrayText();
            var menu = new Forms.ContextMenuStrip();
            menu.Items.Add(T("Open LastBlip", "打开 LastBlip"), null, delegate { Reveal(); });
            var pin = menu.Items.Add(T("Pin last minute", "固定最近一分钟"), null, delegate { SilentPin(); });
            pin.Enabled = session.Running;
            menu.Items.Add(session.Running ? T("Pause & clear", "暂停并清空") : T("Start watching", "开始观察"),
                null, delegate { Reset(!session.Running); });
            menu.Items.Add(new Forms.ToolStripSeparator());
            menu.Items.Add(T("Exit", "退出"), null, delegate { Close(); });
            var old = tray.ContextMenuStrip;
            tray.ContextMenuStrip = menu;
            if (old != null) Dispatcher.BeginInvoke(new Action(old.Dispose), DispatcherPriority.Background);
        }
        private void Stash()
        {
            Hide();
            ClearView();
        }
        private void ClearView()
        {
            // When hidden or minimized, leave no stale live rows or search in WPF controls.
            session.Find("");
            visible = new Frame(0, new PointEvent[0]);
            dash.Show(w, visible, null, null, Mode.Paused, false, false, "", false);
        }
        public void Reveal()
        {
            if (closing) return;
            Show();
            if (WindowState == WindowState.Minimized) WindowState = WindowState.Normal;
            Refresh();
            Activate();
        }
        private void SilentPin()
        {
            if (!session.Running || closing) return;
            repeatOpen = false;
            session.Pin(Clock.Now);
            Refresh(); // no Show, Activate, toast or sound
        }

        private IntPtr HandleMessage(IntPtr h, int message, IntPtr wp, IntPtr lp, ref bool handled)
        {
            // End the watch before suspend. Elapsed sleep cannot be evidence of a repeat.
            if (message == 0x0218 && wp.ToInt32() == 0x0004 && session.Capture.Active)
                session.Capture.Stop(Clock.Now);
            if (bound && message == Shortcut.Message && wp.ToInt32() == Shortcut.Id)
            {
                SilentPin();
                handled = true;
            }
            return IntPtr.Zero;
        }
    }
}
