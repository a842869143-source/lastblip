using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;

namespace LastBlip.Audio
{
    internal enum AudioState { Starting, Available, Partial, NoOutput, Offline }

    [ComVisible(true), ClassInterface(ClassInterfaceType.None)]
    public sealed class Arrival : ISessionNotice
    {
        // Do not hold a borrowed pointer or perform COM calls inside the callback.
        private int dirty;
        internal readonly AutoResetEvent Wake = new AutoResetEvent(false);
#if LASTBLIP_TEST
        internal int Notifications;
#endif
        public int OnSessionCreated(IntPtr borrowed)
        {
#if LASTBLIP_TEST
            Interlocked.Increment(ref Notifications);
#endif
            Interlocked.Exchange(ref dirty, 1);
            try { Wake.Set(); } catch (ObjectDisposedException) { }
            return 0;
        }
        internal bool Drain() { return Interlocked.Exchange(ref dirty, 0) != 0; }
    }

    internal sealed class AudioWorker : IDisposable
    {
        private sealed class Stream
        {
            internal IControl Control;
            internal IMeter Meter;
            internal uint Pid;
            internal bool SystemSound, Shared;
            internal PeakGate Gate;
        }

        [DllImport("ole32.dll")] private static extern int PropVariantClear(ref Variant value);
        private const int NoEndpoint = unchecked((int)0x80070490);
        private readonly Action<PointEvent> send;
        private readonly ManualResetEvent stop = new ManualResetEvent(false);
        private readonly Thread thread;
        private readonly Arrival arrival = new Arrival();
        private readonly List<Stream> streams = new List<Stream>();
        private Dictionary<string, PeakGate> gates = new Dictionary<string, PeakGate>();
        private IDevices devices;
        private IManager manager;
        private bool hasBaseline, subscribed;
        private string routeId;
        private Subject route;
        private long nextRoute, nextScan;
        public volatile AudioState State;
        public volatile int SessionCount;
        public volatile int Scans;
        public volatile int Samples;
#if LASTBLIP_TEST
        private readonly uint self = (uint)System.Diagnostics.Process.GetCurrentProcess().Id;
        public volatile int SelfSamples;
        public volatile int SelfPeaks;
        public long FirstSample;
        public int Notifications { get { return arrival.Notifications; } }
#endif

        public AudioWorker(Action<PointEvent> send)
        {
            this.send = send;
            thread = new Thread(Loop) { IsBackground = true, Name = "LastBlip playback meters" };
            thread.SetApartmentState(ApartmentState.MTA);
            thread.Start();
        }

        private static void Release(object obj)
        {
            if (obj != null && Marshal.IsComObject(obj))
                try { Marshal.ReleaseComObject(obj); } catch (InvalidComObjectException) { }
        }

        private static string FriendlyName(IDevice device)
        {
            IStore store = null;
            try
            {
                if (device.OpenPropertyStore(0, out store) != 0) return "";
                var key = new PropertyKey("a45c254e-df1c-4efd-8020-67d146a850e0", 14);
                Variant v;
                if (store.GetValue(ref key, out v) != 0) return "";
                try { return v.Type == 31 ? Names.Clean(Marshal.PtrToStringUni(v.Text)) : ""; }
                finally { PropVariantClear(ref v); }
            }
            finally { Release(store); }
        }

        private void ReadOutput(long now)
        {
            IDevice device = null;
            try
            {
                if (devices == null) devices = (IDevices)new EnumeratorClass();
                int hr = devices.GetDefaultAudioEndpoint(0 /* render */, 1 /* multimedia */, out device);
                if (hr != 0 && hr != NoEndpoint) Marshal.ThrowExceptionForHR(hr);
                string id = null;
                if (device != null) Marshal.ThrowExceptionForHR(device.GetId(out id));
                if (!hasBaseline || id != routeId)
                {
                    var next = id == null ? null : new Subject("out" + id.GetHashCode(), FriendlyName(device));
                    if (hasBaseline) send(new PointEvent(now, Kind.Output, next, route));
                    hasBaseline = true;
                    route = next;
                    routeId = id;
                    Disconnect();
                }
                if (device == null) { State = AudioState.NoOutput; return; }
                if (manager != null) return;
                Guid iid = typeof(IManager).GUID;
                object value;
                if (device.Activate(ref iid, 23, IntPtr.Zero, out value) != 0)
                {
                    State = AudioState.Partial;
                    return;
                }
                manager = (IManager)value;
                subscribed = manager.RegisterSessionNotification(arrival) == 0;
                nextScan = 0;
            }
            finally { Release(device); }
        }

