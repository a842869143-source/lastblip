using System;
using System.Text;

namespace LastBlip
{
    internal sealed partial class Words
    {
        public string PairAnchor(ClipPair pair)
        {
            switch (pair.Trigger)
            {
                case 'R': return T("Focus return","焦点切回");
                case 'D': return T("Focus left","焦点切出");
                case 'P': return T("Level rise","电平升高");
                case 'K': return T("USB disconnect","USB 断开");
                default: return T("Output switch","音频输出切换");
            }
        }

        public string PairTime(ClipPair pair, Slice s, Track lane)
        {
            var at=pair.Offset(s,lane);
            return at.HasValue ? Offset(at.Value) :
                s.View.Trimmed ? T("Unknown","未知") : T("None seen","未见");
        }

        public string PairHeadline(ClipPair pair)
        {
            var a=pair.Offset(pair.A,pair.Lane);
            var b=pair.Offset(pair.B,pair.Lane);
            string item=pair.Lane==Track.Output ? T("output change","输出切换") :
                pair.Lane==Track.Focus ? T("focus switch","焦点变化") :
                pair.Lane==Track.Sound ? T("level rise","电平升高") : T("USB event","USB 变化");
            if (pair.Lane==pair.A.Center.Lane) item=T("extra ","额外的")+item;
            if (a.HasValue && b.HasValue)
            {
                long diff=b.Value-a.Value;
                return diff==0 ? T("Same "+item+" offset in both clips","两段的"+item+"出现在相同偏移处") :
                    T("B’s "+item+" is "+Math.Abs(diff)+" ms "+(diff>0?"later":"earlier"),
                      "B 的"+item+"比 A "+(diff>0?"晚 ":"早 ")+Math.Abs(diff)+" 毫秒");
            }
            if ((!a.HasValue && pair.A.View.Trimmed) || (!b.HasValue && pair.B.View.Trimmed))
                return T("Incomplete evidence for this track","这条轨道的记录不足，无法判断");
            if (!a.HasValue && !b.HasValue) return T("No "+item+" seen in either clip","两段均未见"+item);
            string who=a.HasValue ? "A" : "B";
            string article=item.StartsWith("e",StringComparison.Ordinal) || item.StartsWith("o",StringComparison.Ordinal) ? "an " : "a ";
            return T("Only "+who+" shows "+article+item,"仅 "+who+" 记录到"+item);
        }

        public string PairBasis(ClipPair p)
        {
            string label="0 ms = "+PairAnchor(p);
            if (p.Trigger!='R') return label+T("   ·   Nearest extra event per track","   ·   每条轨道取最近的额外变化");
            long d=p.Away(p.B).Value-p.Away(p.A).Value;
            return label+T("   ·   Time away    A ","   ·   切出时长    A ")+p.Away(p.A)+" ms    B "+p.Away(p.B)+
                " ms    ("+(d==0 ? T("same","相同") : "B − A   "+Offset(d))+")";
        }

        public string PairScope(ClipPair pair)
        {
            return (pair.Partial ? T("Partial record. ","记录不完整。") : "")+
                T("Aliases reset for each clip. Timing alone cannot establish cause.",
                  "两段分别编号，同名代号不代表同一对象。时间接近不能证明因果。");
        }

        // Leave the compact code by itself on the last line. Both offline
        // readers can accept the whole Markdown report as well as the code.
        public string PairReport(ClipPair pair)
        {
            var s=new StringBuilder();
            s.AppendLine("**LastBlip A/B"+(pair.Demo?T(" · Demo"," · 演示"):"")+"**  ");
            s.AppendLine(PairHeadline(pair)+"  ");
            s.AppendLine(PairBasis(pair)).AppendLine();
            s.AppendLine(T("| Nearest extra event | A | B |","| 最近的额外变化 | A | B |"));
            s.AppendLine("| --- | ---: | ---: |");
            for (int n=0;n<4;n++)
            {
                var lane=(Track)n;
                string hi=pair.Lane==lane ? "**" : "";
                s.AppendLine("| "+hi+Lane(lane)+hi+" | "+PairTime(pair,pair.A,lane)+" | "+PairTime(pair,pair.B,lane)+" |");
            }
            s.AppendLine().AppendLine(PairScope(pair));
            s.AppendLine(T("Open in LastBlip 0.6+ or its [offline reader](https://github.com/a842869143-source/lastblip/releases/latest).",
                "用 LastBlip 0.6+ 或配套的[离线回放页](https://github.com/a842869143-source/lastblip/releases/latest)打开。"));
            s.AppendLine().Append(pair.Code);
            return s.ToString();
        }
    }
}
