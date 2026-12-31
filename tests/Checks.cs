using System;

namespace LastBlip
{
    internal static partial class Checks
    {
        private static int total;
        private static void Check(bool yes, string name)
        {
            if (!yes) throw new Exception("Failed: " + name);
            total++;
        }

        [STAThread]
        public static int Main(string[] args)
        {
            try
            {
                if (Array.IndexOf(args, "--probe") >= 0) return Probe.Run();
                if (Array.IndexOf(args, "--tour") >= 0) { Showcase.Tour(); return 0; }
                CoreChecks();
                TapeChecks();
                SessionChecks();
                ExportChecks();
                Cases();
                WatchChecks();
                SearchChecks();
                CompareChecks();
                BriefChecks();
                PairChecks();
                GuideChecks();
                QuickActionsChecks();
                GroupChecks();
                FileChecks();
                IntervalChecks();
                ReportSetChecks();
                ShelfChecks();
                if (Array.IndexOf(args, "--render") >= 0) Render();
                Console.WriteLine("PASS: {0} assertions", total);
                return 0;
            }
            catch (Exception ex) { Console.Error.WriteLine(ex); return 1; }
        }

        private static void CoreChecks()
        {
            var demo = Demo.Example();
            var selected = demo.Suggest(null);
            var trip = demo.ReturnAt(selected);
            Check(trip != null && trip.Duration == 420, "trip");
            Check(demo.Repeats(trip) == 3, "three returns");
            var sample = Slice.Create(demo, selected, true);
            Console.WriteLine("Synthetic: " + sample.Code);
            Check(sample.View.Events.Length == 5 && sample.Demo, "small vignette");
            Check(sample.View.ReturnAt(sample.Center).Duration == 420, "alias matching");
            Check(Clock.EventTime(4294967300L, 4294967294u) == 4294967294L, "32-bit wrap");
            var usb = UsbWatcher.Describe(@"\\?\USB#VID_12AB&PID_20F9#DoNotCopy#{dummy}", false);
            Check(usb.Label == "12AB:20F9" && !usb.Key.Contains("DoNotCopy"), "drop serial");
        }
    }
}
