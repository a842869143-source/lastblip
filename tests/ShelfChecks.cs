using System;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;

namespace LastBlip
{
    internal static partial class Checks
    {
        private static void ShelfChecks()
        {
            var session=new Session();
            var shelf=session.Shelf;
            var input=Demo.Patterns().Ordered()[0];
            var first=input.Export(input.Clips[0],true);
            var second=input.Export(input.Clips[1],true);
            var a=shelf.Add(first);
            var b=shelf.Add(second);
            Check(first.Rhythm!=null && a.Rhythm==null && a!=first && a.View!=first.View && a.Code.StartsWith("LB1D") &&
                a.View.Events.All(x=>x.At>=0 && x.At<=4000),"shelf strips capture gaps and rebuilds masked views");
            ClipPair pair;
            ReportSet group;
            Check(shelf.Review(new[]{b,a},out pair,out group) && pair.A.Code==a.Code && pair.B.Code==b.Code &&
                group==null,"selection order does not reorder saved clips");
            var scratch=new PairSelection(pair,fromShelf:true);
            scratch.Swap();
            Check(scratch.Left==1 && scratch.Right==0 && !scratch.Received && scratch.Imported,
                "a shelf comparison can be swapped without claiming verified sources");
            var c=shelf.Add(input.Export(input.Clips[2],true));
            var live=shelf.Add(input.Export(input.Clips[3],false));
            var demo=Demo.Example();
            var usb=shelf.Add(Slice.Create(demo,demo.Events[13],true));
            Check(shelf.Related(b).SequenceEqual(new[]{a,b,c}) &&
                shelf.Review(shelf.Related(b),out pair,out group) && group.Count==3 && pair==null,
                "one-click matching keeps triggers and sources separate");
            Check(!shelf.Review(new[]{a,usb},out pair,out group) && !shelf.Review(new[]{b,c,live},out pair,out group)
                && !shelf.Review(new[]{a,a},out pair,out group) && !shelf.Review(new[]{a,second},out pair,out group)
                && !shelf.Review(null,out pair,out group),"invalid or external selections cannot be compared");
            Check(shelf.Remove(live) && !shelf.Remove(live) && !shelf.Review(new[]{live,b},out pair,out group),
                "remove one entry independently");
            for (int i=shelf.Count;i<8;i++) Check(shelf.Add(first)!=null,"explicit duplicates are allowed");
            Check(shelf.Full && shelf.Count==8 && shelf.Add(second)==null && shelf[0]==a && shelf[1]==b,
                "the ninth addition never displaces an earlier clip");
            session.Open(a);
            session.ClosePreview();
            session.Unpin();
            session.Capture.Clear();
            Check(shelf.Count==8,"shelf independent from preview, pin and automatic captures");
            session.Reset(true);
            Check(shelf.Count==0 && shelf.Add(null)==null,"start with empty shelf");
            var privateFrame=new Frame(101200,new[]{F(101120,A,B),F(101150,B,A)});
            var saved=shelf.Add(Slice.Create(privateFrame,privateFrame.Events[1],false));
            Check(saved.View.Events[0].At==1970 && saved.Center.At==2000 && saved.Center.To!=privateFrame.Events[1].To &&
                !saved.Code.Contains("private"),"new alias scope for live timestamps and subjects");
            session.Reset(false);
            Check(shelf.Count==0 && !session.Running,"pause clears shelf");
        }

        private static void ShelfViews(Words w,string suffix)
        {
            var app=new Dashboard();
            var demo=Demo.Example();
            app.Show(w,demo,demo.Events[17],null,Mode.Demo,false,false,"",true);
            var picker=new Dialogs(null,app,w);
            PointEvent other=null;
            app.MeasureTo+=e=>other=e;
            Check(!app.InspectSecond(null) && !app.InspectSecond(demo.Events[17]) &&
                !app.InspectSecond(Demo.Example().Events[13]),"never measure with a stale selection");
            Check(app.InspectSecond(demo.Events[13]) && other==demo.Events[13],
                "a second event goes straight to the interval view");
            Check(AutomationProperties.GetAcceleratorKey(app.B("ShelfButton"))=="Ctrl+B" &&
                AutomationProperties.GetAcceleratorKey(app.B("Measure"))=="Ctrl+M" &&
                app.B("Measure").IsEnabled,"keyboard shortcuts are discoverable");
            var commands=QuickAction.List(Mode.Demo,false,false,id=>true);
            Check(QuickAction.Find(commands,"Ctrl+B").Single().Id=="ShelfButton" &&
                QuickAction.Find(commands,"Ctrl+M").Single().Id=="Measure" &&
                QuickAction.Find(commands,"时间差").First().Id=="Measure","interval and shelf commands");
            foreach(bool dark in new[]{false,true})
            {
                app.SetTheme(dark);
                var shelf=new ClipShelf();
                var series=Demo.Patterns().Ordered()[0];
                for (int i=0;i<3;i++) shelf.Add(series.Export(series.Clips[i],true));
                int reviewed=0;
                Slice opened=null;
                var view=picker.ShelfView(shelf,series.Export(series.Clips[3],true),
                    clip=>opened=clip,(pair,group)=>reviewed=pair!=null ? 2 : group.Count);
                SavePanel("shelf"+(dark?"-night-":"-")+suffix,view);
                Press(view,w.T("Add clip","暂存当前片段"));
                view.UpdateLayout();
                Check(shelf.Count==4 && reviewed==0 && opened==null,"only explicit action adds to shelf");
                Press(view,w.T("Compare","对照所选")+"  (4)");
                Check(reviewed==4,"review the compatible shelf");
                Press(view,w.T("Open clip ","回看片段 ")+"02");
                Check(opened==shelf[1] && opened.Rhythm==null,"reopen independent masked excerpt");
                Press(view,w.T("Remove clip ","移除片段 ")+"04");
                view.UpdateLayout();
                Check(shelf.Count==3 && FindButton(view,w.T("Add clip","暂存当前片段")).IsEnabled,"re-add available after removal");
                Press(view,w.T("Clear shelf","清空片段夹"));
                Check(shelf.Count==3,"one clear click cannot lose a shelf");
                Press(view,w.T("Confirm clear","确认清空"));
                Check(shelf.Count==0,"confirmed clear");
            }
        }
    }
}
