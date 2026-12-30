using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Automation;

namespace LastBlip
{
    internal static partial class Checks
    {
        private static bool OpenText(byte[] bytes,out ReplayFiles value)
        {
            using (var stream=new MemoryStream(bytes)) return ReplayFiles.Read(stream,out value);
        }

        private static string B64(string text)
        {
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(text.Replace("\r\n","\n")));
        }

        private static void FileChecks()
        {
            Check(Program.ReaderArgs(new[]{"--demo","--en"})==null &&
                Program.ReaderArgs(new[]{"--zh"})==null &&
                Program.ReaderArgs(new[]{"--reader","--zh"}).Length==0 &&
                Program.ReaderArgs(new[]{"example.md","example.txt","--en"}).Length==2 &&
                Program.ReaderArgs(new[]{"not-a-report.html"}).Length==1,"reader and file launches are separate from monitoring");
            var template=File.ReadAllText("web/LastBlip-Replay.html",Encoding.UTF8);
            const string replay="<meta name=\"lastblip-replay\" content=\"\">";
            const string language="<meta name=\"lastblip-language\" content=\"\">";
            Check(template.Contains(replay) && template.Contains(language) &&
                template.Contains("connect-src 'none'"),"bundled reader starts empty, without network requests");
            var frame=Demo.Example();
            var masked=Slice.Create(frame,frame.Suggest(null),false);
            Check(masked.View.Events.Length==5,"test scene includes every track");
            var group=Demo.Patterns().Ordered()[0];
            var pair=new PairSelection(group,group.Latest,Track.Output,true).Current;
            var sample=group.Export(group.Latest,true);
            var files=new List<ReplayFiles>();
            foreach(var example in Casebook.All)
            {
                Slice item;
                Check(Slice.TryRead(example.Code,out item),"public example can be exported");
                files.Add(new ReplayFiles(item));
            }
            var gaps=masked.WithSpacing(sample.Rhythm);
            for (int mask=0; mask<=ReplayFiles.All; mask++)
            {
                foreach(bool keep in new[]{false,true})
                {
                    var actual=ReplayFiles.Restrict(gaps,mask,keep);
                    var want=masked.View.Events.Where(e=>e.Lane==masked.Center.Lane || (mask & (1<<(int)e.Lane))!=0);
                    Check(actual.View.Events.Select(e=>e.At).SequenceEqual(want.Select(e=>e.At))
                        && actual.Center.Kind==masked.Center.Kind && actual.View.ReturnAt(actual.Center).Duration==420,
                        "track selection preserves trigger, order, trip and time");
                    Check(actual.View.Trimmed==(want.Count()<masked.View.Events.Length) &&
                        (actual.Rhythm!=null)==keep,"partial flag and capture gaps are independent");
                    files.Add(new ReplayFiles(actual));
                }
            }
            var repeats=Demo.Patterns();
            foreach(var series in repeats.Ordered())
                foreach(var clip in series.Clips) files.Add(new ReplayFiles(series.Export(clip,true)));
            foreach(string id in new[]{"LB1RN0/0P-X","LB1RT0/0F-A","LB1DN0/0OA-","LB1DN1/0J-A/0K-A",
                "LB1RT1/-1P-A/0P-B/10P-C","LB1RN1/-420FAB/0FBA/0P-S/100O-A/300K-A/400J-A"})
            {
                ReplayFiles item;
                Check(ReplayFiles.Parse(id,out item),"special input "+id);
                files.Add(item);
            }
            files.Add(new ReplayFiles(pair));
            var rows=new List<string>();
            foreach (var f in files.GroupBy(x=>x.Code).Select(x=>x.First()))
            {
                foreach(bool zh in new[]{false,true})
                {
                    var w=new Words(zh);
                    string html=f.Html(w);
                    string expected=template.Replace(replay,replay.Insert(replay.Length-2,f.Code))
                        .Replace(language,language.Insert(language.Length-2,zh?"zh":"en"));
                    Check(html==expected && !html.Contains("OrbitRacer.exe"),"only language and masked data added");
                    Check(Encoding.UTF8.GetString(f.Bytes(".HTML",w))==expected,"correct HTML bytes");
                    foreach(string type in new[]{".md",".txt"})
                    {
                        ReplayFiles back;
                        var bytes=f.Bytes(type,w);
                        string text=Encoding.UTF8.GetString(bytes);
                        Check(OpenText(bytes,out back) && back.Code==f.Code && text.EndsWith(f.Code) &&
                            !text.Contains("Overlay") && !text.Contains("OrbitRacer") && !text.Contains("Headset"),
                            "replayable masked "+type);
                        Check(OpenText(new byte[]{0xef,0xbb,0xbf}.Concat(bytes).ToArray(),out back) && back.Code==f.Code,
                            "UTF-8 BOM accepted");
                    }
                }
                if (f.Single!=null)
                    rows.Add(f.Code+"\t"+B64(f.Markdown(new Words(false)))+"\t"+B64(f.Markdown(new Words(true))));
            }
            Directory.CreateDirectory("build");
            File.WriteAllLines("build/file-cases.tsv",rows,Encoding.ASCII);
            Check(rows.Count>=30,"cross-platform report fixtures");
            var folder="build/file-fixtures";
            Directory.CreateDirectory(folder);
            foreach(var item in new[]{new ReplayFiles(masked),new ReplayFiles(sample),new ReplayFiles(pair)})
            foreach(bool zh in new[]{false,true})
            foreach(var ext in new[]{".md",".txt",".html"})
            {
                string name=item.Code.Substring(0,3)+(zh?"-zh":"-en")+ext;
                File.WriteAllBytes(Path.Combine(folder,name),item.Bytes(ext,new Words(zh)));
            }
            ReplayFiles parsed;
            string a=Path.GetFullPath(folder+"/LB2-zh.md"),b=Path.GetFullPath(folder+"/LB2-en.txt");
            Check(ReplayFiles.TryOpen(new[]{a,b},out parsed) && parsed.Pair!=null &&
                !parsed.Code.Contains("LB2"),"two files combine without spacing");
            Check(!ReplayFiles.TryOpen(new[]{a,Path.GetFullPath(folder+"/LB1-zh.md")},out parsed) &&
                !ReplayFiles.TryOpen(new[]{a,Path.GetFullPath(folder+"/LB3-zh.md")},out parsed) &&
                !ReplayFiles.TryOpen(new[]{a,b,a},out parsed) &&
                !ReplayFiles.TryOpen(new[]{folder+"/LB1-zh.html"},out parsed),"no mixed, nested, excessive or active files");
            Check(ReplayFiles.TextExtension("clip.MD") && !ReplayFiles.TextExtension("clip.md.html"),"text-only selection");
            Check(!OpenText(new byte[]{0xff,0xfe,0x44,0},out parsed) &&
                !OpenText(new byte[8193],out parsed) && !OpenText(new byte[0],out parsed),"reject bad or oversized bytes");
            foreach(string bad in new[]{"",new string(' ',2048)+sample.Code,"LB1DN0/0P-A\nLB1DN0/0K-A",
                "LastBlip\n LB1DN0/0P-A\nLB1DN0/0K-A","prefix\0\n"+sample.Code,
                "LB1DN0/0P-A\n\n"+sample.Code,sample.Code+"<script>",sample.Code+"\"",
                "LB3XX:LB1DN0/0P-A:LB1DN0/0K-A"})
                Check(!ReplayFiles.Parse(bad,out parsed) && parsed==null,"reject malformed file");
            Check(ReplayFiles.Parse("C:\\private\\secret-name.md\n"+sample.Code,out parsed)
                && !parsed.Html(new Words(false)).Contains("secret-name")
                && !parsed.Markdown(new Words(true)).Contains("secret-name"),"ignore untrusted preamble");
        }

