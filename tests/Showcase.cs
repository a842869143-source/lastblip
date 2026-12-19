using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace LastBlip
{
    // These are real UI renders of the sample, never pixels from the user's desktop.
    internal static class Showcase
    {
        private static TextBlock Line(string text, int size, Brush color, int top, bool bold)
        {
            return new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap,
                FontFamily = new FontFamily("Segoe UI, Microsoft YaHei UI"), Foreground = color, FontSize = size,
                LineHeight = Math.Round(size * 1.36), FontWeight = bold ? FontWeights.Bold : FontWeights.Normal,
                Margin = new Thickness(0, top, 0, 0) };
        }
        internal static void Render(Words w, string suffix)
        {
            var frames = new[] { "demo", "output", "share", "replay" };
            string[] captions = {
                w.T("Lost focus for\n420 ms?", "游戏突然切出，\n420 毫秒后又\n切了回来？"),
                w.T("The headset\nalso dropped.", "切出之前，\n耳机也断开了。"),
                w.T("Share just\nthe moment.", "只分享这一刻。"),
                w.T("Replay it\noffline.", "收到回放码，\n离线还原现场。")
            };
            string[] detail = {
                w.T("Open LastBlip first. Press\nCtrl + Shift + F8 to pin the last minute without opening a window.",
                    "提前打开 LastBlip。出问题时按\nCtrl + Shift + F8，就能静默固定\n最近一分钟。"),
                w.T("Check which events happened close together. Timing alone cannot tell you why.",
                    "USB 断开后 360 毫秒，默认输出变了。时间相近只是线索。"),
                w.T("Preview a PNG or text report. App and device names become labels. Times are relative.",
                    "发送前先看预览。应用和设备换成代号，时间换成相对值。"),
                w.T("Paste a code into LastBlip or its offline HTML reader. No account or server required.",
                    "粘贴到 LastBlip 或配套的离线网页。无需注册，也不用上传日志。")
            };
            for (int i = 0; i < frames.Length; ++i)
            {
                var shot = new BitmapImage();
                shot.BeginInit();
                shot.CacheOption = BitmapCacheOption.OnLoad;
                shot.UriSource = new Uri(Path.GetFullPath("build/previews/" + frames[i] + "-" + suffix + ".png"));
                shot.EndInit();
                var scene = new Grid { Background = Art.Brush("#E6EFF9") };
                scene.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(550) });
                scene.ColumnDefinitions.Add(new ColumnDefinition());
                var left = new Grid { Margin = new Thickness(57, 86, 30, 86) };
                scene.Children.Add(left);
                var brand = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Top };
                brand.Children.Add(new Image { Source = Art.Logo(), Width = 49, Height = 49, Margin = new Thickness(0,0,13,0) });
                brand.Children.Add(Line(w.T("LastBlip  /  Demo", "LastBlip  /  演示"), 32, Art.Blue, 0, true));
                left.Children.Add(brand);
                var words = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
                words.Children.Add(Line(captions[i], w.Zh ? 52 : 57, Art.Ink, 0, true));
                words.Children.Add(Line(detail[i], w.Zh ? 28 : 27, Art.Muted, 24, false));
                left.Children.Add(words);
                var credit = Line("github.com/a842869143-source/lastblip", 22, Art.Blue, 0, true);
                credit.VerticalAlignment = VerticalAlignment.Bottom;
                left.Children.Add(credit);
                var picture = new Image { Source = shot, Width = 984, Stretch = Stretch.Uniform, SnapsToDevicePixels = true,
                    VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Left };
                RenderOptions.SetBitmapScalingMode(picture, BitmapScalingMode.HighQuality);
                Grid.SetColumn(picture, 1);
                scene.Children.Add(picture);
                var time = new Border { Background = Art.Blue, Height = 10, Width = 400 * (i+1),
                    HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Bottom };
                Grid.SetColumnSpan(time,2);
                scene.Children.Add(time);
                File.WriteAllBytes("build/previews/" + suffix + "-" + i + ".png", Art.Encode(Art.Render(scene,1600,900,1)));
            }
        }
    }
}
