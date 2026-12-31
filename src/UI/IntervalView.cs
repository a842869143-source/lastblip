using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Win32;

namespace LastBlip
{
    // The horizontal scale spans exactly the selected times, even when B was
    // recorded first. Simultaneous events share one x position, never a false gap.
    internal sealed class IntervalRuler : FrameworkElement
    {
        private static readonly Palette Ink = Palette.Scope;
        private static readonly Typeface Face = new Typeface(new FontFamily("Segoe UI, Microsoft YaHei UI"),
            FontStyles.Normal,FontWeights.SemiBold,FontStretches.Normal);
        private static readonly Brush Mint = Art.Brush("#73EBD1");
        private readonly Words w;
        private readonly Interval span;
        private readonly PointEvent a, b;
        private readonly PointEvent[] inside;
        private readonly Point[] points;
        private int hovered=-1, selected=-1;
        public event Action<int> Inspect;

        public IntervalRuler(Words words, Interval result, PointEvent first, PointEvent second, PointEvent[] between)
        {
            w=words; span=result; a=first; b=second; inside=between;
            points=new Point[inside.Length];
            Height=182;
            AutomationProperties.SetName(this,w.IntervalReport(span).Replace("**",""));
        }

        protected override AutomationPeer OnCreateAutomationPeer()
        {
            return new FrameworkElementAutomationPeer(this);
        }

        private void Label(DrawingContext dc,string text,double x,double y,double size,Brush color,int align=0)
        {
            var fmt=new FormattedText(text,CultureInfo.CurrentUICulture,FlowDirection.LeftToRight,
                Face,size,color,VisualTreeHelper.GetDpi(this).PixelsPerDip);
            dc.DrawText(fmt,new Point(Math.Round(x-fmt.Width*align/2),Math.Round(y-fmt.Height/2)));
        }

        private void Edge(DrawingContext dc,bool left)
        {
            bool isA=left==(span.Delta>=0);
            var row=isA ? a : b;
            var brush=Ink.Lanes[(int)row.Lane];
            double x=left ? 29 : ActualWidth-29;
            double sign=left ? 1 : -1;
            dc.DrawRoundedRectangle(Ink.Bands[(int)row.Lane],null,new Rect(x-13,19,26,26),7,7);
            Label(dc,isA ? "A" : "B",x,32,15,brush,1);
            Label(dc,w.IntervalLabel(row.Kind),x+sign*22,32,15,brush,left ? 0 : 2);
            if (span.Delta==0) return;
            dc.DrawLine(new Pen(brush,1.7),new Point(x,76),new Point(x,102));
            dc.DrawEllipse(Ink.Canvas,null,new Point(x,89),10,10);
            Art.Glyph(dc,(int)row.Lane,x,89,13,brush);
            Label(dc,Words.Offset(row.At-a.At),x-sign*5,116,13,Ink.Muted,left ? 0 : 2);
        }

        public void Select(int index)
        {
            if (selected==index) return;
            selected=index;
            InvalidateVisual();
        }

        private int Hit(Point mouse)
        {
            int hit=-1;
            double best=100;
            for (int i=0;i<points.Length;i++)
            {
                double distance=(mouse-points[i]).LengthSquared;
                if (distance<best) { best=distance; hit=i; }
            }
            return hit;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            int hit=Hit(e.GetPosition(this));
            if (hovered==hit) return;
            hovered=hit;
            Cursor=hit<0 ? Cursors.Arrow : Cursors.Hand;
            ToolTip=hit<0 ? null : Words.Offset(inside[hit].At-a.At)+"   ·   "+w.IntervalLabel(inside[hit].Kind);
            InvalidateVisual();
        }

        protected override void OnMouseLeave(MouseEventArgs e)
        {
            base.OnMouseLeave(e);
            hovered=-1;
            ToolTip=null;
            Cursor=Cursors.Arrow;
            InvalidateVisual();
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            int hit=Hit(e.GetPosition(this));
            if (hit<0 || Inspect==null) return;
            Inspect(hit);
            e.Handled=true;
        }

