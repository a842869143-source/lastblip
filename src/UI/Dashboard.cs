using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;

namespace LastBlip
{
    internal enum Mode { Live, Pinned, Paused, Demo, Replay }

    internal sealed class LogRow : INotifyPropertyChanged
    {
        public PointEvent Source { get; private set; }
        public string Time { get; private set; }
        public string Lane { get; private set; }
        public string Shape { get; private set; }
        public Brush Color { get; private set; }
        public string Text { get; private set; }
        public event PropertyChangedEventHandler PropertyChanged;

        public LogRow(PointEvent e, Words w, bool masked)
        {
            Source = e;
            Lane = w.Lane(e.Lane);
            Text = w.Flow(e, masked);
            Color = Art.Dark[(int)e.Lane];
            Shape = Art.Shapes[(int)e.Lane];
        }
        public void Tick(Words w, long origin, bool replay)
        {
            Time = replay ? Words.Offset(Source.At - origin) : w.Stamp(Source.At - origin);
            if (PropertyChanged != null) PropertyChanged(this, new PropertyChangedEventArgs("Time"));
        }
        public override string ToString() { return Time + " " + Lane + " " + Text; }
    }

    internal sealed class Dashboard
    {
        public const int Width = 984, Height = 683;
        public readonly Grid Root;
        public readonly ListBox Log;
        public readonly WatchPanel Repeats;
        private readonly Plot plot = new Plot();
        private readonly string[] filters = { "All", "FocusFilter", "SoundFilter", "OutputFilter", "UsbFilter" };
        private List<LogRow> rows = new List<LogRow>();
        private bool changing;
        private Words w;
        public event Action<PointEvent> Choose;
        public event Action<Track?> Filter;
        private string T(string en, string zh) { return w.T(en, zh); }
        public TItem Get<TItem>(string id) where TItem : FrameworkElement { return (TItem)Root.FindName(id); }
        public Button B(string id) { return Get<Button>(id); }
        private TextBlock Text(string id) { return Get<TextBlock>(id); }

        public Dashboard()
        {
            using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Shell.xaml"))
                Root = (Grid)XamlReader.Load(stream);
            Get<ContentControl>("Brand").Content = new Image { Source = Art.Logo() };
            Get<Grid>("PlotHost").Children.Add(plot);
            Repeats = new WatchPanel(Get<Grid>("WatchHost"));
            plot.Click = Select;
            Log = Get<ListBox>("Log");
            Log.SelectionChanged += delegate
            {
                var row = Log.SelectedItem as LogRow;
                if (row != null && !changing) Select(row.Source);
            };
            // An already highlighted live row should pin on a deliberate click too.
            Log.PreviewMouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
            {
                var item = ItemsControl.ContainerFromElement(Log, e.OriginalSource as DependencyObject) as ListBoxItem;
                if (item != null && item.IsSelected && item.Content is LogRow)
                    Select(((LogRow)item.Content).Source);
            };
            Log.PreviewKeyDown += delegate(object s, KeyEventArgs e)
            {
                if (e.Key == Key.Enter && Log.SelectedItem is LogRow)
                {
                    Select(((LogRow)Log.SelectedItem).Source);
                    e.Handled = true;
                }
            };
            for (int i = 0; i < filters.Length; i++)
            {
                int n = i;
                B(filters[i]).Click += delegate
                {
                    if (Filter != null) Filter(n == 0 ? (Track?)null : (Track)(n - 1));
                };
            }
        }

        private void Select(PointEvent e) { if (Choose != null) Choose(e); }

        public void Navigate(Watch watch, bool open, bool demo, bool running, long now)
        {
            string suffix = watch == null || demo || !watch.HasSession ? "" :
                (watch.Active ? "  ● " : "  ·  ") + watch.Count;
            B("MinuteTab").Content = T("Last minute", "最近一分钟");
            B("RepeatTab").Content = T("Repeats", "重复观察") + suffix;
            B("MinuteTab").Foreground = open ? Art.Muted : Art.Blue;
            B("MinuteTab").Background = open ? Brushes.Transparent : Art.SoftBlue;
            B("RepeatTab").Foreground = open ? Art.Blue : Art.Muted;
            B("RepeatTab").Background = open ? Art.SoftBlue : Brushes.Transparent;
            foreach (var id in new [] { "Tracks", "TimelineFilters", "TimelineRows" })
                Get<FrameworkElement>(id).Visibility = open ? Visibility.Collapsed : Visibility.Visible;
            Get<Grid>("WatchHost").Visibility = open ? Visibility.Visible : Visibility.Collapsed;
            if (open) Repeats.Show(w, watch, demo, running, now);
            else Repeats.Forget();
        }

