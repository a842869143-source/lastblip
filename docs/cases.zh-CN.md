# 刚才发生了什么？

[English](cases.md) &nbsp;·&nbsp; [下载离线回放页](https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-Replay.html) &nbsp;·&nbsp; [返回首页](../README.zh-CN.md)

## [Windows 异常排查案例库](https://a842869143-source.github.io/lastblip/#zh/cases)

Windows 客户端、浏览器演示和[离线回放页](https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-Replay.html)都能查这 12 个案例。它们是按常见症状编写的练习，所有时间和事件都是虚构的。下表的背景链接说明相关症状或 Windows 行为，不能验证某个故障的原因。

| 轨道 | 打开案例 | 先问自己 | 背景 |
| --- | --- | --- | --- |
| 焦点 | [F01 · 游戏闪到桌面又切回](https://a842869143-source.github.io/lastblip/#zh/cases/game-flash) | 两次都短暂切到同一个程序吗？ | [GitHub](https://github.com/microsoft/PowerToys/issues/16410) |
| 焦点 | [F02 · 每隔几分钟就丢焦点](https://a842869143-source.github.io/lastblip/#zh/cases/focus-interval) | 间隔接近，中间的程序也相同吗？ | [Microsoft Q&A](https://learn.microsoft.com/en-us/answers/questions/2814846/windows-10-losing-focus-periodically) |
| 焦点 | [F03 · 游戏最小化后没回来](https://a842869143-source.github.io/lastblip/#zh/cases/game-stays-out) | 两次离开后都切到了同一程序吗？ | [Microsoft Q&A](https://learn.microsoft.com/en-us/answers/questions/2814846/windows-10-losing-focus-periodically) |
| 声音 | [S01 · 电脑偶尔叮一声](https://a842869143-source.github.io/lastblip/#zh/cases/mystery-chime) | 两次听到的声音都对上了同一应用吗？ | [Microsoft Support](https://support.microsoft.com/en-us/windows/experience/notifications-and-do-not-disturb-in-windows) |
| 声音 | [S02 · 有播放记录却没听见](https://a842869143-source.github.io/lastblip/#zh/cases/silent-meter) | 同一应用静音时仍然有电平变化吗？ | [Microsoft Learn](https://learn.microsoft.com/en-us/windows/win32/coreaudio/peak-meters) |
| 声音 | [S03 · 总响起设备插拔声](https://a842869143-source.github.io/lastblip/#zh/cases/usb-chime) | 声音附近反复出现同一型号的断开吗？ | [Microsoft Support](https://support.microsoft.com/en-us/windows/hardware/input-devices/mouse-and-keyboard-problems-in-windows) |
| 输出 | [O01 · 耳机突然变成外放](https://a842869143-source.github.io/lastblip/#zh/cases/headset-speakers) | 两次都在 USB 断开附近切向扬声器吗？ | [Microsoft Q&A](https://learn.microsoft.com/en-us/answers/questions/4250590/stop-windows-11-from-switching-to-usb-audio-when-p) |
| 输出 | [O02 · 插上设备后声音换了地方](https://a842869143-source.github.io/lastblip/#zh/cases/usb-output) | 每次接入后，默认输出都切向新设备吗？ | [Microsoft Q&A](https://learn.microsoft.com/en-us/answers/questions/4250590/stop-windows-11-from-switching-to-usb-audio-when-p) |
| 输出 | [O03 · 只有一个应用没声音](https://a842869143-source.github.io/lastblip/#zh/cases/app-silent) | 该应用单独指定了另一个输出吗？ | [Microsoft Support](https://support.microsoft.com/en-us/windows/hardware/audio/fix-app-audio-not-working-while-system-sounds-work-in-windows) |
| USB | [U01 · 鼠标断一下又连上](https://a842869143-source.github.io/lastblip/#zh/cases/usb-return) | 每次都只有这个型号短暂消失吗？ | [Microsoft Support](https://support.microsoft.com/en-us/windows/hardware/input-devices/mouse-and-keyboard-problems-in-windows) |
| USB | [U02 · 键鼠和扩展坞一起掉线](https://a842869143-source.github.io/lastblip/#zh/cases/hub-burst) | 这些型号都经过同一个集线器吗？ | [Microsoft Support](https://support.microsoft.com/en-us/windows/hardware/usb/fix-usb-c-problems-in-windows) |
| USB | [U03 · USB 断开后没再出现](https://a842869143-source.github.io/lastblip/#zh/cases/usb-window) | 在片段以外找到了同型号接入吗？ | [Microsoft Support](https://support.microsoft.com/en-us/windows/hardware/input-devices/mouse-and-keyboard-problems-in-windows) |

逐条点选时间记录，再选「吻合」「不吻合」或「没抓到」。如果结果和预想不同，先按提示做一次只改一个条件的复查。若设备缺失，请勿断开正在读写的存储设备。

[排查卡示例](images/case-card-zh.png)和 Markdown 清单会写上你选的答案。二维码与「复制案例链接」只打开公开示例，均不含搜索、答案、回放码或本机记录。打开链接和背景资料需要联网。

## 四个详细排查过程

下面的**问题来自 Windows 用户的公开求助**。回放码和截图使用**虚构数据**，用来演示在自己电脑上怎么查。原帖作者没有提供 LastBlip 日志，也没有为本项目背书。

选中记录看「自动摘要」，切换到「事件依据」核对时间差。「查看场景预设」只会打开设置，是否开始观察由你决定。

## 每隔十分钟，突然闪出一个窗口

一位 [Windows Help 用户](https://www.reddit.com/r/WindowsHelp/comments/pqp3rf/conhost_takes_window_focus/)反映，控制台窗口约每十分钟闪现一次，根本看不清。另一个[求助帖](https://www.reddit.com/r/techsupport/comments/vbe8tv/windows_11_active_window_losing_focus_periodically/)也提到前台短暂切走，但间隔并不稳定。

**先看示例。** [在线对照四次切窗](https://a842869143-source.github.io/lastblip/#zh/repeat)，或把下面这行粘贴到离线回放页。

```text
LB23:600.599.601:LB1DN1/-420FAB/0FBA
```

网页有四段独立的虚构记录。[第三段](https://a842869143-source.github.io/lastblip/#zh/repeat/460/3)里，输出在焦点切回 460 毫秒后改变，第四段却没看到输出变化。

回放码里的三次间隔分别为十分钟、九分五十九秒和十分零一秒。第四次是应用 A 切到 B，再回到 A，一共 420 毫秒。其余三段的具体事件和名称都没有发给你。

**在自己电脑上查。** 在“重复观察”中选“游戏被切出”，点“观察 1 小时”。预计快到时间时先别主动切换，看看同一个进程名是否还会出现。在时间线按 Ctrl+F 搜应用名称，切走和切回都能找到。在“对齐对照”里选一条轨道，看看有没有哪一段与其他几段不同。即使看到通用的控制台宿主进程，也还不知道哪个任务启动了它。

**找一段不同的记录。** [把第三、四段对齐](https://a842869143-source.github.io/lastblip/#zh/repeat/460/4/pair/3/output/a)。A 在焦点切回后 460 毫秒切换了输出，B 未见变化。一次恰好相邻的输出切换，无法解释全部四次切窗。把下面的两段码粘贴到离线回放页试试。

```text
LB3RO:LB1DN1/-340FAB/0FBA/460OAB:LB1DN1/-420FAB/0FBA
```

## 被切到桌面，要自己点任务栏才能回去

一位 [Microsoft Q&A 用户](https://learn.microsoft.com/en-us/answers/questions/2814846/windows-10-losing-focus-periodically)说，全屏游戏会定时回到桌面，需要手动切回来。

[试试 F03 的单向切出](https://a842869143-source.github.io/lastblip/#zh/cases/game-stays-out)，或把这段粘贴到离线回放页。

```text
LB1DN0/0FAB
```

**为什么默认设置可能漏掉？** 默认规则会等一次快速返回。只切走、没切回时，不会形成这对记录。

**在自己电脑上查。** 正常打开 LastBlip 后，切到游戏再回来。在“重复观察”里选“游戏被切出”，再展开“焦点”下拉框，找到该游戏对应的[“切出此应用时捕获”](images/target-zh.png)。开始观察，收至托盘，返回游戏。再出现时查看谁来到了前台。列表里找不到应用时，可以尝试手动固定。受保护的窗口、同进程内部的切换可能观察不到。

## 耳机断了一下，声音跑到了外放

在离线回放页里选中 USB 断开，再点“相对选中事件”。列表中输出变化的时间会显示为 **+360 ms**，上面的图仍按发送者选定的原始零点绘制。

一位 [Microsoft Q&A 用户](https://learn.microsoft.com/en-us/answers/questions/4250590/stop-windows-11-from-switching-to-usb-audio-when-p)反映，接入 USB 音频设备时系统默认输出也会跟着改变。另一位[遇到断连提示音的用户](https://www.reddit.com/r/techsupport/comments/i9ihkz/my_pc_mysteriously_makes_the_doodee_usb/)用 USBLogView 找到了一个摇杆控制器。

**先看示例。** [直接看第 360 毫秒的输出变化](https://a842869143-source.github.io/lastblip/#zh/usb/360)，或把下面这行粘贴到离线回放页。

```text
LB22:692.503:LB1DN0/0K-A/360OAB/1450J-A
```

[这段演示](images/disconnect-zh.png)里，USB 设备断开后 360 毫秒，默认输出发生了变化。1.45 秒后，同型号的设备重新出现。USB A 和输出 A 分开编号，不能据此认定为同一件硬件。

**在自己电脑上查。** 选[“耳机突然无声”](images/preset-headset-zh.png)，默认输出变化或 USB 断开都会触发。只关心断开时，可以改用“USB 反复断开”。核对[应用里选的输出和 Windows 默认输出](https://support.microsoft.com/en-us/windows/hardware/audio/fix-app-audio-not-working-while-system-sounds-work-in-windows)。多看几段，是否每次断开后都会切换输出？如果有时没有切换，也记下来。声音可能来自其他设备。不要在传输文件时拔出存储设备。

## 突然“叮”一声，却没有通知

有[用户](https://www.reddit.com/r/techsupport/comments/n15hsv)每隔约五分钟听到一次提示音。另一个[单独的案例](https://www.reddit.com/r/techsupport/comments/1vpaq4o/mysterious_notification_sound_on_windows/)里，用户最后找到了 Steam 的通知音。

**先看示例。** [在线查看播放电平变化](https://a842869143-source.github.io/lastblip/#zh/sound)，或把下面这行粘贴到离线回放页。

```text
LB23:38.82.144:LB1DN0/0P-A
```

虽然捕获了四次，但相邻间隔从 38 秒到 144 秒不等。凭这几次观察，还看不出稳定周期。

**在自己电脑上查。** 选“莫名提示音”预设，核对是否已勾选“播放电平升高”，在音量混合器中核对对应应用。如果条件允许，只临时关闭一个候选应用自己的声音，重复原来的操作，然后恢复设置。记录实际是否听到声音。静音时电平也可能变化，过短的声音或其他输出设备上的声音则可能漏记。

---

欢迎[贡献一次排查经历](https://github.com/a842869143-source/lastblip/issues/new?template=case.yml)，写清看见的变化、之后验证了什么。回放码可选，请先检查时间信息，避免上传个人信息和未脱敏截图。
