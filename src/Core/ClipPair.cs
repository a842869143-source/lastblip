using System;
using System.Linq;

namespace LastBlip
{
    // A portable comparison has two independent alias maps. Never retain a
    // Series, absolute clock, clip number, gap or local Subject in this model.
    internal sealed class ClipPair
    {
        public const string Tracks = "FSOU";
        public readonly char Trigger;
        public readonly Track Lane;
        public readonly Slice A, B;
        public bool Demo { get { return A.Demo; } }
        public string Code { get { return "LB3" + Trigger + Tracks[(int)Lane] + ":" + A.Code + ":" + B.Code; } }

        public ClipPair(Slice a, Slice b, char trigger, Track lane)
        {
            if (a == null || b == null || a.Demo != b.Demo || a.Rhythm != null || b.Rhythm != null ||
                !Matches(a,trigger) || !Matches(b,trigger) || (uint)lane >= Tracks.Length)
                throw new ArgumentException("Incompatible excerpts.");
            A=a; B=b; Trigger=trigger; Lane=lane;
        }

        public static char TriggerFor(Series series)
        {
            switch (series.Latest.Mark.Kind)
            {
                case Kind.Focus: return series.Departure ? 'D' : 'R';
                case Kind.Output: return 'O';
                case Kind.UsbOut: return 'K';
                default: return 'P';
            }
        }

        private static bool Matches(Slice slice, char trigger)
        {
            var e = slice.Center;
            switch (trigger)
            {
                case 'R':
                    var trip = slice.View.ReturnAt(e);
                    return trip != null && trip.Back == e;
                case 'D': return e.Kind == Kind.Focus && e.From != null;
                case 'O': return e.Kind == Kind.Output;
                case 'K': return e.Kind == Kind.UsbOut;
                case 'P': return e.Kind == Kind.Peak;
                default: return false;
            }
        }

        public long? Away(Slice slice)
        {
            return Trigger == 'R' ? (long?)slice.View.ReturnAt(slice.Center).Duration : null;
        }
        public PointEvent Nearest(Slice slice, Track lane)
        {
            var partner = Trigger == 'R' ? slice.View.ReturnAt(slice.Center).Out : null;
            return Comparison.Closest(slice.View,slice.Center,partner,lane);
        }
        public long? Offset(Slice slice, Track lane)
        {
            var nearest = Nearest(slice,lane);
            return nearest == null ? null : (long?)(nearest.At - slice.Center.At);
        }
        public bool Partial { get { return A.View.Trimmed || B.View.Trimmed; } }


        // Two old single-line codes pasted together are a deliberate local
        // comparison. Validate both before accepting either as the result.
        public static bool LooksLikeTwo(string text)
        {
            if (string.IsNullOrWhiteSpace(text) || text.Length>2048) return false;
            var lines=text.Trim().Split('\n');
            return lines.Length==2 && lines[0].StartsWith("LB",StringComparison.Ordinal);
        }
        internal static char Infer(Slice s)
        {
            if (Matches(s,'R')) return 'R';
            if (Matches(s,'D')) return 'D';
            if (Matches(s,'P')) return 'P';
            if (Matches(s,'O')) return 'O';
            if (Matches(s,'K')) return 'K';
            return '?';
        }
        private static bool Combine(string[] lines, out ClipPair result)
        {
            result=null;
            Slice a,b;
            if (!Slice.TryRead(lines[0],out a) || !Slice.TryRead(lines[1],out b) || a.Demo!=b.Demo) return false;
            char anchor=Infer(a);
            if (anchor=='?' || anchor!=Infer(b)) return false;
            // Original grouping and elapsed time do not survive this operation.
            var first=new ClipPair(a.WithSpacing(null),b.WithSpacing(null),anchor,
                anchor=='O' ? Track.Usb : Track.Output);
            var lane=new[]{first.Lane,Track.Output,Track.Sound,Track.Usb,Track.Focus}
                .OrderByDescending(t=>first.Offset(first.A,t)!=first.Offset(first.B,t))
                .ThenByDescending(t=>first.Offset(first.A,t).HasValue).First();
            result=new ClipPair(first.A,first.B,anchor,lane);
            return true;
        }

