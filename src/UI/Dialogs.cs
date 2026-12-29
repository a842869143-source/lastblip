using System;
using System.IO;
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
        private void Present(string title,Border body)
        {
            var view = new Viewbox { Child=body,StretchDirection=StretchDirection.DownOnly,
                MaxHeight=Math.Max(280,SystemParameters.WorkArea.Height-70),
                MaxWidth=Math.Max(300,SystemParameters.WorkArea.Width-36) };
            var dialog=new Window { Title=title+"  ·  LastBlip",Owner=owner,Content=view,Background=body.Background,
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
            var preview = new Border {BorderBrush=Colors.Line,BorderThickness=new Thickness(1)};
            var toggle = new Button { Padding=new Thickness(10,5,10,5), Foreground=Colors.Accent,
                HorizontalAlignment=HorizontalAlignment.Left, Margin=new Thickness(0,0,0,8) };
            bool textMode=false;
            Action updatePreview=delegate
            {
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
            page.Children.Add(toggle);
            updatePreview();
            var scroller = new ScrollViewer {Content=preview,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,
                MaxHeight=Math.Max(260,SystemParameters.WorkArea.Height-340),Focusable=false};
            // Keep the complete preview at a readable size with the actions in reach.
            if (ShareCard.Height(slice,w)+2>scroller.MaxHeight)
                page.Width+=SystemParameters.VerticalScrollBarWidth;
            preview.HorizontalAlignment=HorizontalAlignment.Left;
            page.Children.Add(scroller);
            toggle.Click+=delegate { textMode=!textMode; updatePreview(); scroller.ScrollToHome(); };
            string explanation=T("Up to 9 events within ±2 s. Copied text includes the code. Nothing is sent automatically.",
                "仅分享前后各 2 秒内的最多 9 条事件。文字包含回放码，不会自动发送。");
            var status=Note(explanation);
            if (slice.Rhythm!=null)
            {
                var original=slice;
                var include=new CheckBox {Content=T("Include gaps between captures (LB2)","附上各次捕获之间的间隔（LB2）"),
                    IsChecked=true,VerticalContentAlignment=VerticalAlignment.Center,Margin=new Thickness(0,15,0,3)};
                RoutedEventHandler change=delegate
                {
                    slice=include.IsChecked==true ? original : original.WithSpacing(null);
                    updatePreview();
                    scroller.ScrollToHome();
                    status.Text=slice.Rhythm==null ? T("Single clip only. This LB1 code works with LastBlip v0.1.",
                        "仅保留选中的片段。此 LB1 回放码可用于 LastBlip v0.1。") : explanation;
                    status.Foreground=Colors.Muted;
                };
                include.Checked+=change;
                include.Unchecked+=change;
                page.Children.Add(include);
            }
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
            actions.Children.Add(ButtonFor(T("Copy text","复制文字"),"document",true,() =>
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
            return Body(page,true);
        }

        public Slice Read()
        {
            Slice result=null;
            ClipPair pair=null;
            var view=ReaderView(s=>result=s,p=>pair=p);
            Present(T("Read a replay code","读取回放码"),view);
            if (pair!=null) Compare(new PairSelection(pair));
            return result;
        }
        internal Border ReaderView(Action<Slice> open,Action<ClipPair> compare=null)
        {
            var page=new StackPanel {Width=482};
            page.Children.Add(Heading(T("Paste a replay code","粘贴回放码"),"code"));
            page.Children.Add(Note(T("Paste a code or report. To compare older LB1 or LB2 codes with the same trigger, paste one per line.",
                "粘贴回放码或完整报告。也可分两行粘贴同类触发的 LB1 或 LB2 旧码，直接对照。")));
            var input=new TextBox {Height=110,AcceptsReturn=true,TextWrapping=TextWrapping.Wrap,MaxLength=2048,
                Padding=new Thickness(10),BorderThickness=new Thickness(0),Background=Brushes.Transparent,
                FontFamily=new FontFamily("Consolas, Microsoft YaHei UI"),FontSize=14,CaretBrush=Colors.Accent,
                VerticalScrollBarVisibility=ScrollBarVisibility.Auto,Foreground=Colors.Ink};
            AutomationProperties.SetName(input,T("Replay code","回放码"));
            var field=new Border {Margin=new Thickness(0,15,0,3),BorderBrush=Colors.Scroll,BorderThickness=new Thickness(1.5),
                Background=Colors.Panel,CornerRadius=new CornerRadius(8),Child=input};
            input.IsKeyboardFocusedChanged+=delegate { field.BorderBrush=input.IsKeyboardFocused ? Colors.Accent : Colors.Scroll; };
            page.Children.Add(field);
            string warning=T("The sender supplied this data. Its accuracy cannot be verified.",
                "数据由分享者提供，无法验证其真实性。");
            var note=Note(warning);
            page.Children.Add(note);
            input.TextChanged+=delegate { note.Text=warning; note.Foreground=Colors.Muted; };
            Action submit=delegate
            {
                Slice result;
                ClipPair pair;
                if (compare!=null && ClipPair.TryPaste(input.Text,out pair))
                {
                    compare(pair);
                    var dialog=Window.GetWindow(page);
                    if (dialog!=null) dialog.Close();
                }
                else if (!ClipPair.LooksLikeTwo(input.Text) && Slice.TryPaste(input.Text,out result))
                {
                    open(result);
                    var dialog=Window.GetWindow(page);
                    if (dialog!=null) dialog.Close();
                }
                else
                {
                    note.Foreground=Colors.Lanes[3];
                    note.Text=ClipPair.LooksLikeTwo(input.Text) ?
                        T("Use two complete LB1 or LB2 codes of the same trigger type. Keep demo and shared clips separate.",
                          "请用两行完整的 LB1 或 LB2，触发类型须相同。演示与实际记录不能混用。") :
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
            text.Children.Add(Note(T("Review two clips","对照或分享两段"),true));
            text.Children.Add(Note(T("Select A/B review to keep the chosen clip as B. Suggest A looks for a different result on this track. You can change either clip, swap them, or preview a Markdown report. The LB3 code includes both clips across all tracks without capture gaps. Aliases reset in each clip.",
                "点「两段对照」，选中的片段就是 B。「推荐 A」优先找出这条轨道上结果不同的片段。可以换一段、交换 A 和 B 或预览 Markdown。LB3 码包含两段的所有轨道，不带捕获间隔，代号在每段里单独编号。")));
            text.Children.Add(Note(T("Use Read code for a shared report. Two LB1 or LB2 codes on separate lines can be paired if the triggers match. Compare the timing and read the events before drawing conclusions.",
                "在「读取回放码」粘贴收到的报告。两条触发类型相同的 LB1 或 LB2 旧码也能分两行粘贴。核对两段的相对时间和事件，再判断接下来要查什么。")));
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
