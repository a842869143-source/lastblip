using System;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using System.Windows.Media;

namespace LastBlip
{
    internal sealed class WatchPanel
    {
        private readonly Grid root;
        private readonly Triggers[] flags = { Triggers.Focus, Triggers.Disconnect, Triggers.Output, Triggers.Sound };
        private readonly CheckBox[] checks = new CheckBox[4];
        private readonly ComboBox focusMode = new ComboBox { Height = 29, MaxDropDownHeight = 235,
            Margin = new Thickness(10,0,0,0), VerticalContentAlignment = VerticalAlignment.Center, FontSize = 14 };
        public Func<string[]> RecentApps;
        public string FocusSource
        {
            get
            {
                var selected = focusMode.SelectedItem as ComboBoxItem;
                return selected == null || !focusMode.IsEnabled ? null : selected.Tag as string;
            }
        }
        private Words w;
        private Watch watch;
        private Series group;
        private Clip clip;
        private int revision = -1;
        private bool demo, running;
        private string T(string en, string zh) { return w.T(en, zh); }
        private TItem Get<TItem>(string id) where TItem : FrameworkElement { return (TItem)root.FindName(id); }
        private TextBlock Text(string id) { return Get<TextBlock>(id); }
        public Button B(string id) { return Get<Button>(id); }
        private void Visible(string id, bool on)
        {
            Get<FrameworkElement>(id).Visibility = on ? Visibility.Visible : Visibility.Collapsed;
        }
        public Triggers Options
        {
            get
            {
                Triggers result = Triggers.None;
                for (int i = 0; i < checks.Length; ++i) if (checks[i].IsChecked == true) result |= flags[i];
                return result;
            }
        }

        public WatchPanel(Grid host)
        {
            using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Watch.xaml"))
                root = (Grid)XamlReader.Load(stream);
            host.Children.Add(root);
            for (int i = 0; i < checks.Length; ++i)
            {
                var box = new CheckBox { IsChecked = (Triggers.Usual & flags[i]) != 0,
                    Padding = new Thickness(6,0,0,0), Height = 34, FontSize = 15,
                    Foreground = Art.Ink, VerticalContentAlignment = VerticalAlignment.Center };
                RoutedEventHandler changed = delegate
                {
                    B("Start").IsEnabled = Options != Triggers.None;
                    focusMode.IsEnabled = checks[0].IsChecked == true;
                    if (!focusMode.IsEnabled) focusMode.SelectedIndex = 0;
                };
                box.Checked += changed;
                box.Unchecked += changed;
                checks[i] = box;
                var slots = Get<StackPanel>("TriggersPanel");
                if (i == 0)
                {
                    var row = new DockPanel();
                    row.Children.Add(box);
                    row.Children.Add(focusMode);
                    slots.Children.Add(row);
                }
                else slots.Children.Add(box);
            }
            focusMode.DropDownOpened += delegate { FillSources(true); };
            focusMode.DropDownClosed += delegate
            {
                if (watch != null && !watch.HasSession) FillSources(false);
            };
        }

        internal void FillSources(bool open)
        {
            string target = FocusSource;
            focusMode.Items.Clear();
            focusMode.Items.Add(new ComboBoxItem { Content = TriggerName(Triggers.Focus) });
            var names = !open || !running || RecentApps == null ? new string[0] : RecentApps();
            if (target != null && !names.Contains(target)) names = new [] {target}.Concat(names).ToArray();
            foreach (string name in names)
            {
                string text = T("Any switch away from ", "切出此应用时捕获 · ") + name;
                // A TextBlock here becomes a VisualBrush whose source may not be
                // measured when the list closes. Keep the selected item plain text.
                string choice = name.Length > 24 ? name.Substring(0,13) + "…" + name.Substring(name.Length - 9) : name;
                var item = new ComboBoxItem { Tag = name, Content = T("Any switch away from ", "切出此应用时捕获 · ") + choice, ToolTip = text };
                AutomationProperties.SetName(item,text);
                focusMode.Items.Add(item);
            }
            if (open && names.Length == 0)
                focusMode.Items.Add(new ComboBoxItem { IsEnabled = false, Content = running ?
                    T("Switch to an app and back to list it here.", "切到另一个应用再回来，即可在此选择它。") :
                    T("Start live monitoring to list apps.", "开启实时观察后可在此选择应用。") });
            focusMode.SelectedIndex = target == null ? 0 : Array.IndexOf(names,target) + 1;
        }

