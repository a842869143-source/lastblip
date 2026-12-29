<p align="center">
  <picture>
    <source media="(max-width: 640px) and (prefers-color-scheme: dark)" srcset="https://a842869143-source.github.io/lastblip/images/keys-mobile-dark.webp">
    <source media="(max-width: 640px)" srcset="https://a842869143-source.github.io/lastblip/images/keys-mobile-light.webp">
    <source media="(prefers-color-scheme: dark)" srcset="https://a842869143-source.github.io/lastblip/images/keys-dark.webp">
    <img src="https://a842869143-source.github.io/lastblip/images/keys-light.webp" width="100%" alt="LastBlip · Ctrl + Shift + F8">
  </picture>
</p>

<p align="center">
  <strong>Which window just flashed?</strong><br>
  Search the last minute on Windows. Line up repeat interruptions to see what changed.
</p>

<p align="center">
  <a href="https://a842869143-source.github.io/lastblip/#en/switch/-420"><img src="https://a842869143-source.github.io/lastblip/images/play-en.svg" alt="Replay a fictional 420 ms focus switch in your browser" width="192"></a>
  <a href="https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-win-x64.zip"><img src="https://a842869143-source.github.io/lastblip/images/get-en.svg" alt="Download LastBlip for Windows x64, portable ZIP" width="192"></a>
</p>

<p align="center">
  <a href="README.zh-CN.md"><strong>简体中文</strong></a> &nbsp;·&nbsp;
  <a href="docs/cases.md">Cases</a> &nbsp;·&nbsp;
  <a href="https://github.com/a842869143-source/lastblip/releases/latest">Releases</a>
</p>

<p align="center">
  <a href="https://a842869143-source.github.io/lastblip/#en/repeat/460/3">
    <picture>
      <source media="(max-width: 640px)" srcset="https://a842869143-source.github.io/lastblip/images/compare-mobile-en.svg">
      <img src="https://a842869143-source.github.io/lastblip/images/compare-en.svg" width="100%" alt="Compare four fictional focus returns. Audio output changed twice before the return and once after it. No change was recorded in the fourth clip.">
    </picture>
  </a>
</p>

