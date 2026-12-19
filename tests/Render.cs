using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace LastBlip
{
    internal static partial class Checks
    {
        private static void Render()
        {
            Directory.CreateDirectory("build/previews");
            foreach (bool zh in new [] {false, true})
            {
                var demo = Demo.Example();
                var w = new Words(zh);
                string suffix = zh ? "zh" : "en";
                var selected = demo.Suggest(null);
                var slice = Slice.Create(demo, selected, true);
                File.WriteAllBytes("build/previews/share-" + suffix + ".png", Art.Encode(ShareCard.ImageOf(slice, w)));
                var app = new Dashboard();
                app.Show(w, demo, selected, null, Mode.Demo, false, false,
                    w.T("Fictional events   ·   Sensors off", "示例数据   ·   未开启观察"), true);
                Save("demo-" + suffix, app.Root, Dashboard.Width, Dashboard.Height);
                Check(app.Log.Items.Count == 18, "demo list items");
                app.Show(w, demo, demo.Last(Track.Output), Track.Output, Mode.Demo, false, false,
                    w.T("Fictional events   ·   Sensors off", "示例数据   ·   未开启观察"), true);
                Save("output-" + suffix, app.Root, Dashboard.Width, Dashboard.Height);
                Check(app.Log.Items.Count == 2, "output filter");
                app.Show(w, slice.View, slice.Center, null, Mode.Replay, false, false,
                    w.T("Sensors off   ·   Memory only", "未开启观察   ·   仅在内存中保留"), true);
                Save("replay-" + suffix, app.Root, Dashboard.Width, Dashboard.Height);
                Check(app.Log.Items.Count == 5, "shared row count");
                foreach (var row in app.Log.Items)
                    Check(!row.ToString().Contains("Orbit") && !row.ToString().Contains("Headset"), "masked UI");
                app.Show(w, new Frame(0, new PointEvent[0]), null, null, Mode.Live, true, true,
                    w.T("4 tracks active   ·   Memory only", "4 条轨道可用   ·   仅在内存中保留"), false);
                Save("empty-" + suffix, app.Root, Dashboard.Width, Dashboard.Height);
                Showcase.Render(w, suffix);
            }
        }
        private static void Save(string name, FrameworkElement view, int width, int height)
        {
            File.WriteAllBytes("build/previews/" + name + ".png", Art.Encode(Art.Render(view, width, height, 1)));
        }
    }
}