        internal static IEnumerable<T> Descend<T>(DependencyObject root) where T : DependencyObject
        {
            if (root is T) yield return (T)root;
            for(int i=0;i<VisualTreeHelper.GetChildrenCount(root);i++)
                foreach(var item in Descend<T>(VisualTreeHelper.GetChild(root,i))) yield return item;
        }

        private static void FileViewChecks(Dialogs dialogs, Words words, string suffix)
        {
            var source=Demo.Example();
            var clip=Slice.Create(source,source.Suggest(null),true);
            var view=dialogs.ShareView(clip);
            SavePanel("handoff"+suffix,view);
            var boxes=Descend<CheckBox>(view).ToArray();
            Check(boxes.Length==4 && boxes.Count(c=>!c.IsEnabled)==1,"anchor track locked");
            var keep=boxes.Single(c=>!c.IsEnabled);
            Check(AutomationProperties.GetName(keep)==words.Lane(Track.Focus),"anchor named for assistive tech");
            foreach(var box in boxes.Where(c=>c.IsEnabled)) box.IsChecked=false;
            SavePanel("reduced"+suffix,view);
            var text=Child<TextBox>(view).Text;
            Check(text=="LB1DT1/-420FAB/0FBA","preview narrows, event time stays");
            Check(Descend<TextBlock>(view).Any(t=>AutomationProperties.GetName(t)==
                words.T("Sharing 2 of 5 events","分享 2 / 5 条事件")),"assistive technology gets the updated count");
            Check(Descend<TextBlock>(view).Any(t=>t.Text.Contains(words.T("cannot rule out","无法排除"))),
                "a reduced preview never rules out changes outside the excerpt");
            Press(view,words.T("Preview copied text","预览复制的文字"));
            Check(Child<TextBox>(view).Text.EndsWith(text) && !Child<TextBox>(view).Text.Contains("USB"),
                "hidden events removed from report");
            foreach(var box in boxes.Where(c=>c.IsEnabled)) box.IsChecked=true;
            view.UpdateLayout();
            Check(Child<TextBox>(view).Text.EndsWith(clip.Code),"restore original share");
            Check(FindButton(view,words.T("Save replay…","保存回放…"))!=null,"save is discoverable");
        }
    }
}
