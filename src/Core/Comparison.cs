using System;
using System.Linq;

namespace LastBlip
{
    // Compare retained excerpts. LB2 has just one excerpt
    // and rounded gaps, so a received code can never supply the other rows.
    internal sealed class Comparison
    {
        public readonly Track Lane;
        public readonly PointEvent[] Nearest;
        private readonly PointEvent[,] matches;
        public readonly int[] Counts = new int[4];
        public readonly int Before, After, Together, Missing, Unknown, Partial;
        public int Hits { get { return Counts[(int)Lane]; } }
        public PointEvent NearestOn(int clip, Track lane) { return matches[clip,(int)lane]; }

        public static PointEvent Closest(Frame frame, PointEvent mark, PointEvent partner, Track lane)
        {
            // Exclude both required edges of a return. Other switches count.
            // Stable chronological order gives tied distances to the earlier row.
            PointEvent closest = null;
            foreach (var e in frame.Events)
                if (e.Lane == lane && e != mark && e != partner &&
                    (closest == null || Math.Abs(e.At-mark.At) < Math.Abs(closest.At-mark.At)))
                    closest = e;
            return closest;
        }

        public Comparison(Series series, Track? chosen)
        {
            var clips = series.Clips;
            if (clips.Count == 0) throw new ArgumentException("No clips to compare.");
            matches = new PointEvent[clips.Count,4];
            for (int i=0; i<clips.Count; i++)
            {
                var clip = clips[i];
                for (int n=0; n<4; n++)
                {
                    matches[i,n]=Closest(clip.Context,clip.Mark,clip.Partner,(Track)n);
                    if (matches[i,n]!=null) Counts[n]++;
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
            return TimingSummary(c.Before,c.Together,c.After,c.Missing,c.Unknown,missingOnly);
        }

        private string TimingSummary(int before,int together,int after,int missing,int unknown,bool missingOnly)
        {
            var parts = new System.Collections.Generic.List<string>();
            if (!missingOnly && before>0) parts.Add(before + T(" before"," 次在触发前"));
            if (!missingOnly && together>0) parts.Add(together + T(" at zero"," 次同时"));
            if (!missingOnly && after>0) parts.Add(after + T(" after"," 次在触发后"));
            if (missing>0) parts.Add(missing + T(" with none seen"," 段未见"));
            if (unknown>0) parts.Add(unknown + T(" unknown"," 段未知"));
            return string.Join(T(", ","，"),parts) + T(".","。");
        }

        public string TriggerLabel(Series group)
        {
            return TriggerLabel(group.Latest.Mark.Kind,group.Departure);
        }
        private string TriggerLabel(Kind trigger, bool departure)
        {
            switch (trigger)
            {
                case Kind.Focus: return departure ? T("switch away","切走") : T("focus return","焦点切回");
                case Kind.UsbOut: return T("disconnect","设备断开");
                case Kind.Peak: return T("meter rise","电平升高");
                default: return T("output switch","输出切换");
            }
        }
    }
}
