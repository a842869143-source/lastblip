using System;
using System.IO;
using System.Linq;
using Microsoft.Win32;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace LastBlip
{
    internal sealed partial class Dialogs
    {
        public void BrowseCases(CaseFile start, Action<Slice> open, Action<Preset> configure)
        {
            Slice replay = null;
            Preset preset = Preset.Custom;
            Action<Preset> choose = null;
            if (configure != null) choose = value => preset=value;
            Present(T("Windows casebook","Windows 异常排查案例库"),
                BookView(start, sample=>replay=sample, choose));
            if (replay != null) open(replay);
            if (preset != Preset.Custom && configure != null) configure(preset);
        }

        private static TextBlock BookLine(string text, Brush ink, double size, bool bold=false)
        {
            return new TextBlock {Text=text,Foreground=ink,FontSize=size,TextWrapping=TextWrapping.Wrap,
                FontWeight=bold ? FontWeights.SemiBold : FontWeights.Normal,LineHeight=Math.Ceiling(size*1.46),
                VerticalAlignment=VerticalAlignment.Center};
        }
        private void MarkChoice(Button button, bool active)
        {
            button.Background = active ? Colors.Chosen : Brushes.Transparent;
            button.Foreground = active ? Colors.Accent : Colors.Ink;
            AutomationProperties.SetItemStatus(button,active?T("Selected","已选中"):"");
        }

        internal Border BookView(CaseFile start, Action<Slice> open, Action<Preset> configure)
        {
            var page=new StackPanel {Width=1024};
            var head=new DockPanel {Margin=new Thickness(0,0,0,15)};
            var hint=BookLine(T("Fictional replays   /   No device events in links or notes",
                "虚构回放   /   链接和排查清单不含本机事件"),Colors.Muted,13);
            DockPanel.SetDock(hint,Dock.Right);
            head.Children.Add(hint);
            head.Children.Add(Heading(T("Windows casebook","Windows 异常排查案例库"),"book"));
            page.Children.Add(head);
            var grid=new DockPanel {Height=655};
            page.Children.Add(grid);
            var nav=new StackPanel {Width=318,Margin=new Thickness(0,0,23,0)};
            DockPanel.SetDock(nav,Dock.Left);
            grid.Children.Add(nav);
            var search=new DockPanel {Margin=new Thickness(12,0,6,0)};
            var glass=Icons.Make("find",16,Colors.Muted);
            glass.Margin=new Thickness(0,0,9,0);
            search.Children.Add(glass);
            var input=new TextBox {Height=40, Padding=new Thickness(0), BorderThickness=new Thickness(0),
                VerticalContentAlignment=VerticalAlignment.Center, FontSize=14,MaxLength=80,IsUndoEnabled=false,
                Foreground=Colors.Ink,CaretBrush=Colors.Accent,Background=Brushes.Transparent};
            AutomationProperties.SetName(input,T("Search cases","搜索案例"));
            var field=new Border {Child=search, Background=Colors.Panel,CornerRadius=new CornerRadius(8),
                BorderBrush=Colors.Line, BorderThickness=new Thickness(1)};
            var placeholder=BookLine(T("Search “chime”, “USB”…","搜“掉桌面”“外放”“断连”…"),Colors.Muted,14);
            placeholder.IsHitTestVisible=false;
            var editor=new Grid();
            editor.Children.Add(input);
            editor.Children.Add(placeholder);
            var reset=new Button {Width=30,Padding=new Thickness(3),Visibility=Visibility.Collapsed};
            Icons.Label(reset,T("Clear search","清除搜索"),"close",15,true);
            reset.Click+=delegate { input.Clear();input.Focus(); };
            DockPanel.SetDock(reset,Dock.Right);
            search.Children.Add(reset);
            search.Children.Add(editor);
            input.IsKeyboardFocusedChanged+=delegate { field.BorderBrush=input.IsKeyboardFocused?Colors.Accent:Colors.Line; };
            nav.Children.Add(field);
            var filters=new UniformGrid {Columns=5,Rows=1,Margin=new Thickness(0,10,0,10)};
            nav.Children.Add(filters);
            var list=new StackPanel();
            var scroll=new ScrollViewer {Content=list, Height=552,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled};
            nav.Children.Add(scroll);
            var right=new DockPanel();
            var panel=new Border {Child=right,Background=Colors.Panel,Padding=new Thickness(22,17,21,15),
                CornerRadius=new CornerRadius(14),BorderBrush=Colors.Line,BorderThickness=new Thickness(1)};
            grid.Children.Add(panel);
            var detail=new StackPanel();
            var actions=new StackPanel {Margin=new Thickness(0,9,0,0)};
            DockPanel.SetDock(actions,Dock.Bottom);
            right.Children.Add(actions);
            var viewer=new ScrollViewer {Content=detail, VerticalScrollBarVisibility=ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled};
            right.Children.Add(viewer);
            int lane=-1;
            CaseFile current=start??Casebook.All[0];
            Action refresh=null;
            Action<CaseFile> select=null;
            Action close=delegate { var window=Window.GetWindow(page);if (window!=null) window.Close(); };
            select=delegate(CaseFile entry) {
                current=entry;
                if (!Casebook.Search(input.Text,lane).Contains(current)) { lane=-1;input.Clear(); }
                refresh();
                detail.Children.Clear();
                actions.Children.Clear();
                BookPage(detail,actions,current,select,
                    delegate {open(entry.Sample());close();},
                    configure==null ? null : new Action(delegate {configure(entry.Setup);close();}),viewer);
                viewer.ScrollToHome();
            };
            refresh=delegate {
                for(int i=0;i<filters.Children.Count;i++) MarkChoice((Button)filters.Children[i],i==lane+1);
                list.Children.Clear();
                var matches=Casebook.Search(input.Text,lane);
                foreach(var c in matches)
                {
                    bool active=c==current;
                    int track=(int)c.Lane;
                    var row=new DockPanel {VerticalAlignment=VerticalAlignment.Center};
                    var badge=Icons.Make(Icons.Tracks[track],17,Colors.Lanes[track]);
                    badge.Margin=new Thickness(0,0,9,0);
                    row.Children.Add(badge);
                    var number=BookLine(c.Number,Colors.Lanes[track],13,true);
                    number.Width=41;
                    number.FontFamily=new FontFamily("Consolas");
                    row.Children.Add(number);
                    var title=c.Text(w).Title;
                    row.Children.Add(BookLine(title,active?Colors.Accent:Colors.Ink,14,active));
                    var b=new Button {Content=row,MinHeight=43,HorizontalContentAlignment=HorizontalAlignment.Stretch,
                        Padding=new Thickness(10,4,5,4),Margin=new Thickness(0,0,0,2)};
                    MarkChoice(b,active);
                    AutomationProperties.SetName(b,c.Number+" · "+title);
                    b.Click+=delegate { select(c); };
                    list.Children.Add(b);
                    if (active) b.Loaded+=delegate { b.BringIntoView(); };
                }
                if (matches.Length==0)
                {
                    list.Children.Add(Note(T("No matches. Try “USB” or “chime”.","没找到，试试“USB”或“声音”。")));
                    var all=ButtonFor(T("Show all cases","显示全部案例"),"all",false,delegate {
                        lane=-1; input.Clear();refresh();input.Focus();
                    });
                    all.Margin=new Thickness(0,12,0,0);
                    list.Children.Add(all);
                }
            };
            for (int i=-1;i<4;i++)
            {
                int filter=i;
                var b=new Button {Height=34,Padding=new Thickness(0)};
                Icons.Label(b, i<0 ? T("All","全部") : w.Lane((Track)i), null,0);
                b.Click+=delegate { lane=filter;refresh(); };
                filters.Children.Add(b);
            }
            input.TextChanged+=delegate {
                placeholder.Visibility=input.Text.Length==0 ? Visibility.Visible : Visibility.Collapsed;
                reset.Visibility=input.Text.Length==0 ? Visibility.Collapsed : Visibility.Visible;
                refresh();
            };
            input.KeyDown+=delegate(object sender,KeyEventArgs e) {
                if (e.Key!=Key.Enter) return;
                var match=Casebook.Search(input.Text,lane).FirstOrDefault();
                if(match!=null) select(match);
                e.Handled=true;
            };
            page.PreviewKeyDown+=delegate(object sender,KeyEventArgs e) {
                if(e.Key==Key.F && Keyboard.Modifiers==ModifierKeys.Control) { input.Focus(); input.SelectAll(); e.Handled=true; }
            };
            select(current);
            return Body(page);
        }

        private void BookPage(StackPanel page, StackPanel actions, CaseFile c, Action<CaseFile> select,
                              Action open, Action setup, ScrollViewer viewer)
        {
            var words=c.Text(w);
            var top=new DockPanel();
            var setupText=BookLine(T("Preset   /   ","预设   /   ")+w.Scene(c.Setup),Colors.Muted,13);
            DockPanel.SetDock(setupText,Dock.Right);
            top.Children.Add(setupText);
            top.Children.Add(BookLine(w.Lane(c.Lane)+"    /    "+c.Number,Colors.Lanes[(int)c.Lane],14,true));
            page.Children.Add(top);
            var title=BookLine(words.Title,Colors.Ink,25,true);
            title.Margin=new Thickness(0,3,0,12);
            page.Children.Add(title);
            page.Children.Add(BookEvidence(c));
            var steps=BookLine(T("Check on your PC","在自己的电脑上核对"),Colors.Ink,16,true);
            steps.Margin=new Thickness(0,15,0,1);
            page.Children.Add(steps);
            int n=0;
            foreach (var step in new[]{words.First,words.Second})
            {
                var row=new DockPanel {Margin=new Thickness(0,6,2,0)};
                var digit=BookLine((++n).ToString(),Colors.Accent,13,true);
                digit.HorizontalAlignment=HorizontalAlignment.Center;
                row.Children.Add(new Border {Child=digit, Width=21,Height=21,CornerRadius=new CornerRadius(11),
                    Background=Colors.Chosen,VerticalAlignment=VerticalAlignment.Top,Margin=new Thickness(0,0,9,0)});
                row.Children.Add(BookLine(step,Colors.Ink,14));
                page.Children.Add(row);
            }
            var question=BookLine(words.Question,Colors.Ink,16,true);
            question.Margin=new Thickness(0,16,0,8);
            page.Children.Add(question);
            var responses=new StackPanel {Orientation=Orientation.Horizontal};
            page.Children.Add(responses);
            var advice=BookLine("",Colors.Ink,14);
            var answer=new Border {Child=advice,Background=Colors.Canvas,CornerRadius=new CornerRadius(6),
                BorderBrush=Colors.Accent, BorderThickness=new Thickness(3,0,0,0),Margin=new Thickness(0,10,0,1),
                Padding=new Thickness(12,8,12,8),Visibility=Visibility.Collapsed};
            page.Children.Add(answer);
            var related=Casebook.All.First(x=>x.Id==c.Related);
            var other=new Button {Foreground=Colors.Accent,Padding=new Thickness(1,5,5,5),HorizontalAlignment=HorizontalAlignment.Left,
                Margin=new Thickness(0,5,0,0)};
            Icons.Label(other,T("See also  ·  ","另查  ·  ")+related.Number+"  ·  "+related.Text(w).Title+"  →",null,0);
            other.Click+=delegate { select(related); };
            page.Children.Add(other);
            int choice=-1;
            var message=T("Notes and images include your answer. Links open the example.",
                          "链接只打开示例，清单和排查卡包含所选回答。");
            var status=BookLine(message,Colors.Muted,13);
            var preview=new TextBox {IsReadOnly=true,IsUndoEnabled=false,TextWrapping=TextWrapping.Wrap,Foreground=Colors.Ink,
                CaretBrush=Colors.Accent,Background=Colors.Canvas,Padding=new Thickness(10),MaxHeight=200,FontSize=13,
                BorderBrush=Colors.Line,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,Visibility=Visibility.Collapsed};
            AutomationProperties.SetName(preview,T("Checklist preview","排查清单预览"));
            Action refresh=delegate {
                int i=0;
                foreach(Button b in responses.Children) MarkChoice(b,i++==choice);
                advice.Text=T("Next check   ·   ","下一步   ·   ")+words.Next(choice);
                answer.Visibility=choice<0?Visibility.Collapsed:Visibility.Visible;
                preview.Text=c.Checklist(w,choice);
                status.Text=message;
                status.Foreground=Colors.Muted;
            };
            var icons=new[]{"tick","close","help"};
            for(int i=0;i<3;i++)
            {
                int index=i;
                var b=ButtonFor(CaseFile.Answer(w,i),icons[i],false,delegate {
                    choice=index; refresh(); page.UpdateLayout(); answer.BringIntoView();
                });
                b.Padding=new Thickness(13,7,13,7);
                responses.Children.Add(b);
            }
            var bottom=new DockPanel();
            var inspect=new Button {Foreground=Colors.Accent, Padding=new Thickness(5,4,1,4)};
            Icons.Label(inspect,T("Preview Markdown","预览 Markdown"),"document",14);
            DockPanel.SetDock(inspect,Dock.Right);
            bottom.Children.Add(inspect);
            bottom.Children.Add(status);
            actions.Children.Add(bottom);
            page.Children.Add(preview);
            inspect.Click+=delegate {
                bool show=preview.Visibility!=Visibility.Visible;
                preview.Visibility=show?Visibility.Visible:Visibility.Collapsed;
                preview.Text=c.Checklist(w,choice);
                Icons.Label(inspect,show?T("Hide Markdown","收起 Markdown"):T("Preview Markdown","预览 Markdown"),"document",14);
                if(show) viewer.ScrollToEnd(); else viewer.ScrollToHome();
            };
            Action<bool> copy=delegate(bool note) {
                var text=note ? c.Checklist(w,choice) : c.Link(w);
                try {
                    Clipboard.SetText(text.Replace("\n","\r\n"));
                    status.Text=note?T("Checklist copied.","清单已复制。"):T("Case link copied.","案例链接已复制。");
                    status.Foreground=Colors.Accent;
                }
                catch (System.Runtime.InteropServices.ExternalException) {
                    preview.Text=text; preview.Visibility=Visibility.Visible;
                    viewer.ScrollToEnd(); preview.Focus(); preview.SelectAll();
                    status.Text=T("Clipboard busy. Copy the selected text.","剪贴板忙，请手动复制所选内容。");
                }
            };
            var buttons=Actions();
            buttons.Margin=new Thickness(0,7,0,0);
            buttons.Children.Add(ButtonFor(T("Copy case link","复制案例链接"),"link",true,()=>copy(false)));
            buttons.Children.Add(ButtonFor(T("Copy checklist","复制排查清单"),"copy",false,()=>copy(true)));
            buttons.Children.Add(ButtonFor(T("Case image","排查卡"),"photo",false,delegate {
                var modal=new Dialogs(Window.GetWindow(page),app,w);
                modal.Present(T("Case image","排查卡"),modal.CardPreview(c,choice));
            }));
            buttons.Children.Add(ButtonFor(T("Open sample","打开示例"),"demo",false,open));
            var apply=ButtonFor(T("Use preset","使用预设"),"repeat",false,delegate{ if(setup!=null)setup(); });
            apply.ToolTip=setup==null ? T("Finish and clear your current watch first.","请先结束并清除本轮捕获。") :
                c.Number=="F03" ? T("Then pick the game in Focus before starting.","开始前还要在焦点菜单选中游戏。") :
                T("Opens Repeats without starting a watch.","仅打开重复观察设置，不会开始捕获。");
            apply.IsEnabled=setup!=null;
            ToolTipService.SetShowOnDisabled(apply,true);
            buttons.Children.Add(apply);
            foreach(Button button in buttons.Children) button.Padding=new Thickness(9,9,9,9);
            actions.Children.Add(buttons);
            refresh();
        }

        internal Border CardPreview(CaseFile file,int choice)
        {
            var page=new StackPanel {Width=456};
            page.Children.Add(Heading(T("Share a case","分享排查卡"),"photo"));
            var png=CaseCard.ImageOf(file,w,choice);
            var image=new Image {Source=png,Width=456,Height=570,Margin=new Thickness(0,10,0,0)};
            RenderOptions.SetBitmapScalingMode(image,BitmapScalingMode.HighQuality);
            AutomationProperties.SetName(image,file.Checklist(w,choice));
            page.Children.Add(image);
            var status=Note(T("The QR code opens only this public example.","扫码只会打开这篇公开案例。"));
            page.Children.Add(status);
            Action<Action,string> run=delegate(Action task,string done) {
                try {
                    task();
                    status.Text=done;
                    status.Foreground=Colors.Lanes[1];
                } catch(Exception) {
                    status.Text=T("Could not copy or save. Try the other option.","未能复制或保存，请尝试另一种方式。");
                    status.Foreground=Colors.Lanes[3];
                }
            };
            var row=Actions();
            row.Children.Add(ButtonFor(T("Copy image","复制图片"),"copy",true,()=>
                run(()=>Clipboard.SetImage(png),T("Image copied.","图片已复制。"))));
            row.Children.Add(ButtonFor(T("Save PNG","保存 PNG"),"save",false,delegate {
                var save=new SaveFileDialog {FileName="LastBlip-"+file.Number+w.T("-en","-zh")+".png",
                    Filter="PNG (*.png)|*.png",AddExtension=true,DefaultExt=".png",OverwritePrompt=true};
                if (save.ShowDialog(Window.GetWindow(page))==true)
                    run(()=>File.WriteAllBytes(save.FileName,Art.Encode(png)),T("PNG saved.","已保存 PNG。"));
            }));
            row.Children.Add(ButtonFor(T("Back","返回"),"back",false,delegate {
                var dialog=Window.GetWindow(page);
                if(dialog!=null)dialog.Close();
            }));
            page.Children.Add(row);
            return Body(page);
        }

        private Border BookEvidence(CaseFile c)
        {
            var sample=c.Sample();
            var box=new StackPanel();
            var ink=Palette.Scope;
            var cap=new DockPanel();
            string gaps=sample.Rhythm==null?"":T("Gaps  ","间隔  ")+string.Join(" · ",sample.Rhythm.Gaps)+" s     /     ";
            var clock=BookLine(gaps+(sample.View.Trimmed?T("Partial    /    ","片段不完整    /    "):"")+"±2 s",ink.Muted,13);
            DockPanel.SetDock(clock,Dock.Right);
            cap.Children.Add(clock);
            cap.Children.Add(BookLine(T("Sample replay","示例回放"),ink.Lanes[1],14,true));
            box.Children.Add(cap);
            var ruler=new ExampleRuler(sample) {Height=30,Margin=new Thickness(4,6,4,5)};
            box.Children.Add(ruler);
            var rows=new UniformGrid {Columns=2};
            box.Children.Add(rows);
            var note=BookLine(c.Text(w).Clue,ink.Ink,14);
            note.Margin=new Thickness(1,8,0,0);
            box.Children.Add(note);
            var points=sample.View.Events;
            Action<PointEvent> choose=delegate(PointEvent point) {
                int i=0;
                foreach(Button row in rows.Children)
                {
                    bool selected=point==points[i++];
                    row.Background=selected ? ink.Chosen : Brushes.Transparent;
                    AutomationProperties.SetItemStatus(row,selected?T("Selected","已选中"):"");
                }
                ruler.Selected=point;ruler.InvalidateVisual();
                int index=Array.IndexOf(points,point);
                note.Text=point==sample.Center ? c.Text(w).Clue : w.Flow(point,true)+"     /     "+
                    (index==0 ? T("From reference  ","相对参照点  ")+Words.Offset(point.At-sample.Center.At) :
                    T("Since previous row  ","距上一条记录  ")+Words.Offset(point.At-points[index-1].At));
            };
            foreach(var ev in points)
            {
                var offset=Words.Offset(ev.At-sample.Center.At);
                var line=new DockPanel();
                var time=BookLine(offset,ink.Muted,13);
                time.FontFamily=new FontFamily("Consolas");
                time.Width=68;
                time.TextAlignment=TextAlignment.Right;
                line.Children.Add(time);
                var icon=Icons.Make(Icons.Tracks[(int)ev.Lane],15,ink.Lanes[(int)ev.Lane]);
                icon.Margin=new Thickness(12,0,8,0);
                line.Children.Add(icon);
                line.Children.Add(BookLine(w.Flow(ev,true),ink.Ink,13));
                var b=new Button {Content=line,Padding=new Thickness(3,4,0,4),
                    HorizontalContentAlignment=HorizontalAlignment.Stretch};
                AutomationProperties.SetName(b,offset+" · "+w.Flow(ev,true));
                b.Click+=delegate {choose(ev);};
                rows.Children.Add(b);
            }
            ruler.Cursor=Cursors.Cross;
            ruler.ToolTip=T("Select the nearest event","选择离这里最近的事件");
            ruler.MouseLeftButtonDown+=delegate(object sender, MouseButtonEventArgs e) {
                double at=sample.Center.At+(e.GetPosition(ruler).X/Math.Max(1,ruler.ActualWidth)-.5)*2*Slice.Radius;
                choose(points.OrderBy(p=>Math.Abs(p.At-at)).First());
            };
            choose(sample.Center);
            return new Border {Child=box,Background=ink.Canvas,Padding=new Thickness(16,12,16,13),CornerRadius=new CornerRadius(10)};
        }

        private sealed class ExampleRuler : FrameworkElement
        {
            private readonly Slice sample;
            public PointEvent Selected;
            internal ExampleRuler(Slice slice) { sample=slice; }
            protected override void OnRender(DrawingContext dc)
            {
                double mid=ActualHeight/2, width=ActualWidth;
                dc.DrawRectangle(Brushes.Transparent,null,new Rect(RenderSize));
                var pen=new Pen(Art.Brush("#435A78"),1);
                dc.DrawLine(pen,new Point(0,mid),new Point(width,mid));
                for(int i=0;i<=32;i++)
                {
                    double x=i*width/32, half=i%8==0?11: i%2==0?6:3;
                    dc.DrawLine(pen,new Point(x,mid-half),new Point(x,mid+half));
                }
                foreach(var p in sample.View.Events.OrderBy(p=>p==Selected))
                {
                    double x=width*(.5+(p.At-sample.Center.At)/(2.0*Slice.Radius));
                    double h=p==Selected ? 12:7;
                    var tint=Palette.Scope.Lanes[(int)p.Lane];
                    if(p==Selected) dc.DrawRoundedRectangle(Art.Brush("#3A5276"),null,new Rect(x-6,mid-15,12,30),5,5);
                    dc.DrawRoundedRectangle(tint,null,new Rect(x-2,mid-h,4,h*2),2,2);
                }
            }
        }
    }
}
