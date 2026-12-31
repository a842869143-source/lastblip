using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Win32;

namespace LastBlip
{
    internal sealed partial class Dialogs
    {
        private readonly Window owner;
        private readonly Dashboard app;
        private readonly Words w;
        private Palette Colors { get { return app.Colors; } }
        private string T(string en, string zh) { return w.T(en, zh); }
        public Dialogs(Window owner, Dashboard app, Words words)
        {
            this.owner = owner; this.app = app; w = words;
        }

        private TextBlock Note(string text, bool strong = false)
        {
            return new TextBlock { Text=text, TextWrapping=TextWrapping.Wrap, FontSize=strong ? 16 : 14,
                Foreground=strong ? Colors.Ink : Colors.Muted, FontWeight=strong ? FontWeights.SemiBold : FontWeights.Normal,
                LineHeight=strong ? 24 : 21, Margin=new Thickness(0,strong ? 16 : 6,0,0) };
        }
        private DockPanel Heading(string text,string icon)
        {
            var heading=new DockPanel {Margin=new Thickness(0,0,0,5)};
            var mark=Icons.Make(icon,23,Colors.Accent);
            mark.Margin=new Thickness(0,0,10,0);
            heading.Children.Add(mark);
            heading.Children.Add(new TextBlock { Text=text,FontWeight=FontWeights.SemiBold,
                FontSize=21,VerticalAlignment=VerticalAlignment.Center,Foreground=Colors.Ink });
            return heading;
        }
        private Border Body(StackPanel page,bool dim = false)
        {
            var host=new Border {Child=page,Padding=new Thickness(24),Background=dim ? Colors.Rail : Colors.Canvas,
                UseLayoutRounding=true,SnapsToDevicePixels=true};
            host.Resources.MergedDictionaries.Add(app.Root.Resources);
            System.Windows.Documents.TextElement.SetFontFamily(host,new FontFamily("Segoe UI, Microsoft YaHei UI"));
            System.Windows.Documents.TextElement.SetForeground(host,Colors.Ink);
            TextOptions.SetTextFormattingMode(host,TextFormattingMode.Display);
            return host;
        }
        private void Present(string title,Border body,Window parent=null)
        {
            var view = new Viewbox { Child=body,StretchDirection=StretchDirection.DownOnly,
                MaxHeight=Math.Max(280,SystemParameters.WorkArea.Height-70),
                MaxWidth=Math.Max(300,SystemParameters.WorkArea.Width-36) };
            var dialog=new Window { Title=title+"  ·  LastBlip",Owner=parent ?? owner,Content=view,Background=body.Background,
                WindowStartupLocation=WindowStartupLocation.CenterOwner,
                ShowInTaskbar=false,SizeToContent=SizeToContent.WidthAndHeight,
                ResizeMode=ResizeMode.NoResize,FontSize=14,FontFamily=owner.FontFamily,Icon=owner.Icon };
            dialog.SourceInitialized += delegate { DesktopWindow.ApplyCaption(dialog,Colors.Night); };
            dialog.PreviewKeyDown += delegate(object o, KeyEventArgs e)
            {
                if (e.Key==Key.Escape) { dialog.Close(); e.Handled=true; }
            };
            dialog.ShowDialog();
        }
        private Button ButtonFor(string label,string icon,bool primary,Action action)
        {
            var b = new Button { Style=(Style)app.Root.FindResource(primary ? "action" : "outline"),
                Margin=new Thickness(0,0,8,0),Padding=new Thickness(14,9,14,9) };
            Icons.Label(b,label,icon,16);
            b.Click += delegate { action(); };
            return b;
        }
        private static StackPanel Actions()
        {
            return new StackPanel { Orientation=Orientation.Horizontal,Margin=new Thickness(0,15,0,0) };
        }