        private void Marks(DrawingContext dc,double width)
        {
            long origin=Math.Min(a.At,b.At);
            double scale=(width-58)/Math.Abs(span.Delta);
            for (int i=0;i<inside.Length;i++)
            {
                var row=inside[i];
                double x=29+(row.At-origin)*scale;
                bool crowded=(i>0 && (row.At-inside[i-1].At)*scale<15) ||
                    (i+1<inside.Length && (inside[i+1].At-row.At)*scale<15);
                // Stagger overlapping tracks vertically only. Keep their
                // exact times and use the ledger for dense or tied marks.
                int lane=(int)row.Lane;
                double y=crowded ? 71+lane*12 : 89;
                if (x<47 || x>width-47) y=71;
                points[i]=new Point(x,y);
                if (crowded && inside.Length>42)
                {
                    dc.DrawRectangle(Ink.Lanes[lane],null,new Rect(x-.75,y-4,1.5,8));
                    continue;
                }
                dc.DrawEllipse(Ink.Canvas,null,points[i],6,6);
                Art.Glyph(dc,lane,x,y,10,Ink.Lanes[lane]);
            }
            int hot=hovered<0 ? selected : hovered;
            if (hot<0 || hot>=inside.Length) return;
            int track=(int)inside[hot].Lane;
            dc.DrawEllipse(Ink.Canvas,new Pen(Ink.Lanes[track],1.5),points[hot],9,9);
            Art.Glyph(dc,track,points[hot].X,points[hot].Y,10,Ink.Lanes[track]);
        }

        protected override void OnRender(DrawingContext dc)
        {
            double width=ActualWidth, mid=width/2;
            if (width<=64) return;
            dc.DrawRoundedRectangle(Ink.Canvas,null,new Rect(0,0,width,ActualHeight),12,12);
            Label(dc,Math.Abs(span.Delta).ToString(CultureInfo.InvariantCulture)+" ms",mid,29,30,Ink.Ink,1);
            Label(dc,w.IntervalOrder(span.Delta),mid,57,13,Mint,1);
            if (span.Delta!=0)
            {
                var pen=new Pen(Ink.Line,1);
                for (int i=1;i<40;i++)
                {
                    double x=29+i*(width-58)/40;
                    double h=i%5==0 ? 7 : 3;
                    dc.DrawLine(pen,new Point(x,89-h),new Point(x,89+h));
                }
                dc.DrawLine(new Pen(Ink.Accent,1.4),new Point(29,89),new Point(width-29,89));
                Marks(dc,width);
            }
            else
            {
                dc.DrawEllipse(Mint,null,new Point(mid,89),5,5);
                Label(dc,w.T("Order unknown","无法判断先后"),mid,116,13,Ink.Muted,1);
            }
            Edge(dc,true);
            Edge(dc,false);
            dc.DrawLine(new Pen(Ink.Line,1),new Point(20,135),new Point(width-20,135));
            Label(dc,w.T("Events between · "+span.Between,"两点之间 · "+span.Between+" 条"),22,157,14,Ink.Ink);
            for (int i=0;i<4;i++)
            {
                double x=width-415+i*106;
                Art.Glyph(dc,i,x,157,9,Ink.Lanes[i]);
                Label(dc,w.Lane((Track)i)+"  "+span.Count((Track)i),x+13,157,14,Ink.Lanes[i]);
            }
        }
    }

    internal sealed partial class Dialogs
    {
        public void Measure(Frame frame,PointEvent selected,bool demo,bool masked=false,PointEvent second=null)
        {
            Present(T("Measure interval","测量间隔"),IntervalView(frame,selected,demo,masked,second:second));
        }

