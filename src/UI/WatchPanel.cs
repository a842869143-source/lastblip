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
    internal sealed partial class WatchPanel
    {
        private readonly Grid root;
        private readonly Triggers[] flags = { Triggers.Focus, Triggers.Disconnect, Triggers.Output, Triggers.Sound };
        private readonly CheckBox[] checks = new CheckBox[4];
        private readonly ComboBox focusMode = new ComboBox { Height = 34, MaxDropDownHeight = 235,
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

        private Palette colors;
        private bool repaint;
        private readonly Plot chart = new Plot();
        public void SetTheme(Palette palette)
        {
            colors = palette;
            foreach (var box in checks) box.Foreground = colors.Ink;
            Get<ContentControl>("WaitingIcon").Content = Icons.Make("capture",35,colors.Accent);
            repaint = true;
        }

        public WatchPanel(Grid host, Grid side, Grid actions)
        {
            using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Watch.xaml"))
                root = (Grid)XamlReader.Load(stream);
            host.Children.Add(root);
            var groups = Get<DockPanel>("SideRegion");
            var commands = Get<StackPanel>("Commands");
            root.Children.Remove(groups);
            root.Children.Remove(commands);
            side.Children.Add(groups);
            actions.Children.Add(commands);
            Get<Grid>("CapturePlot").Children.Add(chart);
            BindComparison();
            root.SizeChanged += delegate { FitChart(); };
            for (int i = 0; i < checks.Length; ++i)
            {
                var box = new CheckBox { IsChecked = (Triggers.Usual & flags[i]) != 0,
                    Padding = new Thickness(6,0,0,0), Height = 38, FontSize = 14,
                    Foreground = Art.Ink, VerticalContentAlignment = VerticalAlignment.Center };
                RoutedEventHandler changed = delegate
                {
                    B("Start").IsEnabled = Options != Triggers.None;
                    focusMode.IsEnabled = checks[0].IsChecked == true;
                    if (!focusMode.IsEnabled) focusMode.SelectedIndex = 0;
                    UpdatePreset();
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
            BindPresets();
            focusMode.SelectionChanged += delegate { UpdatePreset(); };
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
            ClearComparison();
            watch = null;
            group = null;
            clip = null;
            focusMode.Items.Clear();
            chart.Set(colors,w,null,null,null,false,false,0);
            Get<Grid>("Intervals").Children.Clear();
            Text("ScopeNote").Text = "";
            Text("ScopeNote").ToolTip = null;
            Text("ClipInfo").ToolTip = null;
            Text("Pattern").ToolTip = null;
            Visible("GroupOverview",false);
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
            Text("SetupTitle").Text = T("What did you notice?", "遇到了什么情况？");
            Text("TriggerPrompt").Text = T("Capture a clip when…", "触发条件");
            for (int i = 0; i < checks.Length; ++i) checks[i].Content = TriggerName(flags[i]);
            checks[0].Content = w.Lane(Track.Focus);
            AutomationProperties.SetName(focusMode,T("Focus trigger", "焦点触发条件"));
            focusMode.ToolTip = T("Pick a recent app to catch a switch even if focus never returns.",
                "选择最近用过的应用，切走后即使不切回也能捕获。");
            FillSources(false);
            UpdatePreset();
            Text("Consent").Text = (running ? "" : T("Starts live monitoring. ", "同时开启实时观察。")) +
                T("Each clip can include changes on all four tracks, up to 2 seconds before and after the trigger.",
                  "每段可能包含所有四条轨道的变化，范围为触发前后各 2 秒。");
            Icons.Label(B("Start"),T("Watch for 1 hour","观察 1 小时"),"clock",16);
            Icons.Label(B("Examples"),T("Preview example","预览示例"),"demo",16);
            Text("PrivacyTitle").Text = T("What stays on this PC", "本机会保留什么？");
            Text("ScopeTitle").Text = T("Event details only", "仅保留事件信息");
            Text("Scope").Text = T("Local clips show app and device names. No screenshots, audio recordings or keystrokes.",
                "本地片段可见应用和设备名称。不截屏、不录音、不记录键盘输入。");
            Text("LimitTitle").Text = T("Kept in memory", "仅在内存保留");
            Text("Limits").Text = T("Up to 12 groups of 8 clips. Clips expire one hour after watching stops. Clear, pause or quit to forget them earlier.",
                "最多 12 组，每组保留最近 8 段。停止观察 1 小时后自动清除。可提前清空、暂停或退出。");
            Text("ShareTitle").Text = T("You choose what to share", "由你选择分享内容");
            Text("ShareDetails").Text = T("Preview one clip, compare two or copy the whole group as a table. Names stay on this PC. Nothing is uploaded.",
                "可预览单段、对照两段或复制整组表格。名称留在本机，不会自动上传。");
        }

        public void Show(Words words, Watch source, bool preview, bool enabled, long now)
        {
            bool redraw = repaint || w != words || source != watch || revision != source.Revision || running != enabled || demo != preview;
            if (source != watch || (!source.HasSession && revision != source.Revision)) Forget();
            w = words;
            watch = source;
            running = enabled;
            demo = preview;
            revision = source.Revision;
            repaint=false;
            if (redraw)
            {
                Visible("Commands",watch.HasSession);
                Visible("SideRegion",watch.HasSession && watch.Count>0);
                Visible("SessionMeta",!demo);
                Visible("DemoState",demo && running);
                Visible("Setup", !watch.HasSession);
                Visible("Results", watch.HasSession);
            }
            if (!watch.HasSession) { if (redraw) Setup(); return; }
            if (focusMode.Items.Count > 0) focusMode.Items.Clear();
            string countdown = Words.Duration((int)Math.Max(0, ((watch.Active ? watch.Deadline : watch.Expires) - now + 999) / 1000));
            string status = (demo ? T("Fictional examples", "虚构示例") :
                watch.Active ? T("Watching · ", "正在观察 · 剩余 ") + countdown + T(" left", "") :
                T("Stopped · clears in ", "已停止 · 将在 ") + countdown + T("", " 后清空")) + "   ·   " +
                watch.Count + T(watch.Count == 1 ? " clip" : " clips", " 个片段");
            if (Text("Status").Text != status) Text("Status").Text = status;
            if (!redraw) return;
            Visible("Stop", watch.Active && !demo);
            Visible("ClearClips", !demo);
            Visible("Leave", demo);
            Icons.Label(B("Stop"),T("Stop & keep","停止并保留"),"stop",15);
            Icons.Label(B("ClearClips"),watch.Active ? T("Stop & clear clips","停止并清除片段") : T("Clear clips","清除片段"),"clear",15);
            B("ClearClips").ToolTip = T("Your pinned minute stays intact.", "不会删除手动固定的一分钟。");
            Icons.Label(B("Leave"),T("Exit preview","退出预览"),"leave",16);
            Text("DemoState").Text = running ? T("Live in background","后台仍在观察") : T("Sensors off","未开启观察");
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
            Text("GroupTitle").Text = T("Captures","捕获分组") + "     " + watch.Count + T(" total"," 段");
            Text("Caution").Text = (watch.Limited ? T("Some events or groups were dropped. ", "部分事件或分组已省略。") : "") +
                T("Timing is a clue. It cannot identify the cause.", "时间和间隔只能提供线索，无法确定原因。");
            if (!watch.Groups.Contains(group))
            {
                group = demo ? watch.Ordered().FirstOrDefault(g=>g.Latest.Mark.Kind == Presets.Example(watch.Options)) : null;
                if (group == null) group = watch.Ordered()[0];
                associated = null;
            }
            if (!group.Clips.Contains(clip)) clip = group.Latest;
            DrawGroups();
            DrawClip();
        }

        private void DrawGroups()
        {
            var list=Get<StackPanel>("GroupList");
            list.Children.Clear();
            foreach (var item in watch.Ordered())
            {
                var row=item;
                var mark=row.Latest.Mark;
                string title=w.GroupName(row);
                string kind=w.Lane(mark.Lane);
                string type=mark.Kind==Kind.UsbOut ? TriggerName(Triggers.Disconnect) : kind;
                var column=new StackPanel();
                var head=new DockPanel();
                var number=new TextBlock { Text=row.Count.ToString(),Foreground=colors.Muted,FontSize=12.5 };
                DockPanel.SetDock(number,Dock.Right);
                head.Children.Add(number);
                var tint=colors.Lanes[(int)mark.Lane];
                head.Children.Add(Icons.Make(Icons.Tracks[(int)mark.Lane],16,tint));
                head.Children.Add(new TextBlock { Text=kind,Margin=new Thickness(7,0,0,0),Foreground=tint,
                    FontSize=13,FontWeight=FontWeights.SemiBold,TextTrimming=TextTrimming.CharacterEllipsis });
                column.Children.Add(head);
                string caption=title.Replace(" ↔ ","\n↔ ").Replace(" → ","\n→ ");
                column.Children.Add(new TextBlock { Text=caption,TextTrimming=TextTrimming.CharacterEllipsis,FontSize=13.5,
                    LineHeight=19,Margin=new Thickness(0,5,0,0),Foreground=colors.Ink,FontWeight=FontWeights.Normal });
                var button=new Button { Content=column,ToolTip=type+" · "+title,Background=row==group ? colors.Chosen : Brushes.Transparent,
                    HorizontalContentAlignment=HorizontalAlignment.Stretch,Padding=new Thickness(11,10,11,10),Margin=new Thickness(1,1,2,3) };
                AutomationProperties.SetName(button,type+" "+title+" "+row.Count);
                MarkCurrent(button,row==group);
                button.Click += delegate
                {
                    if (watch==null || !watch.Groups.Contains(row)) return;
                    if (group != row) associated = null;
                    group=row;
                    clip=row.Latest;
                    foreach (Button b in list.Children)
                    {
                        b.Background = b==button ? colors.Chosen : Brushes.Transparent;
                        MarkCurrent(b,b==button);
                    }
                    DrawClip();
                };
                list.Children.Add(button);
            }
        }

        private void MarkCurrent(Button b,bool active)
        {
            AutomationProperties.SetItemStatus(b,active ? T("Selected","已选中") : "");
        }
        public PairSelection Pair()
        {
            return group==null || watch==null || !watch.Groups.Contains(group) || group.Count<2 || !group.Clips.Contains(clip)
                ? null : new PairSelection(group,clip,associated,demo);
        }

        public Slice Selected()
        {
            return group==null || watch==null || !watch.Groups.Contains(group) || !group.Clips.Contains(clip)
                ? null : group.Export(clip,demo);
        }

        // The nodes are ordered, not a continuous time scale. Put each gap between
        // its actual neighbors and keep the time away underneath its own capture.
        private void DrawClip()
        {
            var spacing=group.Intervals(clip);
            Text("Pattern").Text=w.Pattern(spacing);
            Text("Pattern").ToolTip=Text("Pattern").Text;
            Visible("GroupOverview",CanOpenOverview);
            Icons.Label(B("GroupOverview"),T("Group overview","整组对照"),"all",16);
            B("GroupOverview").ToolTip=T("Compare all four tracks across the retained clips. Preview or copy a Markdown table.",
                "一起查看各段的四条轨道，可预览或复制整组 Markdown 表格。");
            Text("Gaps").Text=spacing==null ? T("Waiting for a second capture","再次捕获后显示间隔") :
                T("Gaps in minutes and seconds","间隔（分:秒）");
            var steps=Get<UniformGrid>("Steps");
            steps.Children.Clear();
            steps.Columns=group.Count;
            var intervals=Get<Grid>("Intervals");
            intervals.Children.Clear();
            intervals.ColumnDefinitions.Clear();
            for (int i=0;i<group.Count*2;i++)
                intervals.ColumnDefinitions.Add(new ColumnDefinition());
            if (spacing!=null)
            {
                for (int i=0;i<spacing.Gaps.Length;i++)
                {
                    var slot=new Grid();
                    Grid.SetColumn(slot,2*i+1); Grid.SetColumnSpan(slot,2);
                    slot.Children.Add(new Border { Height=1.3,Background=colors.Scroll,VerticalAlignment=VerticalAlignment.Center });
                    var label=new TextBlock { Text=Words.Duration(spacing.Gaps[i]),FontSize=13.5,FontWeight=FontWeights.SemiBold,
                        Foreground=colors.Muted,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center,
                        Background=colors.Panel,Padding=new Thickness(6,0,6,0) };
                    label.Typography.NumeralAlignment=FontNumeralAlignment.Tabular;
                    slot.Children.Add(label); intervals.Children.Add(slot);
                }
            }
            for (int i=0;i<group.Count;i++)
            {
                var item=group.Clips[i];
                var trip=item.Context.ReturnAt(item.Mark);
                var body=new StackPanel();
                var badge=new Border { Width=32,Height=32,CornerRadius=new CornerRadius(16),BorderThickness=new Thickness(1),
                    Child=new TextBlock { Text=(i+1).ToString(),FontSize=14,VerticalAlignment=VerticalAlignment.Center,
                    HorizontalAlignment=HorizontalAlignment.Center } };
                body.Children.Add(badge);
                if (trip!=null && !group.Departure)
                    body.Children.Add(new TextBlock { Text=trip.Duration+" ms",Margin=new Thickness(0,5,0,0),
                        FontSize=13,HorizontalAlignment=HorizontalAlignment.Center });
                var step=new Button { Content=body,Padding=new Thickness(6,2,6,2),Tag=badge,Margin=new Thickness(1,0,1,0),
                    VerticalAlignment=VerticalAlignment.Top,HorizontalAlignment=HorizontalAlignment.Center };
                var name=T("Capture ","片段 ")+(i+1);
                AutomationProperties.SetName(step,name);
                step.ToolTip=name;
                step.Click += delegate
                {
                    if (group==null || !group.Clips.Contains(item)) return;
                    clip=item;
                    DrawDetails();
                };
                steps.Children.Add(step);
            }
            Text("StepHint").Text=T("Select a capture to see its events.","点选上方序号，查看对应片段。")+
                (group.Merged>0 ? T("   Merged ","   已合并 ")+group.Merged+T(" nearby."," 次密集触发。") : "")+
                (group.OlderDropped ? T("   Last 8 only.","   仅最近 8 段。") : "");
            Visible("ExportPair",group.Count>1);
            B("ExportClip").SetResourceReference(FrameworkElement.StyleProperty,group.Count>1?"outline":"action");
            Icons.Label(B("ExportPair"),T("A/B review","两段对照"),"compare",16);
            B("ExportPair").ToolTip=T("Pick two clips, then preview the report or share a replay code.",
                "选两段对齐复核，预览报告或分享双片段回放码。");
            Icons.Label(B("ExportClip"),T("Share this clip","分享这一段"),"share",16);
            B("ExportClip").ToolTip=spacing==null ? T("Preview with names replaced.","预览已替换名称的片段。") :
                T("One clip with names replaced. Gaps are optional.","仅分享一段，替换名称，可选附上间隔。");
            DrawComparison();
            DrawDetails();
        }

        private void DrawDetails()
        {
            int index=group.Clips.IndexOf(clip);
            HighlightRow(index);
            int i=0;
            foreach (Button b in Get<UniformGrid>("Steps").Children)
            {
                bool selected=i++==index;
                var badge=(Border)b.Tag;
                badge.Background=selected ? colors.Fill : colors.Canvas;
                badge.BorderBrush=selected ? colors.Fill : colors.Scroll;
                ((TextBlock)badge.Child).Foreground=selected ? colors.OnFill : colors.Muted;
                b.Foreground=selected ? colors.Accent : colors.Muted;
                MarkCurrent(b,selected);
            }
            Text("ClipTitle").Text=group.Departure ?
                T("Switched away from the selected app","已切出选定的应用") : w.Title(clip.Context,clip.Mark);
            Text("ClipInfo").Text=T("Capture ","片段 ")+(index+1)+T("   ·   ±2 s around the trigger","   ·   触发前后各 2 秒")+
                (clip.Context.Trimmed ? T("   ·   Partial clip","   ·   片段不完整") : "");
            if (comparison != null)
            {
                if (group.Merged>0) Text("ClipInfo").Text+=T("   ·   Merged ","   ·   已合并 ")+group.Merged+T(" nearby"," 次密集触发");
                if (group.OlderDropped) Text("ClipInfo").Text+=T("   ·   Last 8 only","   ·   仅最近 8 段");
            }
            Text("ClipInfo").ToolTip = Text("ClipInfo").Text;
            Text("EventHeading").Text=T("Events in this clip","片段内的事件");
            Text("Suggestion").Text=T("What to check","下一步排查");
            chart.Set(colors,w,clip.Context,clip.Mark,null,false,true,clip.Mark.At);
            var rows=Get<StackPanel>("ClipRows");
            rows.Children.Clear();
            foreach (var e in clip.Context.Events)
                rows.Children.Add(Dashboard.EventLine(w,e,clip.Mark.At,false,e==clip.Mark,colors));
            if (comparison!=null)
            {
                Text("Suggestion").Text=T("Group summary","分组摘要");
                Text("Advice").Text=w.Across(group,comparison);
            }
            else
            {
                Text("Suggestion").Text=T("Clip summary","片段摘要");
                var brief=w.Describe(clip.Context,clip.Mark);
                Text("Advice").Text=brief.Observation+w.T(" ","")+brief.Check;
            }
            Get<ScrollViewer>("Excerpt").ScrollToHome();
        }
    }
}
