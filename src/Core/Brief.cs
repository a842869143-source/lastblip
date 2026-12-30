using System;
using System.Collections.Generic;
using System.Linq;

namespace LastBlip
{
    // A brief belongs to a single frame and mark. The sharing path builds it
    // again on the parsed aliases. No narrative travels in a replay code.
    internal sealed class Brief
    {
        public readonly string Observation, Check, Limit;
        public readonly PointEvent[] Evidence;
        public Brief(string observation, string check, string limit, PointEvent[] evidence)
        {
            Observation = observation; Check = check; Limit = limit; Evidence = evidence;
        }
    }

    internal sealed partial class Words
    {
        private string Millis(long ms) { return ms + T(" ms", " 毫秒"); }
        private string Span(long[] values)
        {
            long lo = values.Min(), hi = values.Max();
            return (lo == hi ? "" : lo + "–") + Millis(hi);
        }

        // Relative to the selected edge. Equal timestamps cannot establish order.
        private string Relative(PointEvent other, PointEvent mark, Trip trip)
        {
            string anchor = trip != null ? mark == trip.Back ? T("focus returned","切回") : T("focus left","切出") :
                mark.Kind == Kind.UsbOut ? T("the disconnect","断开") :
                mark.Kind == Kind.UsbIn ? T("the connection","接入") :
                mark.Kind == Kind.Output ? T("the output change","输出变化") :
                mark.Kind == Kind.Peak ? T("the meter rise","电平上升") : T("this focus event","这次前台记录");
            string what = other.Kind == Kind.Output ? T("The default output changed","默认输出发生变化") :
                other.Kind == Kind.UsbOut ? T("A USB disconnect was logged","记录到 USB 断开") :
                other.Kind == Kind.UsbIn ? T("A USB connection was logged","记录到 USB 接入") :
                other.Kind == Kind.Focus ? T("A foreground event was logged","记录到前台活动") :
                other.To.Key == "sys" ? T("The system sounds meter rose","系统声音电平升高") :
                T("A playback meter rose","播放电平升高");
            long d = other.At - mark.At;
            if (d == 0) return T(what+" at the same recorded millisecond.",what+"，与所选事件记录在同一毫秒。");
            string by = Millis(Math.Abs(d));
            return T(what+" "+by+(d < 0 ? " before " : " after ")+anchor+".",
                anchor+(d < 0 ? "前 " : "后 ")+by+"，"+what+"。");
        }