        public void Share(Slice slice)
        {
            Present(T("Preview before sharing","分享前预览"),ShareView(slice));
        }
        internal Border ShareView(Slice slice)
        {
            var page = new StackPanel {Width=ShareCard.Width+2};
            var original = slice;
            int mask = ReplayFiles.All;
            bool allowGaps = true;
            var toolbar=new DockPanel {Margin=new Thickness(0,0,0,10)};
            var scope=new TextBlock {Foreground=Colors.Ink,FontWeight=FontWeights.SemiBold,FontSize=16,
                VerticalAlignment=VerticalAlignment.Center};
            var preview = new Border {BorderBrush=Colors.Line,BorderThickness=new Thickness(1)};
            var toggle = new Button { Padding=new Thickness(10,5,10,5), Foreground=Colors.Accent,
                HorizontalAlignment=HorizontalAlignment.Left };
            bool textMode=false;
            Action updatePreview=delegate
            {
                scope.Text=T("Sharing " + slice.View.Events.Length + " of " + original.View.Events.Length + " events",
                    "分享 " + slice.View.Events.Length + " / " + original.View.Events.Length + " 条事件");
                AutomationProperties.SetName(scope,scope.Text);
                Icons.Label(toggle,textMode ? T("Show image preview","预览图片") : T("Preview copied text","预览复制的文字"),
                    textMode ? "photo" : "document",16);
                if (textMode)
                {
                    var field=new TextBox { IsReadOnly=true, Text=w.Summary(slice), TextWrapping=TextWrapping.Wrap,
                        FontSize=14, Width=ShareCard.Width, Padding=new Thickness(18,14,18,14),
                        Background=Colors.Canvas, Foreground=Colors.Ink, BorderThickness=new Thickness(0) };
                    System.Windows.Automation.AutomationProperties.SetName(field,T("Text to copy","将复制的文字"));
                    preview.Child=field;
                }
                else preview.Child=ShareCard.Compose(slice,w,true);
            };
            DockPanel.SetDock(toggle,Dock.Right);
            toolbar.Children.Add(toggle);
            toolbar.Children.Add(scope);
            page.Children.Add(toolbar);
            updatePreview();
            var scroller = new ScrollViewer {Content=preview,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,
                MaxHeight=Math.Max(224,SystemParameters.WorkArea.Height-375),Focusable=false};
            // Keep the complete preview at a readable size with the actions in reach.
            if (ShareCard.Height(slice,w)+2>scroller.MaxHeight)
                page.Width+=SystemParameters.VerticalScrollBarWidth;
            preview.HorizontalAlignment=HorizontalAlignment.Left;
            page.Children.Add(scroller);
            toggle.Click+=delegate { textMode=!textMode; updatePreview(); scroller.ScrollToHome(); };
            string explanation=T("Save an offline HTML replay, a Markdown report or a plain-text code. Check the tracks first.",
                "可另存为离线 HTML、Markdown 报告或纯码。请先核对预览，文件不会自动发送。");
            var status=Note(explanation);
            Action restriction=delegate {
                slice=ReplayFiles.Restrict(original,mask,allowGaps);
                updatePreview();
                scroller.ScrollToHome();
                status.Text=slice.View.Events.Length!=original.View.Events.Length ?
                    T("Partial excerpt. Only checked tracks are included. Aliases were reassigned.",
                      "已按勾选轨道生成节选并重新编号，未选轨道不会写入。") :
                    !allowGaps ? T("Just this clip. No capture gaps are included.","仅分享这一段，不含各次捕获间隔。") : explanation;
                status.Foreground=Colors.Muted;
            };
            var options=new WrapPanel {Margin=new Thickness(0,9,0,0),Orientation=Orientation.Horizontal};
            if (slice.Rhythm!=null)
            {
                var include=new CheckBox {Content=T("Capture gaps","捕获间隔"),
                    IsChecked=true,VerticalContentAlignment=VerticalAlignment.Center,Margin=new Thickness(0,5,18,5),
                    ToolTip=T("Include time between captures (LB2)","附上各次捕获之间的间隔（LB2）")};
                RoutedEventHandler change=delegate
                {
                    allowGaps=include.IsChecked==true;
                    restriction();
                };
                include.Checked+=change;
                include.Unchecked+=change;
                options.Children.Add(include);
            }
            if (original.View.Events.Any(e=>e.Lane!=original.Center.Lane))
            {
                foreach (Track lane in Enum.GetValues(typeof(Track)))
                {
                    int flag=1<<(int)lane;
                    int count=original.View.Events.Count(e=>e.Lane==lane);
                    if (count==0) continue;
                    var label=w.Lane(lane)+"  "+count;
                    bool anchor=lane==original.Center.Lane;
                    var box=new CheckBox {Content=label,IsChecked=true,IsEnabled=!anchor,
                        Foreground=Colors.Lanes[(int)lane],Margin=new Thickness(0,5,18,5)};
                    AutomationProperties.SetName(box,w.Lane(lane));
                    box.ToolTip=anchor ? T("The selected event stays in the replay.","保留所选事件所在轨道。") :
                        T("Include this track in all exports.","在所有分享格式中保留这条轨道。");
                    ToolTipService.SetShowOnDisabled(box,true);
                    RoutedEventHandler changed=delegate {
                        if (anchor) return;
                        if (box.IsChecked==true) mask |= flag; else mask &= ~flag;
                        restriction();
                    };
                    box.Checked+=changed;
                    box.Unchecked+=changed;
                    options.Children.Add(box);
                }
            }
            if (options.Children.Count>0) page.Children.Add(options);
            page.Children.Add(status);
            var actions=Actions();
            page.Children.Add(actions);
            Action<Action,string> perform=(task,message) =>
            {
                try { task(); status.Text=message; status.Foreground=Colors.Lanes[1]; }
                catch (Exception)
                {
                    status.Text=T("Could not copy or save. Check the destination and try again.","复制或保存失败，请检查目标后重试。");
                    status.Foreground=Colors.Lanes[3];
                }
            };
            actions.Children.Add(ReplayButton(page,status,()=>new ReplayFiles(slice)));
            actions.Children.Add(ButtonFor(T("Copy text","复制文字"),"document",false,() =>
                perform(() => Clipboard.SetText(w.Summary(slice)),T("Summary and code copied.","已复制摘要和回放码。"))));
            actions.Children.Add(ButtonFor(T("Copy code","复制回放码"),"copy",false,() =>
                perform(() => Clipboard.SetText(slice.Code),T("Code copied.","已复制回放码。"))));
            actions.Children.Add(ButtonFor(T("Copy image","复制图片"),"photo",false,() =>
                perform(() => Clipboard.SetImage(ShareCard.ImageOf(slice,w)),T("Image copied.","已复制图片。"))));
            actions.Children.Add(ButtonFor(T("Save PNG","保存 PNG"),"save",false,delegate
            {
                var save=new SaveFileDialog {FileName="LastBlip"+(slice.Demo ? "-demo" : "")+".png",
                    Filter="PNG (*.png)|*.png",AddExtension=true,DefaultExt=".png",OverwritePrompt=true};
                if (save.ShowDialog(Window.GetWindow(page))==true)
                    perform(() => File.WriteAllBytes(save.FileName,Art.Encode(ShareCard.ImageOf(slice,w))),
                        T("PNG saved.","已保存 PNG。"));
            }));
            foreach(Button b in actions.Children)
            {
                b.Padding=new Thickness(9,9,9,9);
                b.Margin=new Thickness(0,0,6,0);
            }
            return Body(page,true);
        }

