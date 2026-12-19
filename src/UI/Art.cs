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
        public static readonly Brush Ink = Brush("#17324C");
        public static readonly Brush Muted = Brush("#526A82");
        public static readonly Brush Blue = Brush("#2155C9");
        public static readonly Brush SoftBlue = Brush("#E8F0FF");
        public static readonly Brush Line = Brush("#C6D7EB");
        public static readonly Brush[] Light = {
            Brush("#83B9FF"), Brush("#54E5CC"), Brush("#D7B4FF"), Brush("#FFBB72") };
        public static readonly Brush[] Dark = {
            Brush("#2459BE"), Brush("#006F61"), Brush("#7541B2"), Brush("#9C4D0A") };
        public static readonly string[] Shapes = {
            "M0,0 H10 V10 H0 Z",
            "M5,0 A5,5 0 1 1 4.999,0 Z",
            "M5,0 L10,5 5,10 0,5 Z",
            "M0,10 L5,0 10,10 Z"
        };
        public static void Glyph(DrawingContext dc, int lane, double x, double y, double size, Brush brush)
        {
            dc.PushTransform(new TranslateTransform(x - size/2, y - size/2));
            dc.PushTransform(new ScaleTransform(size/10, size/10));
            dc.DrawGeometry(brush, null, Geometry.Parse(Shapes[lane]));
            dc.Pop();
            dc.Pop();
        }
        public static DrawingImage Logo()
        {
            var drawing = new DrawingGroup();
            using (var dc = drawing.Open())
            {
                dc.DrawRoundedRectangle(Blue, null, new Rect(0, 0, 64, 64), 16, 16);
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
