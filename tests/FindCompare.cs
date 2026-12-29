using System;
using System.Linq;

namespace LastBlip
{
    internal static partial class Checks
    {
        private static void SearchChecks()
        {
            var session = new Session();
            session.ShowDemo();
            var frame = session.View(0);
            var back = session.Selection(frame);
            session.Find("  ovERlay.EXE ");
            Check(frame.Events.Count(session.Search.Matches)==6, "case insensitive, both focus endpoints");
            Check(session.Selection(frame)==back && frame.ReturnAt(back).Duration==420, "search keeps current match");
            Check(session.Export(frame,back).Code=="LB1DN4/-1320K-A/-960OAB/-740P-S/-420FAB/0FBA","query and filtering never change share scope");
            session.Find("Headset");
            Check(frame.Events.Count(session.Search.Matches)==4,"one device on output and USB tracks");
            session.FilterBy(Track.Focus);
            Check(session.Selection(frame)==null,"no stale selection across filters");
            session.FilterBy(Track.Usb);
            Check(session.Selection(frame).Kind==Kind.UsbOut,"intersect track and term");
            session.Find("断开");
            Check(session.Selection(frame).Kind==Kind.UsbOut,"Chinese event text");
            session.Find("  ");
            Check(!session.Search.Active,"blank query");
            session.Find("process1");
            Check(!session.Search.Matches(F(2000,A,B)),"never match hidden process keys");
            var slice=Slice.Create(frame,back,true);
            session.Open(slice);
            Check(!session.Search.Active && session.Filter==null,"clear when opening a replay");
            session.Find("Overlay");
            Check(session.Selection(slice.View)==null,"replay cannot see original subject");
            session.Find("应用 A");
            Check(session.Selection(slice.View)==slice.Center,"Chinese alias search");
            session.Find("app b");
            Check(session.Selection(slice.View)==slice.Center,"English alias search");
            session.Reset(true);
            Check(!session.Search.Active,"reset query");
            // The filtered rows look like a trip, but the full frame disproves it.
            var chain=new [] {F(1000,A,B),F(1100,B,C),F(1200,C,B),F(1400,B,A)};
            foreach (var e in chain) session.Add(e,1400);
            session.Find("private-one");
            var live=session.View(1500);
            var last=session.Selection(live);
            Check(last==chain[3] && live.Events.Count(session.Search.Matches)==2,"latest local match");
            Check(!session.HasPin && live.ReturnAt(last)==null,"typing cannot pin or manufacture a return");
            session.Choose(live,last);
            Check(session.HasPin && session.View(90000)==live && session.Search.Active,"choose pins complete visible frame");
            session.Pin(2000);
            Check(!session.Search.Active,"hotkey clears stale query");
            session.Find("private");
            session.Reset(false);
            Check(!session.Search.Active && session.View(2000).Events.Length==0,"pause clears query");
        }

        private static void CompareChecks()
        {
            var demo=Demo.Patterns();
            var group=demo.Ordered()[0];
            System.IO.File.WriteAllLines("build/aligned-cases.txt",
                group.Clips.Select(clip=>group.Export(clip,true).Code), new System.Text.UTF8Encoding(false));
            var c=new Comparison(group,null);
            Check(c.Lane==Track.Output && c.Hits==3 && c.Before==2 && c.After==1 && c.Missing==1,"before, after and counterexample");
            Check(c.Counts[(int)Track.Focus]==0,"required pair excluded");
            Check(c.Nearest[0].At-group.Clips[0].At==-720 && c.Nearest[1].At-group.Clips[1].At==-280 &&
                c.Nearest[2].At-group.Clips[2].At==460 && c.Nearest[3]==null,"each row uses its own trigger");
            var usb=demo.Groups.Single(g=>g.Latest.Mark.Kind==Kind.UsbOut);
            var reconnect=new Comparison(usb,Track.Usb);
            Check(reconnect.Hits==3 && reconnect.Nearest.All(e=>e.Kind==Kind.UsbIn),"additional same-track events are eligible");
            Check(new Comparison(usb,null).Lane==Track.Output,"stable preference for companion track");
            var partial=new Series("test",true);
            for (int i=0; i<10; i++)
            {
                int t=5000+i*5000;
                var mark=F(t,A,B);
                var context=new [] {new PointEvent(t-2001,Kind.Peak,C),new PointEvent(t-40,Kind.Peak,C),mark,
                    new PointEvent(t,Kind.UsbIn,B),new PointEvent(t+40,Kind.Peak,B),F(t+410,B,A),new PointEvent(t+1500,Kind.Peak,B)};
                partial.Append(new Clip(mark,context,i==8,null));
            }
            Check(partial.Count==8 && partial.OlderDropped,"only retained rows");
            c=new Comparison(partial,Track.Sound);
            Check(c.Hits==8 && c.Before==8 && c.After==0 && c.Nearest[0].To==C && c.Nearest[0].At==14960,
                "one nearest per retained clip, earlier wins ties");
            Check(c.Partial==1 && c.Unknown==0,"observed events still visible in partial clips");
            c=new Comparison(partial,Track.Usb);
            Check(c.Hits==8 && c.Together==8,"equal timestamps");
            c=new Comparison(partial,Track.Output);
            Check(c.Hits==0 && c.Missing==7 && c.Unknown==1,"partial is not negative evidence");
            c=new Comparison(partial,Track.Focus);
            Check(c.Hits==8 && c.After==8,"departure trigger does not require a return");
            var real=Watching(Triggers.Focus);
            Feed(real,F(1600,A,B),F(1800,B,A),F(8000,A,B),F(8300,B,A));
            real.Stop(8500);
            c=new Comparison(real.Ordered()[0],Track.Sound);
            Check(c.Unknown==2 && c.Missing==0,"both watch boundaries flagged");
            Check(group.Export(group.Latest,true).Code=="LB23:600.599.601:LB1DN1/-420FAB/0FBA","no other clips in export");
        }
    }
}
