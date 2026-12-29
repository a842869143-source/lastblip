<p align="center">
  <picture>
    <source media="(max-width: 640px) and (prefers-color-scheme: dark)" srcset="https://a842869143-source.github.io/lastblip/images/keys-mobile-dark.webp">
    <source media="(max-width: 640px)" srcset="https://a842869143-source.github.io/lastblip/images/keys-mobile-light.webp">
    <source media="(prefers-color-scheme: dark)" srcset="https://a842869143-source.github.io/lastblip/images/keys-dark.webp">
    <img src="https://a842869143-source.github.io/lastblip/images/keys-light.webp" width="100%" alt="LastBlip · Ctrl + Shift + F8">
  </picture>
</p>

<p align="center">
  <strong>刚才是哪个窗口闪了一下？</strong><br>
  在 Windows 上查找切走的应用，按触发时刻对照多次异常。
</p>

<p align="center">
  <a href="https://a842869143-source.github.io/lastblip/#zh/switch/-420"><img src="https://a842869143-source.github.io/lastblip/images/play-zh.svg" alt="在线回放 420 毫秒的切窗示例" width="192"></a>
  <a href="https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-win-x64.zip"><img src="https://a842869143-source.github.io/lastblip/images/get-zh.svg" alt="下载 Windows x64 便携版 ZIP" width="192"></a>
</p>

<p align="center">
  <a href="README.md"><strong>English</strong></a> &nbsp;·&nbsp;
  <a href="docs/cases.zh-CN.md">排查案例</a> &nbsp;·&nbsp;
  <a href="https://github.com/a842869143-source/lastblip/releases/latest">版本下载</a>
</p>

<p align="center">
  <a href="https://a842869143-source.github.io/lastblip/#zh/repeat/460/3">
    <picture>
      <source media="(max-width: 640px)" srcset="https://a842869143-source.github.io/lastblip/images/compare-mobile-zh.svg">
      <img src="https://a842869143-source.github.io/lastblip/images/compare-zh.svg" width="100%" alt="四次虚构的切窗。音频输出两次在切回前变化，一次在切回后变化，第四段未见变化。点此对照四段。">
    </picture>
  </a>
</p>

