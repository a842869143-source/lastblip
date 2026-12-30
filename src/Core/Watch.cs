using System;
using System.Collections.Generic;
using System.Linq;

namespace LastBlip
{
    [Flags]
    internal enum Triggers { None = 0, Focus = 1, Disconnect = 2, Output = 4, Sound = 8,
        Usual = Focus | Disconnect | Output, All = Usual | Sound }

    // One short local excerpt. Never reference the live trail or the manual pin here.
    internal sealed class Clip
    {
        public Frame Context { get; private set; }
        public readonly PointEvent Mark, Partner;
        public long At { get { return Mark.At; } }

        public Clip(PointEvent mark, IList<PointEvent> pending, bool incomplete, PointEvent partner)
        {
            Mark = mark;
            var near = pending.Where(e => Math.Abs(e.At - mark.At) <= Slice.Radius).ToArray();
            bool dense = near.Length > Slice.MaxEvents;
            if (dense)
            {
                // Keep both edges of a return under load. Keep the other closest focus
                // transitions in order, so an omitted transition cannot create a new trip.
                var keep = new HashSet<PointEvent>(near.OrderBy(e => e == mark || e == partner ? -1L :
                    Math.Abs(e.At - mark.At)).Take(Slice.MaxEvents));
                near = near.Where(keep.Contains).ToArray();
            }
            Context = new Frame(mark.At + Slice.Radius, near, dense || incomplete);
            // Reuse the exact departure already in the excerpt. Never infer a
            // different partner from a subset of the foreground events.
            Partner = partner != null && Array.IndexOf(near, partner) >= 0 ? partner : null;
        }

        // Replacing the frame keeps the selected clip stable without mutating
        // an existing preview or inserting rows into an already classified trip.
        public bool FlagLate(long at)
        {
            if (Context.Trimmed || Math.Abs(at - At) > Slice.Radius) return false;
            Context = new Frame(Context.End, Context.Events, true);
            return true;
        }
    }

    internal sealed class Series
    {
        public readonly string Key;
        public readonly bool Departure;
        public readonly List<Clip> Clips = new List<Clip>();
        public int Merged { get; private set; }
        public bool OlderDropped { get; private set; }
        public long LastSeen { get; private set; }
        public Clip Latest { get { return Clips[Clips.Count - 1]; } }
        public int Count { get { return Clips.Count; } }
        public Series(string key, bool departure) { Key = key; Departure = departure; LastSeen = -1; }
        public bool Accept(long now)
        {
            // Sliding quiet period. A stream of chatter cannot create an artificial period.
            bool keep = LastSeen < 0 || now - LastSeen >= Spacing.MinGap * 1000;
            LastSeen = now;
            if (!keep) Merged++;
            return keep;
        }
        public void Append(Clip clip)
        {
            if (Clips.Count == Spacing.MaxClips) { Clips.RemoveAt(0); OlderDropped = true; }
            Clips.Add(clip);
        }
        public Spacing Intervals(Clip example)
        {
            return Spacing.FromTimes(Clips.Select(c => c.At).ToArray(), Clips.IndexOf(example));
        }
        public Slice Export(Clip example, bool demo)
        {
            if (!Clips.Contains(example)) throw new ArgumentException("Select a retained clip.");
            return Slice.Create(example.Context, example.Mark, demo).WithSpacing(Intervals(example));
        }
    }

    internal sealed class Watch
    {
        public const int MaxGroups = 12, Hour = 3600000, Wait = Slice.Radius + 500;
        private readonly List<PointEvent> pending = new List<PointEvent>();
        private long through, began, droppedAt;
        private PointEvent previous;
        public readonly List<Series> Groups = new List<Series>();
        public bool Active { get; private set; }
        public bool Limited { get; private set; }
        public Triggers Options { get; private set; }
        public string FocusSource { get; private set; }
        public long Deadline { get; private set; }
        public long Expires { get; private set; }
        public int Revision { get; private set; }
        public bool HasSession { get { return Options != Triggers.None; } }
        public int Count { get { return Groups.Sum(g => g.Count); } }
        public int PendingCount { get { return pending.Count; } }

        public void Start(long now, Triggers options, string focusSource = null)
        {
            if (HasSession || options == Triggers.None || (options & ~Triggers.All) != 0)
                throw new InvalidOperationException("Clear previous clips and choose a trigger before starting.");
            began = now;
            through = now - 1;
            droppedAt = -1;
            Options = options;
            FocusSource = (options & Triggers.Focus) == 0 || string.IsNullOrWhiteSpace(focusSource)
                ? null : focusSource;
            Deadline = now + Hour;
            Expires = Deadline + Hour;
            Active = true;
            Revision++;
        }

        public void Clear()
        {
            previous = null;
            Groups.Clear();
            pending.Clear();
            Options = Triggers.None;
            FocusSource = null;
            Active = Limited = false;
            Expires = Deadline = 0;
            Revision++;
        }

