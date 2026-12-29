using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace LastBlip
{
    internal static partial class Checks
    {
        private static readonly Subject A = new Subject("process1", "private-one.exe");
        private static readonly Subject B = new Subject("process2", "private-two.exe");
        private static readonly Subject C = new Subject("process3", "private-three.exe");
        private static PointEvent F(long ms, Subject start, Subject end)
        {
            return new PointEvent(ms, Kind.Focus, end, start);
        }

        private static void TapeChecks()
        {
            var tape = new Trail();
            var a = F(100, A, B);
            var b = F(120, B, A);
            tape.Add(b, 123);
            tape.Add(a, 128);
            tape.Add(new PointEvent(140, Kind.UsbIn, C), 139);
            Check(tape.Read(60100).Events.SequenceEqual(new[] {a,b}), "sort delayed events, reject future");
            Check(tape.Read(60101).Events.Single() == b, "expire by age, inclusive boundary");
            tape.Add(a, 60500);
            Check(tape.Read(60500).Events.Length == 0, "discard late arrivals");
            for (int i = 0; i < 600; i++) tape.Add(F(61000 + i, A, B), 62000);
            var packed = tape.Read(62000);
            Check(packed.Trimmed && packed.Events.Length == 512 && packed.Events[0].At == 61088, "bounded flood");
            tape.Clear();
            Check(!tape.Read(62000).Trimmed && packed.Events.Length == 512, "snapshot independent");
            var changes = new FocusChanges();
            Check(changes.Observe(0,A).From == null, "first foreground is a baseline");
            Check(changes.Observe(10, new Subject(A.Key,"renamed")) == null, "same process");
            Check(changes.Observe(20,null) == null && changes.Observe(30,B).From == null, "break at own window");
            Check(changes.Observe(32,A).From == B, "edge from prior process");
            changes.Reset();
            Check(changes.Observe(35,A).From == null, "reset breaks chain");
            var fast = new Frame(2200, new[] { F(100,A,B), new PointEvent(310,Kind.Peak,C), F(2100,B,A) });
            Check(fast.ReturnAt(fast.Events.First()).Duration == 2000, "interleaved signals and 2s boundary");
            Check(fast.ReturnAt(fast.Events.Last()).Duration == 2000, "both edges");
            Check(fast.ReturnAt(fast.Events[1]) == null, "no cross-track blame");
            var slow = new Frame(2400, new[] {F(100,A,B), F(2101,B,A)});
            Check(slow.ReturnAt(slow.Events[0]) == null, "long dwell");
            var multi = new Frame(600, new[] {F(100,A,B), F(200,B,C), F(300,C,A)});
            Check(multi.ReturnAt(multi.Events[0]) == null, "three apps not a quick return");
            var gap = new Frame(600, new[] {F(100,A,B), F(200,null,A)});
            Check(gap.ReturnAt(gap.Events[0]) == null, "hidden window not a return");
            var peak = new PeakGate();
            Check(!peak.Observe(0,float.NaN) && !peak.Observe(0,1.1f) && !peak.Observe(0,0.003f), "invalid or quiet");
            Check(peak.Observe(1,.004f) && !peak.Observe(52,.8f) && !peak.Observe(851,.5f), "onset, no flood");
            Check(!peak.Observe(1520,0f) && peak.Observe(1651,0.05f), "re-arm after silence");
            Check(Names.Clean("  watch\u202e\u0000\n\tme  ") == "watchme", "remove control characters");
            Check(Names.Clean(new string('a',100)).Length == 64, "cap labels");
            Check(UsbWatcher.Describe("not a path",false) == null, "reject unrelated interface");
            Check(UsbWatcher.Describe(@"\\?\usb#vid_9876&pid_42df&mi_00#serial",false).Label ==
                "9876:42DF", "case and composite USB");
            Check(UsbWatcher.Describe(@"\\?\USB#unexpected#private",false).Label == "USB", "USB fallback");
        }

        private static void SessionChecks()
        {
            var s = new Session();
            s.ShowDemo();
            Check(!s.Running && s.Synthetic, "demo only");
            var d = s.View(0);
            var slice = Slice.Create(d, s.Selection(d), true);
            s.Open(slice);
            Check(s.Mode == Mode.Replay && s.Synthetic && s.Selection(s.View(0)) == slice.Center, "replay selected");
            s.ClosePreview();
            s.Add(F(10,A,B),10);
            Check(s.Mode == Mode.Paused && s.View(10).Events.Length == 0, "preview does not start sensors");
            s.Reset(true);
            var a = F(30,A,B);
            s.Add(a,30);
            var visible = s.View(30);
            s.Add(F(40,B,A),40);
            s.Choose(visible,a);
            Check(s.HasPin && s.View(40).Events.Length == 1, "pin exactly the clicked view");
            s.ShowDemo();
            s.Open(slice);
            s.ClosePreview();
            Check(s.View(40).Events.Single() == a, "return to prior pin after preview");
            s.Pin(45);
            s.Prune(60500);
            Check(s.View(60500).Events.Length == 2, "repin then survive live expiry");
            s.FilterBy(Track.Sound);
            Check(s.Selection(s.View(60500)) == null, "empty track filter");
            s.FilterBy(null);
            Check(s.Selection(s.View(60500)) != null, "restore all tracks");
            s.Unpin();
            Check(s.View(60500).Events.Length == 0, "unpin returns to live");
            s.Add(F(60550,B,A),60550);
            s.Pin(60550);
            s.Reset(false);
            Check(!s.Running && !s.HasPin && !s.Preview && s.View(60550).Events.Length == 0, "clear everything");
        }

        private static void ExportChecks()
        {
            var secret = new Subject("private-key", @"private-owner\private-document");
            var samples = new[] { F(0,A,B), F(2000,B,A), new PointEvent(2100,Kind.Peak,A),
                new PointEvent(3900,Kind.UsbOut,secret), new PointEvent(4000,Kind.Output,null,secret),
                new PointEvent(4001,Kind.Output,secret) };
            var tape = new Frame(5000, samples);
            var cut = Slice.Create(tape, samples[1],false);
            Check(cut.View.Events.Length == 5 && !cut.Demo && !cut.View.Trimmed, "inclusive 2s on each side");
            Check(cut.Code == "LB1RN1/-2000FAB/0FBA/100P-A/1900K-A/2000OA-", "aliases and namespaces");
            Slice read;
            foreach (var zh in new [] {false,true})
            {
                var w = new Words(zh);
                string report = w.Summary(cut);
                Check(!report.Contains("private") && !report.Contains(".exe") && !report.Contains("process"), "mask text");
                Check(Slice.TryPaste(report, out read) && read.Code == cut.Code, "paste whole summary");
                Check(Slice.TryPaste("  " + cut.Code + "\r\n",out read), "paste with whitespace");
                Check(!Slice.TryPaste(new string('a',2049),out read), "paste upper bound");
            }
            var equal = Enumerable.Range(0,15).Select(i =>
                new PointEvent(1000,Kind.Peak,new Subject("x" + i,"private-" + i))).ToArray();
            foreach (var selected in equal)
            {
                var snippet = Slice.Create(new Frame(1001, equal), selected,false);
                Check(snippet.View.Trimmed && snippet.View.Events.Length == 9 && snippet.Center.At == 2000, "burst with ties");
            }
            var denied = new[] {
                "", "LB1RN0", "LB1RN1/0P-A", "LB1DN0/0F--", "LB1RN0/0FAA", "LB1RN0/0PAB",
                "LB1RN0/0KAB", "LB1RN0/0O--", "LB1RN0/0FA-", "LB1RN0/0O-S", "LB1RN0/0F-X",
                "LB1RN0/0JX-", "LB1RN0/0P-Z", "LB1RN0/0P-1", "LB1RN0/+0P-A", "LB1RN0/-0P-A",
                "LB1RN0/00P-A", "LB1RN0/2P-A", "LB1RN0/0P-A/2001P-B", "LB1RN1/-2001F-A/0FAB",
                "LB1RN1/200F-A/0FAB", "LB1RN0/0P-a", "LB1RN0/0P-A<script>", "LB1RN0/0F-A|who",
                "LB1RN0/0P-A/0P-B/0P-C/0P-D/0P-E/0P-F/0P-G/0P-H/0P-I/0P-J", "LB1RN0/0P-A/99999999O-A",
                "LB1RN0/0P-A\n/4P-B", new string('0',257)
            };
            foreach (var code in denied) Check(!Slice.TryRead(code,out read), "malformed code rejected");
            Check(Slice.TryRead("LB1DT0/0P-X/2000P-S",out read) && read.View.Trimmed && read.Demo, "fixed sound classes");
        }

        // Cross-runtime fixture, regenerated locally on every test run. No live data.
        private static void Cases()
        {
            var rng = new Random(231);
            var records = new List<string>();
            var before = CultureInfo.CurrentCulture;
            try
            {
                System.Threading.Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("ar-SA");
                for (int pass=0; pass<300; ++pass)
                {
                    long time = 0;
                    var events = new List<PointEvent>();
                    for (int i=0, count=rng.Next(1, 27); i<count; ++i)
                    {
                        time += rng.Next(0,500);
                        var kind = (Kind)rng.Next(5);
                        Subject to = (i%2==0 ? A : B);
                        Subject from = kind == Kind.Focus || kind == Kind.Output ? (i%2==0 ? B : A) : null;
                        if (kind == Kind.Output && rng.Next(3) == 0) to = null;
                        if (kind == Kind.Peak && rng.Next(3) == 0) to = new Subject("sys","private");
                        events.Add(new PointEvent(time,kind,to,from));
                    }
                    var origin = new Frame(time,events.ToArray());
                    var chosen = events[rng.Next(events.Count)];
                    var slice = Slice.Create(origin,chosen,pass%2==0);
                    var trip = slice.View.ReturnAt(slice.Center);
                    Check(slice.View.Events.Length <= 9 && !slice.Code.Contains("private") &&
                        slice.View.Events.All(e=>Math.Abs(e.At - slice.Center.At)<=2000), "bounded private clip");
                    Check(Slice.Create(slice.View,slice.Center,slice.Demo).Code == slice.Code, "canonical re-encode");
                    string facts = "";
                    foreach (bool zh in new []{false,true})
                    {
                        var words = new Words(zh);
                        var brief = words.Describe(slice.View,slice.Center);
                        facts += "\t"+brief.Observation+"\t"+brief.Check+"\t"+brief.Limit;
                        Slice pasted;
                        string summary = words.Summary(slice);
                        Check(!summary.Contains("private") && Slice.TryPaste(summary,out pasted) && pasted.Code == slice.Code,
                            "recomputed masked report round trip");
                    }
                    records.Add(slice.Code + "\t" + slice.View.Events.Length + "\t" +
                        (trip == null ? "none" : trip.Duration.ToString(CultureInfo.InvariantCulture)) + facts);
                }
            }
            finally { System.Threading.Thread.CurrentThread.CurrentCulture = before; }
            Directory.CreateDirectory("build");
            File.WriteAllLines("build/replay-cases.tsv", records.ToArray(), new UTF8Encoding(false));
        }
    }
}
