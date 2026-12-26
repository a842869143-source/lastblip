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
[assembly: AssemblyVersion("0.3.0.0")]
[assembly: AssemblyFileVersion("0.3.0.0")]
[assembly: ComVisible(false)]
[assembly: DefaultDllImportSearchPaths(DllImportSearchPath.System32)]

namespace LastBlip
{
    internal static class Program
    {
        [STAThread]
        public static int Main(string[] args)
        {
            // No reason to keep a GPU context in a background troubleshooting tool.
            System.Windows.Media.RenderOptions.ProcessRenderMode = System.Windows.Interop.RenderMode.SoftwareOnly;
            bool demo = args.Contains("--demo");
            bool zh = args.Contains("--zh") || (!args.Contains("--en") &&
                CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "zh");
            bool first;
            // Reopening the executable brings back a hidden tray window in this session.
            using (var reveal = new EventWaitHandle(false, EventResetMode.AutoReset,
                demo ? null : @"Local\LastBlip.Reveal.v1", out first))
            {
                if (!demo && !first) { reveal.Set(); return 0; }
                var app = new Application { ShutdownMode = ShutdownMode.OnMainWindowClose };
                var shell = new DesktopWindow(demo, zh);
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
