using System;

namespace LastBlip
{
    // A view predicate, never a new Frame. Removing intermediate focus events
    // before classification could turn an unrelated transition into a return.
    internal sealed class EventSearch
    {
        private static readonly Words English = new Words(false), Chinese = new Words(true);
        public static readonly EventSearch Empty = new EventSearch("", false);
        public readonly string Text;
        private readonly string term;
        private readonly bool replay;
        public bool Active { get { return term.Length != 0; } }

        public EventSearch(string text, bool masked)
        {
            Text = text ?? "";
            term = Text.Trim();
            replay = masked;
        }
        private bool Contains(string value)
        {
            return value != null && value.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0;
        }
        public bool MatchesForeground(Subject subject)
        {
            return !Active || (!replay && subject!=null && Contains(subject.Label)) ||
                Contains(English.Actor(subject,Track.Focus,replay)) || Contains(Chinese.Actor(subject,Track.Focus,replay)) ||
                Contains(English.Lane(Track.Focus)) || Contains(Chinese.Lane(Track.Focus));
        }
        public bool Matches(PointEvent e)
        {
            // Never search device IDs or process keys. A replay only has aliases.
            return !Active ||
                (!replay && ((e.To != null && Contains(e.To.Label)) || (e.From != null && Contains(e.From.Label)))) ||
                Contains(English.Flow(e, replay)) || Contains(Chinese.Flow(e, replay)) ||
                Contains(English.Lane(e.Lane)) || Contains(Chinese.Lane(e.Lane));
        }
    }
}
