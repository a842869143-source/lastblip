<p align="center">
  <picture>
    <source media="(max-width: 640px) and (prefers-color-scheme: dark)" srcset="https://a842869143-source.github.io/lastblip/images/keys-mobile-dark.webp">
    <source media="(max-width: 640px)" srcset="https://a842869143-source.github.io/lastblip/images/keys-mobile-light.webp">
    <source media="(prefers-color-scheme: dark)" srcset="https://a842869143-source.github.io/lastblip/images/keys-dark.webp">
    <img src="https://a842869143-source.github.io/lastblip/images/keys-light.webp" width="100%" alt="LastBlip · Ctrl + Shift + F8">
  </picture>
</p>

<p align="center">
  <strong>刚才游戏闪回桌面，前后发生了什么？</strong><br>
  一键固定 Windows 最近一分钟，把窗口、声音、输出和 USB 变化放在同一条时间线上。
</p>

<p align="center">
  <a href="https://a842869143-source.github.io/lastblip/#zh/switch/0?measure=1-5"><img src="https://a842869143-source.github.io/lastblip/images/try-measure-zh.svg" alt="在线测量两次变化的间隔" width="192"></a>
  <a href="https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-win-x64.zip"><img src="https://a842869143-source.github.io/lastblip/images/get-zh.svg" alt="下载 Windows x64 便携版 ZIP" width="192"></a>
</p>

<p align="center">
  <a href="README.md"><strong>English</strong></a> &nbsp;·&nbsp;
  <a href="https://a842869143-source.github.io/lastblip/#zh/cases">12 个案例</a> &nbsp;·&nbsp;
  <a href="https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-Replay.html">离线回放页</a> &nbsp;·&nbsp;
  <a href="https://github.com/a842869143-source/lastblip/releases/latest">版本下载</a>
</p>

<p align="center">
  <a href="https://a842869143-source.github.io/lastblip/#zh/switch/0?measure=1-5">
    <picture>
      <source media="(max-width: 640px)" srcset="https://a842869143-source.github.io/lastblip/images/measure-mobile-zh.svg">
      <img src="https://a842869143-source.github.io/lastblip/images/measure-zh.svg" width="100%" alt="耳机先断开，900 毫秒后游戏切走，又过 420 毫秒切回。点图测量间隔。">
    </picture>
  </a>
</p>

