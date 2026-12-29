namespace LastBlip
{
    // Presets select existing triggers. They never configure sensors, start a
    // session, choose a real application or change the length of a clip.
    internal enum Preset { General, Game, Chime, Usb, Headset, Custom }

    internal static class Presets
    {
        public static Triggers Options(Preset p)
        {
            switch (p)
            {
                case Preset.General: return Triggers.Usual;
                case Preset.Game: return Triggers.Focus;
                case Preset.Chime: return Triggers.Sound;
                case Preset.Usb: return Triggers.Disconnect;
                case Preset.Headset: return Triggers.Output | Triggers.Disconnect;
                default: return Triggers.None;
            }
        }

        public static Preset Identify(Triggers options, string app)
        {
            if (app == null)
                for (var p = Preset.General; p < Preset.Custom; p++)
                    if (Options(p) == options) return p;
            return Preset.Custom;
        }

        public static Preset For(Kind kind)
        {
            switch (kind)
            {
                case Kind.Focus: return Preset.Game;
                case Kind.Peak: return Preset.Chime;
                case Kind.Output: return Preset.Headset;
                default: return Preset.Usb;
            }
        }

        public static Kind Example(Triggers options)
        {
            if ((options & Triggers.Focus) != 0) return Kind.Focus;
            if ((options & Triggers.Output) != 0) return Kind.Output;
            if ((options & Triggers.Disconnect) != 0) return Kind.UsbOut;
            return Kind.Peak;
        }
    }

    internal sealed partial class Words
    {
        public string Scene(Preset p)
        {
            switch (p)
            {
                case Preset.General: return T("General","综合观察");
                case Preset.Game: return T("Game loses focus","游戏被切出");
                case Preset.Chime: return T("Mystery chime","莫名提示音");
                case Preset.Usb: return T("USB drops","USB 反复断开");
                case Preset.Headset: return T("Headset cuts out","耳机突然无声");
                default: return T("Custom","自定义");
            }
        }

        public string SceneGuide(Preset p)
        {
            switch (p)
            {
                case Preset.Game:
                    return T("Catch a switch away and back within 2 s. If the game stays minimized, pick it in the Focus menu below.",
                        "捕捉 2 秒内切出又切回的情况。如果游戏一直停在后台，在下方的焦点菜单里选中它。");
                case Preset.Chime:
                    return T("Save a clip when a playback meter rises. Check the app or system sounds, even if the stream was muted.",
                        "播放电平升高时保留片段，查看是应用还是系统声音。静音的会话也可能被记录。");
                case Preset.Usb:
                    return T("Capture USB disconnects. Look for a matching label reconnecting or a change of output nearby.",
                        "USB 断开时保留片段。查看附近是否有相同标识的设备接入，或默认输出发生变化。");
                case Preset.Headset:
                    return T("Catch a default output change or USB disconnect. This will miss silence with no routing or USB event.",
                        "默认输出切换或 USB 断开时保留片段。如果两者都没变，单纯没声音不会触发。");
                case Preset.General:
                    return T("Catch quick focus returns, USB disconnects and output changes. Pick a symptom above to narrow the watch.",
                        "捕捉短时切窗往返、USB 断开和默认输出变化。也可以选择一个具体场景，缩小观察范围。");
                default:
                    return T("Any checked trigger can save a clip. Changes on all four tracks can appear as context.",
                        "勾选的任一条件都可以触发捕获。四条轨道上的其他变化会作为上下文保留。");
            }
        }
    }
}