        public Slice Read(bool invalidFile=false,ReportProblem problem=null)
        {
            Slice result=null;
            ClipPair pair=null;
            Border view=null;
            view=ReaderView(s=>result=s,p=>pair=p,invalidFile,set=>CompareReports(set,Window.GetWindow(view)),problem);
            Present(T("Open reports","读取回放码"),view);
            if (pair!=null) Compare(new PairSelection(pair));
            return result;
        }
        internal Border ReaderView(Action<Slice> open,Action<ClipPair> compare=null,bool invalidFile=false,
            Action<ReportSet> review=null,ReportProblem problem=null)
        {
            var page=new StackPanel {Width=554};
            var header=Heading(T("Open reports","读取回放码"),"code");
            page.Children.Add(header);
            page.Children.Add(Note(T("Paste a report or drop a .md or .txt file here. To compare 2–8 clips with the same trigger, select the files together or paste one LB1 or LB2 code per line.",
                "粘贴回放码或拖入 .md、.txt 报告。对照 2 至 8 段同类触发记录时，可一次选中多份文件，或每行粘贴一条 LB1 或 LB2 码。")));
            var input=new TextBox {Height=124,AcceptsReturn=true,TextWrapping=TextWrapping.Wrap,MaxLength=ReplayFiles.MaxChars,IsUndoEnabled=false,
                Padding=new Thickness(10),BorderThickness=new Thickness(0),Background=Brushes.Transparent,
                FontFamily=new FontFamily("Consolas, Microsoft YaHei UI"),FontSize=14,CaretBrush=Colors.Accent,
                VerticalScrollBarVisibility=ScrollBarVisibility.Auto,Foreground=Colors.Ink};
            AutomationProperties.SetName(input,T("Replay code","回放码"));
            var clear=ButtonFor(T("Clear input","清空输入"),"clear",false,delegate
            {
                input.Clear();
                input.Focus();
            });
            clear.Margin=new Thickness(0,0,8,0);
            clear.Padding=new Thickness(11,7,11,7);
            clear.MinHeight=36;
            clear.Visibility=Visibility.Collapsed;
            DockPanel.SetDock(clear,Dock.Right);
            header.Children.Insert(0,clear);
            var field=new Border {Margin=new Thickness(0,15,0,3),BorderBrush=Colors.Scroll,BorderThickness=new Thickness(1.5),
                Background=Colors.Panel,CornerRadius=new CornerRadius(8),Child=input};
            input.IsKeyboardFocusedChanged+=delegate { field.BorderBrush=input.IsKeyboardFocused ? Colors.Accent : Colors.Scroll; };
            page.Children.Add(field);
            string warning=T("The sender supplied this data. Its accuracy cannot be verified.",
                "数据由分享者提供，无法验证其真实性。");
            var note=Note(warning);
            AutomationProperties.SetLiveSetting(note,AutomationLiveSetting.Polite);
            page.Children.Add(note);
            if (invalidFile)
            {
                note.Foreground=Colors.Lanes[3];
                note.Text=problem==null ? T("Could not open this file. ","无法打开此文件。")+ReportFileHint() : w.ReportError(problem,true);
            }
            input.TextChanged+=delegate
            {
                clear.Visibility=input.Text.Length==0 ? Visibility.Collapsed : Visibility.Visible;
                ReportSet ready;
                note.Text=input.Text.Contains("\n") && ReportSet.TryPaste(input.Text,out ready) ?
                    w.ReportHint(ready) : warning;
                note.Foreground=Colors.Muted;
            };
            FilePicker(page,input,note,header);
            Action submit=delegate
            {
                ReportSet reports;
                ReportProblem issue;
                if (ReportSet.TryPaste(input.Text,out reports,out issue) && review!=null)
                {
                    // Keep the input available for corrections or another
                    // selection when the comparison window is dismissed.
                    review(reports);
                    input.Focus();
                    return;
                }
                ReplayFiles replay;
                if (issue==null && ReplayFiles.Parse(input.Text,out replay) && (replay.Single!=null || compare!=null))
                {
                    if (replay.Single!=null) open(replay.Single); else compare(replay.Pair);
                    var dialog=Window.GetWindow(page);
                    if (dialog!=null) dialog.Close();
                }
                else
                {
                    note.Foreground=Colors.Lanes[3];
                    note.Text=issue!=null ? w.ReportError(issue,false) : ClipPair.LooksLikeTwo(input.Text) ?
                        T("Use 2–8 complete LB1 or LB2 codes with the same trigger, one per line. Keep demo and shared clips separate.",
                          "请用 2 至 8 条完整的 LB1 或 LB2 码，每行一条，触发类型须相同。演示与实际记录不能混用。") :
                        T("Check the last line. It must start with LB1, LB2 or LB3 and be complete.",
                        "最后一行应是以 LB1、LB2 或 LB3 开头的完整回放码。");
                    input.Focus();
                }
            };
            input.PreviewKeyDown+=delegate(object sender,KeyEventArgs e) {
                if (e.Key==Key.Enter && Keyboard.Modifiers==ModifierKeys.Control) { e.Handled=true; submit(); }
            };
            var actions=Actions();
            var read=ButtonFor(T("Open replay","查看回放"),"demo",true,submit);
            read.ToolTip="Ctrl + Enter";
            actions.Children.Add(read);
            actions.Children.Add(ButtonFor(T("Try a sample","填入示例"),"repeat",false,delegate
            {
                var group=Demo.Patterns().Ordered()[0];
                input.Text=group.Export(group.Latest,true).Code;
                input.Focus(); input.SelectAll();
            }));
            actions.Children.Add(ButtonFor(T("Try A/B","双段示例"),"compare",false,delegate
            {
                var group=Demo.Patterns().Ordered()[0];
                input.Text=new PairSelection(group,group.Latest,Track.Output,true).Current.Code;
                input.Focus(); input.SelectAll();
            }));
            actions.Children.Add(ButtonFor(T("Try 4 clips","四段示例"),"all",false,delegate
            {
                input.Text=ReportSet.Example.Replace("\n",Environment.NewLine);
                input.Focus(); input.SelectAll();
            }));
            foreach (Button button in actions.Children) button.Padding=new Thickness(12,9,12,9);
            page.Children.Add(actions);
            page.Loaded+=delegate { input.Focus(); };
            return Body(page);
        }

