namespace LastBlip
{
    internal static class Demo
    {
        // A time-compressed, synthetic hour using the same classifier as live watches.
        public static Watch Patterns(Triggers options = Triggers.Focus | Triggers.Disconnect | Triggers.Sound,
                                     bool named = false)
        {
            var watch = new Watch();
            watch.Start(0, options, named ? "OrbitRacer.exe" : null);
            var game = new Subject("p1", "OrbitRacer.exe");
            var player = new Subject("p2", "ChatDesk.exe");
            var usb = new Subject("u1", "USB Headset");
            var speakers = new Subject("o1", "Speakers");
            var headset = new Subject("o2", "USB Headset");
            var events = new System.Collections.Generic.List<PointEvent>();
            long[] instants = { 45000, 645000, 1244000, 1845000 };
            int[] durations = { 380, 510, 340, 420 };
            // The fourth clip deliberately has no nearby output switch. These
            // changes alternate with the three USB disconnects below.
            int[] offsets = { -720, -280, 460 };
            for (int i = 0; i < instants.Length; ++i)
            {
                var helper = new Subject("helper" + i, "UpdateHelper.exe");
                events.Add(new PointEvent(instants[i] - durations[i], Kind.Focus, helper, game));
                events.Add(new PointEvent(instants[i], Kind.Focus, game, helper));
                if (i < offsets.Length)
                    events.Add(new PointEvent(instants[i] + offsets[i], Kind.Output, headset, speakers));
            }
            foreach (int t in new[] { 280000, 972000, 1475000 })
            {
                events.Add(new PointEvent(t, Kind.UsbOut, usb));
                events.Add(new PointEvent(t+360, Kind.Output, speakers, headset));
                events.Add(new PointEvent(t+1450, Kind.UsbIn, usb));
            }
            foreach (int t in new[] { 113000, 151000, 233000, 377000 })
                events.Add(new PointEvent(t, Kind.Peak, player));
            events.Sort((x,y) => x.At.CompareTo(y.At));
            foreach (var e in events)
            {
                watch.Tick(e.At);
                watch.Add(e, e.At);
            }
            watch.Stop(1920000);
            return watch;
        }

        // Deliberately fictional app names, no samples from a real desktop.
        public static Frame Example()
        {
            var game = new Subject("p1", "OrbitRacer.exe");
            var helper = new Subject("p2", "Overlay.exe");
            var chat = new Subject("p3", "VoiceChat.exe");
            var usb = new Subject("u1", "USB Headset");
            var speakers = new Subject("o1", "Speakers");
            var headset = new Subject("o2", "USB Headset");
            var sys = new Subject("sys", "System Sounds");
            return new Frame(60000, new [] {
                new PointEvent(3300, Kind.Focus, chat),
                new PointEvent(8100, Kind.UsbIn, usb),
                new PointEvent(8470, Kind.Output, headset, speakers),
                new PointEvent(8780, Kind.Peak, sys),
                new PointEvent(13600, Kind.Focus, game, chat),
                new PointEvent(15100, Kind.Peak, game),
                new PointEvent(23000, Kind.Focus, helper, game),
                new PointEvent(23560, Kind.Focus, game, helper),
                new PointEvent(32600, Kind.Peak, chat),
                new PointEvent(36720, Kind.Peak, chat),
                new PointEvent(43500, Kind.Focus, helper, game),
                new PointEvent(44020, Kind.Focus, game, helper),
                new PointEvent(48740, Kind.Peak, game),
                new PointEvent(54300, Kind.UsbOut, usb),
                new PointEvent(54660, Kind.Output, speakers, headset),
                new PointEvent(54880, Kind.Peak, sys),
                new PointEvent(55200, Kind.Focus, helper, game),
                new PointEvent(55620, Kind.Focus, game, helper)
            });
        }
    }
}
