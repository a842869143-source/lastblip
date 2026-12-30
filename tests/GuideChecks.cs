using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace LastBlip
{
    internal static partial class Checks
    {
        private static void GuideChecks()
        {
            var all = Casebook.All;
            Check(all.Length == 12 && all.Select(c=>c.Id).Distinct().Count() == 12 &&
                all.Select(c=>c.Number).Distinct().Count() == 12, "case index");
            var fixtures = new List<string>();
            for (int lane=0; lane<4; ++lane)
                Check(Casebook.Search("",lane).Length == 3,"three cases per lane");
            Check(Casebook.Search("  usb ",-1).Take(3).Select(c=>c.Number).SequenceEqual(new[]{"U01","U02","U03"}) &&
                Casebook.Search("USB",-1).Any(c=>c.Number=="S03") &&
                Casebook.Search("输出",-1).Take(3).All(c=>c.Lane==Track.Output),"track priority retains related cases");
            Check(Casebook.Search("掉桌面",-1).Any(c=>c.Number=="F01") &&
                  Casebook.Search("USB  Disconnect",3).Any(c=>c.Number=="U01") &&
                  Casebook.Search("耳机 外放",2).First().Number=="O01" &&
                  Casebook.Search(".*",1).Length==0 && Casebook.Search("f02",2).Length==0,"literal case search");
            foreach (var code in new[] {"LB1RN1/-10K-A/0J-B", "LB1RN0/0J-A/20K-A", "LB1RN1/0K-A/0J-A",
                "LB1RN0/0K-A/20J-B", "LB1RN0/0K-A/0J-A", "LB1RN1/-10J-A/0K-A"})
            {
                Slice unpaired;
                Check(Slice.TryRead(code,out unpaired) && Casebook.Suggest(unpaired).Number=="U03",
                    "no USB return from a different label, reversal or tie");
            }
            Slice arrival;
            Check(Slice.TryRead("LB1RN1/-10K-A/0J-A",out arrival) && Casebook.Suggest(arrival).Number=="U01",
                "selected arrival matches an earlier removal");
            foreach (var c in all)
            {
                var slice = c.Sample();
                Check(Regex.IsMatch(c.Id,@"\A[a-z-]{2,38}\z") && Casebook.Suggest(slice)==c &&
                     c.Lane == slice.Center.Lane && Presets.Options(c.Setup)!=Triggers.None, "case " + c.Number);
                Check(c.Id!=c.Related && all.Any(x=>x.Id==c.Related),"valid next case");
                foreach (bool zh in new[]{false,true})
                {
                    var w=new Words(zh);
                    var text=c.Text(w);
                    Check(!String.IsNullOrWhiteSpace(text.Title) && text.Title.Length<45 &&
                        text.First.Length>8 && text.Second.Length>8 && text.Question.Length>8 &&
                        text.Clue.Length>8, "useful bilingual guide");
                    for (int i=-1;i<3;i++)
                    {
                        string note=c.Checklist(w,i);
                        Check(note.Contains(c.Link(w)) && note.Contains(text.Question) &&
                              !note.Contains(c.Code) && !note.Contains("LB1") &&
                              (i<0 || text.Next(i).Length>8 && note.Contains(text.Next(i))),"checklist");
                        fixtures.Add(c.Id+"\t"+(zh?"zh":"en")+"\t"+i+"\t"+c.Link(w)+"\t"+
                            Convert.ToBase64String(Encoding.UTF8.GetBytes(note)));
                    }
                }
            }
            File.WriteAllLines("build/guide-cases.tsv",fixtures,new UTF8Encoding(false));
        }
    }
}
