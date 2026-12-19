# LastBlip · 刚才发生了什么？

**游戏突然切到桌面？电脑莫名响了一声？耳机断了，声音跑到外放？** 提前打开 LastBlip，出问题时按 **Ctrl + Shift + F8**，把最近一分钟固定下来。焦点、播放电平、默认输出、USB 插拔在同一条时间线上。

[**下载 Windows x64 便携包**](https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-win-x64.zip) · [只下载 EXE](https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip.exe) · [离线回放页](https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-Replay.html) · [English](README.md)

![演示数据。游戏切出 420 毫秒又切回，附近还有耳机断开和输出变化，导出时应用与设备名称被替换。](docs/images/tour-zh.gif)

[主界面静图](docs/images/demo-zh.png) · [别人收到的分享卡](docs/images/share-zh.png) · [版本说明与 SHA-256 校验值](https://github.com/a842869143-source/lastblip/releases/latest)

## 第一次用

1. **先打开。** 解压运行 `LastBlip.exe`，切到其他应用再回来，就能看见第一条记录。点“收至托盘”，继续用电脑。
2. **出问题时按 Ctrl + Shift + F8。** 固定最近一分钟，不弹窗、不播放提示音。如果快捷键被占用，也可以右键托盘图标，选择“固定最近一分钟”。
3. **有空再看。** 点托盘图标，选时间线上的标记或下方记录。发生短暂切窗时，可以看到切走多久、相同往返发生了几次，以及前后两秒内的其他变化。
4. **想让别人帮忙看，点“脱敏分享”。** 先看预览，再复制文字、图片或回放码。程序不会替你发出去。

无法追溯启动前的情况。“暂停并清空”会停止观察并清掉记录。关闭主窗口即退出。支持 Windows 10/11 x64，需 [.NET Framework 4.8 或更高版本](https://learn.microsoft.com/zh-cn/dotnet/framework/install/)。程序免安装，无需账号，不申请管理员权限。当前发行版没有代码签名，也可[自行构建](#自己构建)。

## 不开观察也能试

运行 `LastBlip.exe --demo`，或者只下载[离线回放页](https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-Replay.html)，用浏览器打开。把下面这段虚构的回放码粘贴进去就能看。

```text
LB1DN4/-1320K-A/-960OAB/-740P-S/-420FAB/0FBA
```

| 相对时刻 | 演示里观察到了什么 |
| ---: | --- |
| −1,320 毫秒 | USB A 断开。 |
| −960 毫秒 | 默认输出从 A 变为 B。 |
| −740 毫秒 | 系统声音的播放电平升高。 |
| −420 毫秒 | 应用 B 来到前台。 |
| 0 毫秒 | 切回应用 A。 |

这里有两条值得分开验证的线索。一次切窗持续了 420 毫秒。USB 断开 360 毫秒后，默认输出变了。可以先看看不主动切窗时能否复现，再检查重新接入耳机时默认输出是否跟着变化。时间接近不能证明因果。

## 哪条记录有用？

| 遇到的问题 | 建议先看 | 需要留意 |
| --- | --- | --- |
| 游戏突然切出 | 筛选“焦点”，看同一组应用有没有反复切换。 | 手动切换也会有相同表现。同进程内部切窗会合并。 |
| 不知道谁响了一声 | 在“声音”里找应用或系统声音会话。 | 短促、微弱的声音可能漏掉。电平升高不等于实际听到。 |
| 耳机突然变成外放 | 对照“输出”和“USB”的时间。 | 只观察多媒体默认播放设备，应用可能单独指定了其他输出。 |
| 反复听到拔插提示 | 在“USB”里查看型号及连接方向。 | 设备重置也可能表现为断开。同型号设备共用标识。 |

## 哪些内容会被看见？

- **本机界面**显示应用和设备名称。最近 60 秒的记录只放在内存里，最多 512 条。可额外固定一段。再次固定会替换旧片段，返回实时会释放它。
- **导出片段**只取选中记录前后各两秒内最多 9 条事件。使用相对时间和临时代号，保留“系统声音”“共享会话”这类通用分类。回放码可被编辑，不能证明来源。
- **不截屏、不录音、不记录按键、不自动上传、不自动写活动日志。** 手动复制后，Windows 剪贴板历史和同步设置仍然适用。保护本机名称时请使用分享预览，别直接截实时窗口。

## 自己构建

在 Windows PowerShell 中运行，无需 NuGet 依赖。

```powershell
.\build.ps1 -Test -Render
.\build\LastBlip.exe --demo --zh
```

`-Package` 生成便携包和校验文件。`-Probe` 会接入真实接口并短暂打开静音播放流。可在测试后执行 `node tests/reader.cjs` 核对网页和桌面端的回放结果。

如果遇到漏记或误判，欢迎[用中文提交反馈](https://github.com/a842869143-source/lastblip/issues/new/choose)，说明现象和底部轨道状态，按需附上检查过的回放码即可。

[相关工具](docs/why.md) · [观察范围](docs/observations.md) · [回放码格式](docs/replay.md) · [MIT 许可证](LICENSE)
