using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Globalization;

namespace LastBlip
{
    internal static partial class Checks
    {
        private static Watch Watching(Triggers t = Triggers.Usual)
        {
            var book = new Watch();
            book.Start(1000, t);
            return book;
        }

        private static void Feed(Watch w, params PointEvent[] rows)
        {
            foreach (var e in rows) { w.Tick(e.At); w.Add(e,e.At); }
        }
        private static void WatchChecks()
        {
            var demo = Demo.Patterns();
            var f = demo.Groups.Single(g => g.Latest.Mark.Kind == Kind.Focus);
            var u = demo.Groups.Single(g => g.Latest.Mark.Kind == Kind.UsbOut);
            var p = demo.Groups.Single(g => g.Latest.Mark.Kind == Kind.Peak);
            var sample = f.Export(f.Latest, true);
            Console.WriteLine("Synthetic series: " + sample.Code);
            Check(demo.Count == 11 && demo.Groups.Count == 3, "demo uses classifier");
            Check(f.Count == 4 && f.Intervals(f.Latest).Regular, "recognize helper after PID change");
            Check(sample.Code == "LB23:600.599.601:LB1DN1/-420FAB/0FBA", "four captures with one shared example");
            Check(p.Export(p.Latest,true).Code == "LB23:38.82.144:LB1DN0/0P-A", "web sound sample parity");
            Check(u.Export(u.Latest,true).Code == "LB22:692.503:LB1DN0/0K-A/360OAB/1450J-A", "web USB sample parity");
            Check(!p.Intervals(p.Latest).Regular, "variable gaps are not regular");
            Check(!u.Intervals(u.Latest).Regular && u.Latest.Context.Events.Length == 3, "preserve context for disabled trigger");
            Check(u.Latest.Context.Events.Last().Kind == Kind.UsbIn, "USB re-attachment is context");
            Check(f.Latest.Context.Events.Length == 2, "only nearby rows");
            var s = new Session();
            s.Reset(true);
            s.Add(F(2000,A,B),2000); s.Add(F(2450,B,A),2450);
            s.Prune(60000);
            Check(!s.Capture.HasSession && s.Capture.Count == 0 && s.Capture.PendingCount == 0, "opt-in");
            s.Pin(60000);
            var original = s.View(60000);
            s.Capture.Start(62000,Triggers.Usual);
            s.Add(F(61999,A,B),62010);
            s.Add(F(62020,B,A),62020);
            s.Prune(65500);
            Check(s.Capture.Count == 0, "no pre-watch activity");
            s.Add(F(69000,A,B),69005);
            s.Add(F(69800,B,A),69800);
            s.Prune(72299);
            Check(s.Capture.Count == 0, "defer until right-hand context received");
            s.Add(new PointEvent(71800,Kind.Peak,C),72300);
            s.Prune(72300);
            Check(s.Capture.Count == 1 && s.Capture.Groups.Single().Latest.Context.Events.Length == 3, "inclusive right edge");
            Check(s.View(73000) == original, "watch cannot replace manual pin");
            s.Unpin();
            s.Prune(150000);
            Check(s.Capture.Count == 1 && s.View(150000).Events.Length == 0, "survives live expiry");
            s.Open(sample);
            Check(s.Export(sample.View,sample.Center).Code == sample.Code, "re-share keeps marked metadata");
            Check(s.Export(sample.View,sample.View.Events.First()).Rhythm == null, "new anchor discards old spacing");
            s.ClosePreview();
            s.ShowDemo();
            s.ClosePreview();
            Check(s.Capture.Count == 1, "demo and replay cannot train watch");
            s.Reset(false);
            Check(!s.Capture.HasSession && s.Capture.Count == 0 && !s.Capture.Active, "pause discards all");

            var w = Watching();
            w.Add(F(5000,B,A),5150);
            w.Add(F(4600,A,B),5200);
            w.Tick(8000);
            Check(w.Count == 1 && w.Groups.Single().Latest.Context.ReturnAt(w.Groups.Single().Latest.Mark).Duration == 400,
                "out-of-order callbacks within grace");
            w.Add(F(4700,A,C),8400);
            Check(w.Limited && w.Count == 1, "flag late data, no duplicate");
            w.Tick(10000);
            Check(w.PendingCount == 0, "short queue expires");
            Feed(w, F(15000,A,B), F(17001,B,A));
            w.Tick(20200);
            Check(w.Count == 1, "slow return ignored");
            Feed(w, F(21000,A,B), F(21300,B,A), F(21500,A,B), F(21900,B,A));
            w.Tick(25000);
            Check(w.Groups.Count == 1 && w.Count == 2 && w.Groups.Single().Merged == 1, "no sliding reverse pairs");
            w.Stop(30000);
            w.Add(new PointEvent(31000,Kind.UsbOut,C),31000);
            w.Tick(35000);
            Check(!w.Active && w.Count == 2 && w.PendingCount == 0, "manual stop retains captured data only");
            w.Tick(30000 + Watch.Hour);
            Check(!w.HasSession && w.Count == 0, "expiry after stop");
            w = Watching();
            Feed(w,new PointEvent(5000,Kind.Peak,B),new PointEvent(5100,Kind.UsbIn,C));
            w.Tick(12000);
            Check(w.Count == 0, "no standalone peak or plug-in by default");
            Feed(w,new PointEvent(14000,Kind.UsbOut,C),new PointEvent(14200,Kind.Output,B,A));
            w.Tick(17000);
            Check(w.Count == 2, "separate selected USB and route observations");
            Feed(w,new PointEvent(w.Deadline-1,Kind.UsbOut,C));
            w.Tick(w.Deadline);
            Check(!w.Active && w.Count == 3 && w.Groups.First().Latest.Context.Trimmed, "end of watch incomplete capture");
            w.Tick(w.Expires);
            Check(!w.HasSession && w.Count == 0, "automatic expiry");
            w = Watching(Triggers.Sound);
            for (int i=0;i<60;++i) Feed(w,new PointEvent(4000+i*1000,Kind.Peak,B));
            w.Tick(70000);
            Check(w.Count == 1 && w.Groups[0].Merged == 59, "continuous noise has no artificial cadence");
            for (int i=0;i<14;++i) Feed(w,new PointEvent(80000+i*10000,Kind.Peak,B));
            w.Tick(220000);
            Check(w.Count == Spacing.MaxClips && w.Groups[0].OlderDropped, "per-group cap");
            for (int i=0;i<90;++i)
                Feed(w,new PointEvent(230000+i*4000,Kind.Peak,new Subject("x"+i,"helper"+i)));
            w.Tick(610000);
            Check(w.Limited && w.Groups.Count == Watch.MaxGroups && w.Count == 19, "protect repeated groups under pressure");
            w = Watching(Triggers.Focus);
            Feed(w,F(5000,A,B));
            for (int i=0;i<45;++i) Feed(w,new PointEvent(5010+i*35,Kind.Peak,C));
            Feed(w,F(6710,B,A));
            w.Tick(12000);
            var busy = w.Groups[0].Export(w.Groups[0].Latest,false);
            Check(busy.View.Trimmed && busy.View.Events.Length == 9 && busy.View.ReturnAt(busy.Center).Duration == 1710,
                "preserve trip in a dense interval");
            w = Watching(Triggers.Sound);
            for (int i=0;i<900;++i) w.Add(new PointEvent(3500+i,Kind.Peak,C),4600);
            Check(w.PendingCount == 512 && w.Limited, "cap pending queue");
            w.Stop(4600);
            Check(w.Count == 1 && w.Groups[0].Latest.Context.Trimmed, "dense capture marked");
            w = Watching(Triggers.Focus);
            Feed(w,F(6000,A,B),F(6200,B,C),F(6300,C,A));
            w.Tick(9500);
            Check(w.Count == 0, "no false positive across other windows");
            CheckDepartureMode();
            Check(!Spacing.FromTimes(new long[]{0,4000,8000,12000},2).Regular, "short gaps");
            Check(Spacing.FromTimes(new long[]{0,9000,19000,30000},2).Regular, "10 percent boundary");
            Check(!Spacing.FromTimes(new long[]{0,8000,18000,29000},0).Regular, "beyond 10 percent");
            Check(!Spacing.FromTimes(new long[]{0,10000,20000},0).Regular, "insufficient evidence");
            Check(!Spacing.FromTimes(new long[]{0,10000,20000,30000,80000},3).Regular, "one outlier blocks pattern");
            Slice result;
            foreach (var wds in new[]{new Words(true),new Words(false)})
            {
                string report = wds.Summary(sample);
                Check(Slice.TryPaste(report,out result) && result.Code == sample.Code, "whole report accepted");
                Check(!report.Contains("Orbit") && !report.Contains("Helper") && !report.Contains("1845000"), "no name or uptime");
                Check(wds.Intervals(result.Rhythm).Contains("9:59"), "rounded interval list");
            }
            var wrong = new [] { "LB20:", "LB20:0:", "LB21:4.030:", "LB20:3:", "LB28:100:", "LB20:3601:",
                "LB20:2000.2000:", "LB20:400.900.100.500.60.70.50.500:", "LB20:50.:", "LB2a:100:",
                "LB20:à:", "LB20:10:LB21:30:", "LB20:9.99.-8:", "LB20:44<script>:", "LB23:500.500:" };
            foreach (var prefix in wrong) Check(!Slice.TryRead(prefix+"LB1RN0/0P-A",out result),"reject malformed spacing");
            Check(Slice.TryRead("LB21:3600:LB1DN0/0P-A",out result) && result.Demo,"hour boundary");
            Check(Slice.TryRead("LB1RN0/0P-A",out result) && result.Rhythm == null, "preserve legacy");
            WriteIntervalFixtures(sample);
        }

