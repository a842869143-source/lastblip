<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/images/cover-dark.webp">
    <img src="docs/images/cover-light.webp" width="100%" alt="LastBlip">
  </picture>
</p>

<h3 align="center">刚才电脑怎么了？</h3>
<p align="center">在同一条时间线上排查 Windows 切窗、提示音和 USB 断连。</p>

<p align="center">
  <a href="https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-win-x64.zip"><img src="docs/images/download-zh.png" alt="下载 Windows x64 便携压缩包" width="224"></a>
  <a href="https://a842869143-source.github.io/lastblip/#zh/switch"><img src="docs/images/try-zh.svg" alt="在线体验四个虚构回放示例，无需下载" width="224"></a>
</p>

<p align="center">
  <a href="README.md"><strong>English</strong></a> ·
  <a href="https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip.exe">EXE</a> ·
  <a href="https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-Replay.html">离线回放</a> ·
  <a href="docs/cases.zh-CN.md">案例库</a>
</p>

<p align="center">
  <picture>
    <source media="(max-width: 640px)" srcset="docs/images/glance-zh.svg">
    <source media="(prefers-reduced-motion: reduce) and (prefers-color-scheme: dark)" srcset="docs/images/night-zh.png">
    <source media="(prefers-reduced-motion: reduce)" srcset="docs/images/demo-zh.png">
    <source media="(prefers-color-scheme: dark)" srcset="docs/images/tour-night-zh.gif">
    <img src="docs/images/tour-zh.gif" width="100%" alt="先放大到 420 毫秒的切窗，再比较四次捕获，最后只分享选中的片段与间隔。">
  </picture>
</p>
<p align="center"><sub><a href="https://github.com/a842869143-source/lastblip/releases/latest">v0.3.0</a> 演示 · <a href="docs/images/demo-zh.png">浅色界面</a> · <a href="docs/images/night-zh.png">深色界面</a> · <a href="docs/images/repeats-zh.png">重复观察</a> · <a href="https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-zh.mp4">12 秒视频</a></sub></p>

## 下次再出现，怎么抓住它？

**提前打开**解压后的 `LastBlip.exe`。切到另一个应用再回来，就能看见[时间线](docs/images/demo-zh.png)。选择“收至托盘”可以在后台观察，关闭主窗口会退出程序。

**刚才发生了一次。** 按 <kbd>Ctrl</kbd> + <kbd>Shift</kbd> + <kbd>F8</kbd>，静默固定最近一分钟。有空再点托盘图标查看。再按一次快捷键会替换之前固定的片段。

**想看清先后顺序。** 点选标记或事件，切到[前后 2 秒](docs/images/zoom-zh.png)。焦点轨道的色带连接两次相邻且匹配的前台切换。把鼠标移到记录上，可在图中对齐时刻。点“最新在前”能反转顺序。

**反复发生，来不及按。** 打开[**重复观察**](docs/images/watch-zh.png)，选好触发条件，点“观察 1 小时”。程序会按变化类型和涉及的应用或设备分组，显示每次相隔多久。手动固定的一分钟会单独保留。

| 现象 | 先查哪里 |
| --- | --- |
| 游戏一闪，又切了回来 | 看“焦点”，查哪个应用来到前台、持续多久。手动切换也会留下相同记录。 |
| 被切到桌面，得自己点回来 | 在“重复观察”的焦点下拉框选最近用过的游戏，切出后即使没立刻切回也会捕获。 |
| 响了一声，没看到通知 | 看“声音”，也可以勾选“播放电平升高”自动捕捉。电平变化无法证明你实际听到了什么。 |
| 耳机没声，声音跑到外放 | 对照 [USB 和输出变化](docs/images/disconnect-zh.png)。有的应用会单独指定输出设备。 |

启动时跟随 Windows 的应用配色。点左下角的太阳或月亮，可以在当前窗口切换[浅色](docs/images/repeats-zh.png)和[深色](docs/images/repeat-night-zh.png)。

[按四类案例排查](docs/cases.zh-CN.md) &nbsp;·&nbsp; [观察范围](docs/observations.md) &nbsp;·&nbsp; [同类工具](docs/why.md)

## 只把有用的那一段发给别人

选中一次捕获，打开[分享预览](docs/images/timing-zh.png)。应用名和设备名会换成代号。可复制**文字、图片或回放码**，也可以保存 PNG。需要说明重复出现的规律时再附上间隔，其他片段留在自己电脑上。

对方可以用浏览器打开[离线回放页](https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-Replay.html)，也可以用程序里的“读取回放码”。试试这段虚构示例。

```text
LB23:600.599.601:LB1DN1/-420FAB/0FBA
```

第四次切窗持续了 **420 毫秒**。三次间隔分别是 **10 分钟、9 分 59 秒、10 分 01 秒**。接近十分钟时，可以看看相同变化会不会再出现。仅凭这些时间还无法断定是谁发起了切窗。

<details>
<summary><strong>本机保留什么，别人能看到什么？</strong></summary>

- 本地窗口显示应用和设备名称，请使用分享预览，避免直接截图。内存里最多保留最近 60 秒、512 条事件，可另外手动固定一段。
- 重复观察需要主动开启。内存里最多保留 12 组，每组 8 段。每段包含触发前后各 2 秒内最多 9 条事件，可能来自全部四条轨道。停止观察 1 小时后自动清除这些片段。“暂停并清空”会一起清除实时记录、手动固定和重复观察。
- 不截屏、不录音、不记录按键、不自动上传。手动复制后，系统剪贴板历史与同步设置仍然适用。[回放码](docs/replay.md)保留相对时间，可被编辑。
- 很短的变化、受保护窗口和部分播放会话可能漏记。USB 重置也可能显示为断开，同型号设备共用标识。

</details>

<details>
<summary><strong>系统要求、备用操作和自行构建</strong></summary>

适用于 Windows 10 或 11 x64，需要 [.NET Framework 4.8 或更高版本](https://learn.microsoft.com/zh-cn/dotnet/framework/install/)。免安装，无需管理员权限或账号。发行版未做代码签名，附有 [SHA-256 校验值](https://github.com/a842869143-source/lastblip/releases/latest/download/SHA256SUMS.txt)。快捷键被占用时，右键托盘图标，选择“固定最近一分钟”。

用 Windows PowerShell 构建，无需安装 NuGet 包。加 `--demo` 只显示虚构事件，观察默认关闭。

```powershell
.\build.ps1 -Render -Package
.\build\LastBlip.exe --demo --zh
node tests/reader.cjs
```

最后一行是可选的 Node.js 检查，用来对照 Windows 和浏览器的回放结果。[构建与验证说明](CONTRIBUTING.md)

</details>

## 抓到了吗？

欢迎[用中文分享排查过程](https://github.com/a842869143-source/lastblip/issues/new?template=case.yml)，写清现象、做过的一次验证和结果就好。没能复现也有参考价值。请勿附带隐私信息。

[反馈漏记或误判](https://github.com/a842869143-source/lastblip/issues/new?template=bug.yml) &nbsp;·&nbsp; [参与贡献](CONTRIBUTING.md) &nbsp;·&nbsp; [安全反馈](SECURITY.md) &nbsp;·&nbsp; [MIT 许可证](LICENSE)
