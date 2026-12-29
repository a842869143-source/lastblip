using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace LastBlip
{
    // One visual for the on-screen preview and the exported image. All of
    // its text, including the event ledger, comes from the two masked slices.
    internal sealed class PairCard : FrameworkElement
    {
        public const int CardWidth=724;
        private static readonly Palette Ink=Palette.Scope;
        private static readonly Brush Mint=Art.Brush("#6BE7CA");
        private static readonly Brush Field=Art.Brush("#0B162B");
        private static readonly Brush Tint=Art.Brush("#203654");
        private static readonly Typeface Face=new Typeface(new FontFamily("Segoe UI, Microsoft YaHei UI"),
            FontStyles.Normal,FontWeights.Normal,FontStretches.Normal);
        private static readonly Typeface Bold=new Typeface(Face.FontFamily,FontStyles.Normal,FontWeights.SemiBold,FontStretches.Normal);
        private static readonly Typeface Mono=new Typeface("Consolas");
        private readonly ClipPair pair;
        private readonly Words w;
        private readonly int rows;

        public PairCard(ClipPair value,Words words)
        {
            pair=value; w=words;
            rows=Math.Max(pair.A.View.Events.Length,pair.B.View.Events.Length);
            Width=CardWidth;
            Height=333+rows*23;
            AutomationProperties.SetName(this,(pair.Demo ? w.T("Demo. ","演示。") : "")+w.PairHeadline(pair)+
                "\n"+w.PairBasis(pair)+"\n"+w.Lane(pair.Lane)+"  A "+w.PairTime(pair,pair.A,pair.Lane)+
                "  B "+w.PairTime(pair,pair.B,pair.Lane)+"\n"+w.PairScope(pair)+"\n"+string.Join("\n",
                new[]{pair.A,pair.B}.SelectMany(s=>s.View.Events.Select(e=>(s==pair.A?"A  ":"B  ")+
                    Words.Offset(e.At-s.Center.At)+"  "+w.Flow(e,true)))));
        }
        protected override AutomationPeer OnCreateAutomationPeer()
        {
            return new FrameworkElementAutomationPeer(this);
        }

        public static BitmapSource ImageOf(ClipPair pair,Words w)
        {
            var view=new PairCard(pair,w);
            return Art.Render(view,CardWidth,(int)view.Height,2);
        }
        private void Text(DrawingContext dc,string label,double x,double y,double size,Brush brush,
            bool strong=false,int align=0,bool mono=false)
        {
            var fmt=new FormattedText(label,CultureInfo.CurrentUICulture,FlowDirection.LeftToRight,
                mono ? Mono : strong ? Bold : Face,size,brush,VisualTreeHelper.GetDpi(this).PixelsPerDip);
            dc.DrawText(fmt,new Point(Math.Round(x-fmt.Width*align/2),Math.Round(y-fmt.Height/2)));
        }
        private static void Rule(DrawingContext dc,Brush color,double x,double y,double x2,double y2,double width=1)
        {
            dc.DrawLine(new Pen(color,width),new Point(x,y),new Point(x2,y2));
        }
        private static double X(long ms) { return 338.5+ms*.119; }
        private void Line(DrawingContext dc,Slice s,string letter,int y)
        {
            long? away=pair.Away(s), d=pair.Offset(s,pair.Lane);
            var tint=Ink.Lanes[(int)pair.Lane];
            var zero=X(0);
            var signal=Ink.Lanes[(int)s.Center.Lane];
            dc.DrawRoundedRectangle(Tint,null,new Rect(36,y-13,26,26),7,7);
            Text(dc,letter,49,y-1,15,Ink.Ink,true,1);
            Text(dc,s.View.Trimmed?"*":"",70,y-1,16,Mint,true);
            Rule(dc,Ink.Line,X(-2000),y+.5,X(2000),y+.5);
            if (away.HasValue && away>0)
            {
                double l=X(-away.Value);
                dc.PushOpacity(.25);
                dc.DrawRectangle(signal,null,new Rect(l,y-7,zero-l,14));
                dc.Pop();
                Rule(dc,signal,l,y-7,l,y+7,2);
            }
            Art.Glyph(dc,(int)s.Center.Lane,zero,y,9,signal);
            if (d.HasValue)
            {
                double x=X(d.Value);
                // Vertical separation preserves an extra event at exactly 0 ms.
                double py=Math.Abs(d.Value)<125 ? y-11 : y;
                if (d!=0) Rule(dc,tint,zero,y+.5,x,y+.5,1.5);
                if (py!=y) Rule(dc,tint,x,y,x,py);
                dc.PushOpacity(.16);
                dc.DrawEllipse(tint,null,new Point(x,py),11,11);
                dc.Pop();
                Art.Glyph(dc,(int)pair.Lane,x,py,13,tint);
            }
            Text(dc,w.PairTime(pair,s,pair.Lane).Replace("-","−"),687,y-1,16,
                d.HasValue ? tint : Ink.Muted,true,2);
        }

        private void Ledger(DrawingContext dc,Slice s,string letter,int x)
        {
            var near=pair.Nearest(s,pair.Lane);
            Text(dc,letter+w.T("   /   Events","   /   事件")+(s.View.Trimmed ? w.T("    * Partial","    * 不完整"):""),
                x,265,13,Ink.Muted,true);
            int y=290;
            foreach (var e in s.View.Events)
            {
                var color=Ink.Lanes[(int)e.Lane];
                Art.Glyph(dc,(int)e.Lane,x+5,y,9,color);
                Text(dc,Words.Offset(e.At-s.Center.At),x+91,y,13.5,e==near ? color : Ink.Muted,false,2,true);
                Text(dc,w.Flow(e,true),x+108,y,14,e==near ? color : Ink.Ink,e==s.Center || e==near);
                if (e==s.Center) Icons.Draw(dc,"pin",new Point(x+302,y),13,Mint);
                y+=23;
            }
        }
        protected override void OnRender(DrawingContext dc)
        {
            dc.DrawRoundedRectangle(Ink.Canvas,null,new Rect(0,0,Width,Height),12,12);
            dc.DrawImage(Art.Logo(),new Rect(24,18,22,22));
            Text(dc,"LastBlip",54,28,15,Ink.Ink,true);
            Text(dc,w.T("A/B comparison","A/B 对照"),130,29,13,Ink.Muted,true);
            Text(dc,pair.Demo?w.T("DEMO   /   FICTIONAL DATA","演示   /   虚构数据"):w.T("MASKED   /   TWO CLIPS","已脱敏   /   两段"),
                700,29,12,Mint,true,2);
            Text(dc,w.PairHeadline(pair),24,65,24,Ink.Ink,true);
            Text(dc,w.PairBasis(pair),24,96,14,Ink.Muted);
            dc.DrawRoundedRectangle(Field,null,new Rect(20,120,684,124),9,9);
            Text(dc,w.T("Clip","片段"),49,141,12,Ink.Muted,true,1);
            Text(dc,w.Lane(pair.Lane),687,141,13,Ink.Lanes[(int)pair.Lane],true,2);
            for (int n=-20;n<=20;n++)
            {
                double x=X(n*100);
                bool major=n%10==0;
                Rule(dc,major ? n==0 ? Ink.Accent : Ink.Line : Tint,x,156,x,major ? 230 : n%5==0 ? 163:159);
                if (major) Text(dc,n==0 ? "0 ms" : (n<0?"−":"+")+Math.Abs(n/10)+" s",x,141,12,
                    n==0?Ink.Ink:Ink.Muted,n==0,1);
            }
            Line(dc,pair.A,"A",176);
            Line(dc,pair.B,"B",218);
            Ledger(dc,pair.A,"A",26);
            Ledger(dc,pair.B,"B",384);
            Rule(dc,Ink.Line,362.5,259,362.5,Height-54);
            Rule(dc,Ink.Line,24,Height-43.5,700,Height-43.5);
            Text(dc,w.PairScope(pair),24,Height-23,12.5,Ink.Muted);
        }
    }
}
