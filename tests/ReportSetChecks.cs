using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace LastBlip
{
    internal static partial class Checks
    {
        private static string ReportDemo()
        {
            var source=Demo.Patterns().Ordered()[0];
            return string.Join("\n",source.Clips.Select(c=>source.Export(c,true).Code));
        }

        private static void ReportSetChecks()
        {
            ReportSet reports;
            string demo=ReportDemo();
            Check(ReportSet.TryPaste(demo.Replace("\n","\r\n"),out reports),"four pasted LB2 excerpts");
            var summary=reports.Summary;
            Check(summary.Imported && !summary.Duplicates && summary.Demo && reports.Trigger=='R' &&
                reports.Count==4 && !reports.Lines.Contains("LB2") && summary.Hits(Track.Focus)==0 &&
                summary.Offset(2,Track.Output)==460 && !summary.Offset(3,Track.Output).HasValue,
                "independent reports match the original table and exclude return partners");
            var compare=new PairSelection(reports,2,Track.Output);
            Check(compare.Right==2 && compare.Left==3 && compare.Count==4 && !compare.Received &&
                compare.Imported && new PairSelection(compare.Current).Imported,
                "clicked report is B, strongest contrast is A");
            compare.Pick(true,0);
            compare.Pick(false,0);
            compare.Swap();
            Check(compare.Left==2 && compare.Right==0 && compare.Current.B.Code==reports[0].Code,
                "select any two different positions without reassigning aliases");

            const string plain="LB1RN0/0P-S";
            const string echo="LB20:579:"+plain;
            const string tied="LB1RT1/-2000OAB/0P-X/0K-A/2000OBA";
            const string mixed=plain+"\n"+tied+"\n"+echo;
            Check(ReportSet.TryPaste(mixed,out reports) && reports.Summary.Duplicates &&
                reports.Summary.Offset(1,Track.Output)==-2000 && reports.Summary.Offset(1,Track.Usb)==0 &&
                reports.Summary.Incomplete(1) && reports.Summary.Missing==2,
                "ignore gap headers when flagging equal clips, include edges and resolve ties");
            foreach (bool zh in new[]{false,true})
            {
                var w=new Words(zh);
                string report=w.GroupReport(reports.Summary);
                Check(!report.Contains("579") && !report.Contains("LB") && !report.Contains("Demo") &&
                    report.Contains(w.T("Sources unverified","来源未经验证")) &&
                    report.Contains(w.T("Identical clips counted separately","相同片段已逐份计数")) &&
                    report.Contains("| 2\\* | ? | ? | -2000 ms | 0 ms |"),
                    "copy preserves caveats, with no aliases, timing gaps or codes");
            }
            foreach (var bad in new[]{null,"","LB1RN0/0P-S",plain+"\n"+plain,plain+"\n\n"+plain,
                plain+"\n"+plain+"\nLB1DN0/0P-S",plain+"\nLB1RN0/0K-A\n"+plain,
                plain+"\n"+plain+"\nLB3PO:"+plain+":"+plain,"hello\n"+mixed,mixed+"\n?",
                mixed+"\0",new string(' ',2048)+mixed,string.Join("\n",Enumerable.Repeat(plain,9)),
                "LB1DN0/0J-A\nLB1DN0/0J-A\nLB1DN0/0J-A","LB1DN0/0F-A\nLB1DN0/0F-A\nLB1DN0/0F-A",
                demo+"\nLB1DN0/0FAB/10FBA"})
                Check(!ReportSet.TryPaste(bad,out reports) && reports==null,"reject invalid sets atomically");

            ReportProblem problem;
            ReplayFiles fallback;
            foreach(var item in new[]{
                new { Text="LBX\nbroken\n"+plain, Issue=ReportIssue.Invalid, Number=1 },
                new { Text="report\n "+plain+"\n"+plain, Issue=ReportIssue.Invalid, Number=1 },
                new { Text=plain+"\n\n"+plain, Issue=ReportIssue.Invalid, Number=2 },
                new { Text=plain+"\nLB1RN0/0J-A\n"+plain, Issue=ReportIssue.Unsupported, Number=2 },
                new { Text=plain+"\nLB1DN0/0P-S\n"+plain, Issue=ReportIssue.Source, Number=2 },
                new { Text=plain+"\n"+plain+"\nLB1RN0/0K-A", Issue=ReportIssue.Trigger, Number=3 },
                new { Text=string.Join("\n",Enumerable.Repeat(plain,9)), Issue=ReportIssue.TooMany, Number=0 }})
            {
                Check(!ReportSet.TryPaste(item.Text,out reports,out problem) && reports==null &&
                    problem!=null && problem.Issue==item.Issue && problem.Number==item.Number &&
                    !ReplayFiles.Parse(item.Text,out fallback),
                    "identify the first incompatible row and never fall back to the last code");
                foreach(bool zh in new[]{false,true})
                {
                    var message=new Words(zh).ReportError(problem,false);
                    Check(!message.Contains("LBX") && !message.Contains(plain) &&
                        (item.Number==0 || message.Contains(item.Number.ToString())),
                        "diagnostic contains a position but no pasted content");
                }
            }
            string preamble="LastBlip report\nReview these times.\n\n"+plain;
            Check(!ReportSet.TryPaste(preamble,out reports,out problem) && problem==null &&
                ReplayFiles.Parse(preamble,out fallback) && fallback.Code==plain,
                "a report with only one final code stays a single report");

            var folder=Directory.CreateDirectory("build/report-fixtures").FullName;
            var paths=ReportSet.Example.Split('\n').Select((s,i)=>
            {
                Slice slice;
                Check(Slice.TryRead(s,out slice),"valid masked file fixture");
                string ext=i%2==0 ? ".txt" : ".md";
                string path=Path.Combine(folder,"clip-"+(i+1)+ext);
                File.WriteAllBytes(path,new ReplayFiles(slice).Bytes(ext,new Words(i>1)));
                return path;
            }).ToArray();
            Check(ReportSet.TryOpen(paths.Reverse().ToArray(),out reports) &&
                reports.Summary.Offset(1,Track.Output)==-180 && reports.Summary.Offset(3,Track.Output)==360,
                "multi-file selection preserves the order supplied by the picker");
            string prior=reports.Lines;
            string badFile=Path.GetFullPath("build/report-invalid.txt");
            File.WriteAllText(badFile,"private report\n"+plain);
            ReportSet invalid;
            foreach (var bad in new[]{null,new string[0],paths.Take(2).ToArray(),paths.Concat(paths).Concat(paths).ToArray(),
                new[]{paths[0],paths[1],null},new[]{paths[0],paths[1],badFile},
                new[]{paths[0],paths[1],"build/file-fixtures/LB3-zh.md"},
                new[]{paths[0],paths[1],"build/file-fixtures/LB2-zh.html"},
                new[]{paths[0],paths[1],paths[2]+":stream.txt"},new[]{paths[0],paths[1],folder+"/absent.md"}})
                Check(!ReportSet.TryOpen(bad,out invalid) && invalid==null && prior==reports.Lines,
                    "failed multi-file import preserves the previous set");
            Check(!ReportSet.TryOpen(new[]{paths[0],paths[1],badFile},out invalid,out problem) &&
                problem.Number==3 && problem.Issue==ReportIssue.Source &&
                !new Words(false).ReportError(problem,true).Contains("invalid.txt"),
                "multi-file error points to a position without echoing a path");
            Check(ReportSet.TryOpen(paths.Concat(paths).ToArray(),out reports) &&
                reports.Count==8 && reports.Summary.Duplicates,"eight files, equal codes counted separately");

            // Feed the offline reader the same good inputs and compare both
            // localized Markdown outputs plus the suggested A/B selection.
            string[] examples={
                demo,ReportSet.Example,mixed,string.Join("\n",Enumerable.Repeat(plain,8)),
                "LB1DT0/0K-R\nLB1DN0/0K-A\nLB1DT0/0K-G",
                "LB1DT0/0K-R\nLB1DN0/0K-A/360OAB\nLB1DN1/-803OBA/0K-A/1300J-A",
                "LB1RN0/0O-A/2P-S\nLB1RN0/0OAB/0P-A/200K-A\nLB1RT0/0OA-\nLB1RN1/-33K-A/0O-A\nLB1RN0/0OAB",
                "LB1DN0/0FAB/220FBA\nLB1DT0/0FCD\nLB1DN0/0FGH/0FAB\nLB1DT0/0FBA\nLB1DN0/0FCA\nLB1DN0/0FBC",
                "LB1RN0/0O-A\nLB1RN0/0OA-\nLB1RT0/0OAB/0P-S",
                string.Join("\n",Enumerable.Repeat(tied,7)),
                "LB1DN1/-500FAB/0FBA/0FBC\nLB1DT1/-80FBC/0FCB\nLB1DN1/0FAB/0FBA/1P-S"
            };
            var rows=new List<string>();
            foreach (var input in examples)
            {
                Check(ReportSet.TryPaste(input,out reports),"report comparison fixture");
                var pair=new PairSelection(reports,reports.Count-1,reports.Summary.Primary);
                rows.Add(string.Join("\t",B64(input),B64(new Words(false).GroupReport(reports.Summary)),
                    B64(new Words(true).GroupReport(reports.Summary)),pair.Current.Code));
                for (int i=0;i<reports.Count;i++)
                    for (int lane=0;lane<4;lane++)
                    {
                        var review=new PairSelection(reports,i,(Track)lane);
                        Check(review.Left!=i && review.Current.B.Code==reports[i].Code &&
                            reports.Summary.Offset(i,(Track)lane)==review.Current.Offset(review.Current.B,(Track)lane),
                            "exact agreement of the table with every A/B drill-down");
                    }
            }
            File.WriteAllLines("build/report-sets.tsv",rows,Encoding.ASCII);
        }

        private static void ReportSetViews(Words w,string suffix)
        {
            var app=new Dashboard();
            foreach (bool dark in new[]{false,true})
            {
                app.SetTheme(dark);
                var dialogs=new Dialogs(null,app,w);
                string tag=(dark ? "-night-" : "-")+suffix;
                ReportSet received=null;
                var reader=dialogs.ReaderView(s=>{throw new Exception("Unexpected single");},
                    p=>{throw new Exception("Unexpected pair");},false,set=>received=set);
                reader.Measure(new Size(double.PositiveInfinity,double.PositiveInfinity));
                reader.Arrange(new Rect(reader.DesiredSize));
                reader.UpdateLayout();
                var input=Child<TextBox>(reader);
                Press(reader,w.T("Try 4 clips","四段示例"));
                SavePanel("read-reports"+tag,reader);
                Check(!input.IsUndoEnabled && input.Text.Split('\n').Length==4 &&
                    Descend<TextBlock>(reader).Any(t=>t.Text.Contains("Ctrl + Enter")),
                    "four complete example lines and keyboard shortcut");
                Press(reader,w.T("Open replay","查看回放"));
                Check(received!=null && received.Count==4 && received.Summary.Demo &&
                    received.Summary.Primary==Track.Output && received.Summary.Unknown==1 &&
                    received.Summary.After==2 && received.Summary.Before==1,
                    "sample opens a set instead of the last single report");
                var accepted=received;
                input.AppendText("\nLB1DN0/0J-A");
                Press(reader,w.T("Open replay","查看回放"));
                Check(received==accepted && input.Text.EndsWith("0J-A") &&
                    Descend<TextBlock>(reader).Any(t=>t.Text.Contains(w.T("Clip 5","第 5 段"))),
                    "invalid input remains available for editing with the first bad position");
                Press(reader,w.T("Clear input","清空输入"));
                Check(input.Text.Length==0 && !input.CanUndo,"clear input also clears local edit history");

                string copied=null;
                PairSelection pair=null;
                var table=dialogs.ReportSetView(accepted,p=>pair=p,text=>copied=text);
                SavePanel("reports"+tag,table);
                Press(table,w.T("Compare A/B","两段对照"));
                Check(pair.Right==3 && pair.Lane==accepted.Summary.Primary,"default B uses the last input");
                Press(table,w.T("Clip 2 · Output","片段 2 · 输出"));
                Check(pair.Right==1 && pair.Lane==Track.Output,"clicked table item sets B and its track");
                Press(table,w.T("Clip 3 · Output","片段 3 · 输出"));
                var review=dialogs.PairView(pair);
                SavePanel("reports-pair"+tag,review);
                Check(pair.Left==0 && pair.Right==2 && pair.Imported &&
                    Descend<ComboBox>(review).Count()==2,"two editable selectors for the imported reports");
                Press(review,w.T("Swap","交换"));
                Check(pair.Left==2 && pair.Right==0 && Descend<TextBlock>(review).Any(t=>t.Text==
                    w.T("Sources unverified","来源未经验证")),"retain the source warning when changing reports");
                Press(table,w.T("Clip 1 · Sound","片段 1 · 声音"));
                Check(pair.Right==0 && pair.Lane==Track.Sound,"the table stays available after review");
                Press(table,w.T("Preview Markdown","预览 Markdown"));
                var preview=Child<TextBox>(table);
                Press(table,w.T("Copy Markdown","复制 Markdown"));
                Check(copied==w.GroupReport(accepted.Summary) && copied==preview.Text &&
                    preview.IsReadOnly && !preview.IsUndoEnabled,"copy matches the exact masked Markdown");
                Press(table,w.T("View table","查看表格"));
                Check(FindButton(table,w.T("Clip 3 · USB","片段 3 · USB"))!=null,"return to the comparison");
            }
        }
    }
}
