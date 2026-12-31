using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace LastBlip
{
    // Every row uses the same ±2 s scale. Four separate lanes keep
    // simultaneous events from obscuring other kinds of activity.
    internal sealed class ShelfStrip : FrameworkElement
    {
        private readonly Slice clip;
        private readonly Palette ink;
        public ShelfStrip(Slice source, Palette colors)
        {
            clip=source;
            ink=colors;
            Height=40;
            Width=188;
        }

        protected override void OnRender(DrawingContext dc)
        {
            double center=ActualWidth/2;
            var grid=new Pen(ink.Line,1);
            dc.DrawLine(new Pen(ink.Scroll,1),new Point(center,1),new Point(center,39));
            for (int i=0;i<4;i++)
                dc.DrawLine(grid,new Point(4,5+i*10),new Point(ActualWidth-4,5+i*10));
            foreach (var e in clip.View.Events)
            {
                var lane=(int)e.Lane;
                double x=center+(center-5)*(e.At-clip.Center.At)/Slice.Radius;
                Art.Glyph(dc,lane,x,5+lane*10,e==clip.Center?9:6,ink.Lanes[lane]);
            }
        }
    }

    internal sealed partial class Dialogs
    {
        public Slice BrowseShelf(ClipShelf shelf, Slice candidate)
        {
            Slice choice=null;
            Border view=null;
            view=ShelfView(shelf,candidate,clip=>{
                choice=clip;
                Window.GetWindow(view).Close();
            },(pair,set)=>{
                var parent=Window.GetWindow(view);
                if(set!=null) CompareReports(set,parent);
                else Present(T("Compare two clips","两段对照"),PairView(new PairSelection(pair,fromShelf:true)),parent);
            });
            Present(T("Clip shelf","片段夹"),view);
            return choice;
        }

        internal Border ShelfView(ClipShelf shelf,Slice candidate,Action<Slice> view,Action<ClipPair,ReportSet> compare)
        {
            var page=new StackPanel { Width=670 };
            var title=new DockPanel();
            var count=Note("");
            count.FontWeight=FontWeights.SemiBold;
            count.Foreground=Colors.Accent;
            DockPanel.SetDock(count,Dock.Right);
            title.Children.Add(count);
            title.Children.Add(Heading(T("Clip shelf","片段夹"),"shelf"));
            page.Children.Add(title);
            page.Children.Add(Note(T("Keep a masked clip before the next interruption. Each clip has its own aliases.",
                "把这次异常暂存在内存中，下次再对照。每段都用独立的代号。")));

            var selected=new HashSet<Slice>();
            Action draw=null,update=null;
            Slice added=null;
            Action<Slice> related=clip=>{
                selected.Clear();
                selected.UnionWith(shelf.Related(clip));
            };
            if (shelf.Count>0) related(shelf[shelf.Count-1]);
            var preview=new DockPanel();
            var prompt=new StackPanel();
            prompt.Children.Add(Note(candidate==null ? T("No event selected","还没有选中事件") :
                T("Selected","当前选中")+"   ·   "+w.ShelfLabel(candidate)+
                (candidate.Demo ? T("   ·   Demo","   ·   演示") : ""),true));
            ((TextBlock)prompt.Children[0]).Margin=new Thickness(0);
            prompt.Children.Add(Note(candidate==null ?
                T("Pick an event on the timeline or in Repeats.","在时间线或重复观察中选中一条事件。") :
                T("±2 s   ·   Up to 9 events, including hidden tracks. No gaps.","前后各 2 秒，含隐藏轨道，最多 9 条。去掉捕获间隔。")));
            var add=ButtonFor(T("Add clip","暂存当前片段"),"shelf",true,()=>{
                if (added!=null) return;
                added=shelf.Add(candidate);
                if (added==null) return;
                related(added);
                draw();
            });
            add.Margin=new Thickness(10,0,0,0);
            add.VerticalAlignment=VerticalAlignment.Center;
            DockPanel.SetDock(add,Dock.Right);
            preview.Children.Add(add);
            preview.Children.Add(prompt);
            page.Children.Add(new Border { Background=Colors.Panel,Padding=new Thickness(16,12,16,14),
                CornerRadius=new CornerRadius(10),Margin=new Thickness(0,16,0,14),Child=preview });

            var list=new StackPanel();
            var scroll=new ScrollViewer {Content=list,Focusable=false,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,
                VerticalScrollBarVisibility=ScrollBarVisibility.Auto,MaxHeight=Math.Max(126,SystemParameters.WorkArea.Height-491)};
            page.Children.Add(scroll);
            var status=Note("");
            AutomationProperties.SetLiveSetting(status,AutomationLiveSetting.Polite);
            status.Margin=new Thickness(0,12,0,0);
            page.Children.Add(status);
            var foot=new DockPanel { Margin=new Thickness(0,15,0,0) };
            var compareButton=ButtonFor(T("Compare","对照所选"),"compare",true,()=>{
                ClipPair pair;
                ReportSet reports;
                if (shelf.Review(selected,out pair,out reports)) compare(pair,reports);
            });
            bool clearing=false;
            var clear=ButtonFor(T("Clear shelf","清空片段夹"),"clear",false,()=>{
                if (clearing)
                {
                    selected.Clear();
                    shelf.Clear();
                    added=null;
                    draw();
                }
                else { clearing=true; update(); }
            });
            clear.Margin=new Thickness(0);
            DockPanel.SetDock(clear,Dock.Right);
            foot.Children.Add(clear);
            var left=new StackPanel {Orientation=Orientation.Horizontal};
            left.Children.Add(compareButton);
            var close=ButtonFor(T("Back","返回"),"back",false,()=>{
                var parent=Window.GetWindow(page);
                if (parent!=null) parent.Close();
            });
            left.Children.Add(close);
            foot.Children.Add(left);
            page.Children.Add(foot);
            page.Children.Add(Note(T("Memory only. Pausing, starting, clearing or quitting removes the shelf.",
                "只存于本次运行的内存。暂停、开始观察、清空或退出时会移除全部暂存片段。")));

            update=()=>{
                count.Text=shelf.Count+" / "+Spacing.MaxClips;
                add.IsEnabled=candidate!=null && added==null && !shelf.Full;
                Icons.Label(add,added!=null ? T("Added","已暂存") : shelf.Full ? T("Shelf full","片段夹已满") :
                    T("Add clip","暂存当前片段"),added==null?"shelf":"tick",16);
                clear.IsEnabled=shelf.Count>0;
                Icons.Label(clear,clearing ? T("Confirm clear","确认清空") : T("Clear shelf","清空片段夹"),"clear",16);
                var first=selected.FirstOrDefault();
                bool match=first!=null && selected.All(item=>ClipShelf.Match(first,item));
                compareButton.IsEnabled=selected.Count>=2 && match;
                Icons.Label(compareButton,T("Compare","对照所选")+(selected.Count>0 ? "  ("+selected.Count+")" : ""),"compare",16);
                bool duplicates=selected.Select(s=>s.Code).Distinct(StringComparer.Ordinal).Count()!=selected.Count;
                string message=shelf.Count==0 ? T("The shelf is empty. Add a clip to revisit it here.","暂无片段。暂存后可以随时回来查看。") :
                    selected.Count<2 ? T("Select 2–8 clips of the same trigger type. Keep demo and other clips separate.",
                        "勾选 2–8 份同类触发的片段。演示和其他记录需分开对照。") :
                    !match ? T("Choose the same trigger and source type. Use Match to select compatible clips.",
                        "触发类型或来源不匹配。点「同类」选中可以一起对照的片段。") :
                    duplicates ? T("Identical clips selected. They may describe one occurrence.",
                        "有片段内容完全相同，可能是同一次记录。") :
                    T("0 ms aligns each trigger. Rows follow shelf order, not capture time.",
                        "以各段的触发时刻为 0 ms，按暂存顺序排列，无法还原捕获时间。");
                status.Text=clearing ? T("Select Confirm clear to remove all clips from this shelf.",
                    "再次点「确认清空」会移除这里的全部片段。") : message;
            };

            draw=()=>{
                clearing=false;
                list.Children.Clear();
                for (int n=0;n<shelf.Count;n++)
                {
                    var clip=shelf[n];
                    string number=(n+1).ToString("00");
                    string label=w.ShelfLabel(clip);
                    var row=new DockPanel {LastChildFill=true,Margin=new Thickness(4,3,4,3)};
                    var line=new Border {Margin=new Thickness(0,1,3,1),CornerRadius=new CornerRadius(6),Child=row};
                    var field=new StackPanel {Orientation=Orientation.Horizontal};
                    var titleText=Note(number+"    "+label);
                    titleText.Margin=new Thickness(0);
                    titleText.Width=167;
                    titleText.Foreground=Colors.Lanes[(int)clip.Center.Lane];
                    titleText.FontWeight=FontWeights.SemiBold;
                    titleText.VerticalAlignment=VerticalAlignment.Center;
                    field.Children.Add(titleText);
                    var strip=new ShelfStrip(clip,Colors);
                    strip.ToolTip=T("Trigger at center   ·   2 s on each side","中心为触发时刻，左右各 2 秒");
                    field.Children.Add(strip);
                    var info=Note(clip.View.Events.Length+T(" events"," 条")+
                        (clip.Demo ? T(" · Demo"," · 演示") : "")+(clip.View.Trimmed?" *":""));
                    info.FontSize=12.5;
                    info.Margin=new Thickness(11,0,0,0);
                    info.VerticalAlignment=VerticalAlignment.Center;
                    if(clip.View.Trimmed) info.ToolTip=T("Partial record","记录不完整");
                    field.Children.Add(info);
                    var box=new CheckBox {Content=field,IsChecked=selected.Contains(clip),Margin=new Thickness(7,0,0,0)};
                    AutomationProperties.SetName(box,number+" · "+label+" · "+info.Text+
                        (clip.View.Trimmed ? T(" partial"," 记录不完整") : ""));
                    line.Background=box.IsChecked==true ? Colors.Chosen : Brushes.Transparent;
                    box.Click+=delegate {
                        if(box.IsChecked==true) selected.Add(clip); else selected.Remove(clip);
                        line.Background=box.IsChecked==true ? Colors.Chosen : Brushes.Transparent;
                        clearing=false;
                        update();
                    };
                    var remove=new Button {Width=30,Height=32,Padding=new Thickness(0),Foreground=Colors.Muted};
                    Icons.Label(remove,T("Remove clip ","移除片段 ")+number,"close",14,true);
                    remove.Click+=delegate {
                        if(!shelf.Remove(clip)) return;
                        selected.Remove(clip);
                        if(clip==added) added=null;
                        draw();
                        close.Focus();
                    };
                    var open=new Button {Padding=new Thickness(8,5,8,5),Foreground=Colors.Accent};
                    Icons.Label(open,T("Open","回看"),null,0);
                    AutomationProperties.SetName(open,T("Open clip ","回看片段 ")+number);
                    open.Click+=delegate { view(clip); };
                    var similar=new Button {Padding=new Thickness(7,5,7,5),Foreground=Colors.Accent};
                    Icons.Label(similar,T("Match","同类"),null,0);
                    similar.IsEnabled=ClipPair.Infer(clip)!='?';
                    similar.ToolTip=T("Select all clips comparable to ","选中全部可与此片段对照的记录 ")+number;
                    AutomationProperties.SetName(similar,(string)similar.ToolTip);
                    similar.Click+=delegate { related(clip); draw(); compareButton.Focus(); };
                    foreach(var action in new[]{remove,open,similar})
                    {
                        DockPanel.SetDock(action,Dock.Right);
                        action.VerticalAlignment=VerticalAlignment.Center;
                        row.Children.Add(action);
                    }
                    row.Children.Add(box);
                    list.Children.Add(line);
                }
                update();
            };
            draw();
            add.Click+=delegate {
                scroll.ScrollToEnd();
                if (!compareButton.Focus()) close.Focus();
            };
            page.Loaded+=delegate { if(!add.Focus() && !compareButton.Focus()) close.Focus(); };
            return Body(page);
        }
    }
}
