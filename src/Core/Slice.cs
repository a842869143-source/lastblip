using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace LastBlip
{
    // The renderer and the clipboard receive only the result of parsing this tiny grammar.
    // No fields for strings, paths, wall clocks or identifiers exist on the wire.
    internal sealed class Slice
    {
        public const int Radius = 2000, MaxEvents = 9;
        private const string Types = "FPOJK"; // focus, peak, output, USB joined, USB left
        private static readonly Regex Entry = new Regex(
            @"\A(0|-?[1-9][0-9]{0,3})([FPOJK])([A-R-])([A-SX-])\z",
            RegexOptions.CultureInvariant);
        public readonly string Code;
        public readonly Frame View;
        public readonly PointEvent Center;
        public readonly bool Demo;
        public readonly Spacing Rhythm;
        private Slice(string code, Frame view, PointEvent center, bool demo, Spacing rhythm = null)
        {
            Code = code; View = view; Center = center; Demo = demo; Rhythm = rhythm;
        }

        public Slice WithSpacing(Spacing spacing)
        {
            string core = Rhythm == null ? Code : Code.Substring(Code.LastIndexOf(':') + 1);
            return new Slice((spacing == null ? "" : spacing.Header()) + core, View, Center, Demo, spacing);
        }

        private static char Alias(Dictionary<string, char> map, Subject actor)
        {
            if (actor == null) return '-';
            if (!map.ContainsKey(actor.Key)) map.Add(actor.Key, (char)('A' + map.Count));
            return map[actor.Key];
        }

        public static Slice Create(Frame frame, PointEvent selected, bool demo)
        {
            var nearby = frame.Nearby(selected);
            int i = Array.IndexOf(nearby, selected);
            if (i < 0) throw new ArgumentException("Select a visible event.");
            // Take a contiguous window including the selected row, even for equal timestamps.
            int start = i, end = i;
            while (end - start + 1 < MaxEvents && (start > 0 || end + 1 < nearby.Length))
            {
                if (start > 0 && (end + 1 == nearby.Length ||
                    selected.At - nearby[start - 1].At <= nearby[end + 1].At - selected.At)) start--;
                else end++;
            }
            bool trimmed = frame.Trimmed || nearby.Length > MaxEvents;
            var apps = new Dictionary<string, char>();
            var outputs = new Dictionary<string, char>();
            var devices = new Dictionary<string, char>();
            var parts = new List<string> {
                "LB1" + (demo ? "D" : "R") + (trimmed ? "T" : "N") + (char)('0' + i - start)
            };
            for (int j = start; j <= end; j++)
            {
                PointEvent e = nearby[j];
                var map = e.Lane == Track.Usb ? devices : e.Lane == Track.Output ? outputs : apps;
                char from = Alias(map, e.From);
                char to = e.Kind == Kind.Peak && e.To.Key == "sys" ? 'S' :
                    e.Kind == Kind.Peak && e.To.Key == "shared" ? 'X' : Alias(map, e.To);
                parts.Add((e.At - selected.At).ToString(CultureInfo.InvariantCulture)
                    + Types[(int)e.Kind] + from + to);
            }
            Slice slice;
            if (!TryRead(string.Join("/", parts), out slice)) throw new InvalidOperationException("Invalid slice.");
            return slice;
        }

        public static bool TryPaste(string text, out Slice result)
        {
            result = null;
            if (string.IsNullOrWhiteSpace(text) || text.Length > 2048) return false;
            string trimmed = text.Trim();
            return TryRead(trimmed.Substring(trimmed.LastIndexOf('\n') + 1), out result);
        }

        // Untrusted input is never treated as markup, a command, a filename or a URL.
        public static bool TryRead(string input, out Slice result)
        {
            result = null;
            if (string.IsNullOrWhiteSpace(input) || input.Length > 256) return false;
            string code = input.Trim();
            string core = code;
            Spacing spacing = null;
            if (code.StartsWith("LB2", StringComparison.Ordinal))
            {
                int split = code.LastIndexOf(':');
                if (split < 6 || !Spacing.TryHeader(code.Substring(0, split), out spacing)) return false;
                core = code.Substring(split + 1);
            }
            var parts = core.Split('/');
            var head = parts[0];
            if (parts.Length < 2 || parts.Length > MaxEvents + 1 || head.Length != 6 ||
                !head.StartsWith("LB1", StringComparison.Ordinal) ||
                (head[3] != 'D' && head[3] != 'R') || (head[4] != 'N' && head[4] != 'T')) return false;
            int index = head[5] - '0';
            if (index < 0 || index >= parts.Length - 1) return false;
            var rows = new List<PointEvent>();
            int last = -Radius;
            for (int n = 1; n < parts.Length; ++n)
            {
                Match m = Entry.Match(parts[n]);
                if (!m.Success) return false;
                int time = int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture);
                if (time < last || time > Radius || (n - 1 == index && time != 0)) return false;
                last = time;
                Kind kind = (Kind)Types.IndexOf(m.Groups[2].Value[0]);
                string a = m.Groups[3].Value, b = m.Groups[4].Value;
                if ((b == "S" || b == "X") && kind != Kind.Peak) return false;
                if (a == b || (kind != Kind.Output && b == "-") ||
                    (kind != Kind.Focus && kind != Kind.Output && a != "-")) return false;
                string prefix = kind == Kind.Output ? "output" :
                    kind == Kind.UsbOut || kind == Kind.UsbIn ? "usb" : "app";
                Subject before = a == "-" ? null : new Subject(prefix + a, a);
                Subject after = b == "-" ? null : new Subject(b == "S" ? "sys" : b == "X" ? "shared" : prefix + b, b);
                rows.Add(new PointEvent(Radius + time, kind, after, before));
            }
            result = new Slice(code, new Frame(2 * Radius, rows.ToArray(), head[4] == 'T'),
                               rows[index], head[3] == 'D', spacing);
            return true;
        }
    }
}
