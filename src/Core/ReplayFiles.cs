using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

namespace LastBlip
{
    // A report is rebuilt from the validated wire model. The original paste,
    // a file name and the live Frame are never inputs to an exported file.
    internal sealed class ReplayFiles
    {
        public const int MaxBytes = 8192;
        public const int MaxChars = 2048;
        public const int All = 15;
        private const string Replay = "<meta name=\"lastblip-replay\" content=\"\">";
        private const string Language = "<meta name=\"lastblip-language\" content=\"\">";
        private static readonly UTF8Encoding Utf8 = new UTF8Encoding(false,true);
        public readonly Slice Single;
        public readonly ClipPair Pair;
        public string Code { get { return Pair == null ? Single.Code : Pair.Code; } }
        public bool Demo { get { return Pair == null ? Single.Demo : Pair.Demo; } }

        public ReplayFiles(Slice single)
        {
            if (single == null) throw new ArgumentNullException("single");
            Single = single;
        }
        public ReplayFiles(ClipPair pair)
        {
            if (pair == null) throw new ArgumentNullException("pair");
            Pair = pair;
        }

        // Filter whole tracks only. Removing a single intervening focus
        // transition could make a false round trip. Renumber remaining actors
        // and signal a partial record whenever anything was taken out.
        public static Slice Restrict(Slice original, int mask, bool gaps)
        {
            mask |= 1 << (int)original.Center.Lane;
            var rows = original.View.Events.Where(e => (mask & (1 << (int)e.Lane)) != 0).ToArray();
            if (rows.Length == original.View.Events.Length)
                return gaps || original.Rhythm == null ? original : original.WithSpacing(null);
            var reduced = Slice.Create(new Frame(original.View.End,rows,true),original.Center,original.Demo);
            return gaps && original.Rhythm != null ? reduced.WithSpacing(original.Rhythm) : reduced;
        }

        // Ordinary Markdown can contain many lines but only one code at
        // the end. Never reduce a failed comparison to its last valid row.
        internal static bool HasEarlierCode(string[] lines)
        {
            if (lines.Length>=3 && lines[0].StartsWith("LB",StringComparison.Ordinal)) return true;
            for (int i = 0; i < lines.Length - 1; i++)
            {
                string line = lines[i].TrimStart();
                if (line.Length >= 3 && line[0] == 'L' && line[1] == 'B' &&
                    line[2] >= '1' && line[2] <= '3') return true;
            }
            return false;
        }

        public static bool Parse(string text, out ReplayFiles result)
        {
            result = null;
            if (string.IsNullOrWhiteSpace(text) || text.Length > MaxChars || text.IndexOf('\0') >= 0) return false;
            if (!ClipPair.LooksLikeTwo(text) && HasEarlierCode(text.Trim().Split('\n'))) return false;
            ClipPair pair;
            Slice single;
            if (ClipPair.TryPaste(text,out pair)) result = new ReplayFiles(pair);
            else if (!ClipPair.LooksLikeTwo(text) && Slice.TryPaste(text,out single)) result = new ReplayFiles(single);
            return result != null;
        }

        public static bool TextExtension(string name)
        {
            string ext = Path.GetExtension(name);
            return string.Equals(ext,".txt",StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(ext,".md",StringComparison.OrdinalIgnoreCase);
        }

        // Size is checked while reading as well. A file that grows between
        // selection and opening cannot turn into an unbounded read.
        public static bool Read(Stream stream, out ReplayFiles result)
        {
            result = null;
            byte[] buffer = new byte[MaxBytes + 1];
            int count = 0, n;
            while (count < buffer.Length && (n = stream.Read(buffer,count,buffer.Length - count)) > 0) count += n;
            if (count == 0 || count > MaxBytes) return false;
            int bom = count >= 3 && buffer[0] == 0xef && buffer[1] == 0xbb && buffer[2] == 0xbf ? 3 : 0;
            try { return Parse(Utf8.GetString(buffer,bom,count - bom),out result); }
            catch (DecoderFallbackException) { return false; }
        }

        // Shared by the single/pair reader and the multi-report table. Reject
        // remote paths and alternate data streams before opening any file.
        internal static bool TryFile(string input, out ReplayFiles result)
        {
            result=null;
            try
            {
                if (string.IsNullOrWhiteSpace(input) || !TextExtension(input)) return false;
                var path = Path.GetFullPath(input);
                if (path.StartsWith(@"\\",StringComparison.Ordinal) || path.IndexOf(':',2) >= 0 ||
                    new DriveInfo(Path.GetPathRoot(path)).DriveType == DriveType.Network) return false;
                using (var stream = new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read))
                    return Read(stream,out result);
            }
            catch (IOException) { return false; }
            catch (UnauthorizedAccessException) { return false; }
            catch (System.Security.SecurityException) { return false; }
            catch (ArgumentException) { return false; }
            catch (NotSupportedException) { return false; }
        }