Did the audio output change every time the game lost focus? In [clip 3](https://a842869143-source.github.io/lastblip/#en/repeat/460/3), the purple diamond lands **460 ms after** the game came back. [Clip 4](https://a842869143-source.github.io/lastblip/#en/repeat) shows another switch with no output change. These fictional examples illustrate a difference you can check on your PC.

## Catch the next one

LastBlip runs locally on Windows 10 and 11 x64. It doesn't record your screen, audio or keystrokes.

1. **Before you play**, unzip the [Windows x64 download](https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-win-x64.zip), open `LastBlip.exe` and choose **Hide to tray**. Closing the window exits.
2. **When it happens**, press <kbd>Ctrl</kbd> + <kbd>Shift</kbd> + <kbd>F8</kbd>. LastBlip pins the last minute without opening a window. Pressing again replaces that pin.
3. **When you're ready**, open the tray icon. Use <kbd>Ctrl</kbd> + <kbd>F</kbd> to [find an app or device](docs/images/search-en.png), press <kbd>Enter</kbd> for the next match and switch to [**±2 s**](docs/images/zoom-en.png) to see nearby events.

<p align="center">
  <picture>
    <source media="(max-width: 640px)" srcset="https://a842869143-source.github.io/lastblip/images/glance-en.svg">
    <source media="(prefers-reduced-motion: reduce) and (prefers-color-scheme: dark)" srcset="https://a842869143-source.github.io/lastblip/images/night-en.png?v=040">
    <source media="(prefers-reduced-motion: reduce)" srcset="https://a842869143-source.github.io/lastblip/images/demo-en.png?v=040">
    <source media="(prefers-color-scheme: dark)" srcset="https://a842869143-source.github.io/lastblip/images/tour-night-en.gif?v=040">
    <img src="https://a842869143-source.github.io/lastblip/images/tour-en.gif?v=040" width="100%" alt="Windows demo. Zoom in on a switch, compare four captures and share one clip with its intervals.">
  </picture>
</p>
<p align="center"><sub>Windows v0.4.0 &nbsp;·&nbsp; <a href="docs/images/demo-en.png">Light</a> &nbsp;·&nbsp; <a href="docs/images/night-en.png">Dark</a> &nbsp;·&nbsp; <a href="https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-en.mp4">12 s video</a></sub></p>

## Too quick to catch?

Open [**Repeats**](docs/images/watch-en.png), choose a trigger and select **Watch for 1 hour**. Once a group has two clips, [Compare](docs/images/repeats-en.png) lines up their triggers at zero. Pick a track to see the closest extra event in each clip. Select a row and choose [One clip](docs/images/individual-en.png) to inspect its events and the gaps between captures.

- [**A window flashes every ten minutes.**](https://a842869143-source.github.io/lastblip/#en/repeat) Look for the same app across captures. If the game stays minimized, [pick it by name](docs/images/target-en.png) to catch switches away from it, even without a quick return.
- [**The headset goes quiet.**](https://a842869143-source.github.io/lastblip/#en/usb/360) The default output changed 360 ms after a USB disconnect. Check the game's own audio settings too.
- [**A chime has no notification.**](https://a842869143-source.github.io/lastblip/#en/sound) Check which playback meter rose. The meter alone can't tell you what was audible.

## Share one clip

Choose **Share safely** or **Share this clip** and [check the preview](docs/images/timing-en.png). App and device names become labels. Send text, a PNG or a replay code. Include the intervals if they help. The other clips stay on your PC.

<p align="center">
  <a href="docs/images/timing-en.png">
    <picture>
      <source media="(max-width: 640px)" srcset="https://a842869143-source.github.io/lastblip/images/aliases-mobile-en.svg">
      <img src="https://a842869143-source.github.io/lastblip/images/aliases-en.svg" width="100%" alt="OrbitRacer and Overlay become App A and App B. The time between switches stays at 420 ms.">
    </picture>
  </a>
</p>

Paste this sample into **Read code** or the [offline HTML reader](https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-Replay.html).

```text
LB23:600.599.601:LB1DN1/-420FAB/0FBA
```

The fourth switch lasted **420 ms**. The gaps between captures were **10:00**, **9:59** and **10:01**. [Replay the fourth clip](https://a842869143-source.github.io/lastblip/#en/repeat/0/4/one).

<details>
<summary><strong>Reading the timeline and switching themes</strong></summary>

Search apps, devices, tracks or replay aliases with <kbd>Ctrl</kbd> + <kbd>F</kbd>. The first <kbd>Enter</kbd> in live view pins the minute. Then use <kbd>Enter</kbd> or <kbd>Shift</kbd> + <kbd>Enter</kbd> to step between matches. <kbd>Esc</kbd> clears the search. Your query stays private. Nearby events hidden by filters can still appear in the share preview.

[Try another example](https://a842869143-source.github.io/lastblip/#en/switch/-1320). USB disconnects, the output changes, then Overlay comes forward. In the offline reader, select the disconnect and press **Measure from selection** to see the delay before the output changed.

Hover over a row to find it on the chart. Select **Newest first** to reverse the order. A bar links adjacent, matching focus changes. Switching windows yourself looks the same. You can also opt into playback triggers or compare [USB and output changes](docs/images/disconnect-en.png).

LastBlip starts in your Windows app theme. Use the sun or moon at the bottom left to switch between [light](docs/images/repeats-en.png) and [dark](docs/images/repeat-night-en.png) for this session.

[Casebook](docs/cases.md) &nbsp;·&nbsp; [What each sensor sees](docs/observations.md) &nbsp;·&nbsp; [Related tools](docs/why.md)

</details>

<details>
<summary><strong>Privacy, retention and accuracy</strong></summary>

- The live view shows local app and device names. The rolling buffer holds up to 512 events for 60 seconds, plus one manual pin. Use the share preview instead of a screenshot of your desktop.
- Repeats is optional. It keeps up to 12 groups of 8 clips in memory. Each clip holds up to 9 events from any track within two seconds either side. The clips expire one hour after the watch stops. **Pause &amp; clear** discards the history, pin and watch.
- No screen capture, microphone, audio recording, keystroke log, telemetry or automatic upload. Clipboard history and sync can apply when you copy. [Replay codes](docs/replay.md) contain relative timing and can be edited.
- Very brief events, protected windows and some playback sessions may be missed. A reset can look like a USB disconnect. Identical USB models share a label.

</details>

<details>
<summary><strong>Standalone EXE, requirements and building from source</strong></summary>

The [standalone EXE](https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip.exe) runs on Windows 10 or 11 x64 with [.NET Framework 4.8 or later](https://learn.microsoft.com/en-us/dotnet/framework/install/). Portable and unsigned. No installer, admin prompt or account. [SHA-256 checksums](https://github.com/a842869143-source/lastblip/releases/latest/download/SHA256SUMS.txt) are included with each release. If the shortcut is in use, right-click the tray icon and choose **Pin last minute**.

Build with Windows PowerShell. No NuGet restore is needed. Use `--demo` to explore fictional events with the sensors off.

```powershell
.\build.ps1 -Render -Package
.\build\LastBlip.exe --demo --en
node tests/reader.cjs
```

The optional Node.js check compares the browser reader against Windows exports. [Build and test guide](CONTRIBUTING.md)

</details>

## What did you find?

[Share a case](https://github.com/a842869143-source/lastblip/issues/new?template=case.yml) with the symptom and one thing you tested. A negative result helps too. Leave out private details. English and Chinese are welcome.

[Report a bug](https://github.com/a842869143-source/lastblip/issues/new?template=bug.yml) &nbsp;·&nbsp; [Contribute](CONTRIBUTING.md) &nbsp;·&nbsp; [Security](SECURITY.md) &nbsp;·&nbsp; [MIT license](LICENSE)
