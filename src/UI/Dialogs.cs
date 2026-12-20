using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Win32;

namespace LastBlip
{
    internal sealed class Dialogs
    {
        private readonly Window owner;
        private readonly Dashboard app;
        private readonly Words w;
        private string T(string en, string zh) { return w.T(en, zh); }
        public Dialogs(Window owner, Dashboard app, Words words)
        {
            this.owner = owner; this.app = app; w = words;
        }

        private static TextBlock Note(string text, bool strong = false)
        {
            return new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap, FontSize = strong ? 16 : 14,
                Foreground = strong ? Art.Ink : Art.Muted, FontWeight = strong ? FontWeights.SemiBold : FontWeights.Normal,
                LineHeight = strong ? 24 : 21, Margin = new Thickness(0, strong ? 12 : 5, 0, 0) };
        }

        private Window Panel(string title, StackPanel content)
        {
            var host = new Border { Child = content, Padding = new Thickness(22,14,22,22),
                Background = Art.Brush("#F4F8FC") };
            var view = new Viewbox { Child = host, StretchDirection = StretchDirection.DownOnly,
                MaxHeight = Math.Max(280, SystemParameters.WorkArea.Height - 65),
                MaxWidth = Math.Max(300, SystemParameters.WorkArea.Width - 36) };
            var dialog = new Window { Title = title + "  ·  LastBlip", Owner = owner, Content = view,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                ShowInTaskbar = false, SizeToContent = SizeToContent.WidthAndHeight,
                ResizeMode = ResizeMode.NoResize, FontSize = 14, FontFamily = owner.FontFamily, Icon = owner.Icon };
            dialog.Resources.MergedDictionaries.Add(app.Root.Resources);
            dialog.PreviewKeyDown += delegate(object o, KeyEventArgs e)
            {
                if (e.Key == Key.Escape) { dialog.Close(); e.Handled = true; }
            };
            return dialog;
        }