每次切回游戏，声音也跟着变了吗？[点开第三段](https://a842869143-source.github.io/lastblip/#zh/repeat/460/3)，紫色菱形出现在蓝色方块之后，晚了 **460 毫秒**。[第四段](https://a842869143-source.github.io/lastblip/#zh/repeat)同样切了窗，却没记录到输出变化。这些虚构记录可以帮你找出差别，不能单凭先后认定原因。

## 下次再闪，怎么抓住它？

LastBlip 在 Windows 10 和 11 x64 上本地运行。记录前台切换、播放电平、默认输出和 USB 变化，不截屏、不录音、不记录按键。

1. **开始玩之前**，解压 [Windows x64 便携包](https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-win-x64.zip)，打开 `LastBlip.exe`，点“收至托盘”。关闭主窗口会退出程序。
2. **窗口一闪**，按 <kbd>Ctrl</kbd> + <kbd>Shift</kbd> + <kbd>F8</kbd>。程序会固定最近一分钟，不弹窗。再按一次就会替换上次固定的记录。
3. **回来排查时**，点托盘图标，按 <kbd>Ctrl</kbd> + <kbd>F</kbd> [搜索应用或设备](docs/images/search-zh.png)。按 <kbd>Enter</kbd> 切到下一条，再点[**前后 2 秒**](docs/images/zoom-zh.png)查看附近变化。

<p align="center">
  <picture>
    <source media="(max-width: 640px)" srcset="https://a842869143-source.github.io/lastblip/images/glance-zh.svg">
    <source media="(prefers-reduced-motion: reduce) and (prefers-color-scheme: dark)" srcset="https://a842869143-source.github.io/lastblip/images/night-zh.png?v=040">
    <source media="(prefers-reduced-motion: reduce)" srcset="https://a842869143-source.github.io/lastblip/images/demo-zh.png?v=040">
    <source media="(prefers-color-scheme: dark)" srcset="https://a842869143-source.github.io/lastblip/images/tour-night-zh.gif?v=040">
    <img src="https://a842869143-source.github.io/lastblip/images/tour-zh.gif?v=040" width="100%" alt="Windows 版演示。放大到切窗前后两秒，比较四次捕获，再分享选中的片段和间隔。">
  </picture>
</p>
<p align="center"><sub>Windows v0.4.0 &nbsp;·&nbsp; <a href="docs/images/demo-zh.png">浅色</a> &nbsp;·&nbsp; <a href="docs/images/night-zh.png">深色</a> &nbsp;·&nbsp; <a href="https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-zh.mp4">12 秒演示</a></sub></p>

## 总是来不及按快捷键？

打开[**重复观察**](docs/images/watch-zh.png)，选好触发条件，点“观察 1 小时”。同组有两段后，[对齐对照](docs/images/repeats-zh.png)把每次触发放在零点。点一条轨道，看每段最接近零点的额外变化。点一行，再选[单段详情](docs/images/individual-zh.png)，可以查看所有保留的事件和捕获间隔。

- [**每隔十分钟，窗口就闪一下。**](https://a842869143-source.github.io/lastblip/#zh/repeat) 看每次出现的前台应用是否相同。如果游戏切出去就没再回来，在焦点设置里[选中游戏名](docs/images/target-zh.png)，单次切出也能捕获。
- [**耳机没声了，声音跑到外放。**](https://a842869143-source.github.io/lastblip/#zh/usb/360) 这个示例里，USB 断开 360 毫秒后，默认输出才改变。记得也检查游戏里选的输出设备。
- [**听到提示音，却没看到通知。**](https://a842869143-source.github.io/lastblip/#zh/sound) 看看当时哪个应用的播放电平升高。单看电平，还无法确定你听到的声音来自哪里。

## 只分享选中的一段

点“脱敏分享”或“分享这一段”，在[预览里](docs/images/timing-zh.png)检查应用名和设备名是否已换成代号。可以发文字、PNG 图片或回放码。需要说明规律时，再附上间隔。其他片段留在本机。

<p align="center">
  <a href="docs/images/timing-zh.png">
    <picture>
      <source media="(max-width: 640px)" srcset="https://a842869143-source.github.io/lastblip/images/aliases-mobile-zh.svg">
      <img src="https://a842869143-source.github.io/lastblip/images/aliases-zh.svg" width="100%" alt="本机显示 OrbitRacer 和 Overlay，分享后分别显示应用 A 和应用 B。切换仍相隔 420 毫秒。">
    </picture>
  </a>
</p>

把下面的示例粘贴到“读取回放码”或[离线回放页](https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-Replay.html)，就能看到对方收到的内容。

```text
LB23:600.599.601:LB1DN1/-420FAB/0FBA
```

第四次切窗持续了 **420 毫秒**。四次捕获之间分别相隔 **10 分钟、9 分 59 秒、10 分 01 秒**。[单独回放第四段](https://a842869143-source.github.io/lastblip/#zh/repeat/0/4/one)。

<details>
<summary><strong>怎么看时间线，如何切换深浅主题？</strong></summary>

按 <kbd>Ctrl</kbd> + <kbd>F</kbd> 可查应用、设备、轨道或回放代号。实时状态下第一次按 <kbd>Enter</kbd> 会固定这一分钟。之后用 <kbd>Enter</kbd> 和 <kbd>Shift</kbd> + <kbd>Enter</kbd> 来回切换，<kbd>Esc</kbd> 清除。搜索词不会被分享，预览中仍可能有被筛掉的附近事件。

[看另一段示例](https://a842869143-source.github.io/lastblip/#zh/switch/-1320)。耳机先断开，默认输出随后变化，最后 Overlay 切到前台。离线回放页里，选择 USB 断开并点“相对选中事件”，可以直接读出到输出切换的时间差。

把鼠标移到记录上，可以在图中找到对应时刻。点“最新在前”能反转顺序。焦点轨道的色带连接两次相邻且匹配的切换，主动切窗也会留下同样的记录。还可以勾选“播放电平升高”自动捕捉，或对照 [USB 和输出变化](docs/images/disconnect-zh.png)。

启动时跟随 Windows 的应用配色。点左下角的太阳或月亮，可以在本次使用中切换[浅色](docs/images/repeats-zh.png)和[深色](docs/images/repeat-night-zh.png)。

[排查案例](docs/cases.zh-CN.md) &nbsp;·&nbsp; [观察范围](docs/observations.md) &nbsp;·&nbsp; [同类工具](docs/why.md)

</details>

<details>
<summary><strong>本机保留什么，别人能看到什么？</strong></summary>

- 本地窗口显示应用和设备名称，请使用分享预览，避免直接截图。内存里最多保留最近 60 秒、512 条事件，可另外手动固定一段。
- 重复观察需要主动开启。内存里最多保留 12 组，每组 8 段。每段包含触发前后各 2 秒内最多 9 条事件，可能来自全部四条轨道。停止观察 1 小时后自动清除这些片段。“暂停并清空”会一起清除实时记录、手动固定和重复观察。
- 不截屏、不录音、不记录按键、不自动上传。手动复制后，系统剪贴板历史与同步设置仍然适用。[回放码](docs/replay.md)保留相对时间，可被编辑。
- 很短的变化、受保护窗口和部分播放会话可能漏记。USB 重置也可能显示为断开，同型号设备共用标识。

</details>

<details>
<summary><strong>单文件下载、系统要求与自行构建</strong></summary>

[单文件 EXE](https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip.exe) 适用于 Windows 10 或 11 x64，需要 [.NET Framework 4.8 或更高版本](https://learn.microsoft.com/zh-cn/dotnet/framework/install/)。免安装，无需管理员权限或账号。发行版未做代码签名，附有 [SHA-256 校验值](https://github.com/a842869143-source/lastblip/releases/latest/download/SHA256SUMS.txt)。快捷键被占用时，右键托盘图标，选择“固定最近一分钟”。

用 Windows PowerShell 构建，无需安装 NuGet 包。加 `--demo` 只显示虚构事件，观察默认关闭。

```powershell
.\build.ps1 -Render -Package
.\build\LastBlip.exe --demo --zh
node tests/reader.cjs
```

最后一行是可选的 Node.js 检查，用来对照 Windows 和浏览器的回放结果。[构建与验证说明](CONTRIBUTING.md)

</details>

## 你查到了什么？

欢迎[用中文分享排查过程](https://github.com/a842869143-source/lastblip/issues/new?template=case.yml)，写清现象、做过的一次验证和结果就好。没能复现也有参考价值。请勿附带隐私信息。

[反馈漏记或误判](https://github.com/a842869143-source/lastblip/issues/new?template=bug.yml) &nbsp;·&nbsp; [参与贡献](CONTRIBUTING.md) &nbsp;·&nbsp; [安全反馈](SECURITY.md) &nbsp;·&nbsp; [MIT 许可证](LICENSE)
