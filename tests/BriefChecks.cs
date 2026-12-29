using System;
using System.Linq;

namespace LastBlip
{
    internal static partial class Checks
    {
        private static void BriefChecks()
        {
            var demo = Demo.Example();
            var mark = demo.Suggest(null);
            var otherEdge = demo.ReturnAt(mark).Out;
            var cut = Slice.Create(demo,mark,true);
            var patterns = Demo.Patterns();
            var focus = patterns.Ordered()[0];
            var usb = patterns.Ordered().Single(g=>g.Latest.Mark.Kind==Kind.UsbOut);
            foreach (bool zh in new [] { true, false })
            {
                var w = new Words(zh);
                var report = w.Describe(demo,mark);
                Check(report.Observation.Contains("420–560") && report.Observation.Contains("740"),"range, peak from return");
                Check(w.Describe(demo,otherEdge).Observation.Contains("320"),"peak from departure");
                Check(!w.Summary(cut).Contains("560") && !w.Summary(cut).Contains("Orbit") &&
                    w.Summary(cut).Contains("740"),"regenerate from aliases with clip-only context");
                Check(w.Describe(demo,demo.Last(Track.Output)).Observation.Contains("360"),"prefer USB to closer peak");
                var detail = w.Describe(usb.Latest.Context,usb.Latest.Mark);
                Check(detail.Observation.Contains("360") && detail.Observation.Contains("1450"),"two USB clues");
                var comparison = w.Across(focus,new Comparison(focus,Track.Output));
                Check(comparison.Contains("340–510") && comparison.Contains(w.T("1 with none","1 段未见")) &&
                    comparison.Contains(w.T("2 before","2 次在触发前")),"mixed order and counterexample");
                Check(w.Across(usb,new Comparison(usb,Track.Output)).Contains("360"),"consistent offset");
                var clipped = w.Summary(focus.Export(focus.Latest,true));
                Check(!clipped.Contains("510") && !clipped.Contains("720") && !clipped.Contains("280"),
                    "rounded gaps never imply other contexts");
                Slice ties;
                Check(Slice.TryRead("LB1RT0/0P-S/0K-A",out ties) &&
                    w.Describe(ties.View,ties.Center).Observation.Contains(w.T("same recorded millisecond","同一毫秒")) &&
                    w.Describe(ties.View,ties.Center).Limit.Contains(w.T("Partial","不完整")),"simultaneous, trimmed");
                Slice none;
                Check(Slice.TryRead("LB1RN0/0F-A",out none) && w.Title(none.View,none.Center).Contains(w.T("observed","记录到")),
                    "initial foreground observation not a switch");
                Slice invalidPair;
                Check(Slice.TryRead("LB1DN0/0K-A/210J-B/270K-A/280J-A",out invalidPair) &&
                    !w.Describe(invalidPair.View,invalidPair.Center).Observation.Contains("280"),"no fabricated USB pair");
                var full = "LB27:512.512.512.512.512.512.512:LB1RT4/-2000K-A/-1700OAB/-1500P-S/-1100FAB/0FBA/1020OBA/1300J-A/1820P-X/2000FAE";
                Slice many,pasted;
                Check(Slice.TryRead(full,out many) && Slice.TryPaste(w.Summary(many),out pasted) && pasted.Code==full,
                    "long report fits clipboard reader");
            }
            var masks = new [] { Triggers.Usual, Triggers.Focus, Triggers.Sound, Triggers.Disconnect,
                Triggers.Output | Triggers.Disconnect };
            for (int i=0; i<masks.Length; ++i)
            {
                var p = (Preset)i;
                Check(Presets.Options(p)==masks[i] && Presets.Identify(masks[i],null)==p,"preset round trip "+p);
                var example = Demo.Patterns(masks[i]);
                Check(!example.Active && example.Options==masks[i] &&
                    example.Groups.Any(g=>g.Latest.Mark.Kind==Presets.Example(masks[i])), "preview matches preset "+p);
            }
            Check(Presets.Identify(Triggers.Focus,"OrbitRacer.exe")==Preset.Custom &&
                Presets.Identify(Triggers.None,null)==Preset.Custom, "no hidden named selection");
            Check(Demo.Patterns(Triggers.Focus,true).Groups.All(g=>g.Departure),"named mode has departure examples");
        }
    }
}
