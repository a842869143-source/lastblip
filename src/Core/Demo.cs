namespace LastBlip
{
    internal static class Demo
    {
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