        private ComboBox Endpoint(string name,PointEvent[] rows,bool masked)
        {
            var box=new ComboBox { Width=276,Height=38,MaxDropDownHeight=260,FontSize=14 };
            AutomationProperties.SetName(box,T("Event ","事件 ")+name);
            AutomationProperties.SetAcceleratorKey(box,"Alt+"+name);
            for (int i=0;i<rows.Length;i++)
            {
                string label="#"+(i+1)+"   "+w.Flow(rows[i],masked);
                // The number distinguishes consecutive events with identical names.
                var item=new ComboBoxItem {Content=label,ToolTip=label,MaxWidth=580};
                AutomationProperties.SetName(item,label);
                box.Items.Add(item);
            }
            return box;
        }

        private static void CloseInterval(FrameworkElement page)
        {
            var dialog=Window.GetWindow(page);
            if (dialog!=null) dialog.Close();
        }

        private static string ChooseIntervalPng(Window window)
        {
            var save=new SaveFileDialog { FileName="LastBlip-interval.png", Filter="PNG (*.png)|*.png",
                AddExtension=true, DefaultExt=".png", OverwritePrompt=true, RestoreDirectory=true };
            return save.ShowDialog(window)==true ? save.FileName : null;
        }

        internal Border IntervalView(Frame frame,PointEvent selected,bool demo,bool masked=false,
                                     Action<string> copy=null,PointEvent second=null,Func<string> chooseImage=null)
        {
            if (copy==null) copy=Clipboard.SetText;
            // Keep the snapshot stable if live recording continues behind the dialog.
            var rows=frame==null ? new PointEvent[0] : frame.Events.ToArray();
            var page=new StackPanel {Width=668};
            var heading=new DockPanel {Margin=new Thickness(0,0,0,10)};
            var size=Note((demo ? T("Demo   ·   ","演示   ·   ") : masked ? T("Replay   ·   ","回放   ·   ") : "")+
                (frame!=null && frame.Trimmed ? T("Partial   ·   ","不完整   ·   ") : "")+
                T(rows.Length+(rows.Length==1 ? " event" : " events"),rows.Length+" 条记录"));
            size.Foreground=frame!=null && frame.Trimmed ? Colors.Lanes[3] : Colors.Accent;
            size.FontWeight=FontWeights.SemiBold;
            DockPanel.SetDock(size,Dock.Right);
            heading.Children.Add(size);
            heading.Children.Add(Heading(T("Measure interval","测量间隔"),"ruler"));
            page.Children.Add(heading);
            var actions=Actions();
            var back=ButtonFor(T("Back","返回"),"back",false,()=>CloseInterval(page));
            if (rows.Length<2)
            {
                page.Children.Add(Note(T("Select two events in the same snapshot.","测量需要同一段记录里的两个事件。"),true));
                page.Children.Add(Note(masked ?
                    T("Open a replay with at least two events. Gaps between clips cannot supply the missing event.",
                      "请打开包含至少两个事件的回放。片段之间的间隔无法补全事件。") :
                    demo ? T("Try the lost focus example with events on several tracks.",
                            "试试游戏切出示例，里面有多条轨道的记录。") :
                    T("Return to the live view and wait for another event, then measure again.",
                      "请回到实时观察，等记录到至少两个事件再测量。")));
                actions.Children.Add(back);
                page.Children.Add(actions);
                return Body(page);
            }
            var snapshot=new Frame(frame.End,rows,frame.Trimmed);
            int a=Array.IndexOf(rows,selected), b=Array.IndexOf(rows,second);
            if (a<0) a=rows.Length-1;
            if (b<0 || b==a) b=a==rows.Length-1 ? a-1 : a+1;

            var selectors=new StackPanel {Orientation=Orientation.Horizontal,Margin=new Thickness(0,0,0,14)};
            var first=Endpoint("A",rows,masked);
            var last=Endpoint("B",rows,masked);
            Action refresh=null;
            bool changing=false;
            var swap=ButtonFor(T("Swap A and B","交换 A 和 B"),"repeat",false,delegate {
                int old=a; a=b; b=old; refresh();
            });
            Icons.Label(swap,T("Swap A and B","交换 A 和 B"),"repeat",17,true);
            swap.Width=40;
            swap.Margin=new Thickness(13,0,13,0);
            swap.Padding=new Thickness(0);
            foreach (var box in new[]{first,last})
            {
                if (box==last) selectors.Children.Add(swap);
                selectors.Children.Add(new TextBlock {Text=box==first ? "A" : "B",Width=25,
                    VerticalAlignment=VerticalAlignment.Center,Foreground=Colors.Ink,
                    FontWeight=FontWeights.SemiBold,FontSize=15});
                selectors.Children.Add(box);
                box.SelectionChanged+=delegate {
                    if (changing) return;
                    int target=box.SelectedIndex;
                    if (target>=0 && target!=a && target!=b)
                    {
                        if (box==first) a=target; else b=target;
                    }
                    refresh();
                };
            }
            page.Children.Add(selectors);

            var content=new StackPanel();
            var scope=new Border();
            content.Children.Add(scope);
            var caption=new DockPanel {Margin=new Thickness(0,7,0,5)};
            var evidence=Note("");
            evidence.Margin=new Thickness(0,0,8,0);
            evidence.VerticalAlignment=VerticalAlignment.Center;
            content.Children.Add(caption);
            var list=new ListBox {ItemContainerStyle=app.Log.ItemContainerStyle,ItemTemplate=app.Log.ItemTemplate,
                BorderThickness=new Thickness(0),Background=Colors.Panel,Foreground=Colors.Ink,FontSize=14,
                HorizontalContentAlignment=HorizontalAlignment.Stretch};
            ScrollViewer.SetHorizontalScrollBarVisibility(list,ScrollBarVisibility.Disabled);
            ScrollViewer.SetVerticalScrollBarVisibility(list,ScrollBarVisibility.Auto);
            AutomationProperties.SetName(list,T("Events between A and B","两点之间的记录"));
            int[] indices=null;
            Action<bool> useRow=delegate(bool left)
            {
                if (list.SelectedIndex<0) return;
                int index=indices[list.SelectedIndex];
                if (left) a=index; else b=index;
                refresh();
                (left ? first : last).Focus();
            };
            var setA=ButtonFor(T("Set A","设为 A"),null,false,()=>useRow(true));
            var setB=ButtonFor(T("Set B","设为 B"),null,false,()=>useRow(false));
            foreach(var button in new[]{setB,setA})
            {
                button.Padding=new Thickness(10,4,10,4);
                button.IsEnabled=false;
                button.Margin=new Thickness(7,0,0,0);
                button.ToolTip=T("Use a selected row or ruler mark as this endpoint.","用选中的记录或标尺上的标记作为这一端。");
                ToolTipService.SetShowOnDisabled(button,true);
                DockPanel.SetDock(button,Dock.Right);
                caption.Children.Add(button);
            }
            caption.Children.Add(evidence);
            list.SelectionChanged+=delegate {
                setA.IsEnabled=setB.IsEnabled=list.SelectedIndex>=0;
                ((IntervalRuler)scope.Child).Select(list.SelectedIndex);
            };
            list.PreviewKeyDown+=delegate(object sender,KeyEventArgs e)
            {
                if (Keyboard.Modifiers!=ModifierKeys.None || (e.Key!=Key.A && e.Key!=Key.B)) return;
                useRow(e.Key==Key.A);
                e.Handled=true;
            };
            double height=SystemParameters.WorkArea.Height;
            var ledger=new Border {CornerRadius=new CornerRadius(8),Padding=new Thickness(6),
                Background=Colors.Panel,Height=height>=780 ? 142 : height>=685 ? 100 : 58};
            content.Children.Add(ledger);
            var status=Note("");
            status.Margin=new Thickness(0,9,0,0);
            var field=new TextBox {IsReadOnly=true,IsUndoEnabled=false,FontSize=14,
                TextWrapping=TextWrapping.Wrap,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,
                Padding=new Thickness(15),FontFamily=new FontFamily("Consolas, Microsoft YaHei UI"),
                Background=Colors.Panel,Foreground=Colors.Ink,BorderThickness=new Thickness(0)};
            AutomationProperties.SetName(field,T("Markdown preview","Markdown 预览"));
            var picture=new Image {Stretch=Stretch.Uniform};
            RenderOptions.SetBitmapScalingMode(picture,BitmapScalingMode.HighQuality);
            var preview=new Border {Child=content};
            page.Children.Add(preview);
            page.Children.Add(status);
            Button toggle=null, previewPng=null;
            Interval span=null;
            string normal="";
            Action<UIElement> show=delegate(UIElement next)
            {
                picture.Source=null;
                status.Text=normal;
                status.Foreground=Colors.Muted;
                if (next==picture)
                {
                    picture.Height=preview.ActualHeight;
                    try { picture.Source=IntervalCard.ImageOf(span,w); }
                    catch (Exception)
                    {
                        next=content;
                        status.Text=T("Could not preview the PNG. You can still copy the text.",
                            "暂时无法预览图片，仍可复制文字。");
                        status.Foreground=Colors.Lanes[3];
                    }
                }
                bool markdown=next==field, png=next==picture;
                if (markdown) field.Height=preview.ActualHeight;
                preview.Child=next;
                if (markdown) field.ScrollToHome();
                Icons.Label(toggle,markdown ? T("View interval","查看间隔") : T("Preview Markdown","预览 Markdown"),
                    markdown ? "ruler" : "document",16);
                Icons.Label(previewPng,png ? T("View interval","查看间隔") : T("Preview PNG","预览图片"),
                    png ? "ruler" : "photo",16);
            };
            toggle=ButtonFor(T("Preview Markdown","预览 Markdown"),"document",false,
                ()=>show(preview.Child==field ? (UIElement)content : field));
            previewPng=ButtonFor(T("Preview PNG","预览图片"),"photo",false,
                ()=>show(preview.Child==picture ? (UIElement)content : picture));
            actions.Children.Add(ButtonFor(T("Copy Markdown","复制 Markdown"),"copy",true,delegate
            {
                try
                {
                    copy(field.Text);
                    status.Text=T("Copied the interval without names, clock times or replay codes.",
                        "已复制测量结果，不含名称、时刻和回放码。");
                    status.Foreground=Colors.Lanes[1];
                }
                catch (System.Runtime.InteropServices.ExternalException)
                {
                    show(field);
                    field.Focus();
                    field.SelectAll();
                    status.Text=T("Clipboard unavailable. Select Copy to try again, or copy the selected text.",
                        "剪贴板暂不可用。可重试或手动复制已选中的文字。");
                    status.Foreground=Colors.Lanes[3];
                }
            }));
            actions.Children.Add(toggle);
            actions.Children.Add(previewPng);
            var image=ButtonFor(T("Save PNG","保存图片"),"save",false,delegate
            {
                var result=span;
                try
                {
                    string path=chooseImage==null ? ChooseIntervalPng(Window.GetWindow(page)) : chooseImage();
                    if (string.IsNullOrEmpty(path)) return;
                    if (!string.Equals(Path.GetExtension(path),".png",StringComparison.OrdinalIgnoreCase) ||
                        path.IndexOf(':',Path.GetPathRoot(path).Length)>=0)
                    {
                        status.Text=T("Use a .png file name for the interval image.","请使用 .png 后缀保存测量图片。");
                        status.Foreground=Colors.Lanes[3];
                        return;
                    }
                    File.WriteAllBytes(path,Art.Encode(IntervalCard.ImageOf(result,w)));
                    status.Text=T("Saved the PNG without names, clock times or replay codes.",
                        "已保存 PNG 图片，不含名称、时刻和回放码。");
                    status.Foreground=Colors.Lanes[1];
                }
                catch (Exception)
                {
                    status.Text=T("Could not save the PNG. Choose another folder and try again.",
                        "未能保存 PNG 图片，请换一个目录重试。");
                    status.Foreground=Colors.Lanes[3];
                }
            });
            image.ToolTip=T("Save the measured interval and category counts as a 1200 × 630 PNG.",
                "将测量结果和分类计数保存为 1200 × 630 的 PNG 图片。");
            AutomationProperties.SetHelpText(image,(string)image.ToolTip);
            actions.Children.Add(image);
            actions.Children.Add(back);
            foreach (Button button in actions.Children) button.Padding=new Thickness(10,9,10,9);
            page.Children.Add(actions);

            refresh=delegate
            {
                changing=true;
                foreach (var box in new[]{first,last})
                {
                    for (int i=0;i<rows.Length;i++)
                    {
                        bool enabled=i!=(box==first ? b : a);
                        var option=(ComboBoxItem)box.Items[i];
                        if (option.IsEnabled==enabled) continue;
                        option.IsEnabled=enabled;
                        option.Opacity=enabled ? 1 : 0.45;
                    }
                    box.SelectedIndex=box==first ? a : b;
                    box.ToolTip=((ComboBoxItem)box.SelectedItem).ToolTip+"   ·   Alt+"+(box==first ? "A" : "B");
                }
                changing=false;
                span=new Interval(snapshot,a,b,demo);
                long lo=Math.Min(rows[a].At,rows[b].At), hi=Math.Max(rows[a].At,rows[b].At);
                indices=Enumerable.Range(0,rows.Length).Where(i=>rows[i].At>lo && rows[i].At<hi).ToArray();
                var inner=indices.Select(i=>rows[i]).ToArray();
                var ruler=new IntervalRuler(w,span,rows[a],rows[b],inner);
                ruler.Inspect+=delegate(int i)
                {
                    list.SelectedIndex=i;
                    list.ScrollIntoView(list.SelectedItem);
                    list.Focus();
                };
                scope.Child=ruler;
                list.SelectedIndex=-1;
                setA.Visibility=setB.Visibility=inner.Length>0 ? Visibility.Visible : Visibility.Hidden;
                string extra=span.Peers>0 ? "   ·   "+w.IntervalPeers(span.Peers) : "";
                evidence.Text=T("From A   ·   Excludes endpoints","相对 A 计时   ·   不计入端点")+extra;
                list.ItemsSource=inner.Select(e=>{
                    var row=new LogRow(e,w,masked,Colors);
                    row.Tick(w,rows[a].At,true);
                    return row;
                }).ToArray();
                if (inner.Length!=0)
                {
                    ledger.Child=list;
                    list.ScrollIntoView(list.Items[0]);
                }
                else
                {
                    var none=Note(span.Partial ? T("No events recorded between A and B. Some records are missing.",
                        "两点之间未见记录，部分事件可能缺失。") :
                        T("No other events recorded between A and B.","两点之间未记录到其他事件。"));
                    none.Margin=new Thickness(8,0,8,0);
                    none.VerticalAlignment=VerticalAlignment.Center;
                    none.HorizontalAlignment=HorizontalAlignment.Center;
                    ledger.Child=none;
                }
                field.Text=w.IntervalReport(span);
                AutomationProperties.SetName(picture,field.Text.Replace("**",""));
                normal=w.IntervalLimit(span)+"  "+T("Exports omit names, clock times and replay codes.",
                    "导出时省略名称、时刻和回放码。");
                show(preview.Child);
            };
            refresh();
            page.Loaded+=delegate { last.Focus(); };
            page.PreviewKeyDown+=delegate(object sender,KeyEventArgs key)
            {
                if (Keyboard.Modifiers!=ModifierKeys.Alt || (key.SystemKey!=Key.A && key.SystemKey!=Key.B)) return;
                var box=key.SystemKey==Key.A ? first : last;
                box.Focus();
                box.IsDropDownOpen=true;
                key.Handled=true;
            };
            return Body(page);
        }
    }
}
