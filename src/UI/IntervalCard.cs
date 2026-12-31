using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace LastBlip
{
    // Render a new image from exactly the values in the anonymous report.
    // Nothing from the interactive ruler or its private event list is copied.
    internal sealed class IntervalCard : FrameworkElement
    {
        private readonly Interval span;
        private readonly Words w;
        private static readonly FontFamily Family = new FontFamily("Segoe UI, Microsoft YaHei UI");
        private static readonly Typeface Strong = new Typeface(Family,FontStyles.Normal,FontWeights.SemiBold,FontStretches.Normal);
        private static readonly Typeface Regular = new Typeface(Family,FontStyles.Normal,FontWeights.Medium,FontStretches.Normal);
        private static readonly Brush Night=Art.Brush("#0E1C34"), Paper=Art.Brush("#F6F9FF"),
            Pale=Art.Brush("#B6C9E1"), Mint=Art.Brush("#88EEDC"), GridLine=Art.Brush("#58708F"),
            Muted=Art.Brush("#485B77");

        private IntervalCard(Interval value,Words words)
        {
            span=value;
            w=words;
        }

        public static BitmapSource ImageOf(Interval value,Words words)
        {
            return Art.Render(new IntervalCard(value,words),1200,630,1);
        }

        private void Text(DrawingContext dc,string text,double x,double y,int size,Brush color,
                          double align=0,bool strong=true)
        {
            var label=new FormattedText(text,CultureInfo.GetCultureInfo(w.Zh ? "zh-CN" : "en-US"),
                FlowDirection.LeftToRight,strong ? Strong : Regular,size,color,
                VisualTreeHelper.GetDpi(this).PixelsPerDip);
            dc.DrawText(label,new Point(Math.Round(x-align*label.Width),Math.Round(y-label.Height/2)));
        }

        private void Endpoint(DrawingContext dc,bool first)
        {
            Kind kind=first ? span.A : span.B;
            int lane=kind==Kind.Focus ? 0 : kind==Kind.Peak ? 1 : kind==Kind.Output ? 2 : 3;
            double x=first ? 54 : 1146, align=first ? 0 : 1;
            Text(dc,first ? "A" : "B",x,192,48,Art.Light[lane],align);
            Text(dc,w.IntervalLabel(kind),x,242,26,Art.Light[lane],align);
        }

        private void Scale(DrawingContext dc)
        {
            for (int i=0;i<=80;i++)
            {
                int height=i%10==0 ? 28 : i%5==0 ? 18 : 10;
                dc.DrawRectangle(GridLine,null,new Rect(67+i*13.3,321-height/2,2,height));
            }
            bool same=span.Delta==0;
            dc.DrawRectangle(same ? GridLine : Mint,null,new Rect(68,320,1064,2));
            if (same)
            {
                dc.DrawEllipse(Night,new Pen(Mint,5),new Point(600,321),12.5,12.5);
                dc.DrawEllipse(Mint,null,new Point(600,321),6,6);
                return;
            }
            foreach(int x in new[]{68,1132})
                dc.DrawEllipse(Night,new Pen(Mint,5),new Point(x,321),7.5,7.5);
        }

        protected override void OnRender(DrawingContext dc)
        {
            dc.DrawRectangle(Night,null,new Rect(0,0,1200,380));
            dc.DrawRectangle(Paper,null,new Rect(0,380,1200,250));
            dc.DrawImage(Art.Logo(),new Rect(52,38,40,40));
            Text(dc,"LastBlip",108,58,30,Brushes.White);
            Text(dc,w.T("Measured interval","测量间隔")+(span.Demo?w.T("  /  Demo","  /  演示"):""),
                1148,58,23,Pale,1,false);
            dc.DrawRectangle(Art.Brush("#2B405C"),null,new Rect(52,103,1096,2));
            Text(dc,Math.Abs(span.Delta).ToString(CultureInfo.InvariantCulture)+" ms",600,196,76,Brushes.White,.5);
            Text(dc,w.IntervalOrder(span.Delta),600,255,23,Mint,.5);
            Endpoint(dc,true);
            Endpoint(dc,false);
            Scale(dc);

            Text(dc,w.T("Recorded between A and B · ","两点之间的记录 · ")+span.Between,52,435,29,Night);
            if (span.Peers>0) Text(dc,w.IntervalPeers(span.Peers),1148,435,22,Muted,1,false);
            for (int i=0;i<4;i++)
            {
                int x=52+274*i;
                Art.Glyph(dc,i,x+9,500,i==2 ? 21 : i==3 ? 19 : 18,Art.Dark[i]);
                Text(dc,w.Lane((Track)i)+" "+span.Count((Track)i),x+34,500,25,Art.Dark[i]);
            }
            dc.DrawRectangle(Art.Brush("#D5DFEE"),null,new Rect(52,547,1096,2));
            Text(dc,w.IntervalLimit(span),52,589,22,Muted,0,false);
        }
    }
}