        public void Forget()
        {
            if (watch == null) return;
            watch = null;
            group = null;
            clip = null;
            focusMode.Items.Clear();
            Text("ScopeNote").Text = "";
            Text("ScopeNote").ToolTip = null;
            revision = -1;
            Get<StackPanel>("GroupList").Children.Clear();
            Get<UniformGrid>("Steps").Children.Clear();
            Get<StackPanel>("ClipRows").Children.Clear();
            foreach (var name in new [] { "Pattern", "Gaps", "StepHint", "ClipTitle", "ClipInfo", "Advice" })
                Text(name).Text = "";
        }

        private string TriggerName(Triggers flag)
        {
            switch (flag)
            {
                case Triggers.Disconnect: return T("USB disconnects", "USB 断开");
                case Triggers.Output: return T("Default output changes", "默认输出变化");
                case Triggers.Sound: return T("Playback level rises", "播放电平升高");
                default: return watch != null && watch.FocusSource != null ?
                    T("Leaving ", "切出 ") + watch.FocusSource : T("Quick returns within 2 s", "2 秒内切窗又切回");
            }
        }

        private void Setup()
        {
            Text("SetupTitle").Text = T("Too quick to press the shortcut?", "一闪而过，来不及按快捷键？");
            Text("SetupDescription").Text = T("Let LastBlip keep short event clips for an hour. Come back to see which changes kept happening and how far apart they were.",
                "让 LastBlip 在接下来的一小时里自动保留短片段。回来看看哪些变化反复出现，每次隔了多久。");
            Text("SetupExample").Text = T("Example gaps  ·  minutes and seconds", "示例间隔  ·  分钟和秒");
            Text("ExampleResult").Text = T("4 focus returns · about 10 min apart", "4 次焦点切回 · 间隔约 10 分钟");
            Text("TriggerPrompt").Text = T("What should start a clip?", "哪些变化会触发捕捉？");
            for (int i = 0; i < checks.Length; ++i) checks[i].Content = TriggerName(flags[i]);
            checks[0].Content = w.Lane(Track.Focus);
            AutomationProperties.SetName(focusMode,T("Focus trigger", "焦点触发条件"));
            focusMode.ToolTip = T("Pick a recent app to catch a switch even if focus never returns.",
                "选择最近用过的应用，切走后即使不切回也能捕获。");
            Text("FocusHelp").Text = running ? T("Stays minimized? Pick a recent app in the Focus menu.",
                "切走后没回来？可在焦点下拉框中选择最近用过的应用。") : "";
            FillSources(false);
            Text("Consent").Text = (running ? "" : T("Starts live monitoring. ", "同时开启实时观察。")) +
                T("Each clip can include changes on all four tracks, up to 2 seconds before and after the trigger.",
                  "每段可能包含所有四条轨道的变化，范围为触发前后各 2 秒。");
            B("Start").Content = T("Watch for 1 hour", "观察 1 小时");
            B("Examples").Content = T("Try examples", "试试示例");
            Text("PrivacyTitle").Text = T("What stays on this PC", "本机会保留什么？");
            Text("ScopeTitle").Text = T("Event details only", "仅保留事件信息");
            Text("Scope").Text = T("Local clips show app and device names. No screenshots, audio recordings or keystrokes.",
                "本地片段可见应用和设备名称。不截屏、不录音、不记录键盘输入。");
            Text("LimitTitle").Text = T("Kept in memory", "仅在内存保留");
            Text("Limits").Text = T("Up to 12 groups of 8 clips. Clips expire one hour after watching stops. Clear, pause or quit to forget them earlier.",
                "最多 12 组，每组保留最近 8 段。停止观察 1 小时后自动清除。可提前清空、暂停或退出。");
            Text("ShareTitle").Text = T("You choose what to share", "由你选择分享内容");
            Text("ShareDetails").Text = T("Preview one clip with names replaced. You can include the gaps between captures. Nothing is uploaded.",
                "预览一段已替换名称的片段。可以附上每次捕获的间隔。不会自动上传。");
        }