        public static bool TryOpen(string[] paths, out ReplayFiles result)
        {
            result = null;
            if (paths == null || paths.Length < 1 || paths.Length > 2) return false;
            if (paths.Length == 1) return TryFile(paths[0],out result);
            ReplayFiles first, second;
            return TryFile(paths[0],out first) && first.Single != null &&
                TryFile(paths[1],out second) && second.Single != null &&
                Parse(first.Code + "\n" + second.Code,out result);
        }

        public string Markdown(Words w)
        {
            if (Pair != null) return w.PairReport(Pair);
            var data = Single;
            var brief = w.Describe(data.View,data.Center);
            var report = new StringBuilder();
            report.AppendLine("## LastBlip · " + w.ShareTitle(data)).AppendLine();
            report.AppendLine(brief.Observation).AppendLine();
            report.AppendLine(w.T("**Next check** ","**下一步排查** ") + brief.Check).AppendLine();
            report.AppendLine(brief.Limit).AppendLine();
            if (data.Rhythm != null)
            {
                var rhythm = data.Rhythm;
                int n = rhythm.Example + 1;
                report.AppendLine(w.T("Clip " + n + " of " + rhythm.Count + ". Gaps in seconds",
                    "第 " + n + " 段，共 " + rhythm.Count + " 段。捕获间隔（秒）") +
                    " · " + string.Join(" / ",rhythm.Gaps)).AppendLine();
            }
            report.AppendLine(w.T("| Time | Track | Event |","| 时间 | 轨道 | 事件 |")).AppendLine("| ---: | --- | --- |");
            foreach (var e in data.View.Events)
            {
                string hi = e == data.Center ? "**" : "";
                report.AppendLine("| " + hi + Words.Offset(e.At - data.Center.At) + hi +
                    " | " + w.Lane(e.Lane) + " | " + w.Flow(e,true) + " |");
            }
            report.AppendLine().AppendLine(w.T("Names replaced. Timing alone cannot establish cause.",
                "名称已替换。时间接近不能证明因果。")).AppendLine().Append(Code);
            return report.ToString();
        }

        private static string Fill(string template,string marker,string value)
        {
            int i = template.IndexOf(marker,StringComparison.Ordinal);
            if (i < 0 || i != template.LastIndexOf(marker,StringComparison.Ordinal))
                throw new InvalidDataException("Missing or duplicate reader field.");
            // Do not accept markup even if a future wire format gains free text.
            if (value.Length == 0 || value.Length > 256 || value.Any(c =>
                !(c >= 'A' && c <= 'Z' || c >= 'a' && c <= 'z' || c >= '0' && c <= '9'
                || c == ':' || c == '/' || c == '-' || c == '.')))
                throw new InvalidDataException("Invalid reader field.");
            return template.Insert(i + marker.Length - 2,value);
        }

        // This is an embedded, versioned resource, never a reader found on
        // disk next to a report. The only variable fields are code and locale.
        public string Html(Words w)
        {
            string source;
            using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Replay.html"))
            using (var reader = new StreamReader(stream,Utf8)) source = reader.ReadToEnd();
            return Fill(Fill(source,Replay,Code),Language,w.Zh ? "zh" : "en");
        }

        public byte[] Bytes(string extension, Words w)
        {
            switch (extension.ToLowerInvariant())
            {
                case ".html": return Utf8.GetBytes(Html(w));
                case ".md": return Utf8.GetBytes(Markdown(w));
                case ".txt": return Utf8.GetBytes(Code);
                default: throw new ArgumentException("Unsupported replay format.");
            }
        }
    }
}