        private Button ButtonFor(string label, bool primary, Action action)
        {
            var b = new Button { Content = label, Style = (Style)app.Root.FindResource(primary ? "action" : "outline"),
                Margin = new Thickness(0, 0, 8, 0), Padding = new Thickness(13, 8, 13, 8) };
            b.Click += delegate { action(); };
            return b;
        }
        private static StackPanel Actions()
        {
            return new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0,14,0,0) };
        }

        public void Share(Slice slice)
        {
            var page = new StackPanel { Width = ShareCard.Width };
            var dialog = Panel(T("Preview before sharing", "分享前预览"), page);
            var preview = new Border { Child = ShareCard.Compose(slice, w) };
            page.Children.Add(preview);
            var code = new TextBox { Text = slice.Code, IsReadOnly = true, Background = Brushes.White, Padding = new Thickness(8,5,8,5),
                Margin = new Thickness(0,10,0,0), Foreground = Art.Ink, TextWrapping = TextWrapping.Wrap,
                BorderBrush = Art.Line, FontFamily = new FontFamily("Consolas"), FontSize = 13 };
            System.Windows.Automation.AutomationProperties.SetName(code, T("Replay code", "回放码"));
            string explanation = T("Up to 9 events within 2 s either side. Text includes the replay code. Nothing is sent automatically.",
                "最多展示前后各 2 秒内的 9 个事件。复制文字时附带回放码。不会自动发送。");
            var status = Note(explanation);
            if (slice.Rhythm != null)
            {
                var original = slice;
                var include = new CheckBox { Content = T("Include gaps between captures (LB2)", "附上各次捕获之间的间隔（LB2）"),
                    IsChecked = true, Padding = new Thickness(5,0,0,0), Foreground = Art.Ink,
                    VerticalContentAlignment = VerticalAlignment.Center, Margin = new Thickness(0,12,0,0) };
                RoutedEventHandler change = delegate
                {
                    slice = include.IsChecked == true ? original : original.WithSpacing(null);
                    preview.Child = ShareCard.Compose(slice, w);
                    code.Text = slice.Code;
                    status.Text = slice.Rhythm == null ? T("Single clip only. This LB1 code works with LastBlip v0.1.",
                        "仅保留当前片段。这个 LB1 回放码也适用于 LastBlip v0.1。") : explanation;
                    status.Foreground = Art.Muted;
                };
                include.Checked += change;
                include.Unchecked += change;
                page.Children.Add(include);
            }
            page.Children.Add(code);
            status.MinHeight = 42;
            page.Children.Add(status);
            var actions = Actions();
            page.Children.Add(actions);
            Action<Action,string> perform = (task, message) =>
            {
                try { task(); status.Text = message; status.Foreground = Art.Dark[1]; }
                catch (Exception)
                {
                    status.Text = T("Could not copy or save. Check the destination and try again.", "复制或保存失败，请检查目标后重试。");
                    status.Foreground = Art.Dark[3];
                }
            };
            actions.Children.Add(ButtonFor(T("Copy text", "复制文字"), true, () =>
                perform(() => Clipboard.SetText(w.Summary(slice)), T("Summary and code copied.", "已复制摘要和回放码。"))));
            actions.Children.Add(ButtonFor(T("Copy code", "复制回放码"), false, () =>
                perform(() => Clipboard.SetText(slice.Code), T("Code copied.", "已复制回放码。"))));
            actions.Children.Add(ButtonFor(T("Copy image", "复制图片"), false, () =>
                perform(() => Clipboard.SetImage(ShareCard.ImageOf(slice, w)), T("Image copied.", "已复制图片。"))));
            actions.Children.Add(ButtonFor(T("Save PNG", "保存 PNG"), false, delegate
            {
                var save = new SaveFileDialog { FileName = "LastBlip" + (slice.Demo ? "-demo" : "") + ".png",
                    Filter = "PNG (*.png)|*.png", AddExtension = true, DefaultExt = ".png", OverwritePrompt = true };
                if (save.ShowDialog(dialog) == true)
                    perform(() => File.WriteAllBytes(save.FileName, Art.Encode(ShareCard.ImageOf(slice,w))),
                        T("PNG saved.", "已保存 PNG。"));
            }));
            dialog.ShowDialog();
        }

        public Slice Read()
        {
            Slice result = null;
            var page = new StackPanel { Width = 480 };
            var dialog = Panel(T("Read a replay code", "读取回放码"), page);
            page.Children.Add(Note(T("Paste a LastBlip code", "粘贴 LastBlip 回放码"), true));
            page.Children.Add(Note(T("Only relative times, event types and aliases can be shown. This is a report from someone else, not verified evidence.",
                "只会显示相对时间、事件类型和代号。回放内容来自分享者，不能验证其真实性。")));
            var input = new TextBox { Height = 96, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MaxLength = 2048,
                Padding = new Thickness(8), BorderBrush = Art.Line, Margin = new Thickness(0,12,0,0),
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Foreground = Art.Ink };
            System.Windows.Automation.AutomationProperties.SetName(input, T("Replay code", "回放码"));
            page.Children.Add(input);
            var note = Note(T("You can also paste the whole text summary.", "也可以粘贴完整的文字摘要。"));
            page.Children.Add(note);
            var actions = Actions();
            actions.Children.Add(ButtonFor(T("Open replay", "查看回放"), true, delegate
            {
                if (Slice.TryPaste(input.Text, out result)) dialog.Close();
                else
                {
                    note.Foreground = Art.Dark[3];
                    note.Text = T("Invalid code. Check the last line starts with LB1 or LB2 and is complete.", "回放码无效，请检查最后一行是否以 LB1 或 LB2 开头且完整。");
                }
            }));
            actions.Children.Add(ButtonFor(T("Try a sample", "填入示例"), false, delegate
            {
                var group = Demo.Patterns().Ordered()[0];
                input.Text = group.Export(group.Latest,true).Code;
            }));
            page.Children.Add(actions);
            dialog.Loaded += delegate { input.Focus(); };
            dialog.ShowDialog();
            return result;
        }

        public void Help(string sensorStatus)
        {
            var page = new StackPanel { Width = 525 };
            var dialog = Panel(T("How it works", "使用说明"), page);
            page.Children.Add(Note(T("Catch the next interruption", "记录下一次异常"), true));
            page.Children.Add(Note(T("Start first, then hide to the tray. Ctrl + Shift + F8 silently pins up to 60 seconds. Press again to replace it. If the shortcut is busy, use the tray menu. Click the tray icon to review. Closing the window exits.",
                "提前启动，收至系统托盘。按 Ctrl + Shift + F8 静默固定最近最多 60 秒，再按一次会替换。若快捷键被占用，可用托盘右键菜单。点托盘图标查看。关闭窗口即退出。")));
            page.Children.Add(Note(T("Catch it without the shortcut", "来不及按快捷键时"), true));
            page.Children.Add(Note(T("Repeats can keep event clips for a one-hour watch. Each may contain all four tracks within ±2 seconds. Up to 12 groups of 8 clips expire one hour after stopping. Sleep stops the watch. Clear or pause to remove the clips and your pin.",
                "开启重复观察后，1 小时内自动保留触发前后各 2 秒的事件，可包含全部四条轨道。最多 12 组，每组 8 段，停止 1 小时后自动清除。电脑睡眠会结束观察。清空或暂停会同时清除片段和手动固定的记录。")));
            page.Children.Add(Note(T("What the marks mean", "标记代表什么"), true));
            page.Children.Add(Note(T("Focus tracks changes between foreground processes. It cannot tell manual switching from focus theft. Sound samples playback meters on the default multimedia output. Quiet or brief sounds and other outputs can be missed. A meter reading does not prove audibility.",
                "焦点表示前台进程变化，不能判断是否人为。声音来自默认多媒体输出的播放电平，可能漏掉短促、微弱或走其他输出的声音。读到电平不等于实际听到。")));
            page.Children.Add(Note(T("Output checks the default playback device about every 400 ms. USB tracks interface arrivals and removals by model. Same-model devices can look identical. Timing is approximate and cannot establish cause.",
                "约每 400 毫秒检查默认播放设备。USB 按型号记录设备接口的出现与消失，同型号无法区分。时间是近似值，不能据此断定原因。")));
            page.Children.Add(Note(T("What stays on this PC", "本机保留什么"), true));
            page.Children.Add(Note(T("Up to 512 recent events and one pinned minute stay in memory. Selecting a live row pins it. Back to live drops the pin. Pause & clear stops watching. No screenshots, recordings, key logging or uploads. Preview exports before sharing. Clipboard sync depends on your Windows settings.",
                "内存中最多保留最近 512 条变化和一个固定片段。点实时记录会固定，返回实时会释放片段。暂停并清空会停止观察。不截屏、不录音、不记录按键、不上传。请先预览再分享，剪贴板同步取决于 Windows 设置。")));
            page.Children.Add(Note(sensorStatus));
            var buttons = Actions();
            buttons.Children.Add(ButtonFor(T("Got it", "知道了"), true, dialog.Close));
            page.Children.Add(buttons);
            dialog.ShowDialog();
        }
    }
}