        public void Show(Words words, Watch source, bool preview, bool enabled, long now)
        {
            bool redraw = w != words || source != watch || revision != source.Revision || running != enabled || demo != preview;
            if (source != watch || (!source.HasSession && revision != source.Revision)) Forget();
            w = words;
            watch = source;
            running = enabled;
            demo = preview;
            revision = source.Revision;
            if (redraw)
            {
                Visible("Setup", !watch.HasSession);
                Visible("Results", watch.HasSession);
            }
            if (!watch.HasSession) { if (redraw) Setup(); return; }
            if (focusMode.Items.Count > 0) focusMode.Items.Clear();
            string countdown = Words.Duration((int)Math.Max(0, ((watch.Active ? watch.Deadline : watch.Expires) - now + 999) / 1000));
            string status = (demo ? T("Fictional examples", "虚构示例") :
                watch.Active ? T("Watching · ", "正在观察 · 剩余 ") + countdown + T(" left", "") :
                T("Stopped · clears in ", "已停止 · 将在 ") + countdown + T("", " 后清空")) + "     /     " +
                watch.Count + T(watch.Count == 1 ? " clip" : " clips", " 个片段");
            if (Text("Status").Text != status) Text("Status").Text = status;
            if (!redraw) return;
            Visible("Stop", watch.Active && !demo);
            Visible("ClearClips", !demo);
            Visible("Leave", demo);
            B("Stop").Content = T("Stop & keep", "停止并保留");
            B("ClearClips").Content = watch.Active ? T("Stop & clear clips", "停止并清除片段") : T("Clear clips", "清除片段");
            B("ClearClips").ToolTip = T("Your pinned minute stays intact.", "不会删除手动固定的一分钟。");
            B("Leave").Content = T("Exit preview", "退出预览");
            string tracks = string.Join("  ·  ", flags.Where(f => (watch.Options & f) != 0).Select(TriggerName));
            Text("ScopeNote").Text = demo ? (running ? T("Live monitoring continues in the background.", "后台仍在实时观察。") :
                T("Sensors off. No data from your PC.", "未开启观察。示例不含你的电脑数据。")) : tracks;
            Text("ScopeNote").ToolTip = Text("ScopeNote").Text;
            Visible("Waiting", watch.Count == 0);
            Visible("Browser", watch.Count > 0);
            if (watch.Count == 0)
            {
                Text("WaitingHeading").Text = watch.Active ? T("Waiting for a match", "等待符合条件的变化") : T("No matches captured", "未捕获符合条件的变化");
                Text("WaitingMessage").Text = watch.Active ?
                    T("Hide to the tray and carry on. A clip usually appears about 3 seconds after a match. There is no sound or pop-up.",
                    "可收至托盘。符合条件的变化通常在约 3 秒后显示为片段，不会响铃或弹窗。") :
                    T("Clear clips to choose a new set of triggers. Your pinned minute is separate.", "点“清除片段”可重新选择触发条件。手动固定的片段独立保留。");
                if (watch.Limited) Text("WaitingMessage").Text += T(" Some events were missed.", " 部分变化未能记录。");
                return;
            }
            Text("GroupTitle").Text = T("Groups by capture count", "分组  /  按片段数排序");
            Text("Caution").Text = (watch.Limited ? T("Some events or groups were dropped. ", "部分事件或分组已省略。") : "") +
                T("Timing is a clue. It cannot identify the cause.", "时间和间隔只能提供线索，无法确定原因。");
            if (!watch.Groups.Contains(group)) group = watch.Ordered()[0];
            if (!group.Clips.Contains(clip)) clip = group.Latest;
            DrawGroups();
            DrawClip();
        }

        private void DrawGroups()
        {
            var list = Get<StackPanel>("GroupList");
            list.Children.Clear();
            foreach (var item in watch.Ordered())
            {
                var row = item;
                var mark = row.Latest.Mark;
                string title = w.GroupName(row);
                string kind = mark.Kind == Kind.UsbOut ? TriggerName(Triggers.Disconnect) : w.Lane(mark.Lane);
                var column = new StackPanel { Width = 221 };
                column.Children.Add(new TextBlock { Text = kind + "    /    " + row.Count + T(row.Count == 1 ? " clip" : " clips", " 段"),
                    Foreground = Art.Dark[(int)mark.Lane], FontSize = 13 });
                column.Children.Add(new TextBlock { Text = title, TextTrimming = TextTrimming.CharacterEllipsis, FontSize = 15,
                    Margin = new Thickness(0,4,0,0), Foreground = Art.Ink });
                var button = new Button { Content = column, ToolTip = title, Background = row == group ? Art.SoftBlue : Brushes.Transparent,
                    Padding = new Thickness(7,11,7,11), Margin = new Thickness(0,1,0,2) };
                AutomationProperties.SetName(button, kind + " " + title + " " + row.Count);
                button.Click += delegate
                {
                    if (watch == null || !watch.Groups.Contains(row)) return;
                    group = row;
                    clip = row.Latest;
                    foreach (Button b in list.Children) b.Background = b == button ? Art.SoftBlue : Brushes.Transparent;
                    DrawClip();
                };
                list.Children.Add(button);
            }
        }