        private static void CheckDepartureMode()
        {
            var session = new Session();
            session.Reset(true);
            session.Add(F(1050,A,B),1050);
            session.Add(new PointEvent(1300,Kind.Peak,C),1300);
            session.Add(F(1400,B,A),1400);
            session.Pin(2200);
            session.ShowDemo();
            Check(session.RecentApps(3000).SequenceEqual(new[] {A.Label,B.Label}), "foreground names only");
            Check(session.RecentApps(70000).Length == 0, "old pin and demo excluded from picker");
            var watch = session.Capture;
            watch.Start(70000, Triggers.Focus, A.Label.ToUpperInvariant());
            Feed(watch,F(73000,C,B),F(74000,B,A),F(78000,A,C));
            watch.Tick(81000);
            Check(watch.Count == 1 && watch.Groups[0].Latest.Mark.At == 78000, "capture a departure without a return");
            var restarted = new Subject("new process",A.Label);
            Feed(watch,F(86000,C,restarted),F(92000,restarted,C),F(93000,C,restarted));
            watch.Tick(97000);
            var group = watch.Groups.Single();
            Check(group.Departure && group.Count == 2 && group.Latest.Mark.At == 92000, "only departures from selected basename");
            Check(group.Intervals(group.Latest).Typical == 14, "time from departure to departure");
            Check(new Words(false).GroupName(group).Contains("→"), "one-way group label");
            Check(!new Words(false).Summary(group.Export(group.Latest,false)).Contains("private"), "target name stays local");
            session.Reset(false);
            Check(watch.FocusSource == null && !watch.HasSession, "clear selected target with session");
            watch.Start(100000,Triggers.Sound,A.Label);
            Check(watch.FocusSource == null, "unchecked focus ignores target");
        }

        private static void WriteIntervalFixtures(Slice sample)
        {
            var fixtures = new List<string>();
            var r = new Random(874920);
            for (int n = 0; n < 400; ++n)
            {
                int width = r.Next(2,9);
                var times = new long[width];
                int typical = r.Next(10,380);
                for (int i=1; i<width; ++i)
                    times[i] = times[i-1] + (n%2==0 ? typical*1000 + r.Next(-900,901) : r.Next(4000,450000));
                var gaps = Spacing.FromTimes(times,n%width);
                var output = sample.WithSpacing(gaps);
                Slice parsed;
                Check(Slice.TryRead(output.Code,out parsed) && parsed.Rhythm.Example == n%width &&
                    parsed.Rhythm.Regular == gaps.Regular && parsed.Rhythm.Gaps.SequenceEqual(gaps.Gaps), "interval round trip");
                fixtures.Add(output.Code + "\t" + gaps.Count + "\t" + gaps.Typical + "\t" + (gaps.Regular ? "1" : "0"));
            }
            File.WriteAllLines("build/spacing-cases.tsv", fixtures.ToArray(), new UTF8Encoding(false));
        }
    }
}
