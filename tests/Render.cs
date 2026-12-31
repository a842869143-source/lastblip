using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Automation;

namespace LastBlip
{
    internal static partial class Checks
    {
        private static void PresetViews(Dashboard app, Words w, Watch watch, string suffix)
        {
            var panel = app.Repeats;
            foreach (var p in new [] {Preset.Game, Preset.Chime, Preset.Usb, Preset.Headset})
            {
                var b=panel.B(p.ToString());
                b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                app.Root.UpdateLayout();
                Check(panel.Options==Presets.Options(p) && panel.FocusSource==null &&
                    !watch.HasSession && !watch.Active && panel.Selected()==null, "preset only edits the form");
                Check(AutomationProperties.GetItemStatus(b)==w.T("Selected","已选中") &&
                    panel.B("Examples").IsEnabled && panel.B("Start").IsEnabled, "preset announces selection");
                if (p==Preset.Game || p==Preset.Headset)
                    Save("preset-"+p.ToString().ToLowerInvariant()+"-"+suffix,app.Root,Dashboard.Width,Dashboard.Height);
                var fake=Demo.Patterns(panel.Options);
                app.Navigate(fake,true,true,false,0);
                Check(panel.Selected().Demo && panel.Selected().Center.Kind==Presets.Example(Presets.Options(p)),
                    "selected preset opens the right synthetic event");
                app.Navigate(watch,true,false,true,0);
                Check(panel.Options==Presets.Options(p) && !watch.Active,"preview cannot start capture");
            }
            app.SetTheme(true);
            app.Navigate(watch,true,false,true,0);
            Save("preset-night-"+suffix,app.Root,Dashboard.Width,Dashboard.Height);
            app.SetTheme(false);
            app.Navigate(watch,true,false,true,0);
            panel.ApplyPreset(Preset.Game);
            var cb = Child<CheckBox>(app.Root);
            Check(cb!=null && cb.IsChecked==true,"focus enabled");
            cb.IsChecked=false;
            Check(panel.Options==Triggers.None && !panel.B("Start").IsEnabled &&
                !panel.B("Examples").IsEnabled, "empty custom trigger disables capture and preview");
            panel.ApplyPreset(Preset.General);
            Check(panel.Options==Triggers.Usual,"reset general trigger mask");
        }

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
                NewViews(w,demo,selected,suffix);
                File.WriteAllBytes("build/previews/share-" + suffix + ".png", Art.Encode(ShareCard.ImageOf(slice, w)));
                var app = new Dashboard();
                app.Show(w, demo, selected, null, Mode.Demo, false, false,
                    w.T("Fictional events   ·   Sensors off", "示例数据   ·   未开启观察"), true);
                Save("demo-" + suffix, app.Root, Dashboard.Width, Dashboard.Height);
                Check(app.Log.Items.Count == 18, "demo list items");
                Check(app.Get<TextBlock>("Observation").Text.Contains("740") &&
                    app.Get<TextBlock>("Observation").Text.Contains("420–560"),"summary on launch");
                app.B("EvidenceTab").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Save("evidence-"+suffix,app.Root,Dashboard.Width,Dashboard.Height);
                Check(app.Get<StackPanel>("Near").Children.Count==5 &&
                    app.Get<StackPanel>("Reading").Visibility==Visibility.Collapsed,"evidence includes selection");
                app.B("AutoBrief").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                app.Show(w, demo, demo.Last(Track.Output), Track.Output, Mode.Demo, false, false,
                    w.T("Fictional events   ·   Sensors off", "示例数据   ·   未开启观察"), true);
                Save("output-" + suffix, app.Root, Dashboard.Width, Dashboard.Height);
                Check(app.Log.Items.Count == 2, "output filter");
                Check(app.Get<TextBlock>("Observation").Text.Contains("360"),"hidden tracks still inform the brief");
                app.Show(w, slice.View, slice.Center, null, Mode.Replay, false, false,
                    w.T("Sensors off   ·   Memory only", "未开启观察   ·   仅在内存中保留"), true);
                Save("replay-" + suffix, app.Root, Dashboard.Width, Dashboard.Height);
                Check(app.Log.Items.Count == 5, "shared row count");
                Check(!app.Get<TextBlock>("Observation").Text.Contains("560"),"replay does not retain local brief");
                foreach (var row in app.Log.Items)
                    Check(!row.ToString().Contains("Orbit") && !row.ToString().Contains("Headset"), "masked UI");
                app.Show(w, new Frame(0, new PointEvent[0]), null, null, Mode.Live, true, true,
                    w.T("4 tracks active   ·   Memory only", "4 条轨道可用   ·   仅在内存中保留"), false);
                Save("empty-" + suffix, app.Root, Dashboard.Width, Dashboard.Height);
                var watch = new Watch();
                app.Repeats.RecentApps = delegate { return new[] { "OrbitRacer.exe", "Other.exe" }; };
                app.Navigate(watch, true, false, true, 0);
                Save("watch-" + suffix, app.Root, Dashboard.Width, Dashboard.Height);
                Save("watch-compact-" + suffix, app.Root, Dashboard.MinWidth, Dashboard.MinHeight);
                PresetViews(app,w,watch,suffix);
                var menu = FindCombo(app.Root);
                app.Repeats.FillSources(true);
                Check(menu != null && menu.Items.Count == 3, "two observed apps and quick mode");
                menu.SelectedIndex = 1;
                app.Repeats.FillSources(false);
                Check(menu.Items.Count == 2 && app.Repeats.FocusSource == "OrbitRacer.exe", "retain selected target only");
                Save("target-" + suffix, app.Root, Dashboard.Width, Dashboard.Height);
                Check(menu.SelectionBoxItem is string && ((string)menu.SelectionBoxItem).Contains("OrbitRacer.exe"),
                    "selected name remains visible with list closed");
                app.Repeats.ApplyPreset(Preset.Game);
                Check(app.Repeats.FocusSource==null && app.Repeats.Options==Triggers.Focus,"preset drops named target");
                app.Repeats.FillSources(true);
                menu.SelectedIndex=1;
                watch.Clear();
                app.Navigate(watch,true,false,true,0);
                Check(app.Repeats.FocusSource == null && menu.Items.Count == 1, "cleared picker forgets app");
                watch.Start(0,Triggers.All);
                app.Navigate(watch,true,false,true,42000);
                Save("waiting-" + suffix, app.Root, Dashboard.Width, Dashboard.Height);
                var samples = Demo.Patterns();
                app.Show(w, demo, selected, null, Mode.Demo, false, false,
                    w.T("Fictional events   ·   Sensors off", "示例数据   ·   未开启观察"), true, null,samples,true);
                Save("repeats-" + suffix, app.Root, Dashboard.Width, Dashboard.Height);
                var sample = app.Repeats.Selected();
                Check(sample.Code == "LB23:600.599.601:LB1DN1/-420FAB/0FBA", "repeat example code");
                ClickDemo(app.Root,w.T("Capture 1","片段 1"));
                Check(app.Repeats.Selected().Code == "LB20:600.599.601:LB1DN2/-720OAB/-380FAB/0FBA", "select first capture");
                Save("earlier-" + suffix, app.Root, Dashboard.Width, Dashboard.Height);
                ClickDemo(app.Root,w.T("Capture 4","片段 4"));
                Check(app.Repeats.Selected().Code == sample.Code, "select last capture");
                File.WriteAllBytes("build/previews/timing-" + suffix + ".png", Art.Encode(ShareCard.ImageOf(sample, w)));
                ClickDemo(app.Root,"USB Headset");
                Save("disconnect-" + suffix, app.Root, Dashboard.Width, Dashboard.Height);
                Check(app.Repeats.Selected().Code == "LB22:692.503:LB1DN0/0K-A/360OAB/1450J-A", "change group");
                var widest = "LB27:512.512.512.512.512.512.512:LB1RT4/-2000K-A/-1700OAB/-1500P-S/-1100FAB/0FBA/1020OBA/1300J-A/1820P-X/2000FAE";
                Slice dense;
                Check(Slice.TryRead(widest, out dense), "read dense report");
                DialogChecks(w,sample,dense,suffix);
                GroupViews(w,suffix);
                IntervalViews(w,suffix);
                ReportSetViews(w,suffix);
                ShelfViews(w,suffix);
                app.Show(w, dense.View, dense.Center, null, Mode.Replay, false, false, "", false, dense);
                Save("replay-dense-" + suffix, app.Root, Dashboard.MinWidth, Dashboard.MinHeight);
                File.WriteAllBytes("build/previews/dense-" + suffix + ".png", Art.Encode(ShareCard.ImageOf(dense, w)));
                app.Show(w, sample.View, sample.Center, null, Mode.Replay, false, false,
                    w.T("Sensors off   ·   Memory only", "未开启观察   ·   仅在内存中保留"), true, sample);
                Save("replay2-" + suffix, app.Root, Dashboard.Width, Dashboard.Height);
                Check(app.Repeats.Selected() == null && app.Log.Items.Count == 2, "unload clip names on exit");
                Showcase.Badges(w, suffix);
            }
        }
        private static void ClickDemo(Grid root, string name)
        {
            var match = FindButton(root, name);
            Check(match != null, "accessible button " + name);
            match.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            root.UpdateLayout();
        }
        internal static Button FindButton(DependencyObject parent, string name)
        {
            for (int index = 0; index < VisualTreeHelper.GetChildrenCount(parent); index++)
            {
                var item = VisualTreeHelper.GetChild(parent,index);
                if (item is Button && AutomationProperties.GetName(item).Contains(name)) return (Button)item;
                var nested = FindButton(item,name);
                if (nested != null) return nested;
            }
            return null;
        }
        private static ComboBox FindCombo(DependencyObject parent)
        {
            if (parent is ComboBox) return (ComboBox)parent;
            for (int i=0; i<VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var found = FindCombo(VisualTreeHelper.GetChild(parent,i));
                if (found != null) return found;
            }
            return null;
        }
        private static void Save(string name, FrameworkElement view, int width, int height)
        {
            var shared = new [] {"demo", "night", "zoom", "watch", "target", "repeats", "repeat-night", "disconnect", "search", "individual"};
            int scale = Array.Exists(shared,part=>name==part+"-en" || name==part+"-zh") ? 2 : 1;
            File.WriteAllBytes("build/previews/" + name + ".png", Art.Encode(Art.Render(view,width,height,scale)));
        }
    }
}