        public static bool TryPaste(string text, out ClipPair result)
        {
            result = null;
            if (string.IsNullOrWhiteSpace(text) || text.Length > 2048) return false;
            string trimmed = text.Trim();
            if (LooksLikeTwo(text)) return Combine(trimmed.Split('\n'),out result);
            string code = trimmed.Substring(trimmed.LastIndexOf('\n') + 1).Trim();
            if (code.Length > 256 || !code.StartsWith("LB3",StringComparison.Ordinal)) return false;
            var parts = code.Split(':');
            if (parts.Length != 3 || parts[0].Length != 5) return false;
            char trigger = code[3];
            int lane = Tracks.IndexOf(code[4]);
            Slice a,b;
            if (lane < 0 || !Slice.TryRead(parts[1],out a) || !Slice.TryRead(parts[2],out b) ||
                a.Code != parts[1] || b.Code != parts[2] || a.Demo != b.Demo ||
                !Matches(a,trigger) || !Matches(b,trigger)) return false;
            result = new ClipPair(a,b,trigger,(Track)lane);
            return true;
        }
    }

    // Freeze masked excerpts on opening the review. Capture can keep running
    // without a new trigger changing what will be copied by the next click.
    internal sealed class PairSelection
    {
        private readonly Slice[] clips;
        private readonly char trigger;
        public int Left { get; private set; }
        public int Right { get; private set; }
        public Track Lane { get; private set; }
        public int Count { get { return clips.Length; } }
        // Received is a fixed pair. A set of external reports is unverified
        // too, but its rows can still be picked, swapped and compared.
        public bool Received { get; private set; }
        public bool Imported { get; private set; }
        public ClipPair Current { get { return new ClipPair(clips[Left],clips[Right],trigger,Lane); } }

        public PairSelection(ClipPair received, bool fromShelf=false)
        {
            Received=!fromShelf;
            Imported=true;
            clips=new[]{received.A,received.B};
            trigger=received.Trigger;
            Right=1;
            Lane=received.Lane;
        }

        public PairSelection(ReportSet reports,int selected,Track lane)
        {
            if (selected<0 || selected>=reports.Count || (uint)lane>=ClipPair.Tracks.Length)
                throw new ArgumentOutOfRangeException();
            // Keep the original aliases of each masked row. Re-encoding a
            // received clip could renumber its actors in the A/B view.
            clips=Enumerable.Range(0,reports.Count).Select(i=>reports[i]).ToArray();
            Imported=true;
            trigger=reports.Trigger;
            Lane=lane;
            Right=selected;
            Suggest();
        }

        public PairSelection(Series series, Clip selected, Track? lane, bool demo)
        {
            int index=series.Clips.IndexOf(selected);
            if (series.Count<2 || index<0) throw new ArgumentException("Choose two retained clips.");
            trigger=ClipPair.TriggerFor(series);
            clips=series.Clips.Select(c=>Slice.Create(c.Context,c.Mark,demo)).ToArray();
            Lane=lane ?? new Comparison(series,null).Lane;
            Right=index;
            Suggest();
        }

        // Prefer complete evidence of a presence/absence contrast, then the
        // greatest difference in offset. A closer capture wins equal scores.
        public void Suggest()
        {
            if (Received) return;
            Left=Enumerable.Range(0,Count).Where(i=>i!=Right)
                .OrderByDescending(i=>Contrast(new ClipPair(clips[i],clips[Right],trigger,Lane)))
                .ThenBy(i=>Math.Abs(i-Right)).First();
        }
        private static long Contrast(ClipPair pair)
        {
            long? a=pair.Offset(pair.A,pair.Lane), b=pair.Offset(pair.B,pair.Lane);
            if (a.HasValue && b.HasValue) return Math.Abs(b.Value-a.Value);
            if (pair.Partial) return -2;
            return a.HasValue != b.HasValue ? Slice.Radius*2+1 : -1;
        }
        public void Swap()
        {
            if (Received) return;
            int temp=Left; Left=Right; Right=temp;
        }
        public void Pick(bool left,int index)
        {
            if (index<0 || index>=Count || Received) return;
            if (left && index!=Right) Left=index;
            if (!left && index!=Left) Right=index;
        }
        public void Inspect(Track track)
        {
            if ((uint)track < ClipPair.Tracks.Length) Lane=track;
        }
    }
}
