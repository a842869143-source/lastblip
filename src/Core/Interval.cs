using System;
using System.Globalization;
using System.Text;

namespace LastBlip
{
    // A report can reference this lossy result only. Names, time stamps,
    // positions in the log, replay codes and the input Frame stay in the UI.
    internal sealed class Interval
    {
        public readonly Kind A, B;
        public readonly long Delta;
        public readonly bool Demo, Partial;
        public readonly int Between, Peers;
        private readonly int[] counts = new int[4];
        public int Count(Track lane) { return counts[(int)lane]; }

        public Interval(Frame frame, int a, int b, bool demo)
        {
            if (frame == null) throw new ArgumentNullException("frame");
            var rows = frame.Events;
            if (a == b || (uint)a >= rows.Length || (uint)b >= rows.Length)
                throw new ArgumentException("Select two different events.");
            A = rows[a].Kind;
            B = rows[b].Kind;
            Delta = checked(rows[b].At - rows[a].At);
            Partial = frame.Trimmed;
            Demo = demo;
            long lo = Math.Min(rows[a].At, rows[b].At), hi = Math.Max(rows[a].At, rows[b].At);
            // Ties at either end cannot establish sequence, even if the
            // recorder inserted one of them between the two selected rows.
            for (int i=0; i<rows.Length; i++)
            {
                if (i == a || i == b) continue;
                var row = rows[i];
                if (row.At == lo || row.At == hi) Peers++;
                else if (row.At > lo && row.At < hi)
                {
                    Between++;
                    counts[(int)row.Lane]++;
                }
            }
        }
    }

    internal sealed partial class Words
    {
        public string IntervalLabel(Kind kind)
        {
            switch (kind)
            {
                case Kind.Focus: return Lane(Track.Focus);
                case Kind.Peak: return Lane(Track.Sound);
                case Kind.Output: return Lane(Track.Output);
                case Kind.UsbIn: return T("USB connected","USB 接入");
                default: return T("USB disconnected","USB 断开");
            }
        }

        public string IntervalOrder(long delta)
        {
            if (delta == 0) return T("Same millisecond","同一毫秒");
            return delta > 0 ? T("B after A","B 晚于 A") : T("B before A","B 早于 A");
        }

        public string IntervalPeers(int peers)
        {
            return T("Other events at the endpoints · ","与端点同毫秒的其他记录 · ") + peers;
        }

        public string IntervalLimit(Interval span)
        {
            return (span.Partial ? T("Partial record. ","记录不完整。") : "") +
                T("Timing alone cannot establish cause.","时间接近不能证明因果。");
        }

        public string IntervalReport(Interval span)
        {
            var md = new StringBuilder();
            md.Append("**LastBlip").Append(T(" · Interval"," · 测量间隔"))
                .Append(span.Demo ? T(" · Demo"," · 演示") : "").AppendLine("**  ");
            md.Append("A · ").Append(IntervalLabel(span.A)).Append("   |   B · ")
                .Append(IntervalLabel(span.B)).AppendLine("  ");
            md.Append(Math.Abs(span.Delta).ToString(CultureInfo.InvariantCulture)).Append(" ms · ")
                .Append(IntervalOrder(span.Delta)).AppendLine("  ");
            md.Append(T("Recorded between A and B · ","两点之间的记录 · ")).Append(span.Between).AppendLine("  ");
            for (int i=0; i<4; i++)
            {
                if (i != 0) md.Append(" · ");
                md.Append(Lane((Track)i)).Append(" ").Append(span.Count((Track)i));
            }
            md.AppendLine("  ");
            if (span.Peers != 0) md.Append(IntervalPeers(span.Peers)).AppendLine("  ");
            return md.Append(IntervalLimit(span)).ToString();
        }
    }
}
