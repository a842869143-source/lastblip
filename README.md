<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/images/cover-dark.webp">
    <img src="docs/images/cover-light.webp" width="100%" alt="LastBlip">
  </picture>
</p>

<h3 align="center">What just happened?</h3>
<p align="center">Trace focus switches, mystery sounds and USB drops on one Windows timeline.</p>

<p align="center">
  <a href="https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-win-x64.zip"><img src="docs/images/download-en.png" alt="Download LastBlip for Windows x64, portable ZIP" width="224"></a>
  <a href="https://a842869143-source.github.io/lastblip/#en/switch"><img src="docs/images/try-en.svg" alt="Try four fictional replays in your browser without downloading anything" width="224"></a>
</p>

<p align="center">
  <a href="README.zh-CN.md"><strong>中文</strong></a> ·
  <a href="https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip.exe">EXE</a> ·
  <a href="https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-Replay.html">Offline HTML</a> ·
  <a href="docs/cases.md">Cases</a>
</p>

<p align="center">
  <picture>
    <source media="(max-width: 640px)" srcset="docs/images/glance-en.svg">
    <source media="(prefers-reduced-motion: reduce) and (prefers-color-scheme: dark)" srcset="docs/images/night-en.png">
    <source media="(prefers-reduced-motion: reduce)" srcset="docs/images/demo-en.png">
    <source media="(prefers-color-scheme: dark)" srcset="docs/images/tour-night-en.gif">
    <img src="docs/images/tour-en.gif" width="100%" alt="Zoom in on a 420 ms focus switch, compare four captures and share only the chosen clip and its gaps.">
  </picture>
</p>
<p align="center"><sub><a href="https://github.com/a842869143-source/lastblip/releases/latest">v0.3.0</a> demo · <a href="docs/images/demo-en.png">Light</a> · <a href="docs/images/night-en.png">Dark</a> · <a href="docs/images/repeats-en.png">Repeats</a> · <a href="https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-en.mp4">12 s video</a></sub></p>

## Catch the next interruption

Unzip the download and open `LastBlip.exe` **before** the problem happens. Switch to another app and back to see the [timeline](docs/images/demo-en.png). Choose **Hide to tray**. Closing the main window exits.

**It just happened.** Press <kbd>Ctrl</kbd> + <kbd>Shift</kbd> + <kbd>F8</kbd> to keep the last minute without opening a window. Click the tray icon when you're ready. Pressing the shortcut again replaces the pin.

**Check the order.** Select a mark or row, then switch to [±2 s](docs/images/zoom-en.png). The bars on the Focus track link consecutive, matching foreground changes. Hover over a row to locate it on the chart. Select **Newest first** to reverse the order.

**It keeps happening.** Open [**Repeats**](docs/images/watch-en.png), choose what to catch and start a one-hour watch. LastBlip groups short event clips and shows the gaps between them. Your pinned minute stays separate.

| What you notice | Where to look |
| --- | --- |
| The game blinks and comes back | **Focus** shows who came forward and how long the switch lasted. Manual switches look the same. |
| The game stays minimized | In **Repeats → Focus**, pick the game from the recent list to catch switches away from it, even without a quick return. |
| A sound with no notification | Check **Sound** or opt in to playback triggers. A meter reading alone cannot prove what you heard. |
| Headset audio moves to the speakers | Compare [USB and output changes](docs/images/disconnect-en.png). An app may use its own audio route. |

LastBlip starts in your Windows app theme. The sun or moon in the lower left switches between [light](docs/images/repeats-en.png) and [dark](docs/images/repeat-night-en.png) for this session.

[Work through four cases](docs/cases.md) &nbsp;·&nbsp; [How the sensors work](docs/observations.md) &nbsp;·&nbsp; [Related tools](docs/why.md)

## Share a moment

Choose a capture and check the [preview](docs/images/timing-en.png). Send one **text report, PNG or replay code**. Local names become labels. Include the intervals if they help. The other clips stay on the original PC.

Open the [offline HTML reader](https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-Replay.html) in a browser or choose **Read code** in the app. Try this fictional example.

```text
LB23:600.599.601:LB1DN1/-420FAB/0FBA
```

The fourth switch lasted **420 ms**. The three gaps were **10:00**, **9:59** and **10:01**. That gives you a time to check for another switch. It doesn't tell you which program requested it.

<details>
<summary><strong>Privacy, retention and accuracy</strong></summary>

- The live view shows local app and device names. The rolling buffer holds up to 512 events for 60 seconds, plus one manual pin. Use the share preview instead of a screenshot of your desktop.
- Repeats is optional. It keeps up to 12 groups of 8 clips in memory. Each clip holds up to 9 events from any track within two seconds either side. The clips expire one hour after the watch stops. **Pause &amp; clear** discards the history, pin and watch.
- No screen capture, microphone, audio recording, keystroke log, telemetry or automatic upload. Clipboard history and sync can apply when you copy. [Replay codes](docs/replay.md) contain relative timing and can be edited.
- Very brief events, protected windows and some playback sessions may be missed. A reset can look like a USB disconnect. Identical USB models share a label.

</details>

<details>
<summary><strong>Requirements, shortcuts and building from source</strong></summary>

Windows 10 or 11 x64 with [.NET Framework 4.8 or later](https://learn.microsoft.com/en-us/dotnet/framework/install/). Portable and unsigned. No installer, admin prompt or account. [SHA-256 checksums](https://github.com/a842869143-source/lastblip/releases/latest/download/SHA256SUMS.txt) are included with each release. If the shortcut is in use, right-click the tray icon and choose **Pin last minute**.

Build with Windows PowerShell. No NuGet restore is needed. Use `--demo` to explore fictional events with the sensors off.

```powershell
.\build.ps1 -Render -Package
.\build\LastBlip.exe --demo --en
node tests/reader.cjs
```

The optional Node.js check compares the browser reader against Windows exports. [Build and test guide](CONTRIBUTING.md)

</details>

## Did it catch it?

[Share a case](https://github.com/a842869143-source/lastblip/issues/new?template=case.yml) with the symptom and one thing you tested. A negative result helps too. Leave out private details. English and Chinese are welcome.

[Report a bug](https://github.com/a842869143-source/lastblip/issues/new?template=bug.yml) &nbsp;·&nbsp; [Contribute](CONTRIBUTING.md) &nbsp;·&nbsp; [Security](SECURITY.md) &nbsp;·&nbsp; [MIT license](LICENSE)
