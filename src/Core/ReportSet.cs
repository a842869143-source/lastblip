using System;
using System.Linq;

namespace LastBlip
{
    // A temporary review of independent masked reports, in input order.
    // No file names, pasted prose, inferred collection times or gap headers.
    internal sealed class ReportSet
    {
        public const int MinCount = 3;
        // Fictional USB disconnects. In the final excerpt the output
        // information is incomplete, so a missing mark is inconclusive.
        public const string Example = "LB1DN0/0K-A/360OAB/580P-S/1450J-A\nLB1DN0/0K-A/220OAB\n" +
            "LB1DN1/-180OAB/0K-A/0P-S/1200J-A\nLB1DT0/0K-A";
        private readonly Slice[] clips;
        public readonly GroupSummary Summary;
        public readonly char Trigger;
        public int Count { get { return clips.Length; } }
        public Slice this[int index] { get { return clips[index]; } }
        public string Lines { get { return string.Join(Environment.NewLine,clips.Select(s=>s.Code)); } }

        private ReportSet(Slice[] input, char trigger)
        {
            Trigger=trigger;
            clips=input.Select(s=>s.WithSpacing(null)).ToArray();
            // Reuse the same time windows, partner exclusion and tie rules as
            // local captures. This adapter is discarded after the calculation.
            var source=new Series("",trigger=='D');
            foreach (var s in clips)
            {
                var partner=trigger=='R' ? s.View.ReturnAt(s.Center).Out : null;
                source.Append(new Clip(s.Center,s.View.Events,s.View.Trimmed,partner));
            }
            Summary=new GroupSummary(source,clips[0].Demo,false,imported:true,
                duplicates:clips.Select(s=>s.Code).Distinct(StringComparer.Ordinal).Count()!=Count);
        }

        private static bool Combine(string[] values,bool files,out ReportSet result,out ReportProblem problem)
        {
            result=null;
            problem=null;
            if (values==null || values.Length<MinCount) return false;
            if (values.Length>Spacing.MaxClips)
            {
                problem=new ReportProblem(ReportIssue.TooMany,0);
                return false;
            }
            var input=new Slice[values.Length];
            char trigger='?';
            for(int i=0;i<input.Length;i++)
            {
                if (files)
                {
                    ReplayFiles file;
                    if (ReplayFiles.TryFile(values[i],out file)) input[i]=file.Single;
                }
                else Slice.TryRead(values[i],out input[i]);
                var s=input[i];
                if (s==null) problem=new ReportProblem(ReportIssue.Invalid,i+1);
                else
                {
                    char current=ClipPair.Infer(s);
                    if (i==0) trigger=current;
                    if (current=='?') problem=new ReportProblem(ReportIssue.Unsupported,i+1);
                    else if (s.Demo!=input[0].Demo) problem=new ReportProblem(ReportIssue.Source,i+1);
                    else if (current!=trigger)
                        problem=new ReportProblem(ReportIssue.Trigger,i+1,input[0].Center.Kind,trigger=='D');
                }
                if (problem!=null) return false;
            }
            result=new ReportSet(input,trigger);
            return true;
        }

        public static bool TryPaste(string text,out ReportSet result)
        {
            ReportProblem problem;
            return TryPaste(text,out result,out problem);
        }

        public static bool TryPaste(string text,out ReportSet result,out ReportProblem problem)
        {
            result=null;
            problem=null;
            if (string.IsNullOrWhiteSpace(text) || text.Length>ReplayFiles.MaxChars || text.IndexOf('\0')>=0) return false;
            string[] lines=text.Trim().Split('\n');
            return ReplayFiles.HasEarlierCode(lines) && Combine(lines,false,out result,out problem);
        }

        public static bool TryOpen(string[] paths,out ReportSet result)
        {
            ReportProblem problem;
            return TryOpen(paths,out result,out problem);
        }

        public static bool TryOpen(string[] paths,out ReportSet result,out ReportProblem problem)
        {
            return Combine(paths,true,out result,out problem);
        }
    }

    // Only fixed labels and a one-based position may reach an error message.
    internal enum ReportIssue { Invalid, Unsupported, Source, Trigger, TooMany }

    internal sealed class ReportProblem
    {
        public readonly ReportIssue Issue;
        public readonly int Number;
        public readonly Kind Expected;
        public readonly bool Departure;
        public ReportProblem(ReportIssue issue,int number,Kind expected=Kind.Focus,bool departure=false)
        {
            Issue=issue;
            Number=number;
            Expected=expected;
            Departure=departure;
        }
    }

    internal sealed partial class Words
    {
        public string ReportHint(ReportSet reports)
        {
            var summary=reports.Summary;
            return (summary.Demo ? T("Demo · ","演示 · ") : "") + reports.Count + T(" clips · "," 段 · ") +
                TriggerLabel(summary.Trigger,summary.Departure) +
                T(" · Sources unverified. Press Ctrl + Enter to compare."," · 来源未经验证。按 Ctrl + Enter 对照。");
        }

        public string ReportError(ReportProblem problem,bool files)
        {
            string prefix=T("Clip "+problem.Number+" · ","第 "+problem.Number+" 段 · ");
            switch(problem.Issue)
            {
                case ReportIssue.TooMany:
                    return T("Compare up to 8 single clips at a time.","每次最多对照 8 份单段报告。");
                case ReportIssue.Source:
                    return prefix+T("Keep demo and shared clips separate.","演示与实际记录不能混用。");
                case ReportIssue.Unsupported:
                    return prefix+T("Open this clip on its own. Its trigger does not support comparison.",
                        "该触发类型无法对照，请单独打开此段。");
                case ReportIssue.Trigger:
                    return prefix+T("Match the trigger in clip 1","请匹配第 1 段的触发类型") +
                        T(" (","（")+TriggerLabel(problem.Expected,problem.Departure)+T(").","）。");
                default:
                    return prefix+(files ?
                        T("Choose a single UTF-8 .txt or .md report, up to 8 KiB and 2,048 characters.",
                           "请选择一份 UTF-8 的 .txt 或 .md 单段报告，最多 8 KiB、2,048 字符。") :
                        T("Use one complete LB1 or LB2 code on this line.","这一行应为一条完整的 LB1 或 LB2 码。"));
            }
        }
    }
}
