using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace LastBlip
{
    internal sealed partial class WatchPanel
    {
        private bool settingPreset;
        private static readonly string[] Symbols = { "timeline", "focus", "sound", "usb", "output" };
        private void BindPresets()
        {
            Palette.Scope.Install(Get<UniformGrid>("ProfileRow").Resources);
            for (int i=0; i<Symbols.Length; ++i)
            {
                var preset = (Preset)i;
                B(preset.ToString()).Click += delegate { ApplyPreset(preset); };
            }
        }

        public void ApplyPreset(Preset preset)
        {
            if (watch == null || watch.HasSession || preset == Preset.Custom) return;
            settingPreset = true;
            try
            {
                focusMode.SelectedIndex = 0;
                var options = Presets.Options(preset);
                for (int i=0; i<checks.Length; ++i) checks[i].IsChecked = (options & flags[i]) != 0;
                FillSources(false);
            }
            finally { settingPreset = false; }
            UpdatePreset();
        }

        private void UpdatePreset()
        {
            if (settingPreset || w == null || watch == null || watch.HasSession) return;
            var options = Options;
            var selected = Presets.Identify(options, FocusSource);
            var ink = Palette.Scope;
            var hues = new [] { ink.Fill, ink.Lanes[0], ink.Lanes[1], ink.Lanes[3], ink.Lanes[2] };
            for (int i=0; i<Symbols.Length; ++i)
            {
                var p = (Preset)i;
                var b = B(p.ToString());
                bool active = selected == p;
                Icons.Label(b,w.Scene(p),Symbols[i],16);
                b.Foreground = active ? ink.OnFill : ink.Ink;
                b.Background = active ? hues[i] : Brushes.Transparent;
                b.ToolTip = w.SceneGuide(p);
                MarkCurrent(b,active);
            }
            B("Start").IsEnabled = B("Examples").IsEnabled = options != Triggers.None;
            Text("ProfileState").Text = options == Triggers.None ? T("Choose a trigger","请勾选触发条件") :
                T("Preset  ·  ","场景预设  ·  ") + w.Scene(selected);
            Text("SetupDescription").Text = w.SceneGuide(selected);
            Text("FocusHelp").Text = FocusSource != null ?
                T("Named app selected. A quick return is optional. The example uses a fictional game.",
                  "已指定应用，无需快速切回。预览会改用虚构游戏。") :
                (options & Triggers.Focus) != 0 && selected != Preset.Game && running ?
                T("Stays minimized? Pick a recent app in the Focus menu.",
                  "切走后没回来？可在焦点菜单里选择最近用过的应用。") :
                selected == Preset.Usb ? T("A device reset can also show up as a disconnect.",
                  "设备重置也可能显示为断开。") :
                selected == Preset.Chime ? T("Only the default multimedia output is metered.",
                  "仅观察默认多媒体输出的电平。") :
                selected == Preset.Headset ? T("An app can override the Windows default.",
                  "应用可能使用单独指定的输出设备。") :
                selected == Preset.Game && !running ? T("Start live monitoring to list recent apps.",
                  "开启实时观察后可选择最近用过的应用。") : "";
            Visible("FocusHelp",Text("FocusHelp").Text.Length!=0);
            var diagram = Get<UniformGrid>("Diagram");
            diagram.Children.Clear();
            bool any = options != Triggers.None;
            string zero = Presets.Example(options) == Kind.Focus ? FocusSource == null ? T("Focus back","焦点切回") : T("Switch away","切出应用") :
                Presets.Example(options) == Kind.Peak ? T("Meter rise","电平升高") :
                Presets.Example(options) == Kind.Output ? T("Output switch","切换输出") : T("USB drops","USB 断开");
            Text("SetupExample").Text = any ? T("Example clip  ·  ","示例片段  ·  ")+zero+T(" at 0 ms","为零点") :
                T("No trigger selected","未选择触发条件");
            var mid = any ? hues[(int)Presets.For(Presets.Example(options))] : ink.Muted;
            foreach (var ms in new [] { -2000,0,2000 })
            {
                var cell = new StackPanel { HorizontalAlignment=HorizontalAlignment.Center };
                var color = ms == 0 ? mid : ink.Muted;
                cell.Children.Add(new Border { Margin=new Thickness(0,4,0,6), Width=13, Height=13, CornerRadius=new CornerRadius(7),
                    Background=ms==0 ? mid : ink.Canvas, BorderBrush=color, BorderThickness=new Thickness(2) });
                cell.Children.Add(new TextBlock { Text=ms==0 ? "0 ms" : ms<0 ? "−2 s" : "+2 s",
                    FontSize=13,Foreground=color,TextAlignment=TextAlignment.Center,FontWeight=ms==0 ? FontWeights.SemiBold : FontWeights.Normal });
                diagram.Children.Add(cell);
            }
        }
    }
}
