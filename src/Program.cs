using System;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Threading;

[assembly: AssemblyTitle("LastBlip")]
[assembly: AssemblyDescription("Catch and compare short Windows focus, playback and USB changes locally")]
[assembly: AssemblyProduct("LastBlip")]
[assembly: AssemblyCompany("LastBlip contributors")]
[assembly: AssemblyCopyright("Copyright 2026 LastBlip contributors")]
[assembly: AssemblyVersion("0.9.0.0")]
[assembly: AssemblyFileVersion("0.9.0.0")]
[assembly: ComVisible(false)]
[assembly: DefaultDllImportSearchPaths(DllImportSearchPath.System32)]

namespace LastBlip
{
    internal static class Program
    {
        // Dropping a report on the executable must never start sensors or
        // switch another instance from paused to live. Unsupported arguments
        // take the same read-only startup path and show import guidance.
        internal static string[] ReaderArgs(string[] args)
        {
            var paths = args.Where(a => a != "--reader" && a != "--demo" &&
                a != "--en" && a != "--zh").ToArray();
            return args.Contains("--reader") || paths.Length > 0 ? paths : null;
        }

        [STAThread]
        public static int Main(string[] args)
        {
            // No reason to keep a GPU context in a background troubleshooting tool.
            System.Windows.Media.RenderOptions.ProcessRenderMode = System.Windows.Interop.RenderMode.SoftwareOnly;
            string[] files = ReaderArgs(args);
            bool demo = args.Contains("--demo") && files == null;
            bool zh = args.Contains("--zh") || (!args.Contains("--en") &&
                CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "zh");
            bool first;
            // Reopening the executable brings back a hidden tray window in this session.
            using (var reveal = new EventWaitHandle(false, EventResetMode.AutoReset,
                demo || files != null ? null : @"Local\LastBlip.Reveal.v1", out first))
            {
                if (!demo && files == null && !first) { reveal.Set(); return 0; }
                var app = new Application { ShutdownMode = ShutdownMode.OnMainWindowClose };
                var shell = new DesktopWindow(demo, zh, files);
                var wait = ThreadPool.RegisterWaitForSingleObject(reveal, delegate
                {
                    if (!shell.Dispatcher.HasShutdownStarted)
                        shell.Dispatcher.BeginInvoke(new Action(shell.Reveal));
                }, null, Timeout.Infinite, false);
                try { return app.Run(shell); }
                finally { wait.Unregister(null); }
            }
        }
    }
}
