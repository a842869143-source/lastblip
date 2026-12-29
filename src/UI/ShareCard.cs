using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace LastBlip
{
    // Only an already parsed Slice enters the export. Rendering a fresh tree
    // keeps private names, window decorations and the desktop out of the PNG.
    internal static class ShareCard
    {
        public const int Width = 600;
        private const int LineLength = 64, Row = 36, RhythmHeight = 98;
        private static int Lines(Slice slice) { return 1 + (slice.Code.Length-1) / LineLength; }
        private static TextBlock Observation(Slice slice,Words w)
        {
            var t = Text(w.Describe(slice.View,slice.Center).Observation,14,Art.Muted);
            t.Margin=new Thickness(24,0,24,10);
            t.Width=Width-48;
            t.FontFamily=new FontFamily("Segoe UI, Microsoft YaHei UI");
            t.TextWrapping=TextWrapping.Wrap;
            t.LineHeight=21;
            t.LineStackingStrategy=LineStackingStrategy.BlockLineHeight;
            TextOptions.SetTextFormattingMode(t,TextFormattingMode.Display);
            return t;
        }
        public static int Height(Slice slice,Words w)
        {
            var fact = Observation(slice,w);
            fact.Measure(new Size(Width,double.PositiveInfinity));
            return 104 + (int)Math.Ceiling(fact.DesiredSize.Height) + (slice.Rhythm==null ? 0 : RhythmHeight) + slice.View.Events.Length*Row
                + 24 + 44 + Lines(slice)*20 + 62;
        }
        private static TextBlock Text(string value, double size, Brush color, bool bold = false)
        {
            var t = new TextBlock { Text = value, FontSize = size, Foreground = color,
                FontWeight = bold ? FontWeights.SemiBold : FontWeights.Normal,
                VerticalAlignment = VerticalAlignment.Center };
            t.Typography.NumeralAlignment=FontNumeralAlignment.Tabular;
            return t;
        }
        private static FrameworkElement Header(Slice slice,Words w)
        {
            var head = new StackPanel {Height=104,Margin=new Thickness(24,0,24,0)};
            var brand = new DockPanel {Margin=new Thickness(0,20,0,13),LastChildFill=false};
            brand.Children.Add(new Image {Source=Art.Logo(),Width=27,Height=27,Margin=new Thickness(0,0,9,0)});
            brand.Children.Add(Text("LastBlip",18,Art.Ink,true));
            var mask=Text(w.T("Names replaced","名称已替换"),13,Art.Dark[1],true);
            DockPanel.SetDock(mask,Dock.Right); brand.Children.Add(mask);
            var shield=Icons.Make("shield",17,Art.Dark[1]);
            shield.Margin=new Thickness(0,0,6,0);
            DockPanel.SetDock(shield,Dock.Right); brand.Children.Add(shield);
            if (slice.Demo)
            {
                var demo=new Border {CornerRadius=new CornerRadius(5),Background=Art.Brush("#F2ECFC"),
                    Padding=new Thickness(8,3,8,3),Margin=new Thickness(11,0,0,0),VerticalAlignment=VerticalAlignment.Center,
                    Child=Text(w.T("Demo","演示"),12,Art.Dark[2],true)};
                brand.Children.Add(demo);
            }
            head.Children.Add(brand);
            head.Children.Add(Text(w.Title(slice.View,slice.Center),24,Art.Ink,true));
            return head;
        }
        private static FrameworkElement Rhythm(Spacing rhythm,Words w)
        {
            var panel = new StackPanel();
            var info = new DockPanel();
            var subtitle=Text(w.T("Gaps in m:ss","间隔按分秒显示"),12,Art.Muted);
            DockPanel.SetDock(subtitle,Dock.Right); info.Children.Add(subtitle);
            info.Children.Add(Text(w.Pattern(rhythm),16,Art.Ink,true));
            panel.Children.Add(info);
            var strip=new Grid {Height=26,Margin=new Thickness(0,7,0,6)};
            for (int i=0;i<rhythm.Count;i++)
            {
                if (i>0)
                {
                    strip.ColumnDefinitions.Add(new ColumnDefinition());
                    var link=new Grid();
                    link.Children.Add(new Border {Height=1,Background=Art.Line});
                    link.Children.Add(new Border {HorizontalAlignment=HorizontalAlignment.Center,Padding=new Thickness(3,0,3,0),
                        Background=Art.Brush("#F5F7FC"),Child=Text(Words.Duration(rhythm.Gaps[i-1]),12.5,Art.Muted,true)});
                    Grid.SetColumn(link,2*i-1);
                    strip.Children.Add(link);
                }
                strip.ColumnDefinitions.Add(new ColumnDefinition {Width=new GridLength(24)});
                bool current=i==rhythm.Example;
                var digit=Text((i+1).ToString(),13,current ? Brushes.White : Art.Muted,true);
                digit.HorizontalAlignment=HorizontalAlignment.Center;
                var node=new Border {Height=24,CornerRadius=new CornerRadius(12),Child=digit,BorderThickness=new Thickness(1),
                    BorderBrush=current ? Art.Blue : Art.Line,Background=current ? Art.Blue : Brushes.White};
                Grid.SetColumn(node,2*i); strip.Children.Add(node);
            }
            panel.Children.Add(strip);
            panel.Children.Add(Text(w.Example(rhythm),12.5,Art.Muted));
            return new Border {Margin=new Thickness(14,0,14,0),Padding=new Thickness(12,9,12,8),
                CornerRadius=new CornerRadius(10),Background=Art.Brush("#F5F7FC"),Height=RhythmHeight,Child=panel};
        }
        private static FrameworkElement Event(PointEvent e,PointEvent selected,Words w)
        {
            int lane=(int)e.Lane;
            bool current=selected==e;
            var line=new DockPanel {Margin=new Thickness(10,0,10,0)};
            var delta=Text(Words.Offset(e.At-selected.At),14,current ? Art.Blue : Art.Muted,current);
            delta.Width=95; line.Children.Add(delta);
            line.Children.Add(new System.Windows.Shapes.Path {Data=Geometry.Parse(Art.Shapes[lane]),
                Fill=Art.Dark[lane],Height=9,Width=9,Stretch=Stretch.Uniform,VerticalAlignment=VerticalAlignment.Center,
                Margin=new Thickness(0,0,8,0)});
            var kind=Text(w.Lane(e.Lane),14,Art.Dark[lane],true);
            kind.Width=71; line.Children.Add(kind);
            line.Children.Add(Text(w.Flow(e,true),15,Art.Ink,current));
            return new Border {Child=line,Height=Row,CornerRadius=new CornerRadius(7),
                Background=current ? Art.SoftBlue : Brushes.Transparent};
        }
        private static FrameworkElement Code(Slice slice,Words w,bool selectable)
        {
            const int inset=12;
            var panel=new StackPanel();
            var caption=w.T("Replay code","回放码");
            var label=Text(caption,12.5,Art.Muted,true);
            label.Height=20; panel.Children.Add(label);
            var font=new FontFamily("Consolas");
            if (selectable)
            {
                // A single string for keyboard selection, including wrapped codes.
                var input=new TextBox { Text=slice.Code,IsReadOnly=true,Background=Brushes.Transparent,
                    Foreground=Art.Ink,FontFamily=font,FontSize=14,TextWrapping=TextWrapping.Wrap,Padding=new Thickness(0),
                    BorderThickness=new Thickness(0),CaretBrush=Art.Blue,Height=20*Lines(slice),
                    VerticalContentAlignment=VerticalAlignment.Center };
                AutomationProperties.SetName(input,caption);
                panel.Children.Add(input);
            }
            else
                for (int start=0;start<slice.Code.Length;start+=LineLength)
                {
                    int count=Math.Min(LineLength,slice.Code.Length-start);
                    var t=Text(slice.Code.Substring(start,count),14,Art.Ink);
                    t.FontFamily=font; t.Height=20;
                    panel.Children.Add(t);
                }
            return new Border {Child=panel,Margin=new Thickness(14,0,14,0),CornerRadius=new CornerRadius(9),
                Padding=new Thickness(inset),Background=Art.Brush("#F5F7FC")};
        }

        public static Grid Compose(Slice slice,Words w,bool selectable = false)
        {
            var card=new Grid {Width=Width,Height=Height(slice,w),Background=Brushes.White,UseLayoutRounding=true};
            System.Windows.Documents.TextElement.SetFontFamily(card,new FontFamily("Segoe UI, Microsoft YaHei UI"));
            var page=new StackPanel();
            page.Children.Add(Header(slice,w));
            page.Children.Add(Observation(slice,w));
            if (slice.Rhythm!=null) page.Children.Add(Rhythm(slice.Rhythm,w));
            var rows=new StackPanel {Margin=new Thickness(14,10,14,14)};
            foreach (var e in slice.View.Events) rows.Children.Add(Event(e,slice.Center,w));
            page.Children.Add(rows);
            page.Children.Add(Code(slice,w,selectable));
            var foot=new StackPanel {Margin=new Thickness(24,10,24,0)};
            foot.Children.Add(Text((slice.View.Trimmed ? w.T("Partial. ","节选。") : "")+
                w.T("Relative times only. Timing cannot establish cause.","仅含相对时间。时间接近不能证明因果。"),13,Art.Muted));
            var source=Text("github.com/a842869143-source/lastblip",13,Art.Blue,true);
            source.Margin=new Thickness(0,3,0,0); foot.Children.Add(source);
            page.Children.Add(foot);
            card.Children.Add(page);
            return card;
        }
        public static BitmapSource ImageOf(Slice slice,Words w)
        {
            return Art.Render(Compose(slice,w),Width,Height(slice,w),2);
        }
    }
}