        public void Show(Words words, Frame frame, PointEvent selected, Track? filter,
                         Mode mode, bool running, bool bound, string health, bool synthetic,
                         Slice received = null, Watch watch = null, bool open = false, long now = 0)
        {
            bool langChange = w != words;
            w = words;
            Navigate(watch, open, mode == Mode.Demo, running, now);
            bool replay = mode == Mode.Replay;
            bool preview = mode == Mode.Demo || replay;
            bool paused = mode == Mode.Paused;
            bool live = mode == Mode.Live;
            var modeText = Text("Mode");
            modeText.Text = live ? T("Live", "实时") : paused ? T("Paused", "已暂停") :
                mode == Mode.Pinned ? T("Pinned", "已固定") : replay && !synthetic ? T("Replay", "回放") :
                replay ? T("Demo replay", "演示回放") : T("Demo", "演示");
            var tint = live ? "#006455" : preview ? "#7142A4" : paused ? "#475A6D" : "#2155C9";
            modeText.Foreground = Art.Brush(tint);
            Get<System.Windows.Shapes.Ellipse>("Dot").Fill = modeText.Foreground;
            Get<Border>("StatusPill").Background = Art.Brush(live ? "#DAF5EC" : preview ? "#F1E8FC" :
                paused ? "#E3EAF0" : "#E8F0FF");
            B("DemoButton").Content = T("Try demo", "看演示");
            B("DemoButton").Visibility = mode == Mode.Demo ? Visibility.Collapsed : Visibility.Visible;
            B("ReadButton").Content = T("Read code", "读取回放码");
            B("Language").Content = T("中文", "English");
            B("TrayButton").Content = T("Hide to tray", "收至托盘");
            B("Pin").Content = live ? T("Pin last minute", "固定最近一分钟") :
                paused ? T("Start watching", "开始观察") :
                preview ? T("Exit preview", "退出预览") : T("Back to live", "返回实时");
            Text("KeyHint").Text = preview ? running ? T("Live in background", "后台仍在观察") :
                T("Sensors off", "未开启观察") : !running ? "" :
                !bound ? T("Hotkey unavailable", "快捷键被占用") :
                live ? "Ctrl + Shift + F8" : T("Ctrl + Shift + F8 to re-pin", "再按 Ctrl + Shift + F8 更新");
            B("Share").Content = T("Share safely…", "脱敏分享…");
            B("Share").IsEnabled = selected != null;
            B("Help").Content = T("How it works", "使用说明");
            B("Clear").Content = T("Clear", "清空");
            B("Clear").ToolTip = T("Clear history, pinned minute and repeats.", "清空实时记录、固定片段和重复观察。");
            B("Clear").IsEnabled = running;
            B("Pause").Content = running ? T("Pause & clear", "暂停并清空") : T("Start watching", "开始观察");
            Text("Privacy").Text = T("Names hidden in exports", "导出会替换名称");
            Text("Health").Text = (frame.Trimmed ? T("Some rows omitted   ·   ", "部分事件已省略   ·   ") : "") + health;
            Text("Health").ToolTip = Text("Health").Text;
            if (open)
            {
                // Keep the hidden timeline empty while the watch is on screen.
                frame = new Frame(0, new PointEvent[0]);
                selected = null;
            }
            var spacing = received != null && received.Center == selected ? received.Rhythm : null;
            Text("SpacingNote").Visibility = spacing == null ? Visibility.Collapsed : Visibility.Visible;
            Text("SpacingNote").Text = spacing == null ? "" : w.Pattern(spacing) + "\n" + w.Intervals(spacing) + "\n" + w.Example(spacing);
            for (int n = 0; n < filters.Length; n++)
            {
                var b = B(filters[n]);
                b.Content = n == 0 ? T("All events", "全部事件") : w.Lane((Track)(n - 1));
                bool active = n == 0 ? !filter.HasValue : (Track)(n - 1) == filter;
                b.Foreground = active ? Art.Blue : Art.Muted;
                b.Background = active ? Art.SoftBlue : Brushes.Transparent;
            }
            plot.Frame = frame;
            plot.W = w;
            plot.Small = replay;
            plot.Filter = filter;
            plot.Selected = selected;
            plot.InvalidateVisual();

            changing = true;
            try
            {
                var entries = frame.Events.Reverse().Where(e => !filter.HasValue || e.Lane == filter.Value).ToArray();
                bool replace = langChange || !entries.SequenceEqual(rows.Select(r => r.Source));
                if (replace) rows = entries.Select(e => new LogRow(e, w, replay)).ToList();
                foreach (var row in rows) row.Tick(w, replay ? Slice.Radius : frame.End, replay);
                if (replace) Log.ItemsSource = rows;
                var target = rows.FirstOrDefault(r => r.Source == selected);
                bool moved = target != Log.SelectedItem;
                Log.SelectedItem = target;
                if (moved && target != null) Log.ScrollIntoView(target);
            }
            finally { changing = false; }
            Get<StackPanel>("Empty").Visibility = selected != null ? Visibility.Collapsed : Visibility.Visible;
            if (selected == null) Empty(paused, filter, live);
            else Evidence(frame, selected, replay);
        }

