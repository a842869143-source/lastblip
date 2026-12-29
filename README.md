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
  Get an automatic summary of the last minute on Windows. Pick a preset to catch the next interruption.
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
  <a href="https://a842869143-source.github.io/lastblip/#en/switch/0">
    <picture>
      <source media="(max-width: 640px)" srcset="https://a842869143-source.github.io/lastblip/images/brief-mobile-en.svg">
      <img src="https://a842869143-source.github.io/lastblip/images/brief-en.svg" width="100%" alt="Fictional switch from App A to App B and back in 420 ms. The system sounds meter rose 740 ms before the return. Open the replay.">
    </picture>
  </a>
</p>

**What happened in those four seconds?** Select the return. The system sounds meter rose [**740 ms earlier**](https://a842869143-source.github.io/lastblip/#en/switch/0). Select the departure and that same rise was [**320 ms earlier**](https://a842869143-source.github.io/lastblip/#en/switch/-420). Open [Evidence](docs/images/evidence-en.png) to check the order. Timing alone cannot identify the cause.

## Catch the next one

LastBlip runs locally on Windows 10 and 11 x64. It doesn't record your screen, audio or keystrokes.

1. **Before you play**, unzip the [Windows x64 download](https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-win-x64.zip), open `LastBlip.exe` and choose **Hide to tray**. Closing the window exits.
2. **When it happens**, press <kbd>Ctrl</kbd> + <kbd>Shift</kbd> + <kbd>F8</kbd>. LastBlip pins the last minute without opening a window. Pressing again replaces that pin.
3. **When you're ready**, open the tray icon. Use <kbd>Ctrl</kbd> + <kbd>F</kbd> to [find an app or device](docs/images/search-en.png), press <kbd>Enter</kbd> for the next match and switch to [**±2 s**](docs/images/zoom-en.png) to see nearby events.

<p align="center">
  <picture>
    <source media="(max-width: 640px)" srcset="https://a842869143-source.github.io/lastblip/images/glance-en.svg">
    <source media="(prefers-reduced-motion: reduce) and (prefers-color-scheme: dark)" srcset="https://a842869143-source.github.io/lastblip/images/night-en.png?v=050">
    <source media="(prefers-reduced-motion: reduce)" srcset="https://a842869143-source.github.io/lastblip/images/demo-en.png?v=050">
    <source media="(prefers-color-scheme: dark)" srcset="https://a842869143-source.github.io/lastblip/images/tour-night-en.gif?v=050">
    <img src="https://a842869143-source.github.io/lastblip/images/tour-en.gif?v=050" width="100%" alt="Windows demo. Open a preset from the summary, preview repeated switches and share one masked clip.">
  </picture>
</p>
<p align="center"><sub>Windows v0.5.0 &nbsp;·&nbsp; <a href="docs/images/demo-en.png">Light</a> &nbsp;·&nbsp; <a href="docs/images/night-en.png">Dark</a> &nbsp;·&nbsp; <a href="https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-en.mp4">12 s video</a></sub></p>

## Pick a symptom before it happens

Open [**Repeats**](docs/images/watch-en.png), or choose **View preset** in a summary. Edit the triggers, then choose **Preview example** for fictional data or **Watch for 1 hour** on your PC.

| Try a preset | What starts a clip | What to check |
| --- | --- | --- |
| [Game loses focus](https://a842869143-source.github.io/lastblip/#en/switch) | Switch away and back within 2 s | If the game stays minimized, [pick it by name](docs/images/target-en.png) to catch a one-way switch. |
| [Mystery chime](https://a842869143-source.github.io/lastblip/#en/sound) | Playback meter rises | Check the app in Volume mixer. A meter can move when muted. |
| [USB drops](https://a842869143-source.github.io/lastblip/#en/usb/0?on=usb) | USB disconnects | Watch for a matching label coming back. A reset can look like unplugging. |
| [Headset cuts out](https://a842869143-source.github.io/lastblip/#en/usb/360) | Default output changes or USB disconnects | Compare the app’s own output with the Windows default. |

On the [headset example](https://a842869143-source.github.io/lastblip/#en/usb), **USB drops** matches one event. [**Headset cuts out**](docs/images/preset-headset-en.png) also matches the output change **360 ms later**. Use **Copy preset link** under the player to share the example and your trigger choices. The page uses fictional events only.

## Did it happen every time?

<p align="center">
  <a href="https://a842869143-source.github.io/lastblip/#en/repeat/460/3">
    <picture>
      <source media="(max-width: 640px)" srcset="https://a842869143-source.github.io/lastblip/images/compare-mobile-en.svg">
      <img src="https://a842869143-source.github.io/lastblip/images/compare-en.svg" width="100%" alt="Compare four fictional focus returns. Audio output changed twice before the return and once after it. No change was recorded in the fourth clip.">
    </picture>
  </a>
</p>

Did the audio output change every time the game lost focus? In [clip 3](https://a842869143-source.github.io/lastblip/#en/repeat/460/3), the purple diamond lands **460 ms after** the game came back. [Clip 4](https://a842869143-source.github.io/lastblip/#en/repeat) shows another switch with no output change. These fictional examples illustrate a difference you can check on your PC.

With two or more clips, [Compare](docs/images/repeats-en.png) aligns triggers at zero. The group summary counts the closest extra event on a track once per clip and includes missing observations. Select [One clip](docs/images/individual-en.png) for individual events and gaps.

## Share one clip

Choose **Share safely** or **Share this clip** and [check the preview](docs/images/timing-en.png). The summary is regenerated from the masked clip. **Preview copied text** shows the exact report and code. Share text, a PNG or just the code. Include the intervals if they help. The other clips stay on your PC.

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
