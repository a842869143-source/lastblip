using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace LastBlip
{
    // Theme resources belong to the window. The exported PNG always uses its own
    // light palette, independently of the active view or operating system theme.
    internal sealed class Palette
    {
        public readonly bool Night;
        public readonly Brush Canvas, Rail, Panel, Hover, Chosen, Accent, Fill, OnFill, Ink, Muted, Line, Subtle, Scroll;
        public readonly Brush[] Lanes, Bands;
        // A dark plotting surface keeps lane hues consistent between the
        // minute, comparison view and public demo in either window theme.
        public static readonly Palette Scope = new Palette(true, true);
        public Palette(bool night, bool scope = false)
        {
            Night = night;
            Canvas = Pick("#FFFFFF", "#161E2D");
            Rail = Pick("#F1F5FA", "#101826");
            Panel = Pick("#F4F7FC", "#1F2A3C");
            Hover = Pick("#0F324670", "#14CFD9FF");
            Chosen = Pick("#E6EEFF", "#24375B");
            Accent = Pick("#1D50C3", "#A6C5FF");
            Fill = Pick("#204FCA", "#A4C6FF");
            OnFill = Pick("#FFFFFF", "#0E1C39");
            Ink = Pick("#132039", "#F1F6FF");
            Muted = Pick("#4F607B", "#BDCAE0");
            Subtle = Pick("#58677F", "#ABBBD1");
            Line = Pick("#D9E2EF", "#35455C");
            Scroll = Pick("#BCC5D5", "#555C6F");
            Lanes = night ? Art.Light : Art.Dark;
            Bands = new[] { Pick("#E6EEFF", "#263957"), Pick("#DEF5F0", "#173C39"),
                Pick("#F0EAFE", "#382B4D"), Pick("#FFF1DF", "#483322") };
            if (scope)
            {
                Canvas = Art.Brush("#111E36");
                Panel = Art.Brush("#1C2E4C");
                Ink = Art.Brush("#F4F8FF");
                Muted = Art.Brush("#B5C6E1");
                Line = Art.Brush("#2A405F");
                Chosen = Art.Brush("#234473");
                Accent = Art.Brush("#94C5FF");
                Fill = Art.Brush("#ACD5FF");
                Bands = new[] { Art.Brush("#1E3D6A"), Art.Brush("#133F45"),
                    Art.Brush("#332C58"), Art.Brush("#473545") };
            }
        }
        private Brush Pick(string light, string dark) { return Art.Brush(Night ? dark : light); }
        public void Install(ResourceDictionary r)
        {
            r["CanvasBrush"] = Canvas; r["RailBrush"] = Rail; r["PanelBrush"] = Panel;
            r["LineBrush"] = Line; r["HoverBrush"] = Hover; r["SelectedBrush"] = Chosen;
            r["AccentBrush"] = Accent; r["ActionBrush"] = Fill; r["OnActionBrush"] = OnFill;
            r["InkBrush"] = Ink; r["MutedBrush"] = Muted; r["SubtleBrush"] = Subtle;
            r["ScrollBrush"] = Scroll;
        }
    }

    // All native glyphs use the same 24-unit construction grid. There is no
    // dependency on a particular version of Windows' symbol fonts.
    internal static class Icons
    {
        private static readonly Dictionary<string,string> Paths = new Dictionary<string,string>
        {
            {"book","M3 4H9Q12 4 12 7V21Q12 18 9 18H3Z M21 4H15Q12 4 12 7V21Q12 18 15 18H21Z"},
            {"tick","M5 12L9 16 19 6"},
            {"link","M9 15L15 9 M10 9L14 5A4.25 4.25 0 0 1 20 11L16 15 M14 15L10 19A4.25 4.25 0 0 1 4 13L8 9"},
            {"ruler","M3 5V19 M21 5V19 M3 12H21 M7 8L3 12 7 16 M17 8L21 12 17 16"},
            {"shelf","M6 3H18Q19 3 19 4V21L12 16 5 21V4Q5 3 6 3Z M9 9H15 M12 6V12"},
            {"timeline","M3 6H7 M11 6H21 M3 12H13 M17 12H21 M3 18H5 M9 18H21 M8 4V8 M14 10V14 M6 16V20"},
            {"repeat","M4 10V8A3 3 0 0 1 7 5H20 M16 1L20 5 16 9 M20 14V16A3 3 0 0 1 17 19H4 M8 15L4 19 8 23"},
            {"code","M7 7L2 12 7 17 M17 7L22 12 17 17 M14 4L10 20"},
            {"all","M3 5H6V8H3Z M10 6.5H21 M3 11H6V14H3Z M10 12.5H21 M3 17H6V20H3Z M10 18.5H21"},
            {"focus","M8 8H21V19H8Z M5 15H3V4H16V5 M8 11H21"},
            {"sound","M3 10V14 M7.5 6V18 M12 3V21 M16.5 8V16 M21 10V14"},
            {"output","M3 13V12A9 9 0 1 1 21 12V13 M3 13H6A1 1 0 0 1 7 14V19A1 1 0 0 1 6 20H5A2 2 0 0 1 3 18Z M21 13H18A1 1 0 0 0 17 14V19A1 1 0 0 0 18 20H19A2 2 0 0 0 21 18Z"},
            {"usb","M8 9V3H16V9 M6 9H18V14Q18 18 14 18H10Q6 18 6 14Z M12 18V22 M11 5.5V6 M14 5.5V6"},
            {"globe","M22 12A10 10 0 1 1 2 12A10 10 0 1 1 22 12 M2 12H22 M12 2C6 7 6 17 12 22C18 17 18 7 12 2Z"},
            {"moon","M20.9 14.2A9.3 9.3 0 0 1 9.8 3.1A9.1 9.1 0 1 0 20.9 14.2Z"},
            {"sun","M16 12A4 4 0 1 1 8 12A4 4 0 1 1 16 12 M2 12H4 M20 12H22 M12 2V4 M12 20V22 M5 5L6.5 6.5 M17.5 17.5L19 19 M19 5L17.5 6.5 M6.5 17.5L5 19"},
            {"help","M22 12A10 10 0 1 1 2 12A10 10 0 1 1 22 12 M9 9A3 3 0 1 1 13 12Q12 12.5 12 14 M12 17V17.2"},
            {"demo","M21.5 12A9.5 9.5 0 1 1 2.5 12A9.5 9.5 0 1 1 21.5 12 M10 8L16 12 10 16Z"},
            {"tray","M4 3H20Q21 3 21 4V13 M3 13V4Q3 3 4 3 M3 20H21 M12 8V16 M8 12L12 16 16 12"},
            {"pin","M14 3L21 10 18 11 14 15 14 19 5 10 9 10 13 6Z M9.5 14.5L3 21"},
            {"leave","M10 5H5Q3 5 3 7V17Q3 19 5 19H10 M9 12H22 M17 7L22 12 17 17"},
            {"back","M20 12H4 M10 6L4 12 10 18"},
            {"pause","M7 5H9V19H7Z M15 5H17V19H15Z"},
            {"clear","M3 6H21 M9 6V3H15V6 M5 6L6 20Q6 21 7 21H17Q18 21 18 20L19 6 M10 10V17 M14 10V17"},
            {"shield","M12 2L20 5V11Q20 18 12 22Q4 18 4 11V5Z M8.5 11.5L11 14 15.5 9.5"},
            {"share","M12 15V3 M7 8L12 3 17 8 M5 11H4Q3 11 3 12V19Q3 21 5 21H19Q21 21 21 19V12Q21 11 20 11H19"},
            {"sortDown","M3 5H13 M3 11H10 M3 17H7 M17 4V20 M13 16L17 20 21 16"},
            {"sortUp","M3 5H7 M3 11H10 M3 17H13 M17 4V20 M13 8L17 4 21 8"},
            {"find","M18 10.5A7.5 7.5 0 1 1 3 10.5A7.5 7.5 0 1 1 18 10.5 M16 16L21 21"},
            {"compare","M12 2V22 M3 6H7 M17 6H21 M3 12H9 M15 12H21 M3 18H5 M17 18H21 M7 4V8 M17 10V14 M5 16V20"},
            {"zoom","M17 10A7 7 0 1 1 3 10A7 7 0 1 1 17 10 M15 15L21 21 M7 10H13 M10 7V13"},
            {"clock","M21.5 12A9.5 9.5 0 1 1 2.5 12A9.5 9.5 0 1 1 21.5 12 M12 6V12L16 14"},
            {"hint","M9 17Q9 15 7 13A7 7 0 1 1 17 13Q15 15 15 17Z M10 21H14"},
            {"capture","M3 8V4H8 M16 4H21V8 M3 16V20H8 M21 16V20H16 M6 12H9L11 8 13 16 15 12H18"},
            {"document","M5 3H15L20 8V21H5Z M15 3V8H20 M9 12H16 M9 16H14"},
            {"stop","M5 5H19V19H5Z"},
            {"copy","M9 8H21V21H9Z M5 16H3V3H15V5"},
            {"photo","M3 4H21V20H3Z M3 17L8 12 13 17 M11 15L16 10 21 16 M10 9A1.4 1.4 0 1 1 7.2 9A1.4 1.4 0 1 1 10 9"},
            {"folder","M2 6Q2 4 4 4H9L12 7H20Q22 7 22 9V18Q22 20 20 20H4Q2 20 2 18Z M2 10H22"},
            {"save","M12 3V15 M7 10L12 15 17 10 M3 15V20H21V15"},
            {"close","M5 5L19 19 M5 19L19 5"}
        };
        public static readonly string[] Tracks = {"focus", "sound", "output", "usb"};
        private static readonly Dictionary<string,Geometry> Cache = new Dictionary<string,Geometry>();
        public static Geometry Get(string name)
        {
            Geometry g;
            if (!Cache.TryGetValue(name, out g))
            {
                g = Geometry.Parse(Paths[name]); g.Freeze(); Cache[name] = g;
            }
            return g;
        }
        public static void Draw(DrawingContext dc, string name, Point center, double size, Brush brush)
        {
            var pen = new Pen(brush, 1.8) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round, LineJoin = PenLineJoin.Round };
            dc.PushTransform(new TranslateTransform(center.X - size/2, center.Y - size/2));
            dc.PushTransform(new ScaleTransform(size/24, size/24));
            dc.DrawGeometry(null, pen, Get(name));
            dc.Pop(); dc.Pop();
        }
        public static FrameworkElement Make(string name, double size, Brush brush)
        {
            var path = new Path {Data = Get(name), StrokeThickness = 1.8, StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round, StrokeLineJoin = PenLineJoin.Round };
            if (brush != null) path.Stroke = brush;
            else path.SetBinding(Shape.StrokeProperty, new System.Windows.Data.Binding("Foreground") {
                RelativeSource = new System.Windows.Data.RelativeSource(System.Windows.Data.RelativeSourceMode.FindAncestor, typeof(Button), 1) });
            var grid = new Grid {Width = 24, Height = 24};
            grid.Children.Add(path);
            return new Viewbox { Width = size, Height = size, Child = grid, VerticalAlignment = VerticalAlignment.Center };
        }
        public static void Label(Button b, string name, string icon, double size, bool iconOnly = false)
        {
            string key = icon + "|" + name + "|" + size + "|" + iconOnly;
            if (key == (b.Tag as string)) return;
            b.Tag = key;
            AutomationProperties.SetName(b, name);
            var h = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            if (icon != null) h.Children.Add(Make(icon, size, null));
            if (!iconOnly) h.Children.Add(new TextBlock { Text = name, VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(icon == null ? 0 : 8, 0, 0, 0) });
            if (iconOnly) b.ToolTip = name;
            b.Content = h;
        }
    }
}