游戏切走后，过了 [**420 毫秒**](https://a842869143-source.github.io/lastblip/#zh/switch/0?measure=4-5) 才切回来。从耳机断开算起，到同一次切回却有 [**1320 毫秒**](https://a842869143-source.github.io/lastblip/#zh/switch/0?measure=1-5)。点链接换个起点，看看中间发生了什么。在线演示只用虚构记录，不读取电脑活动。

## 下次再闪，怎么抓住它？

LastBlip 在 Windows 10 和 11 x64 上本地运行。记录前台切换、播放电平、默认输出和 USB 变化，不截屏、不录音、不记录按键。

1. **开始玩之前**，解压 [Windows x64 便携包](https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-win-x64.zip)，打开 `LastBlip.exe`，点“收至托盘”。关闭主窗口会退出程序。
2. **窗口一闪**，按 <kbd>Ctrl</kbd> + <kbd>Shift</kbd> + <kbd>F8</kbd>。程序会固定最近一分钟，不弹窗。再按一次就会替换上次固定的记录。
3. **回来排查时**，点托盘图标，按 <kbd>Ctrl</kbd> + <kbd>F</kbd> [搜索应用或设备](docs/images/search-zh.png)。按 <kbd>Enter</kbd> 切到下一条，再点[**前后 2 秒**](docs/images/zoom-zh.png)查看附近变化。

## 量一量，两个变化隔了多久？

点一条记录，按住 **Shift** 点另一行或时间线标记，也可以按 **Ctrl + M** 选起点 A 和终点 B。交换两端就能核对先后。统计只算两点之间的记录，同一毫秒内的变化无法分出先后。

<p align="center">
  <picture>
    <source media="(max-width: 640px)" srcset="https://a842869143-source.github.io/lastblip/images/interval-card-zh.png?v=090">
    <source media="(prefers-reduced-motion: reduce) and (prefers-color-scheme: dark)" srcset="https://a842869143-source.github.io/lastblip/images/interval-night-zh.png?v=090">
    <source media="(prefers-reduced-motion: reduce)" srcset="https://a842869143-source.github.io/lastblip/images/interval-zh.png?v=090">
    <source media="(prefers-color-scheme: dark)" srcset="https://a842869143-source.github.io/lastblip/images/tour-night-zh.gif?v=090">
    <img src="https://a842869143-source.github.io/lastblip/images/tour-zh.gif?v=090" width="100%" alt="Windows 演示。将终点从 360 毫秒时的输出切换换成 1320 毫秒时的游戏切回，预览测量卡。">
  </picture>
</p>
<p align="center"><sub>Windows v0.9.0 &nbsp;·&nbsp; <a href="docs/images/interval-zh.png">浅色</a> &nbsp;·&nbsp; <a href="docs/images/interval-night-zh.png">深色</a> &nbsp;·&nbsp; <a href="https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-zh.mp4">12 秒演示</a></sub></p>

**只想给别人看间隔？** 保存[测量卡 PNG](docs/images/interval-card-zh.png)或复制 Markdown。两者只展示端点类型、间隔、顺序和各轨道计数等信息，省去名称、实际钟点和回放码。时间接近不能证明因果。

## 第二次出现，顺序还一样吗？

**自己抓了几次** · 选中事件，按 **Ctrl + B**，点[暂存当前片段](docs/images/shelf-zh.png)。下次再遇到就再存一段，点「同类」选中触发相同的记录。片段夹只在内存里暂存，最多 8 段。仅打开不会保存。

**收到朋友发来的报告** · 把 **2 至 8 份**单段 .txt 或 .md 一起拖进「读取回放码」或[离线回放页](https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-Replay.html)。两份并排看，三份以上自动排成表。触发类型要一致，演示和实际记录分开看。

<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="https://a842869143-source.github.io/lastblip/images/reports-night-zh.png">
    <img src="https://a842869143-source.github.io/lastblip/images/reports-zh.png" width="744" alt="四份 USB 断开报告。输出分别晚 360、晚 220、早 180 毫秒变化，第四份数据不足。">
  </picture>
</p>

在 Windows 点「四段示例」，按 **Ctrl + Enter**。第一段在 USB 断开 **360 毫秒后**才切换输出，第三段却**提前了 180 毫秒**。点一个时间，就能[并排核对两段](docs/images/reports-pair-zh.png)。第四段数据不全，问号表示无法判断。

<details>
<summary><strong>复制这四段虚构报告，离线试一次</strong></summary>

把这四行一起粘贴到离线回放页。第 1 段和第 3 段的相对时间相差 **540 毫秒**。复制整张 Markdown 表格时不会附带回放码。

```text
LB1DN0/0K-A/360OAB/580P-S/1450J-A
LB1DN0/0K-A/220OAB
LB1DN1/-180OAB/0K-A/0P-S/1200J-A
LB1DT0/0K-A
```

</details>

**换个例子，看看游戏切回时的输出。** 打开[四段虚构记录](https://a842869143-source.github.io/lastblip/#zh/repeat/0/4/group)，点表里的 **+460 ms**。第 3 段先切回游戏，随后输出才变化。前两段顺序相反。[把第 3、4 段放到一起](https://a842869143-source.github.io/lastblip/#zh/repeat/460/4/pair/3/output/a)，会发现第 4 段没有记录到输出变化。无需安装，网页不读取电脑活动。

## 来不及按快捷键时，先选一个场景

打开[**重复观察**](docs/images/watch-zh.png)，或在摘要里点「查看场景预设」。触发条件可以改。点「预览示例」先看虚构数据，点「观察 1 小时」才开始自动留片段。

| 试用场景 | 哪些变化能触发 | 值得核对的细节 |
| --- | --- | --- |
| [游戏被切出](https://a842869143-source.github.io/lastblip/#zh/switch) | 2 秒内切出又切回 | 切走后一直没回来，可以[指定游戏名](docs/images/target-zh.png)，单次切出就能捕获。 |
| [莫名提示音](https://a842869143-source.github.io/lastblip/#zh/sound) | 播放电平升高 | 在音量混合器里核对应用。静音时电平也可能变化。 |
| [USB 反复断开](https://a842869143-source.github.io/lastblip/#zh/usb/0?on=usb) | USB 断开 | 看看是否有相同标识的设备接入。设备重置也可能显示为断开。 |
| [耳机突然无声](https://a842869143-source.github.io/lastblip/#zh/usb/360) | 默认输出改变或 USB 断开 | 核对应用实际使用的设备，可能与系统默认输出不同。 |

拿[同一段耳机记录](https://a842869143-source.github.io/lastblip/#zh/usb)试试。「USB 反复断开」只命中一次。换成[「耳机突然无声」](docs/images/preset-headset-zh.png)，还能抓到 **360 毫秒后**的输出变化。在线演示只用虚构记录。点「复制条件链接」，别人可以看到相同的示例、时刻和勾选项。

同一触发条件抓到 **2 至 8 段**后，打开[整组对照](docs/images/group-zh.png)。点时间回看原事件，也能只复制四轨 Markdown 表格，里面没有回放码、名称或捕获间隔。横线表示未见额外变化，问号表示片段不完整、无法判断。

**有现象，没头绪？** 在 Windows 按 <kbd>Ctrl</kbd> + <kbd>K</kbd>，[搜操作和案例](docs/images/quick-cases-zh.png)。输入「掉桌面」或「USB」，用 ↑ ↓ 选择，按 Enter 打开。自动摘要旁也能直接打开匹配案例。网页按 <kbd>/</kbd> 就能搜案例。

也可以从[莫名响一声](https://a842869143-source.github.io/lastblip/#zh/cases/mystery-chime)、[耳机突然外放](https://a842869143-source.github.io/lastblip/#zh/cases/headset-speakers)或[键鼠一起掉线](https://a842869143-source.github.io/lastblip/#zh/cases/hub-burst)查起。[全部 12 个案例](https://a842869143-source.github.io/lastblip/#zh/cases)都用虚构事件，点开就能试。

<details>
<summary><strong>游戏最小化后没回来，该看哪一例？</strong></summary>

<p align="center">
  <a href="https://a842869143-source.github.io/lastblip/#zh/cases/game-flash">
    <picture>
      <source media="(max-width: 640px)" srcset="https://a842869143-source.github.io/lastblip/images/case-mobile-zh.svg">
      <img src="https://a842869143-source.github.io/lastblip/images/case-zh.svg" width="100%" alt="F01。游戏闪到桌面，420 毫秒后又切回。点击打开交互案例。">
    </picture>
  </a>
</p>

**游戏自己切回来了吗？** 在 [F01](https://a842869143-source.github.io/lastblip/#zh/cases/game-flash) 里选「没抓到」试试。默认预设等的是两秒内切回。如果你得自己点任务栏才能回来，按 [F03](https://a842869143-source.github.io/lastblip/#zh/cases/game-stays-out) 选中游戏名，就能在切出时捕获。

**帮朋友排查时**，复制案例链接，或者发一张[带二维码的排查卡](docs/images/case-card-zh.png)。清单和图片会写上你选的回答，链接和二维码只打开公开示例。三种方式都不附带本机事件。[Windows 客户端](docs/images/book-zh.png)和[离线 HTML 回放页](https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-Replay.html)里也有整套案例。

</details>

## 怎样只把切窗过程发给别人？

点「脱敏分享」，取消勾选声音、输出和 USB，**5 条事件就只剩 2 条**。所选事件所在轨道始终保留。软件重新分配代号、计算摘要并标明节选。点「预览复制的文字」核对实际内容。时间线上的搜索和筛选只改变显示。

| 你想做什么 | 在 Windows 选择「保存回放」 | 对方怎样打开 |
| --- | --- | --- |
| 发一份能点开的回放 | 互动 HTML | 在浏览器打开可信的文件，断网也能看。回放码保存在文件里。 |
| 提交问题或写排查记录 | Markdown 报告 | 直接读正文，或把 .md 拖入回放页重看事件。 |
| 只交换一行回放码 | 纯码 TXT | 拖入「读取回放码」或离线回放页。一次可打开最多八份同类触发的单段报告。 |

**只想看别人发来的记录？** 从陌生人处接收报告时，优先要 .txt 或 .md，使用自己下载的阅读器。把文件拖到 LastBlip.exe 图标上，或运行 <code>LastBlip.exe --reader</code>，新窗口的观察默认关闭。已运行的窗口保持原状态。网页演示只用虚构记录，浏览器端可另存 .md 和 .txt。

<details>
<summary><strong>把两次异常的区别发给别人</strong></summary>

**每次切回游戏，声音输出都会变吗？** [打开这两段](https://a842869143-source.github.io/lastblip/#zh/repeat/460/4/pair/3/output/a)，A 的输出在切回后 **460 毫秒**发生变化，B 里没看到。[把 B 换成第 1 段](https://a842869143-source.github.io/lastblip/#zh/repeat/0/1/pair/3/output)，输出变化就落到了切回之前。相对于各自的切回时刻，B 比 A 早 **1,180 毫秒**。

示例都是虚构的。[单独看一次切窗](https://a842869143-source.github.io/lastblip/#zh/switch/0)可阅读自动摘要，再点开[事件依据](docs/images/evidence-zh.png)逐条核对。时间先后不能证明因果。

1. 在[重复观察](docs/images/repeats-zh.png)里选中一段和一条轨道，点「两段对照」。这段就是 B。软件会推荐一段 A，优先找出一段有记录、另一段未见的情况。也可以[自行选择两段](docs/images/pair-zh.png)。
2. 核对[图片](docs/images/pair-card-zh.png)或点「预览 Markdown」。聊天可发 PNG，反馈问题可复制带 LB3 码的 Markdown 表格。两段都可能包含**所有四条轨道**的事件，代号分开编号。回放码不含捕获间隔、其他片段、本机名称和实际钟点。
3. 对方用 v0.6 或更新版的「读取回放码」粘贴报告，也可以下载[离线 HTML 回放页](https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-Replay.html)，直接在浏览器里查看两段记录。

试试这组虚构的对照。手头已有两条**相同触发类型的 LB1 或 LB2 旧码**，也可以分两行粘贴。合并会省去间隔，演示和实际记录需要分开。

```text
LB3RO:LB1DN1/-340FAB/0FBA/460OAB:LB1DN1/-420FAB/0FBA
```

[把四段一起对齐](https://a842869143-source.github.io/lastblip/#zh/repeat/460/3)，还能看到更完整的分布。每段每条轨道只统计最近的一次额外变化。没有匹配事件时，片段不完整会标「未知」，完整片段会标「未见」。

</details>

<details>
<summary><strong>只分享一段，可选附上捕获间隔</strong></summary>

点“脱敏分享”或“分享这一段”，在[预览里](docs/images/timing-zh.png)检查应用名和设备名是否已换成代号。摘要只按这段脱敏记录重新生成。「预览复制的文字」能查看完整报告和回放码。可以发文字、PNG 图片或回放码。需要说明规律时，再附上间隔。其他片段留在本机。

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

</details>

<details>
<summary><strong>快捷键和界面图解</strong></summary>

| 想做什么 | 操作 | Windows 预览 |
| --- | --- | --- |
| 固定最近一分钟 | 观察开启时按 Ctrl + Shift + F8 | [浅色](docs/images/demo-zh.png) · [深色](docs/images/night-zh.png) |
| 查找操作 | Ctrl + K 或 Ctrl + Shift + P | [浅色](docs/images/quick-zh.png) · [深色](docs/images/quick-night-zh.png) |
| 查找案例 | 在快捷操作中输入现象，用 ↑ ↓ 选择，按 Enter 打开。网页可按 / | [浅色](docs/images/quick-cases-zh.png) · [深色](docs/images/quick-cases-night-zh.png) |
| 搜本机事件 | Ctrl + F，按 Enter 前进，Shift + Enter 后退 | [事件搜索](docs/images/search-zh.png) |
| 测量间隔 | Shift 点第二个事件，或 Ctrl + M 打开后用 Alt + A、Alt + B 选两端 | [浅色](docs/images/interval-zh.png) · [深色](docs/images/interval-night-zh.png) |
| 暂存脱敏片段 | Ctrl + B，再点「暂存当前片段」 | [浅色](docs/images/shelf-zh.png) · [深色](docs/images/shelf-night-zh.png) |
| 核对多次捕获 | 打开整组对照，用方向键和 Enter 回看 | [浅色](docs/images/group-zh.png) · [深色](docs/images/group-night-zh.png) |
| 只发部分事件 | 在单段预览取消勾选不需要的轨道 | [浅色](docs/images/reduced-zh.png) · [深色](docs/images/reduced-night-zh.png) |
| 查看多份报告 | 在「读取回放码」里拖入 2 至 8 份同类单段报告，按 Ctrl + Enter | [导入](docs/images/read-reports-zh.png) · [对照](docs/images/reports-zh.png) |

</details>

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
- 片段夹最多暂存 8 段手动加入的脱敏记录。每段独立编号，保留前后各 2 秒内最多 9 条事件，可能包含隐藏轨道，不保留片段之间的间隔。暂停、开始观察、清空或退出都会清除。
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
node tests/handoff.cjs
```

最后两行是可选的 Node.js 检查，用来对照 Windows 和浏览器的回放结果。[构建与验证说明](CONTRIBUTING.md)

</details>

## 你查到了什么？

欢迎[用中文分享排查过程](https://github.com/a842869143-source/lastblip/issues/new?template=case.yml)，写清现象、做过的一次验证和结果就好。没能复现也有参考价值。请勿附带隐私信息。

[反馈漏记或误判](https://github.com/a842869143-source/lastblip/issues/new?template=bug.yml) &nbsp;·&nbsp; [参与贡献](CONTRIBUTING.md) &nbsp;·&nbsp; [安全反馈](SECURITY.md) &nbsp;·&nbsp; [MIT 许可证](LICENSE)
