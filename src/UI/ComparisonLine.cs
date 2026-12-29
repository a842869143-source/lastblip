using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace LastBlip
{
    // Each accessible row button supplies the label and interaction. This
    // element draws the same four-second ruler for every retained excerpt.
    internal sealed class ComparisonLine : FrameworkElement
    {
        private static readonly Typeface Face = new Typeface(new FontFamily("Segoe UI, Microsoft YaHei UI"),
            FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
        private static readonly Typeface Strong = new Typeface(Face.FontFamily,
            FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal);
        private static readonly Palette Ink = Palette.Scope;
        private const double Left = 164;
        private double Right { get { return ActualWidth-127; } }
        private readonly Track trigger, lane;
        private readonly bool header;
        private readonly long? offset, departure;
        private readonly string number, duration, nearest;
        public readonly string Accessible;

        public ComparisonLine(Words w, Series group, Comparison c, int index)
        {
            trigger=group.Latest.Mark.Lane;
            lane=c.Lane;
            bool returns=trigger==Track.Focus && !group.Departure;
            header=index<0;
            if (header)
            {
                number=w.T("Clip","片段");
                duration=returns ? w.T("Away","切走时长") : w.T("Gap","间隔");
                nearest=w.Lane(lane);
                return;
            }
            var clip=group.Clips[index];
            var e=c.Nearest[index];
            if (clip.Partner!=null) departure=clip.Partner.At-clip.At;
            number=(index+1).ToString("00", CultureInfo.InvariantCulture);
            duration=returns ? (departure.HasValue ? -departure.Value+" ms" : "—") :
                index==0 ? "—" : Words.Duration(group.Intervals(clip).Gaps[index-1]);
            if (e!=null) offset=e.At-clip.At;
            nearest=offset.HasValue ? Words.Offset(offset.Value).Replace("-","−") :
                clip.Context.Trimmed ? w.T("Unknown","未知") : w.T("None seen","未见");
            if (clip.Context.Trimmed) number+="*";
            Accessible=w.T("Capture ","片段 ")+(index+1)+"   "+
                (returns ? w.T("Away ","切走时长 ") : w.T("Gap ","间隔 "))+duration+
                "   ·   "+w.Lane(lane)+"  "+nearest+(e!=null ? "   "+w.Flow(e,false) : "")+
                (clip.Context.Trimmed ? w.T("   ·   Partial clip","   ·   片段不完整") : "");
        }
        private double X(long ms)
        {
            return Left + (Right-Left)*(ms+Slice.Radius)/(2.0*Slice.Radius);
        }
        private void Label(DrawingContext dc, string text, double x, double size, Brush color, bool bold, int align)
        {
            var fmt=new FormattedText(text,CultureInfo.CurrentUICulture,FlowDirection.LeftToRight,
                bold ? Strong : Face,size,color,VisualTreeHelper.GetDpi(this).PixelsPerDip);
            dc.DrawText(fmt,new Point(Math.Round(x - align*fmt.Width/2),Math.Round((ActualHeight-fmt.Height)/2)));
        }
        protected override void OnRender(DrawingContext dc)
        {
            if (Right<=Left+190 || ActualHeight<10) return;
            double y=Math.Floor(ActualHeight/2)+.5;
            double zero=X(0);
            if (header)
            {
                Label(dc,number,11,12,Ink.Muted,false,0);
                Label(dc,duration,76,12,Ink.Muted,false,0);
                Label(dc,nearest,ActualWidth-12,12,Ink.Lanes[(int)lane],true,2);
                for (int i=-2; i<=2; i++)
                    Label(dc,i==0 ? "0 ms" : (i>0 ? "+" : "−")+Math.Abs(i)+" s",X(1000*i),12,
                        i==0 ? Ink.Ink : Ink.Muted,i==0,1);
                return;
            }
            Label(dc,number,11,13.5,Ink.Ink,true,0);
            Label(dc,duration,76,13.5,Ink.Ink,false,0);
            var tint=Ink.Lanes[(int)lane];
            var anchor=Ink.Lanes[(int)trigger];
            var pen=new Pen(Ink.Line,1);
            dc.DrawLine(pen,new Point(Left,y),new Point(Right,y));
            for (int tick=-20; tick<=20; tick++)
            {
                double x=Math.Floor(X(tick*100))+.5;
                bool major=tick%10==0;
                double h=tick%5==0 ? 4 : 2;
                dc.DrawLine(tick==0 ? new Pen(anchor,1) : pen,
                    new Point(x,major ? 0 : y-h),new Point(x,major ? ActualHeight : y+h));
            }
            if (departure.HasValue)
            {
                double start=X(departure.Value);
                dc.PushOpacity(.44);
                dc.DrawRoundedRectangle(anchor,null,new Rect(start,y-5,zero-start,10),2,2);
                dc.Pop();
                dc.DrawLine(new Pen(anchor,2),new Point(start,y-5),new Point(start,y+5));
            }
            if (offset.HasValue)
            {
                double x=X(offset.Value);
                dc.DrawLine(new Pen(tint,1.7),new Point(x,y),new Point(zero,y));
                Art.Glyph(dc,(int)lane,x,y,16,Ink.Canvas);
                Art.Glyph(dc,(int)lane,x,y,12,tint);
                // Simultaneous events share a coordinate. Leave the center mark
                // legible inside the larger companion symbol.
                if (Math.Abs(x-zero)<8) dc.DrawEllipse(null,new Pen(tint,1.6),new Point(x,y),9,9);
            }
            Art.Glyph(dc,(int)trigger,zero,y,12,Ink.Canvas);
            Art.Glyph(dc,(int)trigger,zero,y,9,anchor);
            Label(dc,nearest,ActualWidth-12,13.5,offset.HasValue ? tint : Ink.Muted,offset.HasValue,2);
        }
    }
}
