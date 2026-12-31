using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Automation;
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

        public LogRow(PointEvent e, Words w, bool masked, Palette colors)
        {
            Source = e;
            Lane = w.Lane(e.Lane);
            Text = w.Flow(e, masked);
            Color = colors.Lanes[(int)e.Lane];
            Shape = Art.Shapes[(int)e.Lane];
        }
        public void Tick(Words w, long origin, bool replay)
        {
            string t = replay ? Words.Offset(Source.At-origin) : w.Stamp(Source.At-origin);
            if (Time == t) return;
            Time = t;
            if (PropertyChanged != null) PropertyChanged(this, new PropertyChangedEventArgs("Time"));
        }
        public override string ToString() { return Time + " " + Lane + " " + Text; }
    }

    internal sealed class Dashboard
    {
        public const int Width = 1144, Height = 724, MinWidth = 1016, MinHeight = 622;
        internal static Size LayoutSize(double width,double height)
        {
            double scale=Math.Min(1,Math.Min(width/MinWidth,height/MinHeight));
            return new Size(width/scale,height/scale);
        }
        public readonly Grid Root;
        public readonly ListBox Log;
        public readonly WatchPanel Repeats;
        private readonly Plot plot = new Plot();
        private readonly string[] filters = { "All", "FocusFilter", "SoundFilter", "OutputFilter", "UsbFilter" };
        private List<LogRow> rows = new List<LogRow>();
        private bool changing, zoom, oldest, colored, masked, revealPending;
        private PointEvent lastDetail;
        private EventSearch search = EventSearch.Empty;
        private readonly TextBox input;
        public event Action<string> Find;
        private Mode current;
        private Words w;
        private Palette colors;
        public Palette Colors { get { return colors; } }
        public event Action<PointEvent> Choose, MeasureTo;
        private string scopeHint;
        private void ShowDistance(PointEvent e)
        {
            if (w==null || plot.Selected==null) return;
            bool pair=e!=null && e!=plot.Selected;
            var label=Text("ScopeCount");
            label.Foreground=pair ? Art.Light[1] : Palette.Scope.Muted;
            label.Text=pair ? Words.Offset(e.At-plot.Selected.At)+T("   ·   Shift+click to measure","   ·   Shift + 单击测量") : scopeHint;
        }
        internal bool InspectSecond(PointEvent e)
        {
            if (MeasureTo==null || e==null || e==plot.Selected || plot.Selected==null ||
                plot.Frame==null || Array.IndexOf(plot.Frame.Events,e)<0) return false;
            MeasureTo(e);
            return true;
        }
        public event Action<Track?> Filter;
        private string T(string en, string zh) { return w.T(en, zh); }
        public TItem Get<TItem>(string id) where TItem : FrameworkElement { return (TItem)Root.FindName(id); }
        public Button B(string id) { return Get<Button>(id); }
        private TextBlock Text(string id) { return Get<TextBlock>(id); }
        private void Visible(string id, bool on)
        {
            Get<FrameworkElement>(id).Visibility = on ? Visibility.Visible : Visibility.Collapsed;
        }
        private void Icon(string id, string icon, double size, Brush tint)
        {
            Get<ContentControl>(id).Content = Icons.Make(icon, size, tint);
        }

        public Dashboard()
        {
            using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Shell.xaml"))
                Root = (Grid)XamlReader.Load(stream);
            Get<ContentControl>("Brand").Content = new Image { Source = Art.Logo() };
            Get<Grid>("PlotHost").Children.Add(plot);
            Repeats = new WatchPanel(Get<Grid>("WatchHost"),Get<Grid>("WatchSide"),Get<Grid>("WatchActions"));
            B("AutoBrief").Click += delegate { SwitchDetails(false); };
            B("EvidenceTab").Click += delegate { SwitchDetails(true); };
            input = Get<TextBox>("Search");
            input.TextChanged += delegate
            {
                if (!changing && Find != null) Find(input.Text);
            };
            B("ClearSearch").Click += delegate { input.Clear(); input.Focus(); };
            Get<Border>("SearchBox").MouseLeftButtonDown += delegate(object sender, MouseButtonEventArgs e)
            {
                if (!e.Handled && !input.IsKeyboardFocused) input.Focus();
            };
            SetTheme(false);
            Root.SizeChanged += delegate
            {
                var rail = (ColumnDefinition)Root.FindName("RailColumn");
                if (w!=null) OrderLabel();
                Visible("QuickLabel",Root.ActualWidth >= 1110);
                rail.Width = new GridLength(Root.ActualWidth < 1080 ? 180 : 198);
                // Leave space for every filter when Try demo is visible at
                // the minimum height. Keep generous targets in taller windows.
                bool shortRail = Root.ActualHeight < 699;
                Get<StackPanel>("RailBrand").Height=shortRail?58:77;
                foreach(string id in new[]{"MinuteTab","RepeatTab","ShelfButton","ReadButton","BookButton","DemoButton","Help"})
                    B(id).Height=shortRail?33:39;
                foreach(string id in new[]{"All","FocusFilter","SoundFilter","OutputFilter","UsbFilter"})
                    B(id).Height=shortRail?32:36;
                var chart = (RowDefinition)Root.FindName("ChartRow");
                chart.Height = new GridLength(Math.Max(186,Math.Min(286,Root.ActualHeight*.315)));
            };
            plot.Hover = ShowDistance;
            plot.Click = e=> { if (Keyboard.Modifiers!=ModifierKeys.Shift || !InspectSecond(e)) Select(e); };
            Log = Get<ListBox>("Log");
            Log.SizeChanged += delegate { RevealSelected(); };
            Log.IsVisibleChanged += delegate { if (Log.IsVisible) RevealSelected(); };
            Log.SelectionChanged += delegate
            {
                var row = Log.SelectedItem as LogRow;
                if (row != null && !changing) Select(row.Source);
            };
            Log.PreviewMouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
            {
                var item = Item(e);
                if (item!=null && Keyboard.Modifiers==ModifierKeys.Shift && item.Content is LogRow &&
                    InspectSecond(((LogRow)item.Content).Source)) { e.Handled=true; return; }
                if (item != null && item.IsSelected && item.Content is LogRow)
                    Select(((LogRow)item.Content).Source);
            };
            Log.MouseMove += delegate(object s, MouseEventArgs e)
            {
                var item = Item(e);
                var row = item == null ? null : item.Content as LogRow;
                plot.FromRow(row == null ? null : row.Source);
            };
            Log.MouseLeave += delegate { plot.FromRow(null); };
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
            B("Overview").Click += delegate { zoom=false; DrawScope(); };
            B("Zoom").Click += delegate
            {
                var item = plot.Selected;
                if (item==null || current==Mode.Replay) return;
                // Selecting a live mark pins the exact same data as a row click.
                if (current == Mode.Live) Select(item);
                zoom=true;
                DrawScope();
            };
            B("Order").Click += delegate
            {
                oldest = !oldest;
                ShowList(plot.Frame,plot.Selected,plot.Filter,masked,false);
            };
        }
        internal void SearchKeyDown(object sender, KeyEventArgs e)
        {
            if (!input.IsVisible || e.Handled) return;
            if (e.Key==Key.F && Keyboard.Modifiers==ModifierKeys.Control)
            {
                input.Focus();
                input.SelectAll();
                e.Handled=true;
            }
            else if (e.Key==Key.Escape && input.Text.Length!=0)
            {
                input.Clear();
                e.Handled=true;
            }
            else if (e.Key==Key.Enter && input.IsKeyboardFocused && search.Active)
            {
                MoveMatch((Keyboard.Modifiers & ModifierKeys.Shift)!=0);
                e.Handled=true;
            }
        }
        // Enter freezes the displayed live match first. Subsequent moves follow
        // the list's sort order and wrap, including in demo and replay views.
        internal void MoveMatch(bool back)
        {
            if (rows.Count==0 || !search.Active) return;
            int n=Math.Max(0,Log.SelectedIndex);
            if (current!=Mode.Live) n=(n + rows.Count + (back ? -1 : 1)) % rows.Count;
            Select(rows[n].Source);
        }
        private void RevealSelected()
        {
            if (revealPending || Log.SelectedItem==null || !Log.IsVisible) return;
            // Wait for the virtualizing panel to learn its new viewport, then
            // look up the current row. Never hold a stale private event here.
            revealPending=true;
            Log.Dispatcher.BeginInvoke(new Action(delegate
            {
                revealPending=false;
                if (Log.IsVisible && Log.SelectedItem!=null) Log.ScrollIntoView(Log.SelectedItem);
            }),System.Windows.Threading.DispatcherPriority.Loaded);
        }
        private ListBoxItem Item(MouseEventArgs e)
        {
            return ItemsControl.ContainerFromElement(Log,e.OriginalSource as DependencyObject) as ListBoxItem;
        }
        private void Select(PointEvent e) { if (Choose != null) Choose(e); }
        public void SetTheme(bool night)
        {
            colors = new Palette(night);
            colors.Install(Root.Resources);
            Palette.Scope.Install(Get<Border>("Tracks").Resources);
            colored = true;
            Repeats.SetTheme(colors);
            Icon("SearchIcon","find",16,colors.Muted);
            Icon("QuickIcon","find",16,colors.Muted);
            Icon("ScopeIcon","capture",19,Art.Light[1]);
            Icon("HealthIcon","shield",17,colors.Muted);
            Icon("HintIcon","hint",17,colors.Muted);
            Icon("EmptyIcon","capture",32,colors.Accent);
        }
        private void Tab(Button button, bool active)
        {
            button.Foreground = active ? colors.Accent : colors.Ink;
            button.Background = active ? colors.Chosen : Brushes.Transparent;
            button.FontWeight = active ? FontWeights.SemiBold : FontWeights.Normal;
            AutomationProperties.SetItemStatus(button,active ? T("Selected","已选中") : "");
        }
        public void Navigate(Watch watch, bool open, bool demo, bool running, long now)
        {
            string suffix = watch == null || demo || !watch.HasSession ? "" : "   " + watch.Count;
            Icons.Label(B("MinuteTab"), T("Timeline","时间线"),"timeline",18);
            Icons.Label(B("RepeatTab"), T("Repeats","重复观察")+suffix,"repeat",18);
            Tab(B("MinuteTab"),!open); Tab(B("RepeatTab"),open);
            Text("Heading").Text = open ? T("Repeats","重复观察") :
                current==Mode.Replay ? T("Shared replay","片段回放") : T("Last minute","最近一分钟");
            foreach (string id in new [] { "Tracks", "TimelineFilters", "TimelineRows", "PinArea" }) Visible(id,!open);
            Visible("WatchHost",open); Visible("WatchSide",open); Visible("WatchActions",open);
            if (open) Repeats.Show(w, watch, demo, running, now);
            else Repeats.Forget();
        }

        public void Show(Words words, Frame frame, PointEvent selected, Track? filter,
                         Mode mode, bool running, bool bound, string health, bool synthetic,
                         Slice received = null, Watch watch = null, bool open = false, long now = 0, EventSearch query = null, bool canConfigure = true, int savedCount = 0)
        {
            bool langChange = w != words;
            bool replay = mode == Mode.Replay;
            bool preview = mode == Mode.Demo || replay;
            bool paused = mode == Mode.Paused;
            bool live = mode == Mode.Live;
            if (live || paused || open || replay || mode != current || selected == null) zoom=false;
            w = words;
            bool changed = current!=mode || langChange || colored;
            var previousMode = current;
            current = mode;
            search = open || paused ? EventSearch.Empty : query ?? EventSearch.Empty;
            changing = true;
            try { if (input.Text != search.Text) input.Text = search.Text; }
            finally { changing = false; }
            Visible("SearchBox",!paused);
            Visible("SearchHint",input.Text.Length==0);
            Visible("SearchKey",input.Text.Length==0);
            Visible("ClearSearch",input.Text.Length!=0);
            Text("SearchHint").Text = replay ? T("Find an alias","搜索代号") : T("Find events","搜索事件");
            input.ToolTip = T("Search this view  ·  Ctrl+F\nEnter / Shift+Enter to navigate. Esc clears.",
                "搜索当前视图  ·  Ctrl+F\n按 Enter 或 Shift+Enter 切换，Esc 清除。");
            AutomationProperties.SetName(input,Text("SearchHint").Text);
            AutomationProperties.SetAcceleratorKey(input,"Ctrl+F");
            Icons.Label(B("ClearSearch"),T("Clear search","清除搜索"),"close",14,true);
            Navigate(watch, open, mode == Mode.Demo, running, now);
            var modeText = Text("Mode");
            modeText.Text = live ? T("Live", "实时") : paused ? T("Paused", "已暂停") :
                mode == Mode.Pinned ? T("Pinned", "已固定") : replay && !synthetic ? T("Replay", "回放") :
                replay ? T("Demo replay", "演示回放") : T("Demo", "演示");
            modeText.Foreground = live ? colors.Lanes[1] : preview ? colors.Lanes[2] : paused ? colors.Muted : colors.Accent;
            Get<System.Windows.Shapes.Ellipse>("Dot").Fill = modeText.Foreground;
            Get<Border>("StatusPill").Background = live ? Art.Brush(colors.Night?"#163832":"#E3F7F0") :
                preview ? Art.Brush(colors.Night?"#33264B":"#F2ECFC") : paused ? colors.Rail : colors.Chosen;
            Icons.Label(B("DemoButton"), T("Try demo","看演示"),"demo",18);
            Visible("DemoButton",mode!=Mode.Demo);
            Icons.Label(B("BookButton"),T("Casebook","排查案例库"),"book",18);
            Icons.Label(B("ReadButton"),T("Open reports","读取回放码"),"code",18);
            B("ReadButton").ToolTip=T("Paste a code or compare up to 8 reports.","粘贴回放码或对照最多 8 份报告。");
            Icons.Label(B("ShelfButton"),T("Clip shelf","片段夹")+(savedCount>0 ? "   "+savedCount+"/8" : ""),"shelf",18);
            B("ShelfButton").ToolTip=T("Keep masked clips in memory and compare later","暂存脱敏片段，稍后对照")+"  ·  Ctrl+B";
            Icons.Label(B("Measure"),T("Measure interval","测量间隔"),"ruler",16);
            B("Measure").ToolTip=T("Choose two events in the full snapshot. Live data will be pinned.",
                "在完整快照中选择两条记录，查看时间差。实时状态下会先固定记录。")+"  ·  Ctrl+M";
            B("Measure").IsEnabled = !open && selected!=null;
            if (changed)
            {
                var quick = B("Quick");
                Text("QuickLabel").Text=T("Quick actions","快捷操作");
                AutomationProperties.SetName(quick,Text("QuickLabel").Text);
                quick.ToolTip=T("Search actions and cases","搜索操作和排查案例")+"  ·  Ctrl+K / Ctrl+Shift+P";
            }
            Icons.Label(B("Language"),T("中文","English"),"globe",17);
            Icons.Label(B("Theme"),colors.Night ? T("Light theme","浅色模式") : T("Dark theme","深色模式"),colors.Night ? "sun":"moon",18,true);
            Icons.Label(B("TrayButton"),T("Hide to tray","收至托盘"),"tray",16);
            if (changed)
            {
                B("Pin").Style=(Style)Root.FindResource(preview ? "outline" : "action");
                B("Share").Style=(Style)Root.FindResource(preview ? "action" : "outline");
            }
            Icons.Label(B("Pin"),live ? T("Pin last minute","固定最近一分钟") :
                paused ? T("Start watching","开始观察") :
                preview ? T("Exit preview","退出预览") : T("Back to live","返回实时"),
                live ? "pin" : paused ? "demo" : preview ? "leave" : "back",16);
            Text("KeyHint").Text = preview ? running ? T("Live in background", "后台仍在观察") : "" : !running ? "" :
                !bound ? T("Hotkey unavailable", "快捷键被占用") :
                live ? "Ctrl + Shift + F8" : T("Ctrl + Shift + F8 to re-pin", "再按 Ctrl + Shift + F8 更新");
            Icons.Label(B("Share"),T("Share safely","脱敏分享"),"share",15);
            B("Share").ToolTip=search.Active || filter.HasValue ?
                T("Nearby events can include filtered rows. Check the masked preview.","附近事件可能包含被隐藏的记录，请先核对脱敏预览。") :
                T("Review with names replaced before copying.","先预览替换名称后的片段，再复制或保存。");
            B("Share").IsEnabled = selected != null;
            Icons.Label(B("Help"),T("How it works","使用说明"),"help",18);
            Icons.Label(B("Clear"),T("Clear","清空"),"clear",15);
            B("Clear").ToolTip = T("Clear the timeline, pin, clip shelf and repeats.", "清空实时记录、固定片段、片段夹和重复观察。");
            B("Clear").IsEnabled = running || savedCount>0;
            Icons.Label(B("Pause"),running ? T("Pause & clear","暂停并清空") : T("Start watching","开始观察"),
                running ? "pause" : "demo",15);
            Text("Health").Text = (frame.Trimmed ? T("Some rows omitted   ·   ", "部分事件已省略   ·   ") : "") + health;
            Text("Health").ToolTip = Text("Health").Text;
            if (open)
            {
                frame = new Frame(0, new PointEvent[0]);
                selected = null;
            }
            var spacing = received != null && received.Center == selected ? received.Rhythm : null;
            Visible("SpacingNote",spacing!=null);
            Text("SpacingNote").Text = spacing == null ? "" : w.Pattern(spacing) + "\n" + w.Intervals(spacing) + "\n" + w.Example(spacing);
            Text("FilterTitle").Text=T("Filter by track","筛选轨道");
            Text("LogTitle").Text=T("Events","事件记录");
            Text("Inspector").Text=search.Active && selected==null ? T("Search tips","搜索提示") : T("Getting started","快速上手");
            if (selected == null || mode != previousMode) rowsVisible = false;
            SetDetails(selected!=null);
            bool presets = selected != null && canConfigure && (mode == Mode.Demo || watch == null || !watch.HasSession);
            Visible("UsePreset",presets);
            if (presets)
            {
                Icons.Label(B("UsePreset"),T("View preset","查看场景预设"),"repeat",14);
                B("UsePreset").ToolTip = T("Review a preset without starting a watch.","查看对应的观察条件，需手动确认后才会开始。");
            }
            Visible("Share",selected!=null);
            Icons.Label(B("Overview"),T("60 s","60 秒"),null,0);
            Icons.Label(B("Zoom"),T("±2 s","前后 2 秒"),"zoom",14);
            B("Zoom").ToolTip=T("Inspect two seconds on each side. Live data will be pinned.","查看前后各两秒。实时状态下会先固定记录。");
            var matching = search.Active ? frame.Events.Where(search.Matches).ToArray() : frame.Events;
            for (int n=0; n<filters.Length; n++)
                FilterButton(n,matching,filter);
            bool eventsChanged = plot.Frame == null || !frame.Events.SequenceEqual(plot.Frame.Events);
            DrawScope(frame,selected,filter);
            ShowList(frame,selected,filter,replay,changed);
            Visible("Empty",selected==null);
            Visible("Order",rows.Count>1);
            Visible("Log",rows.Count>0);
            if (selected==null) Empty(paused,filter,live);
            else if (selected!=lastDetail || changed || eventsChanged)
            {
                Evidence(frame,selected,replay);
                var sample = received!=null && selected==received.Center ? received : Slice.Create(frame,selected,synthetic);
                var match = Casebook.Suggest(sample);
                string label = match.Number+"   "+match.Text(w).Title;
                Text("MatchingCaseText").Text=label;
                Icon("CaseMark","book",16,colors.Accent);
                var link=B("MatchingCase");
                link.ToolTip=T("Check this symptom with a fictional example.","打开相关虚构示例，核对本机现象。");
                System.Windows.Automation.AutomationProperties.SetName(link,T("Open case ","打开案例 ")+label);
            }
            if (selected!=lastDetail || changed) Get<ScrollViewer>("DetailsScroller").ScrollToHome();
            if (selected!=lastDetail || changed)
                Icon("DetailIcon",selected==null ? "hint" : Icons.Tracks[(int)selected.Lane],18,
                    selected==null ? colors.Muted : colors.Lanes[(int)selected.Lane]);
            lastDetail=selected;
            colored=false;
        }

        private void DrawScope()
        {
            DrawScope(plot.Frame,plot.Selected,plot.Filter);
        }
        private void DrawScope(Frame frame,PointEvent e,Track? filter)
        {
            bool replay=current==Mode.Replay;
            bool small=zoom && e!=null;
            Visible("Range",!replay);
            B("Zoom").IsEnabled=e!=null;
            Tab(B("Overview"),!small); Tab(B("Zoom"),small);
            var ink=Palette.Scope;
            B("Overview").Foreground = small ? ink.Muted : ink.OnFill;
            B("Zoom").Foreground = small ? ink.OnFill : ink.Muted;
            B("Overview").Background = small ? Brushes.Transparent : ink.Fill;
            B("Zoom").Background = small ? ink.Fill : Brushes.Transparent;
            Text("ScopeLabel").Text = replay ? T("Shared events","分享片段") :
                small ? T("Selection","选中事件") : T("Activity","事件分布");
            scopeHint = replay ? T("Relative to the shared event","相对分享时刻") :
                small ? T("Centered at ","中心时刻 ") + w.Stamp(e.At-frame.End) :
                e==null ? T("Last 60 seconds","最近 60 秒") : current==Mode.Live ? T("Select a mark to pin","选中标记即可固定") : T("Select a mark to inspect","点选标记查看详情");
            Text("ScopeCount").Text=scopeHint;
            Text("ScopeCount").Foreground=ink.Muted;
            plot.Set(ink,w,frame,e,filter,replay,replay||small,
                replay ? Slice.Radius : small ? e.At : frame.End, search);
        }

        private void FilterButton(int n, PointEvent[] entries, Track? filter)
        {
            string title = n == 0 ? T("All events","全部事件") : w.Lane((Track)(n-1));
            int count = n==0 ? entries.Length : entries.Count(e => (int)e.Lane==n-1);
            bool active = n==0 ? !filter.HasValue : (Track)(n-1)==filter;
            Button b=B(filters[n]);
            string token=title+"|"+count+"|"+active+"|"+colors.Night;
            if (token==(b.Tag as string)) return;
            b.Tag=token;
            AutomationProperties.SetName(b,title);
            AutomationProperties.SetItemStatus(b,(active ? T("Selected, ","已选中，") : "")+count);
            b.Foreground=active ? colors.Ink : colors.Muted;
            b.Background=active ? colors.Canvas : Brushes.Transparent;
            b.BorderBrush=active ? colors.Line : Brushes.Transparent;
            var line=new DockPanel();
            var number=new TextBlock { Text=count.ToString(),Foreground=active ? colors.Accent : colors.Muted,
                VerticalAlignment=VerticalAlignment.Center,FontSize=12.5 };
            DockPanel.SetDock(number,Dock.Right); line.Children.Add(number);
            line.Children.Add(Icons.Make(n==0?"all":Icons.Tracks[n-1],17,n==0 ? b.Foreground : colors.Lanes[n-1]));
            line.Children.Add(new TextBlock { Text=title,Margin=new Thickness(9,0,0,0),VerticalAlignment=VerticalAlignment.Center,
                FontWeight=active?FontWeights.SemiBold:FontWeights.Normal });
            b.Content=line;
        }
        private void OrderLabel()
        {
            Icons.Label(B("Order"),oldest ? T("Oldest first","最早在前") : T("Newest first","最新在前"),
                oldest ? "sortUp":"sortDown",16,Root.ActualWidth < 1090);
            B("Order").ToolTip=oldest ? T("Show newest first","改为最新在前") : T("Show oldest first","改为最早在前");
        }
        private void ShowList(Frame frame,PointEvent selected,Track? filter,bool replay,bool force)
        {
            OrderLabel();
            changing=true;
            try
            {
                var entries = (oldest ? frame.Events.AsEnumerable() : frame.Events.Reverse())
                    .Where(e => (!filter.HasValue || e.Lane == filter.Value) && search.Matches(e)).ToArray();
                bool replace = force || masked!=replay || !entries.SequenceEqual(rows.Select(r => r.Source));
                masked=replay;
                if (replace) rows = entries.Select(e => new LogRow(e,w,replay,colors)).ToList();
                foreach (var row in rows) row.Tick(w,replay ? Slice.Radius : frame.End,replay);
                if (replace) Log.ItemsSource=rows;
                var target=rows.FirstOrDefault(r=>r.Source==selected);
                bool moved=target!=Log.SelectedItem;
                Log.SelectedItem=target;
                if (moved && target!=null)
                {
                    Log.ScrollIntoView(target);
                    if (replace) RevealSelected();
                }
                Text("LogCount").Text=search.Active && target!=null ?
                    (Log.SelectedIndex+1)+" / "+rows.Count : rows.Count.ToString();
            }
            finally { changing=false; }
        }
        private void Empty(bool paused, Track? filter, bool live)
        {
            if (search.Active)
            {
                Text("EmptyTitle").Text = T("No matching events","没有匹配的事件");
                Text("EmptyHelp").Text = filter.HasValue ? T("Try another track or a shorter name.","切换轨道或缩短关键词。") :
                    T("Try part of the name, or press Esc to clear.","输入名称的一部分，或按 Esc 清除。");
                Icons.Label(B("EmptyAction"), T("Clear search","清除搜索"),"close",15);
                Text("Finding").Text = masked ? T("Search by alias","用代号查找") : T("Search both sides of a switch","切换前后的名称都能搜到");
                Text("Detail").Text = masked ? T("Try App A or USB. Shared clips contain aliases only.","试试「应用 A」或「USB」。分享片段只含代号。") :
                    T("Try an app, a device or a track name. Only events in this view are searched.","输入应用、设备或轨道名称。只搜索当前视图中的事件。");
                Text("Around").Text = T("Keyboard","键盘操作");
                Get<StackPanel>("Near").Children.Clear();
                Get<StackPanel>("Near").Children.Add(new TextBlock { Text=T("Enter moves forward, Shift+Enter moves back. In live view the first Enter pins the minute.",
                    "Enter 下一条，Shift+Enter 上一条。实时状态下首次按 Enter 会固定这一分钟。"),TextWrapping=TextWrapping.Wrap,LineHeight=21 });
                Text("Hint").Text = T("Search stays on this device. The original timeline is preserved.","搜索词只留在本机，筛选不会改写原时间线。");
                return;
            }
            Text("EmptyTitle").Text = paused ? T("Watching is off", "观察已暂停") :
                filter.HasValue ? T("No events in this track", "这条轨道暂无事件") :
                live ? T("Waiting for a change", "等待第一次变化") : T("No events in this minute", "这一分钟内没有记录");
            Text("EmptyHelp").Text = paused ? T("The live history and your pin are cleared.", "实时记录和固定片段已清空。") :
                filter.HasValue ? T("Switch tracks to see other events.", "切换轨道查看其他事件。") :
                live ? T("Switch to another app and come back. Its name will appear here.", "切换到另一个应用再回来，这里就会显示它的名字。") :
                T("Go back to live to try again.", "返回实时界面后再试。");
            Icons.Label(B("EmptyAction"),filter.HasValue ? T("Show all", "查看全部") : T("See a 420 ms switch", "查看 420 毫秒切窗示例"),filter.HasValue ? "all" : "demo",16);
            Text("Finding").Text = T("Catch a brief interruption", "如何留住一瞬间的异常");
            Text("Detail").Text = T("Start watching before it happens, then hide LastBlip to the tray.", "提前开启观察，将 LastBlip 收至系统托盘。");
            Text("Around").Text = T("When it happens", "异常发生时");
            var near = Get<StackPanel>("Near");
            near.Children.Clear();
            near.Children.Add(new TextBlock { Text = T("Pin the last minute with the button or hotkey. Open the tray icon later and choose a mark.",
                "点固定按钮或使用快捷键，保留最近一分钟。稍后从托盘打开，选中时间线上的标记。"),
                TextWrapping = TextWrapping.Wrap, LineHeight = 21 });
            Text("Hint").Text = T("Only events since watching started are available. No screenshots, keystrokes or audio.",
                "只保留观察期间的变化。不截屏、不录音、不记录按键。");
        }

        private bool rowsVisible;
        internal bool ShowingEvidence { get { return rowsVisible; } }
        internal bool Zoomed { get { return zoom; } }

        private void SwitchDetails(bool showRows)
        {
            rowsVisible = showRows;
            SetDetails(lastDetail != null);
            Get<ScrollViewer>("DetailsScroller").ScrollToHome();
        }

        private void SetDetails(bool hasMark)
        {
            Visible("EmptyHeading",!hasMark);
            Visible("FindingMark",hasMark);
            Visible("ReadModes",hasMark);
            Visible("Reading",hasMark && !rowsVisible);
            Visible("Sources",!hasMark || rowsVisible);
            Icons.Label(B("AutoBrief"),T("Summary","自动摘要"),"document",15);
            Icons.Label(B("EvidenceTab"),T("Evidence","事件依据"),null,0);
            foreach (string id in new []{"AutoBrief","EvidenceTab"})
            {
                var b = B(id);
                bool active = (id == "EvidenceTab") == rowsVisible;
                Tab(b,active);
                b.Background = active ? colors.Canvas : Brushes.Transparent;
                b.BorderBrush = active ? colors.Line : Brushes.Transparent;
                b.Foreground = active ? colors.Accent : colors.Muted;
            }
            if (!hasMark)
            {
                Text("Observation").Text = Text("NextStep").Text = "";
                B("UsePreset").ToolTip = null;
            }
        }

        private void Evidence(Frame frame, PointEvent selected, bool masked)
        {
            var brief = w.Describe(frame,selected);
            Text("Finding").Text = w.Title(frame, selected);
            var badge=Get<Border>("FindingMark");
            int lane=(int)selected.Lane;
            badge.Background=colors.Bands[lane];
            badge.Child=Icons.Make(Icons.Tracks[lane],20,colors.Lanes[lane]);
            Text("Detail").Text = w.Detail(frame, selected, masked);
            Text("Observation").Text = brief.Observation;
            Text("FollowLabel").Text = T("Next check","下一步排查");
            Text("NextStep").Text = brief.Check;
            Text("Hint").Text = brief.Limit;
            var box = Get<StackPanel>("Near");
            box.Children.Clear();
            var nearby = frame.Nearby(selected);
            Text("Around").Text = T("All tracks  ·  ±2 s from selection","全部轨道  ·  相对选中事件前后 2 秒");
            // Bound WPF row creation during dense bursts while keeping all
            // evidence used in the text and the selected round trip.
            if (nearby.Length > Slice.MaxEvents)
            {
                var trip = frame.ReturnAt(selected);
                nearby = nearby.OrderBy(e=>e==selected || brief.Evidence.Contains(e) ||
                    (trip!=null && (e==trip.Out || e==trip.Back)) ? -1L : Math.Abs(e.At-selected.At))
                    .Take(Slice.MaxEvents).OrderBy(e=>e.At).ToArray();
                Text("Around").Text += T("  ·  9 shown","  ·  显示其中 9 条");
            }
            foreach (var e in nearby)
            {
                var entry=EventLine(w,e,selected.At,masked,e==selected,colors);
                if(e==selected) { entry.Margin=new Thickness(7,6,7,6); box.Children.Add(entry); continue; }
                var row=new Button {Content=entry,HorizontalContentAlignment=HorizontalAlignment.Stretch,
                    Padding=new Thickness(6,1,6,1), HorizontalAlignment=HorizontalAlignment.Stretch};
                row.ToolTip=T("Measure from the selected event","从选中的事件量到这里");
                AutomationProperties.SetName(row,(string)row.ToolTip+" · "+Words.Offset(e.At-selected.At)+" · "+w.Flow(e,masked));
                row.Click+=delegate { InspectSecond(e); };
                row.MouseEnter+=delegate { plot.FromRow(e); };
                row.MouseLeave+=delegate { plot.FromRow(null); };
                box.Children.Add(row);
            }
        }

        internal static FrameworkElement EventLine(Words words, PointEvent e, long at, bool aliases, bool current, Palette palette)
        {
            var line=new DockPanel { Margin=new Thickness(0,4,0,4) };
            var lane=(int)e.Lane;
            var time=new TextBlock { Text=Words.Offset(e.At-at),Width=77,FontSize=13,
                Foreground=current?palette.Accent:palette.Muted,VerticalAlignment=VerticalAlignment.Center };
            time.Typography.NumeralAlignment=FontNumeralAlignment.Tabular;
            line.Children.Add(time);
            var shape=new System.Windows.Shapes.Path { Data=Geometry.Parse(Art.Shapes[lane]),Width=8,Height=8,Stretch=Stretch.Uniform,
                Fill=palette.Lanes[lane],Margin=new Thickness(0,0,7,0),VerticalAlignment=VerticalAlignment.Center };
            line.Children.Add(shape);
            line.Children.Add(new TextBlock { Text=words.Lane(e.Lane),Width=words.Zh?46:57,FontSize=13,VerticalAlignment=VerticalAlignment.Center,
                Foreground=palette.Lanes[lane],FontWeight=FontWeights.SemiBold });
            string text=words.Flow(e,aliases);
            line.Children.Add(new TextBlock { Text=text,ToolTip=text,FontSize=13.5,TextTrimming=TextTrimming.CharacterEllipsis,
                FontWeight=current?FontWeights.SemiBold:FontWeights.Normal,Foreground=palette.Ink,VerticalAlignment=VerticalAlignment.Center });
            return line;
        }
    }
}
