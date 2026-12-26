using System;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace LastBlip
{
    internal static class Art
    {
        public static SolidColorBrush Brush(string hex)
        {
            var b = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
            b.Freeze();
            return b;
        }
        public static readonly Brush Ink = Brush("#181F30");
        public static readonly Brush Muted = Brush("#59657B");
        public static readonly Brush Blue = Brush("#2459DA");
        public static readonly Brush SoftBlue = Brush("#E9F0FF");
        public static readonly Brush Line = Brush("#D9E0EC");
        public static readonly Brush[] Light = {
            Brush("#84B7FF"), Brush("#56DFCF"), Brush("#C1A3FF"), Brush("#FFB874") };
        public static readonly Brush[] Dark = {
            Brush("#255CC7"), Brush("#047566"), Brush("#7942BD"), Brush("#9E500F") };
        public static readonly string[] Shapes = {
            "M2,0 H8Q10,0 10,2V8Q10,10 8,10H2Q0,10 0,8V2Q0,0 2,0Z",
            "M5,0 A5,5 0 1 1 4.999,0 Z",
            "M5,0 L10,5 5,10 0,5 Z",
            "M0,10 L5,0 10,10 Z"
        };
        private static readonly Geometry[] Masks = Array.ConvertAll(Shapes, s => {
            var g = Geometry.Parse(s); g.Freeze(); return g;
        });
        public static void Glyph(DrawingContext dc, int lane, double x, double y, double size, Brush brush)
        {
            dc.PushTransform(new TranslateTransform(x - size/2, y - size/2));
            dc.PushTransform(new ScaleTransform(size/10, size/10));
            dc.DrawGeometry(brush, null, Masks[lane]);
            dc.Pop();
            dc.Pop();
        }
        public static DrawingImage Logo()
        {
            var drawing = new DrawingGroup();
            using (var dc = drawing.Open())
            {
                var blue = new LinearGradientBrush(Brush("#5385FC").Color, Brush("#1643D4").Color, 65);
                dc.DrawRoundedRectangle(blue, null, new Rect(0, 0, 64, 64), 16, 16);
                dc.DrawRoundedRectangle(null, new Pen(Brush("#44FFFFFF"),1.5), new Rect(1, 1, 62, 62), 15, 15);
                var pen = new Pen(Brushes.White, 5.8) { StartLineCap = PenLineCap.Round,
                    EndLineCap = PenLineCap.Round, LineJoin = PenLineJoin.Round };
                dc.DrawGeometry(null, pen, Geometry.Parse("M10,34 L20,34 27,16 35,48 42,28 46,34 53,34"));
                dc.DrawEllipse(Brush("#69F3D2"), new Pen(Blue, 2), new Point(53, 34), 6.2, 6.2);
            }
            drawing.Freeze();
            var result = new DrawingImage(drawing);
            result.Freeze();
            return result;
        }
        public static BitmapSource Render(FrameworkElement root, int width, int height, double scale)
        {
            root.Width = width;
            root.Height = height;
            root.Measure(new Size(width, height));
            root.Arrange(new Rect(0, 0, width, height));
            root.UpdateLayout();
            var bitmap = new RenderTargetBitmap((int)(width * scale), (int)(height * scale),
                96 * scale, 96 * scale, PixelFormats.Pbgra32);
            bitmap.Render(root);
            bitmap.Freeze();
            return bitmap;
        }
        public static byte[] Encode(BitmapSource bitmap)
        {
            using (var stream = new MemoryStream())
            {
                var encoder = new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(bitmap));
                encoder.Save(stream);
                return stream.ToArray();
            }
        }
    }
}
