using System;
using System.Collections.Generic;
using System.Linq;

namespace LastBlip
{
    internal enum Kind { Focus, Peak, Output, UsbIn, UsbOut }
    internal enum Track { Focus, Sound, Output, Usb }

    // Labels stay inside the local view. Keys are for equality only.
    internal sealed class Subject
    {
        public readonly string Key, Label;
        public Subject(string key, string label) { Key = key; Label = label; }
        public static bool Same(Subject a, Subject b)
        {
            return a != null && b != null && a.Key == b.Key;
        }
    }

    internal sealed class PointEvent
    {
        public readonly long At;
        public readonly Kind Kind;
        public readonly Subject From, To;
        public Track Lane
        {
            get
            {
                if (Kind == Kind.Focus) return Track.Focus;
                if (Kind == Kind.Peak) return Track.Sound;
                if (Kind == Kind.Output) return Track.Output;
                return Track.Usb;
            }
        }
        public PointEvent(long at, Kind kind, Subject to, Subject from = null)
        {
            At = at; Kind = kind; To = to; From = from;
        }
    }

    // All access from the UI thread. Times are monotonic milliseconds, never wall time.
    internal sealed class Trail
    {
        public const int Window = 60000;
        public const int Limit = 512;
        private readonly List<PointEvent> events = new List<PointEvent>();
        private long lostAt = -1;
        public void Add(PointEvent e, long now)
        {
            if (e.At < now - Window || e.At > now) return;
            Prune(now);
            int at = events.Count;
            // The audio worker can deliver samples after a foreground callback.
            while (at > 0 && events[at - 1].At > e.At) at--;
            events.Insert(at, e);
            if (events.Count > Limit)
            {
                lostAt = events[0].At;
                events.RemoveAt(0);
            }
        }
        public void Prune(long now)
        {
            int i = 0;
            while (i < events.Count && events[i].At < now - Window) i++;
            if (i > 0) events.RemoveRange(0, i);
        }
        public Frame Read(long now)
        {
            Prune(now);
            return new Frame(now, events.ToArray(), lostAt >= 0 && lostAt >= now - Window);
        }
        public void Clear() { events.Clear(); lostAt = -1; }
    }

    internal sealed class Frame
    {
        public readonly long End;
        public readonly PointEvent[] Events;
        public readonly bool Trimmed;
        public Frame(long end, PointEvent[] events, bool trimmed = false)
        {
            End = end; Events = events; Trimmed = trimmed;
        }
        public PointEvent Last(Track? track)
        {
            return Events.LastOrDefault(e => !track.HasValue || e.Lane == track.Value);
        }
        // Only two consecutive foreground transitions can establish a quick return.
        // Selecting either edge explains the same trip. Other sensors don't break it.
        public Trip ReturnAt(PointEvent chosen)
        {
            if (chosen == null || chosen.Kind != Kind.Focus) return null;
            var prev = (PointEvent)null;
            foreach (PointEvent e in Events)
            {
                if (e.Kind != Kind.Focus) continue;
                if (prev != null && e.At - prev.At <= 2000 &&
                    (prev == chosen || e == chosen) &&
                    Subject.Same(prev.From, e.To) && Subject.Same(prev.To, e.From) &&
                    !Subject.Same(e.From, e.To)) return new Trip(prev, e);
                prev = e;
            }
            return null;
        }
        public int Repeats(Trip trip) { return ReturnDurations(trip).Length; }
        public long[] ReturnDurations(Trip trip)
        {
            if (trip == null) return new long[0];
            var durations = new List<long>();
            PointEvent prev = null;
            foreach (PointEvent e in Events)
            {
                if (e.Kind != Kind.Focus) continue;
                if (prev != null && e.At - prev.At <= 2000 &&
                    Subject.Same(prev.From, trip.Out.From) && Subject.Same(prev.To, trip.Out.To) &&
                    Subject.Same(e.From, trip.Back.From) && Subject.Same(e.To, trip.Back.To)) durations.Add(e.At - prev.At);
                prev = e;
            }
            return durations.ToArray();
        }
        public PointEvent[] Nearby(PointEvent chosen)
        {
            if (chosen == null) return new PointEvent[0];
            return Events.Where(e => Math.Abs(e.At - chosen.At) <= Slice.Radius).ToArray();
        }

        // Favor the latest multi-sensor episode or quick focus return, without
        // treating our own tray interactions as evidence of an interruption.
        public PointEvent Suggest(Track? track)
        {
            var last = Last(track);
            if (last == null) return null;
            for (int i = Events.Length - 1; i >= 0; --i)
            {
                PointEvent e = Events[i];
                if (End - e.At > 10000) break;
                if (track.HasValue && e.Lane != track.Value) continue;
                if (e.Kind == Kind.UsbOut || e.Kind == Kind.Output || ReturnAt(e) != null ||
                    (e.Kind == Kind.Peak && Nearby(e).Any(p => p.Lane != Track.Sound))) return e;
            }
            return last;
        }
    }

    internal sealed class Trip
    {
        public readonly PointEvent Out, Back;
        public long Duration { get { return Back.At - Out.At; } }
        public Trip(PointEvent away, PointEvent back) { Out = away; Back = back; }
    }

    internal sealed class FocusChanges
    {
        private Subject previous;
        public PointEvent Observe(long now, Subject next)
        {
            // A gap, our own window, or a protected desktop breaks the chain.
            var before = previous;
            previous = next;
            return next == null || Subject.Same(before, next) ? null :
                new PointEvent(now, Kind.Focus, next, before);
        }
        public void Reset() { previous = null; }
    }

    internal sealed class PeakGate
    {
        public const float Threshold = 0.004f;
        private long last = -10000;
        public bool Observe(long now, float value)
        {
            if (!(value >= Threshold && value <= 1f)) return false;
            bool onset = now - last >= 800;
            last = now;
            return onset;
        }
    }
}
