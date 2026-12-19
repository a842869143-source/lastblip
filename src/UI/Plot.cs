using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace LastBlip
{
    internal sealed class Plot : FrameworkElement
    {
        private static readonly Brush Ruler = Art.Brush("#AEC8E1"), Rule = Art.Brush("#385570"),
            Strong = Art.Brush("#D3E3F8"), Band = Art.Brush("#1C1F98FF"), CursorColor = Art.Brush("#87BAD8");
        private static readonly Typeface Face = new Typeface(new FontFamily("Segoe UI, Microsoft YaHei UI"),
            FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal);
        public Frame Frame;
        public PointEvent Selected;
        public Words W;
        public bool Small;
        public Track? Filter;
        public Action<PointEvent> Click;
        private const double Left = 110, RowY = 47;
        private double Right { get { return ActualWidth - 23; } }
        private double Gap { get { return (ActualHeight - RowY - 19) / 3; } }
        private double Y(Track lane) { return RowY + Gap * (int)lane; }
        private int WidthMs { get { return Small ? 2 * Slice.Radius : Trail.Window; } }
        private double X(long at)
        {
            return Right - (Right - Left) * (Frame.End - at) / WidthMs;
        }

        private void Label(DrawingContext dc, string value, double x, double y, double size, Brush brush, bool center)
        {
            var fmt = new FormattedText(value, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight,
                Face, size, brush, VisualTreeHelper.GetDpi(this).PixelsPerDip);
            dc.DrawText(fmt, new Point(center ? x - fmt.Width / 2 : x, y - fmt.Height / 2));
        }

        protected override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);
            if (Frame == null || W == null || Right < Left + 120 || Gap <= 0) return;
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(RenderSize));
            int ticks = Small ? 4 : 6;
            var grid = new Pen(Rule, 1);
            for (int i = 0; i <= ticks; i++)
            {
                double x = Left + (Right - Left) * i / ticks;
                string text = Small ? (i > 2 ? "+" : "") + (i - 2) + " s" :
                    i == ticks ? "0 s" : "−" + (ticks - i) * 10 + " s";
                Label(dc, text, x, 15, 12.5, Ruler, true);
                dc.DrawLine(grid, new Point(x, 30), new Point(x, ActualHeight - 6));
            }
            if (Selected != null)
            {
                double start = Math.Max(Left, X(Selected.At - Slice.Radius));
                double end = Math.Min(Right, X(Selected.At + Slice.Radius));
                if (!Small) dc.DrawRoundedRectangle(Band, null, new Rect(start, 30, Math.Max(0, end - start),
                    ActualHeight - 36), 5, 5);
                double cx = X(Selected.At);
                dc.DrawLine(new Pen(CursorColor, 1.25), new Point(cx, 30), new Point(cx, ActualHeight - 6));
                dc.DrawGeometry(Strong, null, Geometry.Parse(string.Format(CultureInfo.InvariantCulture,
                    "M{0},27 l4,0 -4,6 -4,-6 Z", cx)));
            }
            for (int i = 0; i < 4; i++)
            {
                double y = Y((Track)i);
                dc.DrawLine(grid, new Point(Left, y), new Point(Right, y));
                Art.Glyph(dc, i, 16, y, 11, Art.Light[i]);
                Label(dc, W.Lane((Track)i), 31, y, 14, Brushes.White, false);
            }
            foreach (var e in Frame.Events)
            {
                int i = (int)e.Lane;
                bool dim = Filter.HasValue && Filter.Value != e.Lane;
                if (dim) dc.PushOpacity(0.35);
                Art.Glyph(dc, i, X(e.At), Y(e.Lane), 11, Art.Light[i]);
                if (dim) dc.Pop();
            }
            if (Selected != null)
            {
                var p = new Point(X(Selected.At), Y(Selected.Lane));
                dc.DrawEllipse(Art.Brush("#122E49"), new Pen(Brushes.White, 1.6), p, 10.5, 10.5);
                Art.Glyph(dc, (int)Selected.Lane, p.X, p.Y, 10, Art.Light[(int)Selected.Lane]);
            }
        }

        private PointEvent Hit(Point mouse)
        {
            if (Frame == null) return null;
            return Frame.Events.Where(e => Math.Abs(Y(e.Lane) - mouse.Y) < 15 && Math.Abs(X(e.At) - mouse.X) < 14)
                .OrderBy(e => Math.Abs(X(e.At) - mouse.X)).FirstOrDefault();
        }
        protected override void OnMouseMove(MouseEventArgs e)
        {
            Cursor = Hit(e.GetPosition(this)) == null ? Cursors.Arrow : Cursors.Hand;
        }
        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            var row = Hit(e.GetPosition(this));
            if (row != null && Click != null) Click(row);
        }
    }
}
