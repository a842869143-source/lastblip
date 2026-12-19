using System;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;

namespace LastBlip
{
    internal static class Clock
    {
        [DllImport("kernel32.dll")] private static extern ulong GetTickCount64();
        public static long Now { get { return (long)GetTickCount64(); } }
        // WinEvent time is the low 32 bits of system uptime. Preserve short trips
        // through a busy UI thread, including across a 49.7-day wrap.
        public static long EventTime(long now, uint tick) { return now - unchecked((uint)now - tick); }
    }

    internal static class Names
    {
        [DllImport("kernel32.dll")] private static extern IntPtr OpenProcess(uint access, bool inherit, uint pid);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        private static extern bool QueryFullProcessImageName(IntPtr process, int flags, StringBuilder path, ref int size);
        [DllImport("kernel32.dll")] private static extern bool CloseHandle(IntPtr handle);

        public static string Clean(string name)
        {
            if (name == null) return "";
            var safe = new StringBuilder();
            foreach (char c in name)
            {
                var category = char.GetUnicodeCategory(c);
                if (char.IsControl(c) || char.IsSurrogate(c) || category == UnicodeCategory.Format ||
                    category == UnicodeCategory.LineSeparator || category == UnicodeCategory.ParagraphSeparator) continue;
                safe.Append(c);
                if (safe.Length == 64) break;
            }
            return safe.ToString().Trim();
        }

        public static Subject App(uint pid)
        {
            string label = "";
            IntPtr process = OpenProcess(0x1000 /* PROCESS_QUERY_LIMITED_INFORMATION */, false, pid);
            if (process != IntPtr.Zero)
            {
                try
                {
                    int size = 2048;
                    var image = new StringBuilder(size);
                    if (QueryFullProcessImageName(process, 0, image, ref size))
                    {
                        string path = image.ToString();
                        label = Clean(path.Substring(path.LastIndexOf('\\') + 1));
                    }
                }
                finally { CloseHandle(process); }
            }
            return new Subject("p" + pid, label);
        }
    }

    internal sealed class Foreground : IDisposable
    {
        private delegate void WinEvent(IntPtr hook, uint type, IntPtr hwnd, int obj, int child, uint thread, uint time);
        [DllImport("user32.dll")] private static extern IntPtr SetWinEventHook(
            uint from, uint to, IntPtr module, WinEvent callback, uint pid, uint tid, uint flags);
        [DllImport("user32.dll")] private static extern bool UnhookWinEvent(IntPtr hook);
        [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr hwnd, out uint pid);
        [DllImport("user32.dll")] private static extern IntPtr GetForegroundWindow();
        private const uint ForegroundChanged = 0x0003;
        private readonly uint owner = (uint)Process.GetCurrentProcess().Id;
        private readonly FocusChanges changes = new FocusChanges();
        private readonly WinEvent handler;
        private readonly Action<PointEvent> send;
        private IntPtr handle;
        private long began;
        public bool Available { get { return handle != IntPtr.Zero; } }

        public Foreground(Action<PointEvent> send)
        {
            this.send = send;
            handler = Changed;
            began = Clock.Now;
            // Out-of-context, foreground events only. See self as a gap, never as a row.
            handle = SetWinEventHook(ForegroundChanged, ForegroundChanged, IntPtr.Zero, handler, 0, 0, 0);
            if (Available) changes.Observe(began, SubjectOf(GetForegroundWindow()));
        }
        private Subject SubjectOf(IntPtr hwnd)
        {
            uint pid;
            if (hwnd == IntPtr.Zero || GetWindowThreadProcessId(hwnd, out pid) == 0 ||
                pid == 0 || pid == owner) return null;
            return Names.App(pid);
        }
        private void Changed(IntPtr hook, uint type, IntPtr hwnd, int obj, int child, uint thread, uint time)
        {
            if (hook != handle || !Available) return;
            try
            {
                long at = Clock.EventTime(Clock.Now, time);
                if (at < began) return;
                var e = changes.Observe(at, SubjectOf(hwnd));
                if (e != null) send(e);
            }
            catch (Exception) { changes.Reset(); } // The window can already have exited.
        }
        public void Dispose()
        {
            if (Available) UnhookWinEvent(handle);
            handle = IntPtr.Zero;
            changes.Reset();
            GC.KeepAlive(handler);
        }
    }

    internal static class Shortcut
    {
        public const int Id = 0x4271, Message = 0x0312;
        [DllImport("user32.dll")] private static extern bool RegisterHotKey(IntPtr hwnd, int id, uint modifiers, uint vk);
        [DllImport("user32.dll")] private static extern bool UnregisterHotKey(IntPtr hwnd, int id);
        public static bool Bind(IntPtr hwnd)
        {
            // Ctrl + Shift + F8. A single registered chord, no keyboard hook.
            return RegisterHotKey(hwnd, Id, 0x4006, 0x77);
        }
        public static void Release(IntPtr hwnd) { UnregisterHotKey(hwnd, Id); }
    }
}
