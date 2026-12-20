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
        public string Advice(Series group, Clip clip)
        {
            var e = clip.Mark;
            if (e.Kind == Kind.Focus)
            {
                if (group.Departure)
                    return T("Zero marks the switch away. A switch needs no quick return here. Check if it happens without touching the controls.",
                        "0 毫秒标记切走的时刻。本模式无需在 2 秒内切回。试试不操作键鼠时能否复现。");
                var durations = group.Clips.Select(c => c.Context.ReturnAt(c.Mark)).Where(t => t != null).Select(t => t.Duration).ToArray();
                string range = "";
                if (durations.Length > 1)
                {
                    string span = durations.Min() == durations.Max() ? durations.Min().ToString() : durations.Min() + "–" + durations.Max();
                    range = T("Time away was " + span + " ms across these clips. ", "这组切窗持续了 " + span + " 毫秒。");
                }
                return range + T("Try a hands-off run. A manual switch can look identical. Different processes can share a name.",
                    "不主动切窗再试一次。手动切换也能产生相同记录，同名程序可能对应不同进程。");
            }
            if (e.Kind == Kind.UsbOut)
            {
                int paired = group.Clips.Count(c => c.Context.Events.Any(p => p.Kind == Kind.Output));
                if (paired > 0)
                    return T(paired + " of " + group.Count + " clips include an output change. Check the selected output independently.",
                        group.Count + " 段里有 " + paired + " 段同时出现输出变化。请单独核对应用使用的输出设备。");
            }
            if (e.Kind == Kind.Peak)
                return T("Check Volume mixer and test one app at a time. A rise can be ongoing music or a muted stream.",
                    "在音量混合器中逐个核对。音乐、静音的会话也可能产生电平变化。");
            return Hint(clip.Context,e);
        }
    }
}
