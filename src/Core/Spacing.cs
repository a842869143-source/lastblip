using System;
using System.Globalization;
using System.Linq;

namespace LastBlip
{
    // Share the intervals and ONE clip. There is no wire representation for the
    // actor, hardware, wall clock, or any of the other clips in a local series.
    internal sealed class Spacing
    {
        public const int MaxClips = 8;
        public const int MinGap = 4;
        public const int MaxSpan = 3600;
        public readonly int[] Gaps;
        public readonly int Example;
        public readonly int Typical;
        public readonly bool Regular;
        public int Count { get { return Gaps.Length + 1; } }

        private Spacing(int[] gaps, int example)
        {
            Gaps = gaps;
            Example = example;
            var sorted = gaps.OrderBy(n => n).ToArray();
            Typical = (sorted[(gaps.Length - 1) / 2] + sorted[gaps.Length / 2] + 1) / 2;
            // Descriptive only. Requiring three intervals avoids forecasting from a pair.
            Regular = gaps.Length >= 3 && Typical >= 10 &&
                gaps.All(gap => Math.Abs(gap - Typical) * 10 <= Typical);
        }

        public static Spacing FromTimes(long[] times, int example)
        {
            if (times.Length < 2) return null;
            if (times.Length > MaxClips || example < 0 || example >= times.Length)
                throw new ArgumentOutOfRangeException("example");
            int[] gaps = new int[times.Length - 1];
            for (int i = 0; i < gaps.Length; ++i)
            {
                long diff = times[i + 1] - times[i];
                if (diff < MinGap * 1000 || diff > MaxSpan * 1000) throw new ArgumentOutOfRangeException("times");
                gaps[i] = (int)((diff + 500) / 1000);
            }
            if (times[times.Length-1] - times[0] > MaxSpan * 1000) throw new ArgumentOutOfRangeException("times");
            return new Spacing(gaps, example);
        }

        public string Header()
        {
            return "LB2" + Example.ToString(CultureInfo.InvariantCulture) + ":" +
                string.Join(".", Gaps.Select(g => g.ToString(CultureInfo.InvariantCulture))) + ":";
        }

        public static bool TryHeader(string header, out Spacing spacing)
        {
            spacing = null;
            if (header.Length < 6 || header.Length > 39 ||
                !header.StartsWith("LB2",StringComparison.Ordinal) || header[4] != ':') return false;
            int index = header[3] - '0';
            string[] parts = header.Substring(5).Split('.');
            if (parts.Length >= MaxClips || index < 0 || index > parts.Length) return false;
            var gaps = new int[parts.Length];
            for (int i = 0; i < gaps.Length; ++i)
            {
                var s = parts[i];
                if (s.Length == 0 || s.Length > 4 || s[0] == '0' || s.Any(c => c < '0' || c > '9')) return false;
                int value = int.Parse(s, CultureInfo.InvariantCulture);
                if (value < MinGap || value > MaxSpan) return false;
                gaps[i] = value;
            }
            // The independently rounded gaps can differ by up to 0.5 s each.
            if (gaps.Sum() > MaxSpan + gaps.Length / 2) return false;
            spacing = new Spacing(gaps, index);
            return true;
        }
    }
}
