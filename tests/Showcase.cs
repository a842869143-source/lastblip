using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace LastBlip
{
    // Optional publishing assets. Only consume offscreen, fictional renders.
    internal static class Showcase
    {
        public static void Badges(Words w, string lang)
        {
            foreach (bool desktop in new [] {true,false})
            {
                var fill = desktop ? Brushes.White : Art.Blue;
                var root = new Border { CornerRadius = new CornerRadius(10), Margin = new Thickness(4,0,4,0),
                    Background = desktop ? Art.Blue : Art.Brush("#E9F1FF") };
                var row = new StackPanel { Orientation = Orientation.Horizontal,
                    HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
                root.Child = row;
                var icon = new System.Windows.Shapes.Path {
                    Data = Geometry.Parse(desktop ? "M12,2 V15 M6,9 L12,15 18,9 M3,15 V19 Q3,21 5,21 H19 Q21,21 21,19 V15" :
                        "M2,5 Q2,3 4,3 H20 Q22,3 22,5 V19 Q22,21 20,21 H4 Q2,21 2,19 Z M2,8 H22 M9,12 L6,14.5 9,17 M15,12 L18,14.5 15,17"),
                    Stroke = fill, StrokeThickness = 2, StrokeLineJoin = PenLineJoin.Round,
                    StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round,
                    Margin = new Thickness(0,0,12,0), VerticalAlignment = VerticalAlignment.Center };
                row.Children.Add(icon);
                var names = new StackPanel();
                row.Children.Add(names);
                var family = new FontFamily("Segoe UI, Microsoft YaHei UI");
                names.Children.Add(new TextBlock { FontFamily = family, Foreground = fill, FontWeight = FontWeights.SemiBold,
                    FontSize = 16, Text = desktop ? w.T("Download for Windows","下载 Windows 版") :
                        w.T("Try a replay","离线体验回放") });
                names.Children.Add(new TextBlock { FontFamily = family, FontSize = 13, Foreground = desktop ?
                    Art.Brush("#ECF5FF") : Art.Ink, Text = desktop ? w.T("Portable ZIP  /  x64","便携压缩包  /  x64") :
                        w.T("Offline HTML file","下载 HTML 文件") });
                string filename = (desktop ? "download-" : "reader-") + lang;
                var canvas = new Grid();
                canvas.Children.Add(root);
                File.WriteAllBytes("build/previews/" + filename + ".png",Art.Encode(Art.Render(canvas,248,60,3)));
            }
        }

        private const int Inset = 32, Width = Dashboard.Width+2*Inset, Height = Dashboard.Height+2*Inset;
        private static void Picture(DrawingContext dc, BitmapSource image, Rect bounds)
        {
            for (int i = 13; i > 0; i--)
            {
                var blur = new SolidColorBrush(Color.FromArgb((byte)(2 + (13-i)/3),5,24,72));
                dc.DrawRoundedRectangle(blur,null,new Rect(bounds.X - i, bounds.Y - i + 6,
                    bounds.Width + 2*i,bounds.Height + 2*i), 12+i,12+i);
            }
            dc.PushClip(new RectangleGeometry(bounds,12,12));
            dc.DrawImage(image,bounds);
            dc.Pop();
        }
        private static BitmapSource Scene(BitmapSource view, bool dark, BitmapSource report = null)
        {
            var dv = new DrawingVisual();
            RenderOptions.SetBitmapScalingMode(dv, BitmapScalingMode.HighQuality);
            using (var dc = dv.RenderOpen())
            {
                var bg = new LinearGradientBrush(Art.Brush(dark?"#34436A":"#DFE9FF").Color,Art.Brush(dark?"#252840":"#BCCEF2").Color,25);
                dc.DrawRectangle(bg,null,new Rect(0,0,Width,Height));
                Picture(dc,view,new Rect(Inset,Inset,Dashboard.Width,Dashboard.Height));
                if (report != null)
                {
                    dc.DrawRectangle(new SolidColorBrush(Color.FromArgb(204,9,27,54)),null,new Rect(0,0,Width,Height));
                    Picture(dc,report,DialogBounds(report));
                }
            }
            var bmp = new RenderTargetBitmap(Width, Height, 96,96,PixelFormats.Pbgra32);
            bmp.Render(dv); bmp.Freeze();
            return bmp;
        }
        private static Point Move(Point a, Point b, int frame, int end)
        {
            double t = Math.Max(0,Math.Min(1,1+(frame-end)/11.0));
            double eased = t*t*(3-2*t);
            return a + (b-a)*eased + new Vector(0,-Math.Sin(t*Math.PI)*28);
        }
        private static void Pointer(DrawingContext dc, Point at, int elapsed)
        {
            if (elapsed >= 0 && elapsed < 6)
            {
                var color = Color.FromArgb((byte)(255-elapsed*33),37,127,247);
                var ring = new Pen(new SolidColorBrush(color),3.0);
                double r = 6 + 4 * elapsed;
                dc.DrawEllipse(null,ring,at,r,r);
            }
            dc.PushTransform(new TranslateTransform(at.X,at.Y));
            var outline = new Pen(Brushes.White,1.9) { LineJoin = PenLineJoin.Round };
            dc.DrawGeometry(Art.Brush("#0B1626"),outline,Geometry.Parse("M0,0 L2,27 8,21 13,31 19,28 14,18 23,17 Z"));
            dc.Pop();
        }
        private static Point Location(Grid root,Button b)
        {
            if (b==null || b.ActualWidth<1 || b.ActualHeight<1) throw new InvalidOperationException("Missing demo target.");
            Point local=new Point(b.ActualWidth*.51,Math.Min(b.ActualHeight/2,18));
            return b.TranslatePoint(local,root)+new Vector(Inset,Inset);
        }
        private static BitmapSource Screen(Dashboard app)
        {
            return Art.Render(app.Root,Dashboard.Width,Dashboard.Height,2);
        }

        private static Rect DialogBounds(BitmapSource image)
        {
            double width=Math.Min(1072,Dashboard.Height*image.PixelWidth/(double)image.PixelHeight);
            double height=image.PixelHeight*width/image.PixelWidth;
            return new Rect((Width-width)/2,(Height-height)/2,width,height);
        }
        private static BitmapSource RenderDialog(Border dialog)
        {
            dialog.ClearValue(FrameworkElement.WidthProperty);
            dialog.ClearValue(FrameworkElement.HeightProperty);
            dialog.Measure(new Size(double.PositiveInfinity,double.PositiveInfinity));
            return Art.Render(dialog,(int)Math.Ceiling(dialog.DesiredSize.Width),(int)Math.Ceiling(dialog.DesiredSize.Height),2);
        }
        private static Point Target(Border host,FrameworkElement button,BitmapSource image)
        {
            Rect rect=DialogBounds(image);
            var p=button.TranslatePoint(new Point(button.ActualWidth*.5,button.ActualHeight*.5),host);
            return new Point(rect.Left+rect.Width*p.X/host.ActualWidth,rect.Top+rect.Height*p.Y/host.ActualHeight);
        }

        // Drive the same controls as the application. Measure the targets after
        // layout so the pointer follows both language versions as the UI evolves.
        private static void Film(string lang,bool night)
        {
            var w = new Words(lang=="zh");
            var demo=Demo.Example();
            var app=new Dashboard();
            app.SetTheme(night);
            // Start at the disconnect. The next event is an output switch
            // 360 ms later. Moving B to the return changes the span to 1320 ms.
            app.Show(w,demo,demo.Events[13],null,Mode.Demo,false,false,
                w.T("Fictional events   ·   Sensors off","示例数据   ·   未开启观察"),true,null,Demo.Patterns(Triggers.Focus),false);
            var window=Screen(app);
            var overview=Scene(window,night);
            var dialogs=new Dialogs(null,app,w);
            var measure=dialogs.IntervalView(demo,demo.Events[13],true);
            var scenes=new BitmapSource[4];
            scenes[0]=overview;
            var points=new Point[5];
            points[0]=new Point(Width*.46,Height*.45);
            points[1]=Location(app.Root,app.B("Measure"));
            var cuts=new [] {21,51,87,117};
            var picture=RenderDialog(measure);
            scenes[1]=Scene(window,night,picture);
            var end=Checks.Descend<ComboBox>(measure).Last();
            points[2]=Target(measure,end,picture);
            end.SelectedIndex=17;
            picture=RenderDialog(measure);
            scenes[2]=Scene(window,night,picture);
            var preview=Checks.FindButton(measure,w.T("Preview PNG","预览图片"));
            points[3]=Target(measure,preview,picture);
            preview.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            picture=RenderDialog(measure);
            scenes[3]=Scene(window,night,picture);
            // No file dialog, copy or save is triggered by rendering the tour.
            points[4]=Target(measure,Checks.FindButton(measure,w.T("Save PNG","保存图片")),picture);
            string name=lang+(night ? "-night" : "");
            for (int frame=0;frame<144;++frame)
            {
                int step=Array.FindIndex(cuts,n=>n>frame);
                if (step<0) step=cuts.Length-1;
                var dv=new DrawingVisual();
                using (var dc=dv.RenderOpen())
                {
                    dc.DrawImage(scenes[step],new Rect(0,0,Width,Height));
                    Pointer(dc,Move(points[step],points[step+1],frame,cuts[step]),
                            step==0 ? -1 : frame-cuts[step-1]);
                }
                var bmp=new RenderTargetBitmap(Width,Height,96,96,PixelFormats.Pbgra32);
                bmp.Render(dv);
                File.WriteAllBytes("build/tour/"+name+"-"+frame.ToString("000")+".png",Art.Encode(bmp));
            }
        }
        public static void Tour()
        {
            Directory.CreateDirectory("build/tour");
            foreach (string lang in new[] {"en","zh"})
            {
                Film(lang,false);
                Film(lang,true);
            }
        }
    }
}
