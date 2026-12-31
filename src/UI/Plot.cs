using System;
using System.Globalization;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace LastBlip
{
    internal sealed class Plot : FrameworkElement
    {
        private static readonly Typeface Face = new Typeface(new FontFamily("Segoe UI, Microsoft YaHei UI"),
            FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
        private static readonly Typeface Strong = new Typeface(Face.FontFamily,
            FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal);
        private static readonly Brush Wash = Art.Brush("#142C6AFF"), DarkWash = Art.Brush("#1789AEFF"),
            Shade = Art.Brush("#0D58709A"), DarkShade = Art.Brush("#14BACDF9");
        public Palette Colors;
        public Frame Frame;
        public PointEvent Selected;
        public Words W;
        public bool Small;
        public long Origin;
        public Track? Filter;
        private EventSearch search = EventSearch.Empty;
        public Action<PointEvent> Click, Hover;
        private static readonly Brush CursorInk=Art.Brush("#83EFDB"), TimeWash=Art.Brush("#156AE1C8");
        public bool Masked;
        private PointEvent hovered, rowOver;
        private readonly List<KeyValuePair<Rect,PointEvent>> labels = new List<KeyValuePair<Rect,PointEvent>>();
        private const double Left = 111, Axis = 28;
        private double Right { get { return ActualWidth - 27; } }
        private double Gap { get { return (ActualHeight - Axis - 1) / 4; } }
        private double Y(Track lane) { return Math.Floor(Axis + Gap * ((int)lane + .5)) + .5; }
        private int Radius { get { return Small ? Slice.Radius : 0; } }
        private int Span { get { return Small ? 2 * Slice.Radius : Trail.Window; } }
        internal double X(long at)
        {
            return Left + (Right - Left) * (1 + (at - Origin - Radius) / (double)Span);
        }
        public void Set(Palette colors, Words words, Frame frame, PointEvent selected, Track? filter,
                        bool masked, bool small, long origin, EventSearch query = null)
        {
            if (search != query || Frame != frame || W != words || Small != small || selected != Selected || Origin != origin || masked != Masked || Filter != filter)
            {
                ToolTip = null;
                labels.Clear();
                hovered = rowOver = null;
            }
            search = query ?? EventSearch.Empty;
            Colors = colors; Frame = frame; Selected = selected; W = words; Filter = filter;
            Small = small; Origin = origin; Masked = masked;
            InvalidateVisual();
        }
        public void FromRow(PointEvent item)
        {
            if (item == rowOver) return;
            rowOver = item;
            if (Hover!=null) Hover(item);
            InvalidateVisual();
        }
        private FormattedText Format(string text, double size, Brush brush, bool strong)
        {
            return new FormattedText(text, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight,
                strong ? Strong : Face, size, brush, VisualTreeHelper.GetDpi(this).PixelsPerDip);
        }
        private void Label(DrawingContext dc, string value, double x, double y, double size, Brush brush, bool center)
        {
            var fmt = Format(value, size, brush, !center);
            dc.DrawText(fmt, new Point(Math.Round(center ? x - fmt.Width/2 : x), Math.Round(y - fmt.Height/2)));
        }
        private bool InRange(PointEvent e)
        {
            return e != null && e.At >= Origin + Radius - Span && e.At <= Origin + Radius;
        }
        private void Guide(DrawingContext dc, PointEvent mark, bool withTime)
        {
            double x = X(mark.At);
            var color = Colors.Night ? CursorInk : Colors.Accent;
            dc.DrawLine(new Pen(color, 1.25), new Point(x, Axis-3), new Point(x, ActualHeight-2));
            if (!withTime) return;
            string when = Small ? Words.Offset(mark.At - Origin) : W.Stamp(mark.At - Origin);
            var value = Format(when, 12, Colors.OnFill, true);
            double width = Math.Ceiling(value.Width)+15;
            double start = Math.Round(Math.Min(ActualWidth - width - 2, Math.Max(0,x - width/2)));
            var labelBrush=Colors.Night ? CursorInk : Colors.Fill;
            dc.DrawRoundedRectangle(labelBrush, null, new Rect(start,2,width,21), 5,5);
            dc.DrawText(value,new Point(start+7,Math.Round(12.5-value.Height/2)));
            var pointer = new StreamGeometry();
            using (var g = pointer.Open())
            {
                g.BeginFigure(new Point(x-4,22),true,true);
                g.LineTo(new Point(x+4,22),true,false);
                g.LineTo(new Point(x,27),true,false);
            }
            dc.DrawGeometry(labelBrush,null,pointer);
        }

        // Keep annotations in data coordinates. A band requires both observed
        // boundaries and matching foreground subjects. Don't extend it to "now".
        private void Notes(DrawingContext dc, Track lane)
        {
            var marks = new List<PointEvent>();
            foreach (var e in Frame.Events)
            {
                if (e.Lane != lane || !InRange(e)) continue;
                marks.Add(e);
                if (marks.Count > 26) return;
            }
            if (marks.Count==0 || Gap < 22) return;
            double y=Y(lane);
            int index=(int)lane;
            var spans = new bool[marks.Count];
            double guide=InRange(Selected) ? X(Selected.At) : -100;
            if (lane==Track.Focus && !Frame.Trimmed)
            {
                for (int i=0; i+1<marks.Count; ++i)
                {
                    PointEvent a=marks[i], b=marks[i+1];
                    if (!search.MatchesForeground(a.To)) continue;
                    double x=X(a.At), width=X(b.At)-x;
                    if (width<12 || !Subject.Same(a.To,b.From)) continue;
                    bool back=b.At-a.At<=2000 && Subject.Same(a.From,b.To) && !Subject.Same(a.From,a.To);
                    string name=back ? (b.At-a.At)+" ms" : W.Actor(a.To,lane,Masked);
                    var text=Format(name,12.5,Colors.Lanes[0],true);
                    var band=new Rect(x,y-10,width,20);
                    dc.DrawRoundedRectangle(Colors.Bands[0],null,band,3,3);
                    spans[i]=true;
                    double middle=x+width/2;
                    if (text.Width+23 < width && Math.Abs(guide-middle)>text.Width/2+2)
                    {
                        dc.DrawText(text,new Point(Math.Round(middle-text.Width/2),Math.Round(y-text.Height/2)));
                    }
                    labels.Add(new KeyValuePair<Rect,PointEvent>(band,a));
                }
            }
            // Leave enough space for the neighbouring symbol and the selection
            // cursor. When there isn't room, the mark and its tooltip remain.
            double used=Left;
            for (int i=0;i<marks.Count;i++)
            {
                if (spans[i] && i>0 && spans[i-1]) continue;
                var e=marks[i];
                if (!search.Matches(e)) continue;
                double x=X(e.At);
                double min=Math.Max(used,i==0 ? Left : X(marks[i-1].At)+14);
                double max=i==marks.Count-1 ? Right : X(marks[i+1].At)-14;
                if (i>0 && spans[i-1]) min=x;
                if (spans[i]) max=x;
                if (guide<x-1) min=Math.Max(min,guide+5);
                if (guide>x+1) max=Math.Min(max,guide-5);
                if (!Small && lane==Track.Focus && marks.Count>1 && i+1<marks.Count && !search.Active) continue;
                if (lane==Track.Sound && !Small && marks.Count>4) continue;
                var caption=Small || lane==Track.Usb || lane==Track.Output ? W.Flow(e,Masked) :
                    lane==Track.Focus && search.Active && !search.MatchesForeground(e.To) && e.From!=null ?
                    W.Actor(e.From,lane,Masked) : W.Actor(e.To,lane,Masked);
                string duration=null;
                if (search.Active && !Small && lane==Track.Focus && !Frame.Trimmed)
                {
                    var pair=Frame.ReturnAt(e);
                    if (pair!=null && search.Matches(pair.Out) && search.Matches(pair.Back))
                    {
                        if (e==pair.Back) continue;
                        duration=pair.Duration+" ms";
                        caption+="  ·  "+duration;
                    }
                }
                var fmt=Format(caption,12.5,Colors.Lanes[index],false);
                double width=Math.Ceiling(fmt.Width)+14;
                if (duration!=null && x+12+width>max && x-12-width<min)
                {
                    fmt=Format(duration,12.5,Colors.Lanes[index],false);
                    width=Math.Ceiling(fmt.Width)+14;
                }
                bool right=x+12+width<=max;
                if (!right && x-12-width<min) continue;
                double start=right ? x+11 : x-11-width;
                var box=new Rect(Math.Round(start),y-10,width,20);
                dc.DrawRoundedRectangle(Colors.Canvas,null,box,4,4);
                dc.DrawRoundedRectangle(Colors.Bands[index],null,box,4,4);
                dc.DrawText(fmt,new Point(box.Left+7,Math.Round(y-fmt.Height/2)));
                labels.Add(new KeyValuePair<Rect,PointEvent>(box,e));
                used=box.Right+5;
            }
        }

        protected override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);
            labels.Clear();
            if (Frame == null || W == null || Right < Left + 120 || Gap <= 0) return;
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(RenderSize));
            var rule = new Pen(Colors.Line,1);
            var ticks = Small ? 4 : 6;
            var active = InRange(hovered) ? hovered : InRange(rowOver) ? rowOver : Selected;
            if (InRange(active) && InRange(Selected) && active!=Selected)
            {
                double first=X(Selected.At), last=X(active.At);
                dc.DrawRectangle(TimeWash,null,new Rect(Math.Min(first,last),Axis,Math.Abs(first-last),ActualHeight-Axis-1));
                dc.DrawLine(new Pen(Colors.Accent,1){DashStyle=DashStyles.Dash},
                    new Point(first,Axis),new Point(first,ActualHeight-2));
            }
            else if (!Small && InRange(Selected))
            {
                double start = Math.Max(Left,X(Selected.At-Slice.Radius));
                double end = Math.Min(Right,X(Selected.At+Slice.Radius));
                dc.DrawRoundedRectangle(Colors.Night ? DarkWash : Wash,null,
                    new Rect(start,Axis,end-start,ActualHeight-Axis-2),4,4);
            }
            // A zoom near an edge must not imply that missing time was observed.
            if (Small && !Masked)
            {
                double before = X(Frame.End - Trail.Window);
                double after = X(Frame.End);
                Brush missing = Colors.Night ? DarkShade : Shade;
                if (before > Left) dc.DrawRectangle(missing,null,new Rect(Left,Axis,Math.Min(before,Right)-Left,ActualHeight-Axis));
                if (after < Right) dc.DrawRectangle(missing,null,new Rect(Math.Max(Left,after),Axis,Right-Math.Max(Left,after),ActualHeight-Axis));
            }
            for (int i=0; i<=ticks*10; ++i)
            {
                double x = Left + (Right-Left)*i/(ticks*10);
                bool major = i%10 == 0;
                double snapped = Math.Floor(x)+.5;
                if (major)
                {
                    int n=i/10;
                    string text=Small ? (n>2?"+":"")+(n-2)+" s" : n==ticks ? "0 s" : "−"+(ticks-n)*10+" s";
                    if (!InRange(active) || Math.Abs(x-X(active.At))>61)
                        Label(dc,text,x,12,12,Colors.Muted,true);
                }
                dc.DrawLine(rule, new Point(snapped,Axis),new Point(snapped,major ? ActualHeight-2 : Axis+(i%5==0?6:3)));
            }
            for (int i=0;i<4;i++)
            {
                var lane=(Track)i;
                double y=Y(lane);
                bool muted=Filter.HasValue && Filter.Value!=lane;
                if (muted) dc.PushOpacity(.42);
                dc.DrawLine(rule,new Point(Left,y),new Point(Right,y));
                Icons.Draw(dc,Icons.Tracks[i],new Point(20,y-.5),18,Colors.Lanes[i]);
                Label(dc,W.Lane(lane),37,y,13.5,Colors.Ink,false);
                if (muted) dc.Pop();
                else Notes(dc,lane);
            }
            if (InRange(active)) Guide(dc,active,true);
            foreach (PointEvent e in Frame.Events)
            {
                if (!InRange(e)) continue;
                bool dim=(Filter.HasValue && Filter.Value!=e.Lane) || !search.Matches(e);
                if (dim) dc.PushOpacity(.32);
                double x=X(e.At), y=Y(e.Lane);
                int i=(int)e.Lane;
                Brush tint=Colors.Lanes[i];
                Art.Glyph(dc,i,x,y,13,Colors.Canvas);
                Art.Glyph(dc,i,x,y,i==2 ? 12 : 10,tint);
                if (dim) dc.Pop();
            }
            if (InRange(Selected)) Ring(dc,Selected);
            if (active!=Selected && InRange(active)) Ring(dc,active);
        }
        private void Ring(DrawingContext dc, PointEvent e)
        {
            int lane=(int)e.Lane;
            var point = new Point(X(e.At),Y(e.Lane));
            dc.DrawEllipse(Colors.Canvas,new Pen(Colors.Lanes[lane],1.7),point,9,9);
            Art.Glyph(dc,lane,point.X,point.Y,10,Colors.Lanes[lane]);
        }

        internal PointEvent Hit(Point mouse)
        {
            if (Frame==null || Gap<=0) return null;
            PointEvent result=null;
            double best=13;
            foreach (var e in Frame.Events)
            {
                if (!InRange(e) || !search.Matches(e) || Math.Abs(Y(e.Lane)-mouse.Y)>Math.Min(15,Gap*.49)) continue;
                double dx=Math.Abs(X(e.At)-mouse.X);
                if (dx<best) { result=e; best=dx; }
            }
            if (result==null)
            {
                foreach (var label in labels)
                    if (label.Key.Contains(mouse)) return label.Value;
            }
            return result;
        }
        protected override void OnMouseMove(MouseEventArgs e)
        {
            var item=Hit(e.GetPosition(this));
            Cursor = item==null || Click==null ? Cursors.Arrow : Cursors.Hand;
            if (hovered==item) return;
            hovered=item;
            if (Hover!=null) Hover(item);
            ToolTip = item==null ? null : W.Flow(item,Masked);
            InvalidateVisual();
        }
        protected override void OnMouseLeave(MouseEventArgs e)
        {
            base.OnMouseLeave(e);
            hovered=null; ToolTip=null;
            if (Hover!=null) Hover(null);
            InvalidateVisual();
        }
        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            var row=Hit(e.GetPosition(this));
            if (row!=null && Click!=null) Click(row);
        }
    }
}
