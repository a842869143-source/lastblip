using System;
using System.Globalization;
using System.Linq;

namespace LastBlip
{
    internal sealed partial class Words
    {
        public static string Duration(int seconds)
        {
            return (seconds/60).ToString(CultureInfo.InvariantCulture) + ":" +
                (seconds%60).ToString("00", CultureInfo.InvariantCulture);
        }
        private string Period(int seconds)
        {
            if (seconds % 60 == 0) return (seconds / 60) + T(" min", " 分钟");
            if (seconds < 60) return seconds + T(" s", " 秒");
            return (seconds / 60) + T(" min ", " 分 ") + (seconds % 60) + T(" s", " 秒");
        }
        public string Pattern(Spacing spacing)
        {
            if (spacing == null) return T("One capture", "捕获 1 次");
            string count = spacing.Count + T(" captures", " 次记录");
            if (spacing.Regular)
                return count + T(" · about " + Period(spacing.Typical) + " apart",
                                 " · 间隔约 " + Period(spacing.Typical));
            if (spacing.Count == 2) return count + T(" · " + Period(spacing.Typical) + " apart",
                " · 相隔 " + Period(spacing.Typical));
            return count + (spacing.Count == 3 ? T(" · two gaps", " · 两个间隔") :
                spacing.Gaps.Max() < 10 ? T(" · closely spaced", " · 短时重复") : T(" · varying gaps", " · 间隔不一"));
        }
        public string Intervals(Spacing spacing)
        {
            return T("Gaps (m:ss)   ", "间隔（分:秒）  ") + string.Join("   ", spacing.Gaps.Select(Duration));
        }
        public string Example(Spacing spacing)
        {
            return T("Only capture " + (spacing.Example + 1) + " of " + spacing.Count + " included.",
                     "仅附第 " + (spacing.Example + 1) + " 次片段，共 " + spacing.Count + " 次。");
        }
        public string GroupName(Series series)
        {
            var e = series.Latest.Mark;
            switch (e.Kind)
            {
                case Kind.Focus: return series.Departure ? Flow(e,false) :
                    Actor(e.To,e.Lane,false) + " ↔ " + Actor(e.From,e.Lane,false);
                case Kind.Output: return Flow(e,false);
                default: return Actor(e.To,e.Lane,false);
            }
        }

    }
}
