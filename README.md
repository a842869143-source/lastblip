# LastBlip

**Game lost focus? Heard a mystery ding? Headset cut out?** Press **Ctrl + Shift + F8** to pin the last minute of Windows activity. Compare foreground changes, playback meters, default audio output and USB connections on one timeline.

[**Download for Windows x64**](https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-win-x64.zip) · [Just the EXE](https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip.exe) · [Offline replay reader](https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-Replay.html) · [简体中文](README.zh-CN.md)

![A fictional example. OrbitRacer loses focus to Overlay for 420 ms, near a USB disconnect and an output change. The exported report uses aliases.](docs/images/tour-en.gif)

[Still image of the app](docs/images/demo-en.png) · [Example of what a helper sees](docs/images/share-en.png) · [Release notes and SHA-256](https://github.com/a842869143-source/lastblip/releases/latest)

## Catch the next one

1. **Start LastBlip before it happens.** Unzip and run `LastBlip.exe`. Switch to another app and back to see the first mark. Choose **Hide to tray** to get it out of the way.
2. **Pin the moment.** Press **Ctrl + Shift + F8** after an interruption. It keeps one snapshot without popping up a window. If the shortcut is taken, right-click the tray icon and select **Pin last minute**.
3. **Review when ready.** Click the tray icon. Pick a mark or a row. A quick switch away and back shows the duration and how often the same trip occurred. Check the other tracks nearby.
4. **Need a second opinion?** Choose **Share safely…**. Inspect the preview and copy text, a replay code or an image. You choose where it goes.

The app must already be running. It cannot recover an event from before launch. **Pause & clear** stops the sensors and clears the history. Closing the main window exits.

Windows 10/11 x64 with [.NET Framework 4.8 or later](https://learn.microsoft.com/en-us/dotnet/framework/install/). Portable, unsigned, no installer, no admin request, no account. Prefer to inspect it first? [Build from source](#build-and-test) or just view the [example card](docs/images/share-en.png).

## Try a case without monitoring anything

Run `LastBlip.exe --demo` or open the [standalone HTML reader](https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-Replay.html) locally. The reader also works without the Windows app. Both accept this fictional replay code.

```text
LB1DN4/-1320K-A/-960OAB/-740P-S/-420FAB/0FBA
```

| Relative time | What the example shows |
| ---: | --- |
| −1,320 ms | USB A disconnected. |
| −960 ms | The default playback device changed from Output A to B. |
| −740 ms | The system sounds meter rose. |
| −420 ms | App B came to the foreground. |
| 0 ms | App A returned. |

The focus change lasted 420 ms. The output changed 360 ms after a USB disconnect. These observations suggest two things to test separately. See if the same focus change repeats without touching the controls. Then check whether the output changes when you reconnect the headset. The timeline cannot establish cause.

## What stays private

- **On this PC** the rolling log holds up to 60 seconds and 512 events in memory. A single pin lasts until replaced, released, cleared or closed. The live view shows local app and device names. Avoid sharing a screenshot of it.
- **In a shared excerpt** at most nine events within two seconds of the selected mark on either side are represented by relative times, event types and short aliases. System sounds and shared sessions retain those generic labels. Read the [format](docs/replay.md).
- **No screen capture, audio recording, key logging, automatic uploads or saved activity log.** Windows clipboard history and sync can apply when you explicitly copy something. Codes can be edited by anyone. Check the [privacy and accuracy notes](docs/observations.md).

## Which track should I check?

| Symptom | First check | Limitation |
| --- | --- | --- |
| A game tabs out | Filter **Focus**. Look for repeated short returns. | A manual switch can look identical. Changes inside one process are suppressed. |
| A beep with no notification | Check **Sound** for an app or the system sounds session. | Sampled meters can miss short or quiet peaks. A meter cannot establish audibility. |
| Audio moves to the speakers | Compare **Output** with **USB**. | Only the default multimedia playback endpoint is observed. Some apps override it. |
| Random disconnect sound | Check **USB** for a model and direction. | Resets can look like removals. Identical models share a label. |

For application-specific focus logs, per-app sound history and detailed USB inventory, see [related tools and the design choices](docs/why.md). LastBlip never tries to force a window back to the foreground, mute apps or disable hardware.

## Build and test

Windows PowerShell, the .NET Framework compiler included on supported Windows systems and the checked-in sources are sufficient. There are no NuGet packages.

```powershell
.\build.ps1 -Test -Render
.\build\LastBlip.exe --demo
```

Use `-Package` to create a portable release and checksums in `build\dist`. The optional `-Probe` registers real sensors and opens a short silent output stream. For cross-checks with Node.js, run `node tests/reader.cjs` after the test build. [Development and validation](CONTRIBUTING.md)

## Help improve it

A missing event or a false positive is useful. Please include the symptom, the visible sensor status and an optional reviewed replay code in a [report](https://github.com/a842869143-source/lastblip/issues/new/choose). Reports in English and Chinese are welcome.

[MIT license](LICENSE) · [Security reporting](SECURITY.md)
