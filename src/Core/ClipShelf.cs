using System;
using System.Collections.Generic;
using System.Linq;

namespace LastBlip
{
    // An explicit bookmark outlives a changing minute. Only reconstructed,
    // independent LB1 views reach this collection. It cannot retain a live
    // Frame, an app's label, a file path or intervals between captures.
    internal sealed class ClipShelf
    {
        private readonly List<Slice> items=new List<Slice>();
        public int Count { get { return items.Count; } }
        public bool Full { get { return Count>=Spacing.MaxClips; } }
        public Slice this[int i] { get { return items[i]; } }

        public Slice Add(Slice source)
        {
            if (source==null || Full) return null;
            Slice clip;
            if (!Slice.TryRead(source.WithSpacing(null).Code,out clip)) return null;
            items.Add(clip);
            return clip;
        }

        public void Clear() { items.Clear(); }
        public bool Remove(Slice entry) { return items.Remove(entry); }

        public static bool Match(Slice first, Slice other)
        {
            if (first==null || other==null || first.Demo!=other.Demo) return false;
            char type=ClipPair.Infer(first);
            return type!='?' && type==ClipPair.Infer(other);
        }

        public Slice[] Related(Slice current)
        {
            return items.Where(entry => entry==current || Match(current,entry)).ToArray();
        }

        // Respect shelf order, even if the boxes were checked in a different
        // order. A removed or external entry cannot sneak into a comparison.
        public bool Review(ICollection<Slice> marked, out ClipPair pair, out ReportSet group)
        {
            pair=null;
            group=null;
            if (marked==null || marked.Count<2 || marked.Count>Count) return false;
            var kept=items.Where(marked.Contains).ToArray();
            if (kept.Length!=marked.Count) return false;
            string codes=string.Join("\n",kept.Select(s=>s.Code));
            return kept.Length==2 ? ClipPair.TryPaste(codes,out pair) : ReportSet.TryPaste(codes,out group);
        }
    }

    internal sealed partial class Words
    {
        public string ShelfLabel(Slice slice)
        {
            char type=ClipPair.Infer(slice);
            if (type=='?') return IntervalLabel(slice.Center.Kind);
            return TriggerLabel(slice.Center.Kind,type=='D');
        }
    }
}
