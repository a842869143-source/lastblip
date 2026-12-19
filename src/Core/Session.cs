using System;

namespace LastBlip
{
    // There is exactly one live buffer and at most one retained local pin.
    // Demo/received frames are separate views and never enter the live buffer.
    internal sealed class Session
    {
        private readonly Trail live = new Trail();
        private Frame pin, demo;
        private PointEvent pinChoice, previewChoice;
        private Slice replay;
        public bool Running { get; private set; }
        public Track? Filter { get; private set; }
        public bool Synthetic { get { return demo != null || (replay != null && replay.Demo); } }
        public bool Preview { get { return demo != null || replay != null; } }
        public bool HasPin { get { return pin != null; } }
        public Mode Mode
        {
            get
            {
                if (replay != null) return Mode.Replay;
                if (demo != null) return Mode.Demo;
                if (pin != null) return Mode.Pinned;
                return Running ? Mode.Live : Mode.Paused;
            }
        }

        public void Reset(bool start)
        {
            Running = start;
            live.Clear();
            Unpin();
        }
        public void Add(PointEvent e, long now) { if (Running) live.Add(e, now); }
        public void Prune(long now) { live.Prune(now); }

        public void Pin(long now)
        {
            if (!Running) return;
            ClosePreview();
            pin = live.Read(now);
            pinChoice = pin.Suggest(null);
        }
        public void Unpin()
        {
            ClosePreview();
            pin = null;
            pinChoice = null;
        }
        public void ClosePreview()
        {
            Filter = null;
            previewChoice = null;
            demo = null;
            replay = null;
        }
        public void ShowDemo()
        {
            ClosePreview();
            demo = Demo.Example();
            previewChoice = demo.Suggest(null);
        }
        public void Open(Slice slice)
        {
            ClosePreview();
            replay = slice;
            previewChoice = slice.Center;
        }

        public void FilterBy(Track? track)
        {
            Filter = track;
            if (Preview) previewChoice = null;
            else pinChoice = null;
        }
        public Frame View(long now)
        {
            if (replay != null) return replay.View;
            return demo ?? pin ?? live.Read(now);
        }
        public PointEvent Selection(Frame frame)
        {
            var selected = Preview ? previewChoice : pinChoice;
            if (selected != null && (!Filter.HasValue || selected.Lane == Filter)) return selected;
            if (replay != null && !Filter.HasValue) return replay.Center;
            return frame.Suggest(Filter);
        }
        public void Choose(Frame visible, PointEvent selected)
        {
            if (selected == null || Array.IndexOf(visible.Events, selected) < 0 || Mode == Mode.Paused) return;
            if (Filter.HasValue && Filter != selected.Lane) Filter = null;
            if (Preview) previewChoice = selected;
            else { pin = visible; pinChoice = selected; }
        }
    }
}
