using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace LastBlip
{
    internal static partial class Checks
    {
        private const string DemoPair="LB3RO:LB1DN1/-340FAB/0FBA/460OAB:LB1DN1/-420FAB/0FBA";
        private static void PairChecks()
        {
            var en=new Words(false);
            var zh=new Words(true);
            var series=Demo.Patterns().Ordered()[0];
            var model=new PairSelection(series,series.Latest,null,true);
            var first=model.Current;
            Check(first.Code==DemoPair && model.Left==2 && model.Right==3,"suggest a contrast to the selected clip");
            Check(first.Away(first.B)-first.Away(first.A)==80 && first.Offset(first.A,Track.Output)==460 &&
                first.Offset(first.B,Track.Output)==null,"relative positions and time away");
            Check(first.Offset(first.A,Track.Focus)==null && en.PairHeadline(first)=="Only A shows an output change","both edges excluded");
            model.Pick(true,3); model.Pick(false,2); model.Pick(true,-1);
            Check(model.Current.Code==DemoPair,"no self-comparison");
            model.Pick(false,0);
            var timed=model.Current;
            Check(zh.PairHeadline(timed).Contains("早 1180") && en.PairHeadline(timed).Contains("1180 ms earlier"),"signed B minus A");
            model.Suggest();
            Check(model.Left==3 && en.PairHeadline(model.Current).Contains("Only B"),"contrast prefers complete no match");
            model.Inspect(Track.Usb);
            Check(model.Left==3 && model.Current.Code.StartsWith("LB3RU"),"lane switch preserves both picks");
            series.Clips.Clear();
            Check(model.Count==4 && model.Current.Offset(model.Current.B,Track.Output)==-720,"review is stable after live eviction");
            ClipPair parsed;
            Check(ClipPair.TryPaste("LB22:600.599.601:"+first.A.Code+"\r\n"+first.B.Code,out parsed) &&
                parsed.Code==DemoPair,"combine two older codes without history");
            Check(!ClipPair.TryPaste(first.B.Code+"\nLB1DN0/0K-A",out parsed) &&
                !ClipPair.TryPaste("LB1RN0/0K-A\nLB1DN0/0K-A",out parsed),"no comparing incompatible triggers or source flags");
            var cases=new HashSet<string>();
            foreach (var g in Demo.Patterns().Ordered().Where(g=>g.Count>1))
            {
                foreach (Track lane in Enum.GetValues(typeof(Track)))
                {
                    var expected=new Comparison(g,lane);
                    for(int i=0;i<g.Count;i++)
                    {
                        var choice=new PairSelection(g,g.Clips[i],lane,true);
                        for(int j=0;j<g.Count;j++)
                        {
                            if (i==j) continue;
                            choice.Pick(true,j);
                            var pair=choice.Current;
                            Check(pair.Offset(pair.A,lane)==(expected.Nearest[j]==null ? null : (long?)(expected.Nearest[j].At-g.Clips[j].At)),
                                "same comparison semantics in retained and portable view");
                            cases.Add(pair.Code);
                        }
                    }
                }
            }
            const string dense="LB1RT4/-2000K-A/-1700OAB/-1500P-S/-1100FAB/0FBA/1020OBA/1300J-A/1820P-X/2000FAE";
            cases.UnionWith(new[]{
                DemoPair,"LB3RF:"+dense+":"+dense,
                "LB3KO:LB1RN1/-110OAB/0K-A/110OBA:LB1RN0/0K-A/0OAB",
                "LB3PO:LB1RT0/0P-X:LB1RN0/0P-S/2000OAB",
                "LB3DF:LB1RN0/0FAB/500FBA:LB1RT0/0FAB",
                "LB3OS:LB1RN0/0OA-:LB1RN0/0O-A/0P-A",
                "LB3RF:LB1DN1/0FAB/0FBA:LB1DN1/-2000FAB/0FBA/0FAB",
                "LB3KO:LB1RN1/-2000OAB/0K-A:LB1RN0/0K-A/2000OAB",
                "LB3KU:LB1RT0/0K-A/1200J-A:LB1RN0/0K-A/1200J-A"
            });
            var fixtures=new List<string>();
            foreach (string code in cases.OrderBy(c=>c,StringComparer.Ordinal))
            {
                Check(ClipPair.TryPaste(code,out parsed) && parsed.Code==code && code.Length<200,"pair round trip");
                var p=parsed;
                var row=new List<string>{code};
                foreach (var w in new[]{en,zh})
                {
                    string report=w.PairReport(p);
                    Check(report.Length<=2048 && !report.Contains("Orbit") && !report.Contains("LB2") &&
                        ClipPair.TryPaste(report,out parsed) && parsed.Code==code,"Markdown clipboard round trip");
                    row.Add(w.PairHeadline(p));
                    row.Add(w.PairBasis(p));
                    row.Add(w.PairScope(p));
                    row.AddRange(new[]{p.A,p.B}.SelectMany(s=>Enumerable.Range(0,4).Select(t=>w.PairTime(p,s,(Track)t))));
                }
                fixtures.Add(string.Join("\t",row));
            }
            File.WriteAllLines("build/pair-cases.tsv",fixtures,new UTF8Encoding(false));
            Check(ClipPair.TryPaste("LB3KO:LB1RN1/-110OAB/0K-A/110OBA:LB1RN0/0K-A/0OAB",out parsed) &&
                parsed.Offset(parsed.A,Track.Output)==-110 && parsed.Offset(parsed.B,Track.Output)==0,"stable tie break");
            Check(ClipPair.TryPaste("LB3PO:LB1RT0/0P-X:LB1RN0/0P-S/2000OAB",out parsed) &&
                zh.PairTime(parsed,parsed.A,Track.Output)=="未知" && zh.PairHeadline(parsed).Contains("不足"),"no absence claim for a partial excerpt");

            // Exercise the legacy import path against varied aliases, missing
            // edges and partial clips. Compare full report text across runtimes.
            var old=File.ReadAllLines("build/replay-cases.tsv")
                .Concat(File.ReadAllLines("build/spacing-cases.tsv").Take(20))
                .Select(line=>line.Split('\t')[0]).ToArray();
            var imports=new List<string>();
            int matched=0;
            for(int i=0;i<old.Length;i++)
            {
                for(int n=0;n<10;n++)
                {
                    string a=old[i],b=old[(i+n*7)%old.Length];
                    string expected="-";
                    if (ClipPair.TryPaste(a+"\r\n"+b,out parsed))
                    {
                        matched++;
                        expected=parsed.Code;
                        foreach(var w in new[]{en,zh})
                            expected+="\t"+Convert.ToBase64String(Encoding.UTF8.GetBytes(
                                w.PairReport(parsed).Replace("\r\n","\n")));
                    }
                    imports.Add(a+"\t"+b+"\t"+expected);
                }
            }
            Check(matched>100 && imports.Count-matched>100,"mixed legacy combinations");
            File.WriteAllLines("build/pair-imports.tsv",imports,new UTF8Encoding(false));
            foreach (string bad in new[]{null,"",DemoPair+":","LB3RO:"+DemoPair,DemoPair.Replace("RO","RX"),
                DemoPair.Replace("RO","KO"),DemoPair.Replace("RO","CO"),DemoPair.Replace("LB1DN1/-340","LB1RN1/-340"),
                DemoPair.Replace("/0FBA","/0FAB"),DemoPair.Replace("LB1", " LB1"),DemoPair.Replace("LB1","LB20:40:LB1"),
                DemoPair.Replace("DN1","DN0"),DemoPair.Replace("460OAB","2001OAB"),DemoPair+"/0P-Z",DemoPair+"\nextra",
                "LB3RO:LB1DN0/0FAB/50FBA:LB1DN1/-40FAB/0FBA","LB3DF:LB1RN0/0F-A:LB1RN0/0FAB",new string('x',2049)+"\n"+DemoPair})
                Check(!ClipPair.TryPaste(bad,out parsed) && parsed==null,"reject malformed, nested or mismatched pair");
        }
    }
}
