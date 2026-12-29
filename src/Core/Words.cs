using System;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LastBlip
{
    internal sealed partial class Words
    {
        public readonly bool Zh;
        public Words(bool zh) { Zh = zh; }
        public string T(string en, string zh) { return Zh ? zh : en; }
        public string Lane(Track track)
        {
            switch (track)
            {
                case Track.Focus: return T("Focus", "焦点");
                case Track.Sound: return T("Sound", "声音");
                case Track.Output: return T("Output", "输出");
                default: return "USB";
            }
        }
        public string Actor(Subject actor, Track lane, bool masked)
        {
            if (actor == null) return T("No output", "无输出设备");
            if (actor.Key == "shared") return T("Shared session", "共享会话");
            if (actor.Key == "sys") return T("System sounds", "系统声音");
            if (masked)
            {
                string name = lane == Track.Usb ? "USB" : lane == Track.Output ?
                    T("Output", "输出") : T("App", "应用");
                return name + " " + actor.Label;
            }
            if (actor.Label == "") return lane == Track.Output ? T("Unnamed output", "未命名设备") :
                T("Unknown app", "未知应用");
            if (actor.Label.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
                return actor.Label.Substring(0, actor.Label.Length - 4);
            return actor.Label;
        }

        public string Flow(PointEvent e, bool masked)
        {
            string to = Actor(e.To, e.Lane, masked);
            switch (e.Kind)
            {
                case Kind.UsbIn: return to + T(" connected", " 已连接");
                case Kind.UsbOut: return to + T(" disconnected", " 已断开");
                case Kind.Peak: return to + T(" · level rose", " · 电平升高");
                case Kind.Focus:
                    if (e.From == null) return to + T(" in front", " 位于前台");
                    break;
            }
            return Actor(e.From, e.Lane, masked) + " → " + to;
        }
        public string Title(Frame frame, PointEvent e)
        {
            var trip = frame.ReturnAt(e);
            if (trip != null)
            {
                if (trip.Duration == 0) return T("Focus returned in one tick", "焦点在同一计时刻度内切回");
                string ms = trip.Duration.ToString(CultureInfo.InvariantCulture);
                return T("Focus returned in " + ms + " ms", "焦点在 " + ms + " 毫秒后切回");
            }
            switch (e.Kind)
            {
                case Kind.Focus: return e.From == null ? T("Foreground observed","记录到前台应用") :
                    T("Foreground changed", "前台应用变了");
                case Kind.Peak: return T("Playback meter rose", "检测到播放电平上升");
                case Kind.Output: return T("Default output changed", "默认输出变了");
                case Kind.UsbOut: return T("USB disconnected", "USB 设备断开");
                default: return T("USB connected", "USB 设备接入");
            }
        }

        public string Detail(Frame frame, PointEvent e, bool masked)
        {
            var trip = frame.ReturnAt(e);
            if (trip == null) return Flow(e, masked);
            return Flow(trip.Out, masked) + " → " + Actor(trip.Back.To, Track.Focus, masked);
        }
        public static string Offset(long delta)
        {
            return (delta > 0 ? "+" : "") + delta.ToString(CultureInfo.InvariantCulture) + " ms";
        }
        public string Stamp(long delta)
        {
            return (delta < 0 ? "−" : delta > 0 ? "+" : "") +
                (Math.Abs(delta) / 1000.0).ToString("0.00", CultureInfo.InvariantCulture) + " s";
        }

        public string ShareTitle(Slice slice)
        {
            return (slice.Demo ? T("Demo · ", "演示 · ") : "") + Title(slice.View, slice.Center);
        }
        public string Summary(Slice slice)
        {
            var result = new StringBuilder();
            result.AppendLine("LastBlip | " + ShareTitle(slice));
            var brief = Describe(slice.View,slice.Center);
            result.AppendLine(Detail(slice.View,slice.Center,true));
            result.AppendLine(brief.Observation);
            result.AppendLine(T("Next check · ","下一步排查 · ") + brief.Check);
            result.AppendLine(brief.Limit);
            if (slice.Rhythm != null)
            {
                result.AppendLine(Pattern(slice.Rhythm));
                result.AppendLine(Intervals(slice.Rhythm));
                result.AppendLine(Example(slice.Rhythm));
            }
            foreach (var e in slice.View.Events)
                result.AppendLine((e == slice.Center ? "* " : "  ") + Offset(e.At - slice.Center.At) +
                    " | " + Lane(e.Lane) + " | " + Flow(e, true));
            result.AppendLine(T("Names replaced. Timing alone cannot establish cause.",
                                "名称已替换。时间接近不能证明因果。"));
            result.Append(slice.Code);
            return result.ToString();
        }
    }
}
