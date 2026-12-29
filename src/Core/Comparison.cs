using System;
using System.Linq;

namespace LastBlip
{
    // Only the retained local excerpts are comparable. LB2 has one excerpt
    // and rounded gaps, so a received code can never supply the other rows.
    internal sealed class Comparison
    {
        public readonly Track Lane;
        public readonly PointEvent[] Nearest;
        public readonly int[] Counts = new int[4];
        public readonly int Before, After, Together, Missing, Unknown, Partial;
        public int Hits { get { return Counts[(int)Lane]; } }

        public Comparison(Series series, Track? chosen)
        {
            var clips = series.Clips;
            if (clips.Count == 0) throw new ArgumentException("No clips to compare.");
            var matches = new PointEvent[clips.Count,4];
            for (int i=0; i<clips.Count; i++)
            {
                var clip = clips[i];
                foreach (var e in clip.Context.Events)
                {
                    // Exclude both edges required by a quick return. An ordinary
                    // departure has no required return, so that return counts.
                    if (e == clip.Mark || e == clip.Partner) continue;
                    int n = (int)e.Lane;
                    var previous = matches[i,n];
                    if (previous == null) Counts[n]++;
                    // Events are chronological. On a tie keep the earlier one.
                    if (previous == null || Math.Abs(e.At-clip.At) < Math.Abs(previous.At-clip.At))
                        matches[i,n] = e;
                }
            }
            Lane = chosen ?? new [] {Track.Output, Track.Sound, Track.Usb, Track.Focus}
                .OrderByDescending(t => Counts[(int)t]).ThenBy(t => t == series.Latest.Mark.Lane).First();
            Nearest = new PointEvent[clips.Count];
            for (int i=0; i<clips.Count; i++)
            {
                var clip = clips[i];
                var e = Nearest[i] = matches[i,(int)Lane];
                if (clip.Context.Trimmed) Partial++;
                if (e == null)
                {
                    if (clip.Context.Trimmed) Unknown++;
                    else Missing++;
                }
                else if (e.At < clip.At) Before++;
                else if (e.At > clip.At) After++;
                else Together++;
            }
        }
    }

    internal sealed partial class Words
    {
        public string ComparisonTitle(Comparison c, Track trigger)
        {
            bool same = c.Lane == trigger;
            string subject = c.Lane==Track.Focus ? T("focus switch","焦点变化") :
                c.Lane==Track.Output ? T("output change","输出变化") :
                c.Lane==Track.Sound ? T("sound rise","电平升高") : T("USB event","USB 变化");
            string noun = c.Nearest.Length + T(" clips"," 段");
            if (c.Counts.All(n=>n==0))
                return T("No extra events in the retained clips","已保留的片段中未见额外变化");
            string article = same ? "another " : c.Lane==Track.Output ? "an " : "a ";
            if (c.Hits==c.Nearest.Length)
                return T("All " + noun + " show " + article + subject, noun+"都记录到"+(same ? "额外的" : "")+subject);
            if (c.Hits==0)
                return T("No "+(same ? "extra " : "")+subject+" seen in "+noun, noun+"中未见"+(same ? "额外的" : "")+subject);
            return T(c.Hits + " of " + noun + (c.Hits==1 ? " shows " : " show ") + article + subject,
                noun + "中有 " + c.Hits + " 段记录到" + (same ? "额外的" : "") + subject);
        }

        public string TimingSummary(Comparison c, bool missingOnly = false)
        {
            var parts = new System.Collections.Generic.List<string>();
            if (!missingOnly && c.Before>0) parts.Add(c.Before + T(" before"," 次在触发前"));
            if (!missingOnly && c.Together>0) parts.Add(c.Together + T(" at zero"," 次同时"));
            if (!missingOnly && c.After>0) parts.Add(c.After + T(" after"," 次在触发后"));
            if (c.Missing>0) parts.Add(c.Missing + T(" with none seen"," 段未见"));
            if (c.Unknown>0) parts.Add(c.Unknown + T(" unknown"," 段未知"));
            return string.Join(T(", ","，"),parts) + T(".","。");
        }

        public string TriggerLabel(Series group)
        {
            switch (group.Latest.Mark.Kind)
            {
                case Kind.Focus: return group.Departure ? T("switch away","切走") : T("focus return","焦点切回");
                case Kind.UsbOut: return T("disconnect","设备断开");
                case Kind.Peak: return T("meter rise","电平升高");
                default: return T("output switch","输出切换");
            }
        }
    }
}
