using System;
using System.Threading;
using System.Windows.Threading;
using LastBlip.Audio;

namespace LastBlip
{
    // Explicitly opt in with -Probe. Never print local names or hardware details.
    internal static class Probe
    {
        internal static int Run()
        {
            int count = 0;
            Action<PointEvent> accept = e => Interlocked.Increment(ref count);
            using (var focus = new Foreground(accept))
            using (var usb = new UsbWatcher(accept))
            using (var audio = new AudioWorker(accept))
            using (var silence = new Silence())
            {
                var pump = new DispatcherFrame();
                long at = 0;
                var play = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(750) };
                play.Tick += delegate
                {
                    play.Stop();
                    if (audio.State != AudioState.NoOutput) silence.Start();
                    at = Clock.Now;
                };
                play.Start();
                var stop = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(4700) };
                stop.Tick += delegate { pump.Continue = false; };
                stop.Start();
                Dispatcher.PushFrame(pump);
                stop.Stop();
                Console.WriteLine("Silent playback meter reads={0}, threshold crossings={1}", audio.SelfSamples, audio.SelfPeaks);
                Console.WriteLine("New session notifications={0}, first active read after {1} ms",
                    audio.Notifications, audio.FirstSample > 0 ? (audio.FirstSample - at) : -1);
                Console.WriteLine("Foreground={0} USB={1} Audio={2} scans={3} meters={4} samples={5} events={6}",
                    focus.Available, usb.Available, audio.State, audio.Scans, audio.SessionCount, audio.Samples, count);
                return focus.Available && usb.Available && (audio.State == AudioState.NoOutput ||
                    (audio.Scans >= 2 && audio.SelfSamples > 0 && audio.SelfPeaks == 0)) ? 0 : 1;
            }
        }
    }
}