        private void DropStreams()
        {
            foreach (var stream in streams) Release(stream.Control);
            streams.Clear();
            SessionCount = 0;
        }

        private void Disconnect()
        {
            DropStreams();
            gates.Clear();
            if (subscribed && manager != null)
                try { manager.UnregisterSessionNotification(arrival); } catch (COMException) { }
            subscribed = false;
            Release(manager);
            manager = null;
        }

        private void Scan()
        {
            ISessions list = null;
            try
            {
                Marshal.ThrowExceptionForHR(manager.GetSessionEnumerator(out list));
                int count;
                Marshal.ThrowExceptionForHR(list.GetCount(out count));
                DropStreams();
                var next = new Dictionary<string, PeakGate>();
                bool partial = !subscribed || count > 128;
                for (int i = 0; i < Math.Min(128, count); ++i)
                {
                    IControl control;
                    if (list.GetSession(i, out control) != 0) { partial = true; continue; }
                    try
                    {
                        var info = control as IControl2;
                        var meter = control as IMeter;
                        int state;
                        if (control.GetState(out state) != 0 || state == 2) continue;
                        if (info == null || meter == null) { partial = true; continue; }
                        uint pid;
                        int result = info.GetProcessId(out pid);
                        bool system = info.IsSystemSoundsSession() == 0;
                        if (result < 0 && !system) { partial = true; continue; }
                        bool shared = !system && (result != 0 || pid == 0);
                        string key = system ? "sys" : shared ? "shared" : "p" + pid;
                        PeakGate gate;
                        if (!next.TryGetValue(key, out gate) && !gates.TryGetValue(key, out gate)) gate = new PeakGate();
                        next[key] = gate;
                        streams.Add(new Stream { Control = control, Meter = meter, Gate = gate, Pid = pid,
                            SystemSound = system, Shared = shared });
                        control = null; // the stream owns this COM reference now
                    }
                    finally { Release(control); }
                }
                gates = next;
                SessionCount = streams.Count;
                State = partial ? AudioState.Partial : AudioState.Available;
                Scans++;
            }
            finally { Release(list); }
        }

        private void Sample()
        {
            foreach (var stream in streams)
            {
                float level;
                int state;
                if (stream.Control.GetState(out state) != 0 || state != 1) continue;
                if (stream.Meter.GetPeakValue(out level) != 0) { State = AudioState.Partial; continue; }
                Samples++;
#if LASTBLIP_TEST
                if (stream.Pid == self)
                {
                    if (SelfSamples == 0) FirstSample = Clock.Now;
                    SelfSamples++;
                    if (level >= PeakGate.Threshold) SelfPeaks++;
                }
#endif
                long now = Clock.Now;
                if (!stream.Gate.Observe(now, level)) continue;
                Subject subject = stream.SystemSound ? new Subject("sys", "") :
                    stream.Shared ? new Subject("shared", "") : Names.App(stream.Pid);
                send(new PointEvent(now, Kind.Peak, subject));
            }
        }

        private void Loop()
        {
            var signals = new WaitHandle[] { stop, arrival.Wake };
            try
            {
                do
                {
                    try
                    {
                        long now = Clock.Now;
                        if (now >= nextRoute)
                        {
                            nextRoute = now + 400;
                            ReadOutput(now);
                        }
                        if (manager == null) continue;
                        bool newSession = arrival.Drain();
                        if (newSession || now >= nextScan)
                        {
                            Scan();
                            // A callback can precede publication in the session list.
                            // Scan again shortly after the first, then return to housekeeping.
                            nextScan = now + (newSession ? 120 : subscribed ? 2000 : 350);
                        }
                        Sample();
                    }
                    catch (Exception)
                    {
                        // Audio services can disappear during sleep, device removal or a restart.
                        State = AudioState.Offline;
                        Disconnect();
                        Release(devices);
                        devices = null;
                        hasBaseline = false;
                        nextRoute = 0;
                        if (stop.WaitOne(1500)) break;
                    }
                } while (WaitHandle.WaitAny(signals, manager == null ? 200 : 30) != 0);
            }
            finally
            {
                Disconnect();
                Release(devices);
            }
        }

        public void Dispose()
        {
            stop.Set();
            if (thread.Join(500))
            {
                arrival.Wake.Dispose();
                stop.Dispose();
            }
        }
    }
}