        public Brief Describe(Frame frame, PointEvent mark)
        {
            var trip = frame.ReturnAt(mark);
            var other = frame.Nearby(mark).Where(p => p != mark &&
                (trip == null || (p != trip.Out && p != trip.Back)))
                .OrderBy(p => Math.Abs(p.At - mark.At)).ToArray();
            var facts = new List<string>();
            var evidence = new List<PointEvent>();
            if (trip != null)
            {
                long[] durations = frame.ReturnDurations(trip);
                if (durations.Length > 1)
                    facts.Add(T(durations.Length+" matching round trips lasted "+Span(durations)+".",
                        "记录到 "+durations.Length+" 次相同往返，切出持续 "+Span(durations)+"。"));
            }
            // Prefer the USB / routing pair, otherwise the nearest other
            // track. Chronological input breaks ties in favor of the earlier row.
            var across = other.Where(p => p.Lane != mark.Lane).OrderByDescending(p =>
                (mark.Lane == Track.Usb && p.Lane == Track.Output) ||
                (mark.Lane == Track.Output && p.Lane == Track.Usb)).FirstOrDefault();
            if (across != null)
            {
                facts.Add(Relative(across,mark,trip));
                evidence.Add(across);
            }
            if (mark.Kind == Kind.UsbOut)
            {
                var next = other.FirstOrDefault(p => p.Lane == Track.Usb && p.At > mark.At && Subject.Same(p.To,mark.To));
                if (next != null && next.Kind == Kind.UsbIn)
                {
                    string delay = Millis(next.At - mark.At);
                    facts.Add(T("A matching USB label appeared "+delay+" after the disconnect.",
                        "断开 "+delay+" 后，记录到相同标识的设备接入。"));
                    evidence.Add(next);
                }
            }
            if (facts.Count == 0)
                facts.Add(frame.Trimmed ?
                    T("This excerpt cannot rule out changes on other tracks.","这是节选，无法排除其他轨道也有变化。") :
                    other.Length == 0 ?
                    T("No other changes in the available 2 seconds on either side.","在前后各 2 秒的可用记录中，未见其他变化。") :
                    T("Only this track has other events within ±2 s ("+other.Length+" more).",
                        "前后各 2 秒内仅这条轨道有其他记录，共 "+other.Length+" 条。"));
            string check, limit;
            switch (mark.Kind)
            {
                case Kind.Focus:
                    check = trip != null ?
                        T("See if the same app returns when you leave the controls alone.",
                          "不主动切窗再试一次，看是否仍是同一应用切到前台。") :
                        T("To catch a switch that lasts, choose the app you leave in Repeats.",
                          "若切走后不再回来，在重复观察中选定被切出的应用。");
                    limit = T("A manual switch can look identical.","手动切换也会留下相同记录。");
                    break;
                case Kind.Peak:
                    check = mark.To.Key == "sys" ?
                        T("Compare System Sounds in Volume mixer the next time this happens.",
                          "下次出现时，在音量混合器核对“系统声音”。") :
                        T("In Volume mixer, check the app volume and its output device.",
                          "在音量混合器中核对应用音量和输出设备。");
                    limit = T("A meter rise does not prove a sound was audible.","电平升高不能说明实际听到了声音。");
                    break;
                case Kind.Output:
                    check = T("Compare the app output in Volume mixer with the Windows default.",
                        "在音量混合器中对照应用输出和系统默认输出。");
                    limit = T("An app can use a different output.","应用可以单独选择输出设备。");
                    break;
                default:
                    check = across != null && across.Lane == Track.Output ?
                        T("Check which device the app used before and after the switch.",
                          "核对输出变化前后，应用实际使用的设备。") :
                        T("Compare one peripheral at a time and note whether a hub is involved.",
                          "逐个核对外设，并留意是否经过扩展坞。");
                    limit = T("A reset can look like a disconnect. Identical models can share a label.",
                        "设备重置也可能显示为断开，同型号设备可能共用标识。");
                    break;
            }
            if (frame.Trimmed) limit = T("Partial record. ", "记录不完整。") + limit;
            return new Brief(string.Join(T(" ",""), facts),check,limit,
                evidence.Concat(other).Distinct().Take(3).OrderBy(p=>p.At).ToArray());
        }

        // Compare only retained rows. LB2 gap metadata supplies no events.
        public string Across(Series series, Comparison c)
        {
            var parts = new List<string>();
            var away = series.Clips.Where(x=>x.Partner!=null).Select(x=>x.At-x.Partner.At).ToArray();
            if (away.Length > 1)
                parts.Add(T("Time away was "+Span(away)+".","切出持续 "+Span(away)+"。"));
            var offsets = c.Nearest.Select((p,i)=>p == null ? (long?)null : p.At-series.Clips[i].At)
                .Where(d=>d.HasValue).Select(d=>d.Value).ToArray();
            if (offsets.Length >= 2 && (c.Before == offsets.Length || c.After == offsets.Length))
            {
                var range = Span(offsets.Select(d=>Math.Abs(d)).ToArray());
                bool all = offsets.Length == series.Count;
                string lane = c.Lane == Track.Usb ? "USB" : Lane(c.Lane).ToLowerInvariant();
                parts.Add(T("In "+offsets.Length+" of "+series.Count+" clips the nearest "+lane+
                    " event was "+range+(c.Before>0 ? " before" : " after")+" the trigger.",
                    (all ? series.Count+" 段中，" : series.Count+" 段中有 "+offsets.Length+" 段，")+
                    "最近的"+Lane(c.Lane)+"变化"+(all ? "都" : "")+"出现在触发"+(c.Before>0 ? "前 " : "后 ")+range+"。"));
                if (!all) parts.Add(TimingSummary(c, true));
            }
            else parts.Add(TimingSummary(c));
            if (c.Partial > 0) parts.Add(T("Partial clips may miss events.","片段不完整，可能遗漏事件。"));
            return string.Join(T(" ",""),parts);
        }
    }
}
