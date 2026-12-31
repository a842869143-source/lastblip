using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace LastBlip
{
    internal sealed partial class Dialogs
    {
        public void GroupOverview(GroupSummary summary,int row,Track lane,Func<int,Track,bool> inspect)
        {
            Present(T("Group overview","整组对照"),GroupView(summary,row,lane,inspect,Clipboard.SetText));
        }

        public void CompareReports(ReportSet reports,Window parent=null)
        {
            Border table=null;
            table=ReportSetView(reports,
                selection=>Present(T("Compare two clips","两段对照"),PairView(selection),Window.GetWindow(table)),
                Clipboard.SetText);
            Present(T("Report comparison","多份对照"),table,parent);
        }

        internal Border ReportSetView(ReportSet reports,Action<PairSelection> compare,Action<string> copy)
        {
            return GroupView(reports.Summary,reports.Count-1,reports.Summary.Primary,(index,track)=>
            {
                compare(new PairSelection(reports,index,track));
                return true;
            },copy);
        }

        internal Border GroupView(GroupSummary summary,int row,Track lane,Func<int,Track,bool> inspect,Action<string> copy)
        {
            var page = new StackPanel { Width=696 };
            var heading = new DockPanel();
            var count = Note((summary.Demo ? T("Demo   ·   ","演示   ·   ") : "") + summary.Count +
                T(" clips"," 段"));
            count.Foreground = Colors.Accent;
            count.FontWeight = FontWeights.SemiBold;
            DockPanel.SetDock(count,Dock.Right);
            heading.Children.Add(count);
            heading.Children.Add(Heading(summary.Imported ? T("Report comparison","多份对照") :
                T("Group overview","整组对照"),"all"));
            page.Children.Add(heading);
            page.Children.Add(Note(w.GroupBasis(summary)));

            string privacy = T("Names, clock times, capture gaps and replay codes are omitted.",
                "表格省略名称、时刻、捕获间隔和回放码。");
            string instructions = summary.Imported ?
                T("Choose a cell for B. We’ll suggest A on that track. Aliases reset in each report.",
                  "点一格将该段设为 B，按所选轨道推荐 A。代号在每段里独立编号。") :
                T("Click a cell, or use arrow keys and Enter. ",
                "点选任一格回看片段，也可以用方向键和 Enter。") + privacy;
            var hint = Note(instructions);
            // Keep headings in view when eight clips require scrolling on a
            // small display. Both grids use the same available column width.
            var columns = MatrixColumns();
            columns.Height=40;
            columns.HorizontalAlignment=HorizontalAlignment.Left;
            var grid = MatrixColumns();
            grid.SizeChanged+=delegate { columns.Width=grid.ActualWidth; };
            var frame = new StackPanel { Margin=new Thickness(12,5,12,8) };
            frame.Children.Add(columns);
            frame.Children.Add(new ScrollViewer {Content=grid,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,Focusable=false,
                MaxHeight=Math.Max(132,SystemParameters.WorkArea.Height-427)});
            var surface = new Border { Background=Palette.Scope.Canvas,CornerRadius=new CornerRadius(11),Child=frame };
            Palette.Scope.Install(surface.Resources);
            var start = new Button[summary.Count,4];
            columns.Children.Add(MatrixLabel(T("Clip","片段"),Palette.Scope.Muted));
            for (int j=0; j<4; j++)
            {
                var track = (Track)j;
                var ink = Palette.Scope.Lanes[j];
                var head = new StackPanel { Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Center };
                head.Children.Add(Icons.Make(Icons.Tracks[j],15,ink));
                head.Children.Add(MatrixLabel("  " + w.Lane(track),ink));
                head.Children.Add(MatrixLabel("   " + summary.Hits(track) + "/" + summary.Count,Palette.Scope.Muted));
                Grid.SetColumn(head,j+1);
                columns.Children.Add(head);
            }
            var labels=new TextBlock[summary.Count];
            for (int i=0; i<summary.Count; i++)
            {
                int index=i;
                grid.RowDefinitions.Add(new RowDefinition { Height=new GridLength(43) });
                var label = MatrixLabel((i+1)+(summary.Incomplete(i) ? "*" : ""),
                    i==row ? Palette.Scope.Ink : Palette.Scope.Muted);
                labels[i]=label;
                Grid.SetRow(label,i);
                grid.Children.Add(label);
                for (int j=0; j<4; j++)
                {
                    var track=(Track)j;
                    var cell = MatrixCell(summary,i,track);
                    start[i,j]=cell;
                    Grid.SetRow(cell,i);
                    Grid.SetColumn(cell,j+1);
                    grid.Children.Add(cell);
                    if (summary.Imported)
                    {
                        // Keep a keyboard selection available to the A/B
                        // button, including when the table is out of focus.
                        cell.GotKeyboardFocus+=delegate
                        {
                            labels[row].Foreground=Palette.Scope.Muted;
                            row=index;
                            lane=track;
                            labels[row].Foreground=Palette.Scope.Ink;
                        };
                        AutomationProperties.SetHelpText(cell,T("Set this clip as B and suggest A on this track.",
                            "将此段设为 B，并按这条轨道推荐 A。"));
                    }
                    cell.Click+=delegate
                    {
                        if (!inspect(index,track))
                        {
                            hint.Foreground=Colors.Lanes[3];
                            hint.Text=T("This clip is no longer available. Close this snapshot and reopen the current group.",
                                "这段记录已不在当前分组中。请返回后重新打开整组对照。");
                            return;
                        }
                        // A received set stays open behind its A/B review.
                        // A local group returns to the live dashboard instead.
                        if (summary.Imported) return;
                        var dialog=Window.GetWindow(page);
                        if (dialog!=null) dialog.Close();
                    };
                    cell.PreviewKeyDown+=delegate(object sender,KeyEventArgs key)
                    {
                        if (Keyboard.Modifiers!=ModifierKeys.None) return;
                        int x=(int)track, y=index;
                        switch (key.Key)
                        {
                            case Key.Up: y--; break;
                            case Key.Down: y++; break;
                            case Key.Left: x--; break;
                            case Key.Right: x++; break;
                            default: return;
                        }
                        key.Handled=true;
                        if (x>=0 && x<4 && y>=0 && y<summary.Count) start[y,x].Focus();
                    };
                }
            }
            KeyboardNavigation.SetTabNavigation(grid,KeyboardNavigationMode.Once);
            var summaryLine=Note(w.GroupInsight(summary));
            summaryLine.Foreground=Colors.Ink;
            summaryLine.FontWeight=FontWeights.SemiBold;
            page.Children.Add(summaryLine);
            var matrix=new StackPanel();
            matrix.Children.Add(surface);
            matrix.Children.Add(Note(w.GroupLegend(summary)));
            matrix.Children.Add(Note(w.GroupLimits(summary)));
            var field=new TextBox {IsReadOnly=true,IsUndoEnabled=false,Text=w.GroupReport(summary),
                Padding=new Thickness(12),FontFamily=new FontFamily("Consolas, Microsoft YaHei UI"),
                FontSize=14,TextWrapping=TextWrapping.Wrap,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,
                Background=Colors.Panel,Foreground=Colors.Ink,BorderThickness=new Thickness(0)};
            AutomationProperties.SetName(field,T("Markdown preview","Markdown 预览"));
            var preview=new Border { Margin=new Thickness(0,12,0,3), Child=matrix };
            page.Children.Add(preview);
            page.Children.Add(hint);
            var actions=Actions();
            Button toggle=null;
            Action<bool> showText=delegate(bool show)
            {
                if (show) field.Height=preview.ActualHeight;
                preview.Child=show ? (UIElement)field : matrix;
                hint.Text=show ? privacy : instructions;
                hint.Foreground=Colors.Muted;
                Icons.Label(toggle,show ? T("View table","查看表格") : T("Preview Markdown","预览 Markdown"),
                    show ? "all" : "document",16);
                if (show) field.ScrollToHome();
            };
            toggle=ButtonFor(T("Preview Markdown","预览 Markdown"),"document",false,()=>showText(preview.Child!=field));
            if (summary.Imported)
                actions.Children.Add(ButtonFor(T("Compare A/B","两段对照"),"compare",true,()=>inspect(row,lane)));
            actions.Children.Add(ButtonFor(T("Copy Markdown","复制 Markdown"),"copy",!summary.Imported,delegate
            {
                try
                {
                    copy(field.Text);
                    hint.Text=T("Copied the group table without names or replay codes.","已复制整组表格，不含名称或回放码。");
                    hint.Foreground=Colors.Lanes[1];
                }
                catch (System.Runtime.InteropServices.ExternalException)
                {
                    showText(true);
                    field.Focus();
                    field.SelectAll();
                    hint.Foreground=Colors.Lanes[3];
                    hint.Text=T("Clipboard unavailable. The Markdown is selected for manual copying.",
                        "暂时无法访问剪贴板。已选中 Markdown，可稍后手动复制。");
                }
            }));
            actions.Children.Add(toggle);
            actions.Children.Add(ButtonFor(T("Back","返回"),"back",false,delegate
            {
                var dialog=Window.GetWindow(page);
                if(dialog!=null) dialog.Close();
            }));
            page.Children.Add(actions);
            page.Loaded+=delegate { start[row,(int)lane].Focus(); };
            return Body(page);
        }

        private static Grid MatrixColumns()
        {
            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width=new GridLength(64) });
            for (int j=0; j<4; j++) grid.ColumnDefinitions.Add(new ColumnDefinition());
            return grid;
        }

        private static TextBlock MatrixLabel(string text,Brush ink)
        {
            var label = new TextBlock { Text=text,Foreground=ink,FontWeight=FontWeights.SemiBold,
                FontSize=13.5,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center };
            label.Typography.NumeralAlignment=FontNumeralAlignment.Tabular;
            return label;
        }

        private Button MatrixCell(GroupSummary g,int row,Track lane)
        {
            var colors=Palette.Scope;
            int j=(int)lane;
            var value=g.Offset(row,lane);
            var text=w.GroupCell(g,row,lane);
            string meaning = g.Incomplete(row) ? T("Unknown","无法判断") : T("None seen","未见额外变化");
            if (value.HasValue)
                meaning = value.Value==0 ? T("Same millisecond","同一毫秒") :
                    Math.Abs(value.Value) + (value.Value<0 ? T(" ms before"," 毫秒前") : T(" ms after"," 毫秒后"));
            string name=T("Clip ","片段 ")+(row+1)+" · "+w.Lane(lane)+" · "+meaning+
                (g.Incomplete(row) ? T(" · Partial"," · 片段不完整") : "");
            var content = new StackPanel();
            content.Children.Add(MatrixLabel(text,value.HasValue ? colors.Lanes[j] : colors.Muted));
            if (value.HasValue)
                content.Children.Add(new OffsetMark(lane,value.Value));
            var cell = new Button { Padding=new Thickness(0),Margin=new Thickness(3),Content=content,
                Background=value.HasValue ? colors.Bands[j] : colors.Panel,
                HorizontalContentAlignment=HorizontalAlignment.Stretch,ToolTip=name };
            AutomationProperties.SetName(cell,name);
            return cell;
        }

        // The same ±2 s scale for all four tracks. Signed text remains the
        // primary reading for keyboard, high contrast and screen reader users.
        private sealed class OffsetMark : FrameworkElement
        {
            private readonly Track track;
            private readonly int offset;
            public OffsetMark(Track track,int offset)
            {
                this.track=track;
                this.offset=offset;
                Height=9;
                Margin=new Thickness(12,1,12,0);
            }
            protected override void OnRender(DrawingContext dc)
            {
                double mid=ActualWidth/2;
                double x=mid+offset*(mid-4)/Slice.Radius;
                var pen = new Pen(Palette.Scope.Scroll,1);
                dc.DrawLine(pen,new Point(4,4.5),new Point(ActualWidth-4,4.5));
                dc.DrawLine(pen,new Point(mid,1),new Point(mid,8));
                Art.Glyph(dc,(int)track,x,4.5,7,Palette.Scope.Lanes[(int)track]);
            }
        }
    }
}