        public void Add(PointEvent e, long now)
        {
            if (!HasSession || e.At < began || e.At > now || e.At > Deadline || now >= Expires) return;
            if (!Active && e.At > through) return;
            // A callback can arrive after a clip was finalized, even if its
            // timestamp is still eligible as a future trigger. Missing evidence
            // must follow affected clips into comparisons and masked exports.
            bool changed = false;
            if (e.At <= through + Slice.Radius)
                foreach (var series in Groups)
                    foreach (var clip in series.Clips) changed |= clip.FlagLate(e.At);
            if (changed) { Limited = true; Revision++; }
            if (!Active) return;
            if (e.At <= through || now - e.At > Trail.Window)
            {
                // A late foreground transition can invalidate a pending quick return.
                if (e.Kind == Kind.Focus) previous = null;
                // Future clips can also overlap this rejected callback.
                droppedAt = Math.Max(droppedAt, e.At);
                if (!Limited) { Limited = true; Revision++; }
                return;
            }
            int pos = pending.Count;
            while (pos > 0 && pending[pos-1].At > e.At) pos--;
            pending.Insert(pos,e);
            if (pending.Count > Trail.Limit)
            {
                droppedAt = Math.Max(droppedAt, pending[0].At);
                pending.RemoveAt(0);
                previous = null;
                if (!Limited) { Limited = true; Revision++; }
            }
        }

        // Called on the UI thread even while the window is in the tray.
        public void Tick(long now)
        {
            if (!HasSession) return;
            if (now >= Expires) { Clear(); return; }
            if (!Active) return;
            if (now >= Deadline) { Stop(Deadline); return; }
            Sweep(now - Wait, now);
        }
        public void Stop(long now)
        {
            if (!Active) return;
            if (now >= Expires) { Clear(); return; }
            long end = Math.Min(now, Deadline);
            Sweep(end, end);
            Active = false;
            Expires = end + Hour;
            pending.Clear();
            previous = null;
            Revision++;
        }

        private void Sweep(long until, long now)
        {
            if (until <= through) return;
            foreach (PointEvent e in pending)
            {
                if (e.At <= through) continue;
                if (e.At > until) break;
                PointEvent partner = null;
                if (e.Kind == Kind.Focus)
                {
                    if ((Options & Triggers.Focus) == 0) continue;
                    // A user-selected app can lose focus without returning at all.
                    if (FocusSource != null)
                    {
                        if (e.From == null || !string.Equals(e.From.Label, FocusSource, StringComparison.OrdinalIgnoreCase)
                            || Subject.Same(e.From, e.To)) continue;
                    }
                    else if (previous != null && e.At - previous.At <= Slice.Radius &&
                        Subject.Same(previous.From, e.To) && Subject.Same(previous.To, e.From) &&
                        !Subject.Same(e.From, e.To))
                    {
                        partner = previous;
                        previous = null; // disjoint pairs, no double counting a manual toggle
                    }
                    else { previous = e; continue; }
                }
                else if (e.Kind == Kind.UsbOut && (Options & Triggers.Disconnect) == 0) continue;
                else if (e.Kind == Kind.Output && (Options & Triggers.Output) == 0) continue;
                else if (e.Kind == Kind.Peak && (Options & Triggers.Sound) == 0) continue;
                else if (e.Kind == Kind.UsbIn) continue;

                string key = GroupKey(e);
                var series = Groups.FirstOrDefault(g => g.Key == key);
                if (series == null)
                {
                    series = new Series(key, e.Kind == Kind.Focus && FocusSource != null);
                    if (Groups.Count == MaxGroups)
                    {
                        // Prefer to evict a one-off before a repeatedly observed series.
                        var evict = Groups.OrderBy(g => g.Count > 1).ThenBy(g => g.Latest.At).First();
                        Groups.Remove(evict);
                        Limited = true;
                    }
                    Groups.Add(series);
                }
                bool keep = series.Accept(e.At);
                if (keep)
                {
                    bool partial = e.At - Slice.Radius < began || e.At + Slice.Radius > now ||
                        (droppedAt >= 0 && e.At - Slice.Radius <= droppedAt);
                    series.Append(new Clip(e, pending, partial, partner));
                }
                Revision++;
            }
            through = until;
            if (previous != null && previous.At < through - Slice.Radius) previous = null;
            int count = 0;
            while (count < pending.Count && pending[count].At < through - Slice.Radius) count++;
            if (count > 0) pending.RemoveRange(0, count);
        }

        private static string GroupKey(PointEvent e)
        {
            // The short return itself requires the same PIDs. Across occurrences,
            // a helper that restarts is recognized by its basename, when available.
            bool app = e.Kind == Kind.Focus || e.Kind == Kind.Peak;
            return (int)e.Kind + "|" + Key(e.From,app) + "|" + Key(e.To,app);
        }
        private static string Key(Subject actor, bool app)
        {
            if (actor == null) return "-";
            if (app && actor.Label.Length > 0) return "name:" + actor.Label.ToUpperInvariant();
            return actor.Key;
        }
        public Series[] Ordered()
        {
            return Groups.OrderByDescending(g => g.Count).ThenByDescending(g => g.Latest.At).ToArray();
        }
    }
}
