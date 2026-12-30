using System;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;

namespace LastBlip
{
    internal sealed partial class WatchPanel
    {
        private Track? associated;
        private Comparison comparison;
        private bool individual;

        public bool CanOpenOverview
        {
            get { return group!=null && watch!=null && watch.Groups.Contains(group) &&
                group.Count>=2 && group.Clips.Contains(clip); }
        }

        public void OpenOverview(Dialogs dialogs)
        {
            if (!CanOpenOverview) return;
            var snapshot = new GroupSummary(group,demo,watch.Limited);
            // Remember identity, not a shifting row number. Weak handles do not
            // keep expired names, times or recordings alive inside a modal view.
            var clips = group.Clips.Select(c=>new WeakReference(c)).ToArray();
            bool jumped=false;
            dialogs.GroupOverview(snapshot,group.Clips.IndexOf(clip),associated ?? snapshot.Primary,
                (row,lane) => jumped=InspectClip(clips[row].Target as Clip,lane));
            if (jumped && CanOpenOverview && comparison!=null)
            {
                var rows=Get<StackPanel>("CompareRows").Children;
                int index=group.Clips.IndexOf(clip);
                if (index<rows.Count) rows[index].Focus();
            }
        }

        internal bool InspectClip(Clip selected,Track lane)
        {
            if (!CanOpenOverview || (uint)lane>=4 || !group.Clips.Contains(selected)) return false;
            clip=selected;
            associated=lane;
            ShowIndividual(false);
            return true;
        }

        private void BindComparison()
        {
            Palette.Scope.Install(Get<Border>("Comparison").Resources);
            B("Aligned").Click += delegate { ShowIndividual(false); };
            B("Individual").Click += delegate { ShowIndividual(true); };
            for (int i=0; i<4; i++)
            {
                var lane=(Track)i;
                var button=new Button { Padding=new Thickness(8,6,8,6), Margin=new Thickness(1,0,1,0) };
                button.Click += delegate
                {
                    if (group==null || comparison==null) return;
                    associated=lane;
                    DrawComparison();
                    DrawDetails();
                };
                Get<StackPanel>("CompareTracks").Children.Add(button);
            }
        }
        private void ClearComparison()
        {
            individual=false;
            associated=null;
            comparison=null;
            Get<StackPanel>("CompareRows").Children.Clear();
            Get<Grid>("CompareAxis").Children.Clear();
            Text("CompareTitle").Text=Text("CompareBasis").Text="";
        }
        private void ShowIndividual(bool single)
        {
            if (group==null || clip==null) return;
            individual=single;
            DrawComparison();
            DrawDetails();
        }
        private void FitChart()
        {
            var detail=(RowDefinition)root.FindName("DetailRow");
            detail.Height=new GridLength(comparison==null ? Math.Max(124,Math.Min(210,root.ActualHeight*.278)) : 0);
            if (comparison==null) return;
            double available=root.ActualHeight-(demo ? 0 : 34);
            var rows=Get<StackPanel>("CompareRows");
            // Keep the excerpt usable even with eight rows at minimum height.
            double room=Math.Max(120,available-326);
            double height=Math.Floor(Math.Max(31,Math.Min(47,room/Math.Max(1,rows.Children.Count))));
            foreach (Button row in rows.Children) row.Height=height;
            var scroll=Get<ScrollViewer>("CompareScroll");
            scroll.MaxHeight=room;
            Get<Grid>("CompareAxis").Margin=new Thickness(0,0,rows.Children.Count*height>room ? 11 : 0,0);
            if (clip!=null) RevealRow(group.Clips.IndexOf(clip));
        }
        private void ViewTab(string name, bool selected)
        {
            var tab=B(name);
            tab.Background=selected ? colors.Canvas : Brushes.Transparent;
            tab.Foreground=selected ? colors.Accent : colors.Muted;
            MarkCurrent(tab,selected);
        }
        private void DrawComparison()
        {
            bool align=group.Count>1 && !individual;
            Icons.Label(B("Aligned"),T("Compare","对齐对照"),"compare",16);
            Icons.Label(B("Individual"),T("One clip","单段详情"),"timeline",16);
            B("Aligned").IsEnabled=group.Count>1;
            B("Aligned").ToolTip=T("Compare two or more captures at the trigger.","从第二次捕获开始，可按触发时刻对齐。");
            ViewTab("Aligned",align);
            ViewTab("Individual",!align);
            Visible("Comparison",align);
            Visible("Sequence",!align);
            Visible("CapturePlot",!align);
            var rows=Get<StackPanel>("CompareRows");
            var axis=Get<Grid>("CompareAxis");
            rows.Children.Clear();
            axis.Children.Clear();
            comparison=align ? new Comparison(group,associated) : null;
            if (!align) { FitChart(); return; }
            Text("CompareTitle").Text=w.ComparisonTitle(comparison,group.Latest.Mark.Lane);
            Text("CompareBasis").Text=T("0 ms = ","以")+w.TriggerLabel(group)+T("","为零点")+
                T("   ·   Nearest extra event per clip","   ·   标出每段最近的额外变化")+
                (comparison.Partial>0 ? T("   ·   * Partial","   ·   * 不完整") : "");
            var ink=Palette.Scope;
            int n=0;
            foreach (Button tab in Get<StackPanel>("CompareTracks").Children)
            {
                bool active=(Track)n==comparison.Lane;
                string label=w.Lane((Track)n);
                Icons.Label(tab,label,Icons.Tracks[n],16);
                tab.ToolTip=T("Compare nearby events on this track","比较这条轨道上的额外变化")+"   ·   "+
                    comparison.Counts[n]+" / "+group.Count;
                AutomationProperties.SetName(tab,T("Compare ","对照")+label);
                tab.Background=active ? ink.Bands[n] : Brushes.Transparent;
                tab.Foreground=active ? ink.Lanes[n] : ink.Muted;
                tab.BorderBrush=active ? ink.Lanes[n] : Brushes.Transparent;
                MarkCurrent(tab,active);
                n++;
            }
            axis.Children.Add(new ComparisonLine(w,group,comparison,-1));
            for (int index=0; index<group.Count; index++)
            {
                var item=group.Clips[index];
                var line=new ComparisonLine(w,group,comparison,index);
                var row=new Button { Content=line, Padding=new Thickness(0), ToolTip=line.Accessible,
                    HorizontalContentAlignment=HorizontalAlignment.Stretch,VerticalContentAlignment=VerticalAlignment.Stretch };
                AutomationProperties.SetName(row,line.Accessible);
                row.Click+=delegate
                {
                    if (group==null || !group.Clips.Contains(item)) return;
                    clip=item;
                    DrawDetails();
                };
                rows.Children.Add(row);
            }
            FitChart();
        }
        private void RevealRow(int index)
        {
            var rows=Get<StackPanel>("CompareRows");
            if (index<0 || index>=rows.Children.Count) return;
            var scroll=Get<ScrollViewer>("CompareScroll");
            double h=((Button)rows.Children[index]).Height;
            double start=index*h;
            double end=start+h;
            if (start<scroll.VerticalOffset) scroll.ScrollToVerticalOffset(start);
            else if (end>scroll.VerticalOffset+scroll.MaxHeight) scroll.ScrollToVerticalOffset(end-scroll.MaxHeight);
        }
        private void HighlightRow(int index)
        {
            RevealRow(index);
            int i=0;
            foreach (Button row in Get<StackPanel>("CompareRows").Children)
            {
                bool selected=index==i++;
                row.Background=selected ? Palette.Scope.Chosen : Brushes.Transparent;
                MarkCurrent(row,selected);
            }
        }
    }
}
