using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;

namespace LastBlip
{
    [DataContract]
    internal sealed class CaseWords
    {
        [DataMember(Name="qr")] public string Qr { get; private set; }
        [DataMember(Name="title")] public string Title { get; private set; }
        [DataMember(Name="clue")] public string Clue { get; private set; }
        [DataMember(Name="first")] public string First { get; private set; }
        [DataMember(Name="second")] public string Second { get; private set; }
        [DataMember(Name="question")] public string Question { get; private set; }
        [DataMember(Name="yes")] public string Yes { get; private set; }
        [DataMember(Name="no")] public string No { get; private set; }
        [DataMember(Name="miss")] public string Miss { get; private set; }
        public string Next(int choice)
        {
            return choice == 0 ? Yes : choice == 1 ? No : choice == 2 ? Miss : "";
        }
    }

    [DataContract]
    internal sealed class CaseFile
    {
        [DataMember(Name="id")] public string Id { get; private set; }
        [DataMember(Name="no")] public string Number { get; private set; }
        [DataMember(Name="code")] public string Code { get; private set; }
        [DataMember(Name="related")] public string Related { get; private set; }
        [DataMember(Name="lane")] public Track Lane { get; private set; }
        [DataMember(Name="preset")] public Preset Setup { get; private set; }
        [DataMember(Name="keys")] public string Keys { get; private set; }
        [DataMember(Name="en")] public CaseWords English { get; private set; }
        [DataMember(Name="zh")] public CaseWords Chinese { get; private set; }

        public CaseWords Text(Words w) { return w.Zh ? Chinese : English; }
        public Slice Sample()
        {
            Slice example;
            if (!Slice.TryRead(Code, out example) || !example.Demo)
                throw new InvalidDataException(Number);
            return example;
        }
        public string Link(Words w)
        {
            return "https://a842869143-source.github.io/lastblip/#" + w.T("en","zh") + "/cases/" + Id;
        }
        public static string Answer(Words w, int choice)
        {
            return choice == 0 ? w.T("Matches","吻合") : choice == 1 ? w.T("Different","不吻合") :
                w.T("Not captured","没抓到");
        }
        // Deliberately cannot accept user text, local records or a replay.
        public string Checklist(Words w, int choice)
        {
            var s = Text(w);
            var next = s.Next(choice);
            return "### [" + Number + " · " + s.Title + "](" + Link(w) + ")\n\n1. " + s.First +
                "\n2. " + s.Second + "\n\n" + s.Question +
                (next == "" ? "" : "\n\n**" + Answer(w,choice) + "** · " + next) +
                "\n\n" + w.T("_LastBlip checklist · No device events_","_LastBlip 排查清单 · 不含本机事件_");
        }
    }

    internal static class Casebook
    {
        public static readonly CaseFile[] All = Load();
        private static CaseFile[] Load()
        {
            // This is an assembly resource, never a path or pasted content.
            using (var raw = Assembly.GetExecutingAssembly().GetManifestResourceStream("guide-data.js"))
            using (var reader = new StreamReader(raw,Encoding.UTF8))
            {
                var js = reader.ReadToEnd();
                int start = js.IndexOf('[');
                var data = js.Substring(start, js.LastIndexOf(']') - start + 1);
                using (var bytes = new MemoryStream(Encoding.UTF8.GetBytes(data)))
                    return (CaseFile[])new DataContractJsonSerializer(typeof(CaseFile[])).ReadObject(bytes);
            }
        }
        // A bare track name should lead with that track, even when another
        // case mentions it in a keyword. Keep catalog order inside each tier.
        internal static int MatchRank(CaseFile c,string query)
        {
            const StringComparison mode=StringComparison.OrdinalIgnoreCase;
            var en=c.English.Title;
            var zh=c.Chinese.Title;
            if (c.Number.Equals(query,mode) || en.Equals(query,mode) || zh.Equals(query,mode)) return 0;
            if (new Words(false).Lane(c.Lane).Equals(query,mode) ||
                new Words(true).Lane(c.Lane).Equals(query,mode)) return 1;
            if (en.StartsWith(query,mode) || zh.StartsWith(query,mode)) return 2;
            return en.IndexOf(query,mode)>=0 || zh.IndexOf(query,mode)>=0 ? 3 : 4;
        }

        public static CaseFile[] Search(string query, int lane)
        {
            query=query.Trim();
            var terms = query.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
            return All.Where(c => {
                var haystack = String.Join(" ", c.Number, c.English.Title, c.Chinese.Title, c.Keys,
                    new Words(false).Lane(c.Lane), new Words(true).Lane(c.Lane));
                return (lane < 0 || (int)c.Lane == lane) &&
                    terms.All(q => haystack.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0);
            }).OrderBy(c=>MatchRank(c,query)).ToArray();
        }
        // Suggest a reading from the shape of a single masked excerpt. A shared
        // label stands for one alias only within that track, in this one clip.
        public static CaseFile Suggest(Slice slice)
        {
            if (slice == null) return All[0];
            var rows = slice.View.Events;
            var e = slice.Center;
            int drops = rows.Count(p => p.Kind == Kind.UsbOut);
            string number;
            switch (e.Kind)
            {
                case Kind.Focus:
                    number = slice.View.ReturnAt(e) == null ? "F03" :
                        slice.Rhythm != null && slice.Rhythm.Regular ? "F02" : "F01";
                    break;
                case Kind.Peak:
                    number = drops > 0 ? "S03" : e.To.Key == "sys" ? "S02" : "S01";
                    break;
                case Kind.Output:
                    number = drops > 0 ? "O01" : rows.Any(p => p.Kind == Kind.UsbIn) ? "O02" : "O03";
                    break;
                default:
                    if (drops > 1) number = "U02";
                    else if (e.Kind == Kind.UsbIn && drops == 0)
                        number = rows.Any(p => p.Kind == Kind.Output) ? "O02" : "U01";
                    // Whichever edge was selected, require a matching earlier
                    // removal and a strictly later arrival. Ties have no order.
                    else number = rows.Any(p => Subject.Same(p.To,e.To) && (e.Kind == Kind.UsbIn
                        ? p.Kind == Kind.UsbOut && p.At < e.At
                        : p.Kind == Kind.UsbIn && p.At > e.At)) ? "U01" : "U03";
                    break;
            }
            return All.First(c => c.Number == number);
        }
    }
}