        public Slice Selected()
        {
            return group == null || watch == null || !watch.Groups.Contains(group) || !group.Clips.Contains(clip)
                ? null : group.Export(clip,demo);
        }
        private void DrawClip()
        {
            var spacing = group.Intervals(clip);
            Text("Pattern").Text = w.Pattern(spacing);
            Text("Gaps").Text = spacing == null ? T("A second clip will show the gap.", "再次捕获后将显示间隔。") : w.Intervals(spacing);
            var steps = Get<UniformGrid>("Steps");
            steps.Children.Clear();
            steps.Columns = group.Count;
            for (int i = 0; i < group.Count; i++)
            {
                var item = group.Clips[i];
                var step = new Button { Content = "#" + (i+1), Margin = new Thickness(2,1,2,1), Padding = new Thickness(3,7,3,7) };
                AutomationProperties.SetName(step,T("Capture ", "片段 ") + (i+1));
                step.Click += delegate
                {
                    if (group == null || !group.Clips.Contains(item)) return;
                    clip = item;
                    DrawDetails();
                };
                steps.Children.Add(step);
            }
            Text("StepHint").Text = T("Choose a capture to inspect its events.", "选择一次捕获，查看当时的事件。") +
                (group.Merged > 0 ? T("   Merged ", "   已合并 ") + group.Merged + T(" nearby.", " 次密集触发。") : "") +
                (group.OlderDropped ? T("   Last 8 only.", "   仅最近 8 段。") : "");
            B("ExportClip").Content = T("Share this clip…", "分享这一段…");
            Text("ExportNote").Text = spacing == null ? T("Preview with names replaced.", "预览已替换名称的片段。") :
                T("One clip with names replaced. Gaps are optional.", "仅分享一段，替换名称，可选附上间隔。");
            DrawDetails();
        }

        private void DrawDetails()
        {
            int index = group.Clips.IndexOf(clip);
            int i = 0;
            foreach (Button b in Get<UniformGrid>("Steps").Children)
            {
                bool selected = i++ == index;
                b.Background = selected ? Art.Light[1] : Art.Brush("#294966");
                b.Foreground = selected ? Art.Ink : Brushes.White;
            }
            Text("ClipTitle").Text = "#" + (index+1) + "    " + (group.Departure ?
                T("Switched away from the selected app", "已切出选定的应用") : w.Title(clip.Context, clip.Mark));
            Text("ClipInfo").Text = T("Relative to the trigger  ·  ±2 s", "相对触发时刻  ·  前后各 2 秒") +
                (clip.Context.Trimmed ? T("   ·   Partial clip", "   ·   片段不完整") : "");
            var rows = Get<StackPanel>("ClipRows");
            rows.Children.Clear();
            foreach (var e in clip.Context.Events)
            {
                var line = new DockPanel { Margin = new Thickness(0,2,0,2) };
                line.Children.Add(new TextBlock { Text = Words.Offset(e.At - clip.Mark.At), Width = 87, Foreground = Art.Muted });
                line.Children.Add(new TextBlock { Text = w.Lane(e.Lane), Width = 75, FontWeight = FontWeights.SemiBold,
                    Foreground = Art.Dark[(int)e.Lane] });
                string detail = w.Flow(e,false);
                line.Children.Add(new TextBlock { Text = detail, ToolTip = detail, TextTrimming = TextTrimming.CharacterEllipsis,
                    FontWeight = e == clip.Mark ? FontWeights.SemiBold : FontWeights.Normal });
                rows.Children.Add(line);
            }
            Text("Advice").Text = w.Advice(group,clip);
            Get<ScrollViewer>("Excerpt").ScrollToHome();
        }
    }
}