        private void Empty(bool paused, Track? filter, bool live)
        {
            Text("EmptyTitle").Text = paused ? T("Watching is off", "观察已暂停") :
                filter.HasValue ? T("No events in this track", "这条轨道暂无事件") :
                live ? T("Waiting for a change", "等待第一次变化") : T("No events in this minute", "这一分钟内没有记录");
            Text("EmptyHelp").Text = paused ? T("The live history and your pin are cleared.", "实时记录和固定片段已清空。") :
                filter.HasValue ? T("Switch tracks to see other events.", "切换轨道查看其他事件。") :
                live ? T("Switch to another app and come back. Its name will appear here.", "切换到另一个应用再回来，这里就会显示它的名字。") :
                T("Go back to live to try again.", "返回实时界面后再试。");
            B("EmptyAction").Content = filter.HasValue ? T("Show all", "查看全部") : T("See a 420 ms interruption", "看看 420 毫秒的切窗示例");
            Text("Finding").Text = T("Catch a short interruption", "下次出问题时");
            Text("Detail").Text = T("Start before the problem happens.", "提前打开 LastBlip，收至系统托盘。");
            Text("Around").Text = T("When it happens", "刚才发生了什么？");
            var near = Get<StackPanel>("Near");
            near.Children.Clear();
            near.Children.Add(new TextBlock { Text = T("Pin the last minute with the button or hotkey. Open the tray icon later and choose a mark.",
                "点固定按钮或使用快捷键，保留最近一分钟。稍后从托盘打开，选中时间线上的标记。"),
                TextWrapping = TextWrapping.Wrap, LineHeight = 21 });
            Text("Hint").Text = T("Only changes since launch are visible. No screen, keystrokes or audio are recorded.",
                "只能看到启动后的变化。不截屏，不记录按键，不录制声音。");
        }

        private void Evidence(Frame frame, PointEvent selected, bool masked)
        {
            Text("Finding").Text = w.Title(frame, selected);
            Text("Detail").Text = w.Detail(frame, selected, masked);
            Text("Hint").Text = w.Hint(frame, selected);
            var box = Get<StackPanel>("Near");
            box.Children.Clear();
            var trip = frame.ReturnAt(selected);
            var nearby = frame.Nearby(selected).Where(e => e != selected &&
                (trip == null || (e != trip.Out && e != trip.Back))).ToArray();
            Text("Around").Text = T("Nearby  ·  ±2 s", "附近的变化  ·  前后 2 秒") + (nearby.Length > 3 ?
                T("  ·  nearest 3 of ", "  ·  最近 3 条，共 ") + nearby.Length + T("", " 条") : "");
            if (nearby.Length == 0)
                box.Children.Add(new TextBlock { Text = T("No other changes observed.", "没有观察到其他变化。"), Foreground = Art.Muted });
            foreach (var e in nearby.OrderBy(x => Math.Abs(x.At - selected.At)).Take(3).OrderBy(x => x.At))
            {
                var line = new DockPanel { Margin = new Thickness(0, 2, 0, 2) };
                line.Children.Add(new TextBlock { Text = Words.Offset(e.At - selected.At), Width = 82, FontSize = 13, Foreground = Art.Muted });
                line.Children.Add(new TextBlock { Text = w.Lane(e.Lane), Width = 64, FontSize = 13,
                    FontWeight = FontWeights.SemiBold, Foreground = Art.Dark[(int)e.Lane] });
                string text = w.Flow(e, masked);
                line.Children.Add(new TextBlock { Text = text, ToolTip = text, FontSize = 13,
                    TextTrimming = TextTrimming.CharacterEllipsis });
                box.Children.Add(line);
            }
        }
    }
}
