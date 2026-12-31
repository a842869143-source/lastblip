using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace LastBlip
{
    internal static partial class Checks
    {
        private const string TiedReplay = "LB1RT1/-11J-A/0K-A/0OAB/0P-A/2F-B/2P-B/11FBA/11OBA/659P-S";

        private static void IntervalChecks()
        {
            var demo=Demo.Example();
            var sample=new Interval(demo,13,17,true);
            Check(sample.A==Kind.UsbOut && sample.B==Kind.Focus && sample.Delta==1320 &&
                sample.Between==3 && sample.Count(Track.Output)==1 && sample.Count(Track.Sound)==1 &&
                sample.Count(Track.Focus)==1 && sample.Count(Track.Usb)==0 &&
                sample.Peers==0 && sample.Demo && !sample.Partial,"selected four-track interval");
            var reverse=new Interval(demo,14,13,true);
            Check(reverse.Delta==-360 && reverse.Between==0,"earlier B preserves signed offset");
            foreach (int other in new[]{-1,0,demo.Events.Length})
            {
                bool rejected=false;
                try { new Interval(demo,0,other,false); }
                catch (ArgumentException) { rejected=true; }
                Check(rejected,"a missing or repeated row cannot yield a measurement");
            }
            var original=new Frame(1257623,new[]{F(1197623,A,B),F(1197623,B,A),F(1257623,A,C)},true);
            var before=new Interval(original,0,2,false);
            original.Events[0]=new PointEvent(1257000,Kind.Peak,C);
            Check(before.A==Kind.Focus && before.Delta==Trail.Window && before.Peers==1 && before.Between==0,
                "private input rows are not retained by the public result");

            Slice tied;
            Check(Slice.TryRead(TiedReplay,out tied),"partial tied fixture");
            var tie=new Interval(tied.View,1,3,tied.Demo);
            var peers=new Interval(tied.View,6,1,tied.Demo);
            Check(tie.Delta==0 && tie.Peers==1 && tie.Between==0 && tie.Partial,
                "other records at a shared millisecond count once and have no order");
            Check(peers.Delta==-11 && peers.Peers==3 && peers.Between==2 &&
                peers.Count(Track.Focus)==1 && peers.Count(Track.Sound)==1,
                "exclude peers on both boundaries and keep both interior events at one tick");
            foreach (var w in new[]{new Words(false),new Words(true)})
            {
                var text=w.IntervalReport(before);
                Check(text.Contains("60000 ms") && text.Contains(w.T("Partial record","记录不完整")) &&
                    text.Contains(w.IntervalPeers(1)) && !text.Contains(w.T("Demo","演示")) &&
                    !text.Contains("1197623") && !text.Contains("1257623") && !text.Contains("private") &&
                    !text.Contains("process") && !text.Contains("LB"),"interval export keeps categories and duration only");
                var message=w.IntervalReport(sample);
                Check(message.Contains(w.T("Demo","演示")) && message.Contains(w.T("USB disconnected","USB 断开")) &&
                    message.Contains(w.T("B after A","B 晚于 A")) && !message.Contains("Overlay") &&
                    !message.Contains("Headset") && !message.Contains("OrbitRacer") && !message.Contains("LB"),
                    "demo context and category-only report");
                Check(w.IntervalReport(reverse).Contains(w.T("360 ms · B before A","360 ms · B 早于 A")) &&
                    w.IntervalReport(tie).Contains(w.T("0 ms · Same millisecond","0 ms · 同一毫秒")),
                    "earlier and simultaneous are explicit");
                ReplayFiles unwanted;
                Check(!ReplayFiles.Parse(text,out unwanted),"interval evidence is not an executable replay");
            }
            var fixtures=new List<string>();
            foreach (string code in new[]{
                Slice.Create(demo,demo.Events[17],true).Code,
                "LB22:692.503:LB1DN0/0K-A/360OAB/1450J-A",
                TiedReplay,
                "LB1RN1/-2000F-A/0OAB/2000K-A"
            })
            {
                Slice clip;
                Check(Slice.TryRead(code,out clip),"interval fixture");
                for (int a=0;a<clip.View.Events.Length;a++)
                for (int b=0;b<clip.View.Events.Length;b++)
                {
                    if (a==b) continue;
                    var span=new Interval(clip.View,a,b,clip.Demo);
                    int[] counts=Enumerable.Range(0,4).Select(n=>span.Count((Track)n)).ToArray();
                    Check(counts.Sum()==span.Between,"four categories partition the interior");
                    fixtures.Add(string.Join("\t",code,a,b,span.Delta,span.Between,string.Join(",",counts),
                        span.Peers,span.Partial?1:0,B64(new Words(false).IntervalReport(span)),
                        B64(new Words(true).IntervalReport(span))));
                }
            }
            Directory.CreateDirectory("build");
            File.WriteAllLines("build/intervals.tsv",fixtures,Encoding.ASCII);
        }

        private static void IntervalViews(Words w,string suffix)
        {
            var demo=Demo.Example();
            var app=new Dashboard();
            app.Show(w,demo,demo.Events[13],null,Mode.Demo,false,false,"",true);
            var dialogs=new Dialogs(null,app,w);
            string copy=w.T("Copy Markdown","复制 Markdown");
            string swap=w.T("Swap A and B","交换 A 和 B");
            string save=w.T("Save PNG","保存图片");
            string preview=w.T("Preview PNG","预览图片");
            foreach (bool dark in new[]{false,true})
            {
                app.SetTheme(dark);
                string tag=(dark ? "-night-" : "-")+suffix;
                string copied=null;
                string target=null;
                int saves=0;
                var view=dialogs.IntervalView(demo,demo.Events[13],true,false,value=>copied=value,demo.Events[17],
                    ()=>{ saves++; return target; });
                SavePanel("interval"+tag,view);
                var back=FindButton(view,w.T("Back","返回"));
                Check(back.TranslatePoint(new Point(back.ActualWidth,0),view).X<=view.ActualWidth-21,
                    "all interval actions fit in the dialog");
                var first=FindCombo(view);
                var last=((StackPanel)first.Parent).Children.OfType<ComboBox>().Last();
                Check(first.SelectedIndex==13 && last.SelectedIndex==17 &&
                    !((ComboBoxItem)first.Items[17]).IsEnabled && !((ComboBoxItem)last.Items[13]).IsEnabled &&
                    AutomationProperties.GetName(first)==w.T("Event A","事件 A") && copied==null && saves==0,
                    "distinct accessible endpoints without clipboard changes");
                Check(Child<ListBox>(view).Items.Count==3 &&
                    ((LogRow)Child<ListBox>(view).Items[0]).Time=="+360 ms","inner ledger is relative to A");
                Press(view,copy);
                Check(copied==w.IntervalReport(new Interval(demo,13,17,true)),"copy exactly the visible measurement");
                Press(view,preview);
                var picture=Child<Image>(view);
                Check(picture!=null && picture.Source is BitmapSource && saves==0 &&
                    AutomationProperties.GetName(picture)==copied.Replace("**",""),
                    "a preview has only public fields and does not open a save dialog");
                if (!dark) SavePanel("interval-image"+tag,view);
                Press(view,save);
                Check(saves==1 && copied==w.IntervalReport(new Interval(demo,13,17,true)),
                    "cancelling the image picker leaves the measurement available");
                if (!dark)
                {
                    target="build/previews/interval-wrong-format-"+suffix+".txt";
                    Press(view,save);
                    Check(!File.Exists(target),"an interval image requires a PNG extension");
                    target="build/previews/interval-card-"+suffix+".png";
                    Press(view,save);
                    byte[] saved=File.ReadAllBytes(target);
                    Check(saved.SequenceEqual(Art.Encode((BitmapSource)picture.Source)),
                        "the user's file matches the image preview");
                    IntervalImageChecks(w,suffix,saved);
                }
                Press(view,swap);
                Check(AutomationProperties.GetName(picture)==w.IntervalReport(new Interval(demo,17,13,true)).Replace("**","") &&
                    Art.Encode((BitmapSource)picture.Source).SequenceEqual(
                        Art.Encode(IntervalCard.ImageOf(new Interval(demo,17,13,true),w))),
                    "an open image preview follows the two current endpoints");
                Press(view,w.T("View interval","查看间隔"));
                Check(first.SelectedIndex==17 && last.SelectedIndex==13 &&
                    ((LogRow)Child<ListBox>(view).Items[0]).Time=="-960 ms","swapped measurement keeps chronology");
                Press(view,w.T("Preview Markdown","预览 Markdown"));
                var field=Child<TextBox>(view);
                Check(field.IsReadOnly && !field.IsUndoEnabled && field.Text==w.IntervalReport(new Interval(demo,17,13,true)),
                    "preview is exact and read-only");
                if (!dark)
                {
                    target="build/previews/interval-card-reverse-"+suffix+".png";
                    Press(view,save);
                    Check(File.ReadAllBytes(target).SequenceEqual(Art.Encode(IntervalCard.ImageOf(new Interval(demo,17,13,true),w))),
                        "saving during preview uses the updated endpoints");
                }
                last.SelectedIndex=16;
                Press(view,copy);
                Check(field.Text==copied && copied.Contains("420 ms"),"changing an endpoint refreshes an open preview");
                Press(view,w.T("View interval","查看间隔"));
                Check(Child<ListBox>(view)==null,"no fake rows between adjacent endpoints");
                first.SelectedIndex=13;
                var events=Child<ListBox>(view);
                Check(events.Items.Count==2 && !FindButton(view,w.T("Set A","设为 A")).IsEnabled,
                    "interval ledger starts with no implied selection");
                events.SelectedIndex=1;
                Press(view,w.T("Set B","设为 B"));
                Check(first.SelectedIndex==13 && last.SelectedIndex==15 &&
                    Child<ListBox>(view).Items.Count==1 && Child<ListBox>(view).SelectedIndex==-1,
                    "shorten at a ledger row without keeping its old index");
                Child<ListBox>(view).SelectedIndex=0;
                Press(view,w.T("Set A","设为 A"));
                Press(view,copy);
                Check(first.SelectedIndex==14 && last.SelectedIndex==15 &&
                    copied==w.IntervalReport(new Interval(demo,14,15,true)),"editing both ends refreshes measured evidence");
                if (dark) continue;

                Slice slice;
                Check(Slice.TryRead(TiedReplay,out slice),"interval replay UI fixture");
                var tied=dialogs.IntervalView(slice.View,slice.Center,false,true,
                    value=>{throw new System.Runtime.InteropServices.ExternalException();});
                SavePanel("interval-tied"+tag,tied);
                Press(tied,copy);
                field=Child<TextBox>(tied);
                Check(field.IsReadOnly && field.SelectedText==w.IntervalReport(new Interval(slice.View,1,2,false)),
                    "blocked clipboard selects the category-only fallback");
                var many=new Frame(60000,Enumerable.Range(0,Trail.Limit)
                    .Select(i=>new PointEvent(20*i,Kind.Peak,new Subject("secret",new string('W',100)+i))).ToArray(),true);
                var dense=dialogs.IntervalView(many,many.Events[0],false,false,value=>copied=value,many.Events[511]);
                SavePanel("interval-dense"+tag,dense);
                Check(Child<ListBox>(dense).Items.Count==510 && FindCombo(dense).Items.Count==512,
                    "full bounded log stays selectable");
                Press(dense,copy);
                Check(!copied.Contains("WWW") && copied.Contains("510"),"dense private input remains local");
                var replaceable=Demo.Example();
                var stable=dialogs.IntervalView(replaceable,null,false,false,value=>copied=value);
                Array.Clear(replaceable.Events,0,replaceable.Events.Length);
                stable.Measure(new Size(double.PositiveInfinity,double.PositiveInfinity));
                stable.Arrange(new Rect(stable.DesiredSize));
                stable.UpdateLayout();
                Press(stable,swap);
                Press(stable,copy);
                Check(copied==w.IntervalReport(new Interval(demo,16,17,false)),
                    "stale anchor falls back to the last two rows in the snapshot");
                foreach (var frame in new[]{new Frame(0,new PointEvent[0]),new Frame(100,new[]{F(80,A,B)})})
                {
                    var empty=dialogs.IntervalView(frame,null,false,frame.Events.Length==1);
                    SavePanel("interval-empty-"+frame.Events.Length+tag,empty);
                    Check(FindCombo(empty)==null && FindButton(empty,copy)==null && FindButton(empty,save)==null &&
                        FindButton(empty,preview)==null &&
                        FindButton(empty,w.T("Back","返回"))!=null,"fewer than two rows cannot be exported");
                }
            }
        }

        private static void IntervalImageChecks(Words w,string suffix,byte[] saved)
        {
            var sample=new Interval(Demo.Example(),13,17,true);
            var card=IntervalCard.ImageOf(sample,w);
            Check(card.IsFrozen && card.PixelWidth==1200 && card.PixelHeight==630 &&
                saved.SequenceEqual(Art.Encode(card)),"saved image exactly matches the anonymous measurement");
            // Different names, absolute times, positions, event order and
            // offsets inside the interval must make a byte-identical image.
            var changed=new Frame(901320,new[]{
                new PointEvent(900000,Kind.UsbOut,C),F(900001,A,B),
                new PointEvent(900002,Kind.Peak,A),new PointEvent(901319,Kind.Output,A,B),
                F(901320,C,A)
            });
            Check(saved.SequenceEqual(Art.Encode(IntervalCard.ImageOf(new Interval(changed,0,4,true),w))),
                "no names, hidden event timing or clock data in PNG");
            Check(!saved.SequenceEqual(Art.Encode(IntervalCard.ImageOf(new Interval(changed,0,4,false),w))),
                "the demo marker is part of the image");
            var crowded=Enumerable.Range(0,Trail.Limit)
                .Select(i=>new PointEvent(i<411 ? i : Trail.Window,Kind.Peak,A)).ToArray();
            crowded[0]=new PointEvent(0,Kind.UsbOut,A);
            crowded[511]=new PointEvent(Trail.Window,Kind.UsbIn,C);
            var wide=new Interval(new Frame(Trail.Window,crowded,true),511,0,false);
            Check(wide.Peers==100 && wide.Between==410 && wide.Delta==-60000,
                "full minute with three-digit counts and ties");
            File.WriteAllBytes("build/previews/interval-card-long-"+suffix+".png",Art.Encode(IntervalCard.ImageOf(wide,w)));
            Slice mixed;
            Check(Slice.TryRead(TiedReplay,out mixed),"simultaneous image fixture");
            var same=new Interval(mixed.View,1,2,false);
            File.WriteAllBytes("build/previews/interval-card-tied-"+suffix+".png",Art.Encode(IntervalCard.ImageOf(same,w)));
        }
    }
}
