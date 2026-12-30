using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace LastBlip
{
    internal static partial class Checks
    {
        private static void GroupChecks()
        {
            LateContextChecks();
            var demo = Demo.Patterns();
            var group = demo.Ordered()[0];
            var overview = new GroupSummary(group,true,demo.Limited);
            System.IO.Directory.CreateDirectory("build");
            System.IO.File.WriteAllLines("build/public-group.tsv",
                new [] { B64(new Words(false).GroupReport(overview)),B64(new Words(true).GroupReport(overview)) },
                System.Text.Encoding.ASCII);
            Check(overview.Primary==Track.Output && overview.Count==4 && overview.Hits(Track.Focus)==0 &&
                overview.Hits(Track.Output)==3 && overview.Before==2 && overview.After==1 &&
                overview.Missing==1 && overview.Unknown==0, "group primary and negative example");
            Check(overview.Offset(0,Track.Output)==-720 && overview.Offset(1,Track.Output)==-280 &&
                overview.Offset(2,Track.Output)==460 && overview.Offset(3,Track.Output)==null,
                "overview uses the trigger of each row");
            foreach (var g in demo.Groups)
            {
                var summary=new GroupSummary(g,true,false);
                for(int j=0;j<4;j++)
                {
                    var lane=(Track)j;
                    var alignment=new Comparison(g,lane);
                    Check(summary.Hits(lane)==alignment.Hits,"same data as the single-lane view");
                    for(int i=0;i<g.Count;i++)
                    {
                        var nearest=alignment.Nearest[i];
                        Check(summary.Offset(i,lane)==(nearest==null ? (long?)null : nearest.At-g.Clips[i].At),
                            "overview cell agrees with alignment");
                    }
                }
            }
            var mixed=MixedGroup();
            var detail=new GroupSummary(mixed,false,true);
            Check(detail.Count==8 && detail.Partial==1 && detail.OlderDropped && detail.Merged &&
                detail.Offset(0,Track.Sound)==-2000 && detail.Offset(0,Track.Usb)==2000 &&
                detail.Offset(0,Track.Focus)==0 && detail.Offset(0,Track.Output)==null,
                "bounded group, simultaneous events, earliest tie, inclusive edges");
            foreach(bool zh in new[]{false,true})
            {
                var w=new Words(zh);
                var note=w.GroupReport(overview);
                Check(note.Contains(w.T("Demo","演示")) && note.Contains("-720 ms") && note.Contains("+460 ms") &&
                    note.Contains(w.T("Output","输出")+" (3/4)") && !note.Contains("UpdateHelper") &&
                    !note.Contains("600") && !note.Contains("1845000") && !note.Contains("LB"),
                    "demo label, no capture gaps or replay code");
                var table=w.GroupReport(detail);
                Check(table.Contains(w.T("unknown","无法判断")) && table.Contains(w.T("switch away","切走")) &&
                    !table.Contains(w.T("Demo","演示")) && !table.Contains("private") &&
                    !table.Contains("process") && !table.Contains(".exe") && !table.Contains("LB"),
                    "group copy does not contain group keys or actor labels");
                Check(w.GroupCell(detail,0,Track.Output)=="?" && w.GroupCell(detail,1,Track.Output)=="—" &&
                    w.GroupCell(detail,0,Track.Focus)=="0 ms" && w.GroupCell(detail,0,Track.Usb)=="+2000 ms",
                    "partial clips retain positive evidence only");
                Slice single;
                ClipPair pair;
                Check(!Slice.TryPaste(table,out single) && !ClipPair.TryPaste(table,out pair),
                    "summary is not a replay");
            }
            mixed.Clips.Clear();
            Check(detail.Count==8 && detail.Offset(0,Track.Sound)==-2000,
                "clearing the group cannot rewrite an open snapshot");
        }

        private static Series MixedGroup()
        {
            var group=new Series("private-name",true);
            for (int n=0;n<9;n++)
            {
                long at=60000+n*50000;
                var mark=F(at,A,B);
                group.Append(new Clip(mark,new[] {
                    new PointEvent(at-2000,Kind.Peak,A),mark,F(at,B,C),
                    new PointEvent(at+2000,Kind.Peak,B),new PointEvent(at+2000,Kind.UsbIn,C)
                },n==1,null));
            }
            group.Accept(460000);
            group.Accept(460005);
            return group;
        }

        private static void LateContextChecks()
        {
            var watch=Watching(Triggers.Disconnect);
            Feed(watch,new PointEvent(5000,Kind.UsbOut,A));
            watch.Tick(7500);
            var group=watch.Groups.Single();
            var clip=group.Latest;
            var before=group.Export(clip,false);
            var revision=watch.Revision;
            watch.Add(new PointEvent(7001,Kind.Peak,B),7600);
            Check(!clip.Context.Trimmed && !watch.Limited,"outside late context");
            watch.Add(new PointEvent(7000,Kind.Output,B,A),7600);
            Check(watch.Limited && watch.Revision>revision && clip.Context.Trimmed && !before.View.Trimmed &&
                group.Export(clip,false).View.Trimmed && clip.Context.Events.Length==1,
                "late row at right edge marks only the retained evidence");
            Feed(watch,new PointEvent(10000,Kind.UsbOut,A),new PointEvent(15000,Kind.UsbOut,A));
            watch.Tick(17500);
            var snapshot=new GroupSummary(group,false,watch.Limited);
            revision=watch.Revision;
            watch.Add(new PointEvent(8000,Kind.Peak,B),17501);
            var alignment=new Comparison(group,Track.Sound);
            Check(watch.Revision>revision && watch.Count==3 && alignment.Unknown==2 && alignment.Missing==1 &&
                !snapshot.Incomplete(1) && !group.Latest.Context.Trimmed && group.Export(group.Clips[1],false).View.Trimmed,
                "late left edge updates the correct row even when already limited");
            var pair=new PairSelection(group,group.Latest,Track.Sound,false).Current;
            Check(pair.Partial && pair.A.View.Trimmed && !pair.B.View.Trimmed,"late evidence survives A/B export");
            watch.Stop(18000);
            watch.Add(new PointEvent(18001,Kind.Output,B,A),19000);
            Check(!group.Latest.Context.Trimmed && watch.Count==3,"ignore changes after stopping");
            watch.Add(new PointEvent(16500,Kind.Peak,C),19001);
            Check(group.Latest.Context.Trimmed && watch.Count==3 && !watch.Active && watch.PendingCount==0,
                "a pre-stop callback can flag but cannot reopen a stopped clip");
            var lost=new GroupSummary(group,false,watch.Limited);
            Check(lost.Partial==3 && lost.Unknown==3 && lost.Missing==0 &&
                new Words(false).GroupInsight(lost).Contains("incomplete") &&
                new Words(true).GroupInsight(lost).Contains("不完整"),
                "no apparent negative observations when all clips are incomplete");

            foreach(int delay in new[]{0,1})
            {
                var pending=Watching(Triggers.Disconnect);
                Feed(pending,new PointEvent(7000,Kind.UsbOut,A));
                pending.Tick(8500);
                pending.Add(new PointEvent(5000-delay,Kind.Peak,C),8501);
                pending.Tick(9500);
                Check(pending.Groups.Single().Latest.Context.Trimmed==(delay==0),
                    "future captures flag dropped callbacks within their own window");
            }
        }

        private static void GroupViews(Words w,string suffix)
        {
            var demo=Demo.Patterns();
            var group=demo.Ordered()[0];
            var snapshot=new GroupSummary(group,true,false);
            var frame=Demo.Example();
            var app=new Dashboard();
            app.Show(w,frame,frame.Suggest(null),null,Mode.Demo,false,false,"",true);
            app.Navigate(demo,true,true,false,0);
            var panel=app.Repeats;
            Check(panel.CanOpenOverview && panel.B("GroupOverview").Visibility==Visibility.Visible,
                "group overview entry available");
            foreach (var dark in new[]{false,true})
            {
                app.SetTheme(dark);
                app.Navigate(demo,true,true,false,0);
                var dialogs=new Dialogs(null,app,w);
                string copied=null;
                var table=dialogs.GroupView(snapshot,3,Track.Output,
                    (index,lane)=>panel.InspectClip(group.Clips[index],lane),text=>copied=text);
                string tag=(dark ? "-night-" : "-")+suffix;
                SavePanel("group"+tag,table);
                Press(table,w.T("Clip 2 · Output","片段 2 · 输出"));
                Check(panel.Selected().Rhythm.Example==1 && panel.Pair().Lane==Track.Output,
                    "cell opens the same clip and track");
                Press(table,w.T("Clip 3 · Sound","片段 3 · 声音"));
                Check(panel.Selected().Rhythm.Example==2 && panel.Pair().Lane==Track.Sound,
                    "missing cells can be inspected too");
                Press(table,w.T("Preview Markdown","预览 Markdown"));
                var markdown=Child<TextBox>(table);
                Check(markdown.Text==w.GroupReport(snapshot) && markdown.IsReadOnly && !markdown.IsUndoEnabled,
                    "exact, read-only Markdown preview");
                if (SystemParameters.WorkArea.Height>=700)
                    Check(markdown.ExtentHeight<=markdown.ViewportHeight+1,"complete four-row Markdown preview");
                if (!dark) SavePanel("group-text-"+suffix,table);
                Press(table,w.T("View table","查看表格"));
                Check(FindButton(table,w.T("Clip 1 · Output","片段 1 · 输出"))!=null,
                    "return to table after preview");
                Press(table,w.T("Copy Markdown","复制 Markdown"));
                Check(copied==markdown.Text,"copy matches preview without touching the OS clipboard");
                if (!dark)
                {
                    var eight=dialogs.GroupView(new GroupSummary(MixedGroup(),false,true),0,Track.Usb,(i,t)=>false,
                        text=>{throw new System.Runtime.InteropServices.ExternalException();});
                    SavePanel("group-eight-"+suffix,eight);
                    Press(eight,w.T("Clip 1 · Output","片段 1 · 输出"));
                    Check(FindButton(eight,w.T("Clip 8 · Focus","片段 8 · 焦点"))!=null,
                        "expired row leaves snapshot open");
                    Press(eight,w.T("Copy Markdown","复制 Markdown"));
                    var fallback=Child<TextBox>(eight);
                    Check(fallback.IsReadOnly && fallback.SelectedText==fallback.Text,
                        "blocked clipboard exposes the selected Markdown for manual copying");
                }
            }
            demo.Clear();
            app.Navigate(demo,true,false,true,0);
            Check(!panel.CanOpenOverview && !panel.InspectClip(group.Latest,Track.Output) &&
                panel.B("GroupOverview").Visibility==Visibility.Collapsed,
                "no jumping into cleared captures");
            var rolling=Watching(Triggers.Disconnect);
            for (int n=1;n<=8;n++) Feed(rolling,new PointEvent(n*5000,Kind.UsbOut,A));
            rolling.Tick(43000);
            app.Navigate(rolling,true,false,true,43000);
            var old=rolling.Groups[0].Clips.ToArray();
            Check(panel.InspectClip(old[0],Track.Sound),"first row available before rollover");
            Feed(rolling,new PointEvent(45000,Kind.UsbOut,A));
            rolling.Tick(48000);
            app.Navigate(rolling,true,false,true,48000);
            Check(!panel.InspectClip(old[0],Track.Output) && panel.InspectClip(old[1],Track.Usb) &&
                panel.Selected().Rhythm.Example==0 && panel.Pair().Lane==Track.Usb,
                "a snapshot jumps by retained clip identity after rollover, never by row number");
        }
    }
}