        public void Help(string sensorStatus)
        {
            Present(T("How it works","使用说明"),HelpView(sensorStatus));
        }
        internal Border HelpView(string sensorStatus)
        {
            var page=new StackPanel {Width=545};
            page.Children.Add(Heading(T("Review the last minute","回看最近一分钟"),"timeline"));
            var text=new StackPanel {Margin=new Thickness(0,0,10,0)};
            page.Children.Add(new ScrollViewer {Content=text,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,
                VerticalScrollBarVisibility=ScrollBarVisibility.Auto,MaxHeight=Math.Max(250,SystemParameters.WorkArea.Height-265)});
            text.Children.Add(Note(T("Start first, then hide to the tray. Ctrl + Shift + F8 silently pins up to 60 seconds. Press again to replace it. The tray menu also works. Click the tray icon to review. Closing the window exits.",
                "提前启动，收至系统托盘。按 Ctrl + Shift + F8 静默固定最近最多 60 秒，再按一次会替换。若快捷键被占用，可用托盘右键菜单。点托盘图标查看。关闭窗口即退出。")));
            text.Children.Add(Note(T("Select a mark or event to pin it. Zoom to ±2 s for the fine timing. The shaded bands connect matching foreground changes. Return to live to release the pin.",
                "点选标记或记录即可固定片段，切到「前后 2 秒」可看清时间差。焦点轨道的色带连接相邻且匹配的切换。返回实时会释放固定片段。")));
            text.Children.Add(Note(T("Press Ctrl+K or Ctrl+Shift+P to find actions and cases. Search for a symptom or case number, then press Enter.",
                "按 Ctrl+K 或 Ctrl+Shift+P 查找操作和案例。输入现象或案例编号，按 Enter 打开。")));
            text.Children.Add(Note(T("Ctrl+F searches the current view for an app, device, event or alias. Enter and Shift+Enter move through matches. In live view Enter first pins the minute. Esc clears. The query is never shared. A shared clip can include nearby events hidden by the search.",
                "按 Ctrl+F 搜索当前视图中的应用、设备、事件或代号。Enter 和 Shift+Enter 切换结果。实时状态下首次按 Enter 固定这一分钟。Esc 清除。搜索词不会被分享，附近被筛掉的事件仍可能出现在分享片段中。")));
            text.Children.Add(Note(T("Summary uses local rules on the selected event. Evidence includes nearby tracks, even when filtered. Sharing recalculates the summary from the masked clip alone. Check Preview copied text first.",
                "自动摘要按本机规则生成。「事件依据」包含附近其他轨道，即使已被筛掉。分享时只用替换名称后的片段重新计算，可先点「预览复制的文字」。")));
            text.Children.Add(Note(T("Catch repeats","来不及按快捷键时"),true));
            text.Children.Add(Note(T("Choose a symptom in Repeats, adjust triggers, then start the watch explicitly. Preview example uses fictional events. If a game stays minimized, select it from recent apps in Focus.",
                "在「重复观察」选择场景，调整触发条件，再点「观察 1 小时」。「预览示例」只用虚构事件。如果游戏切走后一直没回来，在焦点菜单里选择最近用过的游戏。")));
            text.Children.Add(Note(T("Repeats can save clips from all four tracks within ±2 seconds of a trigger for an hour. Up to 12 groups of 8 clips expire one hour after stopping. Sleep stops the watch. Clear or pause to remove the clips and your pin.",
                "重复观察会在一小时内保留触发前后各 2 秒的事件，可包含全部四条轨道。最多 12 组，每组 8 段，停止 1 小时后自动清除。睡眠会结束观察。清空或暂停会同时清除片段和手动固定的记录。")));
            text.Children.Add(Note(T("Compare aligns each trigger at zero. Select a track to see its nearest extra event per clip. The trigger and its required departure are excluded. * means partial data. A missing mark only describes the saved events. Select One clip for all retained events and gaps.",
                "对齐对照以每段的触发时刻为零点。点轨道查看各段中最近的一次额外变化，触发本身和必要的切走记录除外。* 表示片段不完整，未见标记仅指保存的记录中未见。点「单段详情」查看完整记录和间隔。")));
            text.Children.Add(Note(T("Measure two events","测量两点间隔"),true));
            text.Children.Add(Note(T("Choose an event, then Shift+click another mark or row. Ctrl+M opens both selectors. Use Alt+A or Alt+B to change an endpoint. Counts exclude events tied with either endpoint. The Markdown omits names and clock times.",
                "选中一条记录，按住 Shift 点另一个标记或事件行。Ctrl+M 可直接打开测量，Alt+A、Alt+B 更换端点。两端同毫秒的其他变化单列，Markdown 不包含名称和绝对时刻。")));
            text.Children.Add(Note(T("Clip shelf   ·   Ctrl+B","片段夹   ·   Ctrl+B"),true));
            text.Children.Add(Note(T("Add a masked clip now and compare it later. The shelf holds up to eight clips in memory. Match selects the same trigger and demo status. Pausing, starting, clearing or quitting removes them. Opening the shelf alone never adds a clip.",
                "手动暂存脱敏片段，稍后再对照。片段夹最多保留 8 段。点「同类」选中触发相同且演示标记一致的片段。暂停、开始观察、清空或退出都会清除。打开片段夹不会自动添加。")));
            text.Children.Add(Note(T("Review two clips","对照或分享两段"),true));
            text.Children.Add(Note(T("Select A/B review to keep the chosen clip as B. Suggest A looks for a different result on this track. You can change either clip, swap them, or preview a Markdown report. The LB3 code includes both clips across all tracks without capture gaps. Aliases reset in each clip.",
                "点「两段对照」，选中的片段就是 B。「推荐 A」优先找出这条轨道上结果不同的片段。可以换一段、交换 A 和 B 或预览 Markdown。LB3 码包含两段的所有轨道，不带捕获间隔，代号在每段里单独编号。")));
            text.Children.Add(Note(T("In Open reports, paste 2–8 LB1 or LB2 codes on separate lines or open their .txt or .md reports together. Match the trigger in all clips. Use a focus switch away, focus return, meter rise, output switch or USB disconnect. Keep demo and shared reports separate.",
                "在「读取回放码」每行粘贴一条 LB1 或 LB2 码，或一次打开 2 至 8 份 .txt、.md 报告。请匹配同一触发类型，如焦点切走、切回、电平升高、输出切换或 USB 断开。演示与实际记录不能混用。")));
            text.Children.Add(Note(T("Three or more reports open a table in input order. Choose a cell to compare that clip as B against a suggested A on the same track. The reports may come from different sessions. Aliases are independent and capture gaps are discarded.",
                "三份以上的报告会按输入顺序列成表格。点击一格，把该段设为 B，并与同一轨道上推荐的 A 段对照。各份报告可能来自不同时间，每段代号独立，捕获间隔已去除。")));
            text.Children.Add(Note(T("In the group overview, compare all four tracks across up to eight clips. A question mark means there was too little evidence to tell. The group table omits names, capture gaps and codes.",
                "「整组对照」展示最多八段的四条轨道。问号表示片段不全，无法判断该轨道是否还有变化。整组表格不含名称、捕获间隔或回放码。")));
            text.Children.Add(Note(T("Save or open a report","保存和打开报告"),true));
            text.Children.Add(Note(T("In a single-clip preview, uncheck tracks to leave them out of every format. A partial mark stays on the excerpt. The selected event stays included.",
                "单段预览里可取消勾选轨道。所有分享格式会同步删减并标记为节选。所选事件所在轨道始终保留。")));
            text.Children.Add(Note(T("Save replay creates an offline HTML file, Markdown report or plain-text code. Open trusted HTML in a browser. For a report from an unknown sender, ask for a .txt or .md file and drop it into Open reports.",
                "「保存回放」可导出离线 HTML、Markdown 报告或纯码。可信的 HTML 用浏览器打开。来源不明时，请对方提供 .txt 或 .md 文件，拖进「读取回放码」。")));
            text.Children.Add(Note(T("Read the four tracks","如何读懂四条轨道"),true));
            text.Children.Add(Note(T("Focus records foreground process changes. It cannot tell a manual switch from focus theft. Sound measures playback levels on the default multimedia output. Quiet or brief sounds and other outputs may be missed. A reading cannot prove audibility.",
                "焦点表示前台进程变化，不能判断是否人为。声音来自默认多媒体输出的播放电平，可能漏掉短促、微弱或走其他输出的声音。读到电平不等于实际听到。")));
            text.Children.Add(Note(T("Output checks the default playback device about every 400 ms. USB tracks interface arrivals and removals by model. Identical models can look alike. Timing is approximate and cannot establish cause.",
                "约每 400 毫秒检查默认播放设备。USB 按型号记录设备接口的出现与消失，同型号无法区分。时间是近似值，不能据此断定原因。")));
            text.Children.Add(Note(T("What stays on this PC","本机保留什么"),true));
            text.Children.Add(Note(T("Up to 512 recent events and one pinned minute stay in memory. Pause & clear stops watching. No screenshots, recordings, key logging or uploads. Check the preview before sharing. Windows settings control clipboard sync.",
                "内存中最多保留最近 512 条变化和一个固定片段。暂停并清空会停止观察。不截屏、不录音、不记录按键、不上传。请先预览再分享，剪贴板同步取决于 Windows 设置。")));
            var actions=new DockPanel {Margin=new Thickness(0,18,0,0)};
            var done=ButtonFor(T("Got it","知道了"),null,true,delegate {Window.GetWindow(page).Close();});
            DockPanel.SetDock(done,Dock.Right); actions.Children.Add(done);
            var state=Note(sensorStatus);
            state.FontSize=13; state.VerticalAlignment=VerticalAlignment.Center; state.Margin=new Thickness(0,0,14,0);
            actions.Children.Add(state);
            page.Children.Add(actions);
            return Body(page);
        }
    }
}
