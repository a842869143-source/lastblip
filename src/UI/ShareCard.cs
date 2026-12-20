using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace LastBlip
{
    // Accept a parsed Slice only. The UI that displays process names is never captured.
    internal static class ShareCard
    {
        public const int Width = 552;
        private const int LineLength = 64;
        public static int Height(Slice slice)
        {
            return 234 + slice.View.Events.Length * 34 + (slice.Rhythm == null ? 0 : 87)
                + (slice.Code.Length - 1) / LineLength * 18;
        }
        private static TextBlock Text(string text, double size, Brush color, bool bold)
        {
            return new TextBlock { Text = text, FontSize = size, Foreground = color,
                FontWeight = bold ? FontWeights.SemiBold : FontWeights.Normal,
                VerticalAlignment = VerticalAlignment.Center };
        }
        public static Grid Compose(Slice slice, Words w)
        {
            var card = new Grid { Width = Width, Height = Height(slice), Background = Brushes.White,
                UseLayoutRounding = true };
            TextElementSet(card);
            var page = new StackPanel();
            card.Children.Add(page);
            var head = new StackPanel { Background = Art.Brush("#122E49"), Height = 102 };
            page.Children.Add(head);
            var brand = new DockPanel { Margin = new Thickness(19, 15, 20, 7), LastChildFill = false };
            brand.Children.Add(new Image { Source = Art.Logo(), Width = 26, Height = 26, Margin = new Thickness(0,0,9,0) });
            brand.Children.Add(Text("LastBlip", 17, Brushes.White, true));
            var badge = Text(slice.Demo ? w.T("Demo   /   names hidden", "演示   /   已替换名称") :
                w.T("Names hidden", "已替换名称"), 14, Art.Light[1], true);
            DockPanel.SetDock(badge, Dock.Right);
            brand.Children.Add(badge);
            head.Children.Add(brand);
            var heading = Text(w.Title(slice.View, slice.Center), 25, Brushes.White, true);
            heading.Margin = new Thickness(19,1,5,0);
            head.Children.Add(heading);
            if (slice.Rhythm != null)
            {
                var info = new StackPanel { Background = Art.Brush("#E5F8F4"), Height = 87 };
                var pattern = Text(w.Pattern(slice.Rhythm), 18, Art.Dark[1], true);
                pattern.Margin = new Thickness(19,9,10,0);
                info.Children.Add(pattern);
                var gaps = Text(w.Intervals(slice.Rhythm), 15, Art.Ink, false);
                gaps.Margin = new Thickness(19,1,10,0);
                info.Children.Add(gaps);
                var example = Text(w.Example(slice.Rhythm), 13, Art.Muted, false);
                example.Margin = new Thickness(19,2,10,0);
                info.Children.Add(example);
                page.Children.Add(info);
            }
            var rows = new StackPanel { Margin = new Thickness(10, 10, 10, 9) };
            page.Children.Add(rows);
            foreach (var row in slice.View.Events)
            {
                var line = new DockPanel { Margin = new Thickness(9,0,0,0) };
                var box = new Border { Child = line, Height = 34, CornerRadius = new CornerRadius(6) };
                bool center = row == slice.Center;
                if (center) box.Background = Art.SoftBlue;
                var delta = Text(Words.Offset(row.At - slice.Center.At), 15, center ? Art.Blue : Art.Muted, center);
                delta.Width = 97;
                line.Children.Add(delta);
                var shape = new System.Windows.Shapes.Path { Data = Geometry.Parse(Art.Shapes[(int)row.Lane]),
                    Fill = Art.Dark[(int)row.Lane], Height = 11, Width = 11, Stretch = Stretch.Uniform,
                    VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0,0,8,0) };
                line.Children.Add(shape);
                var lane = Text(w.Lane(row.Lane), 15, Art.Dark[(int)row.Lane], true);
                lane.Width = 84;
                line.Children.Add(lane);
                line.Children.Add(Text(w.Flow(row, true), 16, Art.Ink, center));
                rows.Children.Add(box);
            }
            var codePanel = new StackPanel { Background = Art.Brush("#F2F6FB") };
            var label = Text(w.T("Replay code", "回放码"), 13, Art.Muted, true);
            label.Margin = new Thickness(11,6,10,0);
            codePanel.Children.Add(label);
            for (int start = 0; start < slice.Code.Length; start += LineLength)
            {
                int size = System.Math.Min(LineLength, slice.Code.Length - start);
                var line = Text(slice.Code.Substring(start,size), 14, Art.Ink, false);
                line.FontFamily = new FontFamily("Consolas");
                line.Height = 18;
                line.Margin = new Thickness(11,0,5,0);
                codePanel.Children.Add(line);
            }
            page.Children.Add(new Border { Child = codePanel, Background = codePanel.Background,
                Padding = new Thickness(0,0,0,6), Margin = new Thickness(8,0,8,0) });
            var foot = new StackPanel { Margin = new Thickness(19,7,10,0) };
            foot.Children.Add(Text((slice.View.Trimmed ? w.T("Partial. ", "节选。") : "") +
                w.T("Relative times only. Timing cannot establish cause.", "仅含相对时间。时间接近不能证明因果。"),
                13, Art.Muted, false));
            var source = Text("github.com/a842869143-source/lastblip", 13, Art.Blue, true);
            source.Margin = new Thickness(0,3,0,0);
            foot.Children.Add(source);
            page.Children.Add(foot);
            return card;
        }
        private static void TextElementSet(Grid grid)
        {
            System.Windows.Documents.TextElement.SetFontFamily(grid, new FontFamily("Segoe UI, Microsoft YaHei UI"));
        }
        public static BitmapSource ImageOf(Slice slice, Words w)
        {
            return Art.Render(Compose(slice, w), Width, Height(slice), 2);
        }
    }
}
