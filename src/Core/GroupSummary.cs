using System;
using System.Text;

namespace LastBlip
{
    // An immutable and deliberately lossy snapshot. Only signed offsets, missing
    // evidence and fixed categories survive. No Series, Clip, Subject, source
    // label, mark timestamp or replay code can reach the Markdown formatter.
    internal sealed class GroupSummary
    {
        private readonly int?[,] offsets;
        private readonly bool[] partial;
        private readonly int[] hits;
        public readonly bool Demo, Merged, OlderDropped, Limited, Departure;
        public readonly bool Imported, Duplicates;
        public readonly Kind Trigger;
        public readonly Track Primary;
        public readonly int Before, Together, After, Missing, Unknown, Partial;
        public int Count { get { return partial.Length; } }
        public bool Incomplete(int row) { return partial[row]; }
        public int Hits(Track lane) { return hits[(int)lane]; }
        public int? Offset(int row, Track lane) { return offsets[row,(int)lane]; }

        public GroupSummary(Series source, bool demo, bool limited, bool imported=false, bool duplicates=false)
        {
            if (source == null || source.Count < 2) throw new ArgumentException("Select a group with at least two clips.");
            Demo = demo;
            Imported = imported;
            Duplicates = duplicates;
            Merged = source.Merged > 0;
            OlderDropped = source.OlderDropped;
            Limited = limited;
            Departure = source.Departure;
            Trigger = source.Latest.Mark.Kind;
            var comparison = new Comparison(source, null);
            Primary = comparison.Lane;
            hits = comparison.Counts;
            Before = comparison.Before;
            Together = comparison.Together;
            After = comparison.After;
            Missing = comparison.Missing;
            Unknown = comparison.Unknown;
            Partial = comparison.Partial;
            offsets = new int?[source.Count,4];
            partial = new bool[source.Count];
            for (int i=0; i<source.Count; i++)
            {
                var clip = source.Clips[i];
                partial[i] = clip.Context.Trimmed;
                for (int j=0; j<4; j++)
                {
                    var nearest = comparison.NearestOn(i,(Track)j);
                    if (nearest != null) offsets[i,j] = checked((int)(nearest.At-clip.At));
                }
            }
        }
    }

    internal sealed partial class Words
    {
        public string GroupBasis(GroupSummary g)
        {
            return "0 ms = " + TriggerLabel(g.Trigger,g.Departure) +
                T("   ·   Nearest extra event on each track within ±2 s",
                  "   ·   每条轨道取触发前后各 2 秒内最近的额外变化");
        }

        public string GroupInsight(GroupSummary g)
        {
            if (g.Hits(g.Primary)==0 && g.Partial>0)
                return T("No extra events confirmed. Evidence is incomplete in "+g.Partial+" of "+g.Count+" clips.",
                    "未能确认额外变化，"+g.Count+" 段中有 "+g.Partial+" 段记录不完整。");
            if (g.Hits(g.Primary)==0) return T("No additional events recorded in these clips.",
                "这些片段中未记录到额外变化。");
            return Lane(g.Primary) + "   ·   " +
                TimingSummary(g.Before,g.Together,g.After,g.Missing,g.Unknown,false);
        }

        public string GroupCell(GroupSummary g, int row, Track lane)
        {
            int? at = g.Offset(row,lane);
            return at.HasValue ? Offset(at.Value) : g.Incomplete(row) ? "?" : "—";
        }

        public string GroupLegend(GroupSummary g)
        {
            return T("− before   ·   + after   ·   0 ms same time   ·   — none seen",
                     "− 触发前   ·   + 触发后   ·   0 ms 同一毫秒   ·   — 未见额外变化") +
                (g.Partial==0 ? "" : T("   ·   * partial clip   ·   ? unknown",
                                        "   ·   * 片段不完整   ·   ? 无法判断"));
        }

        public string GroupLimits(GroupSummary g)
        {
            return (g.Imported ? T("Input order. Sources unverified. ","按输入顺序排列，来源未经验证。") : "") +
                (g.Duplicates ? T("Identical clips counted separately. ","相同片段已逐份计数。") : "") +
                (g.OlderDropped ? T("Only the last 8 clips are shown. ","仅列出最近 8 段。") : "") +
                (g.Merged ? T("Close triggers were merged. ","密集触发已合并。") : "") +
                (g.Limited ? T("Some events or groups were omitted. ","部分事件或分组已省略。") : "") +
                T("Timing alone cannot establish cause.","时间接近不能证明因果。");
        }

        public string GroupReport(GroupSummary g)
        {
            var s = new StringBuilder();
            s.Append("**LastBlip").Append(g.Imported ? T(" · Report comparison"," · 多份对照") :
                T(" · Group overview"," · 整组对照"))
                .Append(g.Demo ? T(" · Demo"," · 演示") : "").AppendLine("**  ");
            s.Append(GroupBasis(g)).AppendLine("  ");
            s.AppendLine(GroupInsight(g)).AppendLine();
            s.Append(T("| Clip |","| 片段 |"));
            for (int j=0; j<4; j++)
            {
                var track = (Track)j;
                s.Append(" ").Append(Lane(track)).Append(" (").Append(g.Hits(track)).Append("/")
                    .Append(g.Count).Append(") |");
            }
            s.AppendLine().AppendLine("| --- | ---: | ---: | ---: | ---: |");
            for (int i=0; i<g.Count; i++)
            {
                s.Append("| ").Append(i+1).Append(g.Incomplete(i) ? @"\* |" : " |");
                for (int j=0; j<4; j++) s.Append(" ").Append(GroupCell(g,i,(Track)j)).Append(" |");
                s.AppendLine();
            }
            s.AppendLine().Append(GroupLegend(g).Replace("*",@"\*")).AppendLine("  ");
            return s.Append(GroupLimits(g)).ToString();
        }
    }
}
