using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace LastBlip
{
    // Portrait companion to docs/case-card.js. The input is deliberately
    // limited to a catalog entry, the language and one of three answers.
    internal sealed class CaseCard : FrameworkElement
    {
        private static readonly FontFamily Family = new FontFamily("Segoe UI, Microsoft YaHei UI");
        private readonly CaseFile file;
        private readonly Words w;
        private readonly int choice;
        private static readonly Brush Ink=Art.Brush("#13223B"), Muted=Art.Brush("#475F7C"),
            Link=Art.Brush("#204DCC"), Mint=Art.Brush("#67F1D7");

        private CaseCard(CaseFile c,Words words,int result) { file=c; w=words; choice=result; }

        public static BitmapSource ImageOf(CaseFile c,Words w,int choice)
        {
            return Art.Render(new CaseCard(c,w,choice),1080,1350,1);
        }
        private void Text(DrawingContext dc,string value,double x,double y,int size,int width,Brush ink,
                          int weight=500,int lines=1)
        {
            var font=new Typeface(Family,FontStyles.Normal,FontWeight.FromOpenTypeWeight(weight),FontStretches.Normal);
            var culture=CultureInfo.GetCultureInfo(w.Zh?"zh-CN":"en-US");
            while(size>=20)
            {
                var label=new FormattedText(value,culture,FlowDirection.LeftToRight,font,size,ink,
                    VisualTreeHelper.GetDpi(this).PixelsPerDip) {MaxTextWidth=width,LineHeight=size*1.45};
                if (label.Height<=lines*label.LineHeight+1 && label.Width<=width+1)
                {
                    dc.DrawText(label,new Point(x,Math.Round(y-label.Height/2)));
                    return;
                }
                size--;
            }
            throw new InvalidOperationException("Case card label exceeds layout: "+file.Number);
        }
        protected override void OnRender(DrawingContext dc)
        {
            var s=file.Text(w);
            dc.DrawRectangle(Art.Brush("#F6F9FF"),null,new Rect(0,0,1080,1350));
            var sky=new LinearGradientBrush(Art.Brush("#0C1930").Color,Art.Brush("#193866").Color,17);
            dc.DrawRectangle(sky,null,new Rect(0,0,1080,362));
            dc.DrawImage(Art.Logo(),new Rect(68,54,54,54));
            Text(dc,"LastBlip",138,80,36,244,Brushes.White,700);
            var border=Art.Brush("#C5D7F2");
            Text(dc,w.T("WINDOWS CASEBOOK","WINDOWS 排查案例"),670,81,23,247,border,600);
            Text(dc,file.Number,942,80,32,90,Mint,700);
            Text(dc,s.Title,66,188,64,951,Brushes.White,700);
            var grid=Art.Brush("#436084");
            for(int i=0;i<=64;i++)
            {
                int h=i%16==0?48:i%4==0?32:15;
                dc.DrawRectangle(grid,null,new Rect(70+i*14.7,279-h/2,2,h));
            }
            dc.DrawRectangle(grid,null,new Rect(70,278,941,2));
            var sample=file.Sample();
            foreach(var e in sample.View.Events)
            {
                double x=540+(e.At-sample.Center.At)*.235;
                dc.DrawRoundedRectangle(Art.Light[(int)e.Lane],null,
                    new Rect(x-5,e==sample.Center?248:257,10,e==sample.Center?62:44),5,5);
            }
            Text(dc,"−2 s",69,326,23,120,border,600);
            Text(dc,"0 ms",510,327,23,88,Brushes.White,600);
            Text(dc,"+2 s",962,326,23,100,border,600);
            Text(dc,w.T("FICTIONAL REPLAY","虚构示例"),70,414,24,575,Link,700);
            Text(dc,s.Clue,68,483,33,944,Ink,600,2);
            dc.DrawRectangle(Art.Brush("#D7E0F0"),null,new Rect(68,548,944,2));
            for (int i=0;i<2;i++)
            {
                int y=619+i*110;
                dc.DrawEllipse(Art.Brush("#E0EAFF"),null,new Point(95,y),27,27);
                Text(dc,(i+1).ToString(),86,y,31,40,Link,700);
                Text(dc,i==0?s.First:s.Second,144,y,32,868,Ink,500,2);
            }
            dc.DrawRoundedRectangle(Art.Brush("#E5EDFF"),null,new Rect(50,804,980,230),28,28);
            Text(dc,s.Question,84,856,34,915,Ink,700,2);
            string next=s.Next(choice);
            var advice=next.Length>0 ? CaseFile.Answer(w,choice)+"   /   "+next :
                w.T("Open the case and choose what you observed to get the next check.",
                    "打开案例，按自己的情况选「吻合」「不吻合」或「没抓到」，查看下一步。");
            Text(dc,advice,84,962,31,910,Link,500,3);
            Text(dc,w.T("Open the interactive case","扫码打开交互案例"),68,1148,39,645,Ink,700);
            Text(dc,w.T("Public example only. No device events.","二维码只含公开链接，不带本机记录。"),69,1214,29,644,Muted);
            Text(dc,"a842869143-source.github.io/lastblip/",69,1270,25,644,Muted);
            dc.DrawRectangle(Brushes.White,null,new Rect(741,1059,270,270));
            byte[] bits=Convert.FromBase64String(s.Qr);
            for(int i=0;i<37*37;i++)
                if ((bits[i>>3] & (128>>(i%8)))!=0)
                    dc.DrawRectangle(Ink,null,new Rect(765+(i%37)*6,1083+(i/37)*6,6,6));
        }
    }
}
