<p align="center">
  <picture>
    <source media="(max-width: 640px) and (prefers-color-scheme: dark)" srcset="https://a842869143-source.github.io/lastblip/images/keys-mobile-dark.webp">
    <source media="(max-width: 640px)" srcset="https://a842869143-source.github.io/lastblip/images/keys-mobile-light.webp">
    <source media="(prefers-color-scheme: dark)" srcset="https://a842869143-source.github.io/lastblip/images/keys-dark.webp">
    <img src="https://a842869143-source.github.io/lastblip/images/keys-light.webp" width="100%" alt="LastBlip · Ctrl + Shift + F8">
  </picture>
</p>

<p align="center">
  <strong>What changed when your game lost focus?</strong><br>
  Pin the last minute on Windows. Measure the time between a USB disconnect, an output change and a window switch.
</p>

<p align="center">
  <a href="https://a842869143-source.github.io/lastblip/#en/switch/0?measure=1-5"><img src="https://a842869143-source.github.io/lastblip/images/try-measure-en.svg" alt="Try the interactive timeline" width="192"></a>
  <a href="https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-win-x64.zip"><img src="https://a842869143-source.github.io/lastblip/images/get-en.svg" alt="Download LastBlip for Windows x64, portable ZIP" width="192"></a>
</p>

<p align="center">
  <a href="README.zh-CN.md"><strong>简体中文</strong></a> &nbsp;·&nbsp;
  <a href="https://a842869143-source.github.io/lastblip/#en/cases">12 cases</a> &nbsp;·&nbsp;
  <a href="https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-Replay.html">Offline reader</a> &nbsp;·&nbsp;
  <a href="https://github.com/a842869143-source/lastblip/releases/latest">Releases</a>
</p>

<p align="center">
  <a href="https://a842869143-source.github.io/lastblip/#en/switch/0?measure=1-5">
    <picture>
      <source media="(max-width: 640px)" srcset="https://a842869143-source.github.io/lastblip/images/measure-mobile-en.svg">
      <img src="https://a842869143-source.github.io/lastblip/images/measure-en.svg" width="100%" alt="The headset disconnected 900 ms before the game lost focus. The game came back 420 ms later. Open the timeline.">
    </picture>
  </a>
</p>

The game was in the background for [**420 ms**](https://a842869143-source.github.io/lastblip/#en/switch/0?measure=4-5). Start at the USB disconnect instead and the same return is [**1,320 ms**](https://a842869143-source.github.io/lastblip/#en/switch/0?measure=1-5) away. Change A or B to check the order yourself. The browser demo uses fictional events and cannot read your PC.

## Catch the next one

LastBlip runs locally on Windows 10 and 11 x64. It doesn't record your screen, audio or keystrokes.

1. **Before you play**, unzip the [Windows x64 download](https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-win-x64.zip), open `LastBlip.exe` and choose **Hide to tray**. Closing the window exits.
2. **When it happens**, press <kbd>Ctrl</kbd> + <kbd>Shift</kbd> + <kbd>F8</kbd>. LastBlip pins the last minute without opening a window. Pressing again replaces that pin.
3. **When you're ready**, open the tray icon. Use <kbd>Ctrl</kbd> + <kbd>F</kbd> to [find an app or device](docs/images/search-en.png), press <kbd>Enter</kbd> for the next match and switch to [**±2 s**](docs/images/zoom-en.png) to see nearby events.

## Measure two events

Select an event. Hold **Shift** and click another row or mark, or press **Ctrl + M** to choose A and B. Swap the endpoints to see which came first. Only events strictly between them count. A tie at the same millisecond does not tell you the order.

<p align="center">
  <picture>
    <source media="(max-width: 640px)" srcset="https://a842869143-source.github.io/lastblip/images/interval-card-en.png?v=090">
    <source media="(prefers-reduced-motion: reduce) and (prefers-color-scheme: dark)" srcset="https://a842869143-source.github.io/lastblip/images/interval-night-en.png?v=090">
    <source media="(prefers-reduced-motion: reduce)" srcset="https://a842869143-source.github.io/lastblip/images/interval-en.png?v=090">
    <source media="(prefers-color-scheme: dark)" srcset="https://a842869143-source.github.io/lastblip/images/tour-night-en.gif?v=090">
    <img src="https://a842869143-source.github.io/lastblip/images/tour-en.gif?v=090" width="100%" alt="Windows demo. Change B from the output switch at 360 ms to the game return at 1,320 ms. Preview a measurement card.">
  </picture>
</p>
<p align="center"><sub>Windows v0.9.0 &nbsp;·&nbsp; <a href="docs/images/interval-en.png">Light</a> &nbsp;·&nbsp; <a href="docs/images/interval-night-en.png">Dark</a> &nbsp;·&nbsp; <a href="https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-en.mp4">12 s video</a></sub></p>

**Need a second opinion?** Share a [PNG card](docs/images/interval-card-en.png) or copy Markdown. Both show the endpoint types, interval, order and counts per track. They omit names, clock times and replay codes. Timing alone cannot establish cause.

## Check whether it happens every time

**While you play** · Select an event, press **Ctrl + B** and choose [Add clip](docs/images/shelf-en.png). Do it again when the problem comes back. Choose **Match** to select clips with the same trigger. The shelf holds eight masked clips in memory. Opening it alone saves nothing.

**If someone sent reports** · Drop **2–8** single-clip .txt or .md files into **Open reports** on Windows or the [offline reader](https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-Replay.html). Two open side by side. Three or more open a table. Match the trigger and keep real reports separate from demos.

<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="https://a842869143-source.github.io/lastblip/images/reports-night-en.png">
    <img src="https://a842869143-source.github.io/lastblip/images/reports-en.png" width="744" alt="Four reports aligned at USB disconnect. Output changed 360 ms later, 220 ms later, 180 ms earlier and once the data is incomplete.">
  </picture>
</p>

Choose **Try 4 clips** on Windows and press **Ctrl + Enter**. The first output switch was **360 ms after** the USB disconnect. The third was **180 ms before** it. Select a cell to [compare the two](docs/images/reports-pair-en.png). The last row has too little data to tell.

<details>
<summary><strong>Try the same four reports offline</strong></summary>

Paste these four lines together in the offline reader. The offset changes by **540 ms** between clips 1 and 3. A table copied as Markdown contains no replay codes.

```text
LB1DN0/0K-A/360OAB/580P-S/1450J-A
LB1DN0/0K-A/220OAB
LB1DN1/-180OAB/0K-A/0P-S/1200J-A
LB1DT0/0K-A
```

</details>

**Does it happen when the game comes back?** Open the [four fictional clips](https://a842869143-source.github.io/lastblip/#en/repeat/0/4/group) and select **+460 ms**. The output switched after focus returned in clip 3. In clips 1 and 2, the order was reversed. [Compare clips 3 and 4](https://a842869143-source.github.io/lastblip/#en/repeat/460/4/pair/3/output/a) to see why a single incident can be misleading. No download or device access needed.

## Pick a symptom before it happens

Open [**Repeats**](docs/images/watch-en.png), or choose **View preset** in a summary. Edit the triggers, then choose **Preview example** for fictional data or **Watch for 1 hour** on your PC.

| Try a preset | What starts a clip | What to check |
| --- | --- | --- |
| [Game loses focus](https://a842869143-source.github.io/lastblip/#en/switch) | Switch away and back within 2 s | If the game stays minimized, [pick it by name](docs/images/target-en.png) to catch a one-way switch. |
| [Mystery chime](https://a842869143-source.github.io/lastblip/#en/sound) | Playback meter rises | Check the app in Volume mixer. A meter can move when muted. |
| [USB drops](https://a842869143-source.github.io/lastblip/#en/usb/0?on=usb) | USB disconnects | Watch for a matching label coming back. A reset can look like unplugging. |
| [Headset cuts out](https://a842869143-source.github.io/lastblip/#en/usb/360) | Default output changes or USB disconnects | Compare the app’s own output with the Windows default. |

On the [headset example](https://a842869143-source.github.io/lastblip/#en/usb), **USB drops** matches one event. [**Headset cuts out**](docs/images/preset-headset-en.png) also matches the output change **360 ms later**. Use **Copy preset link** under the player to share the example and your trigger choices. The page uses fictional events only.

After **two to eight** captures of the same trigger, open [Group overview](docs/images/group-en.png). Select a time to inspect the event. Copy a Markdown table for all four tracks without replay codes, names or capture gaps. A dash means no extra event was seen. A question mark means the clip was incomplete and there was no match.

**Looking for a symptom?** On Windows, press <kbd>Ctrl</kbd> + <kbd>K</kbd> to [find an action or case](docs/images/quick-cases-en.png). Search for “chime” or “USB”, then use ↑ ↓ and Enter. From a summary, open the suggested case with one click. In the browser, press <kbd>/</kbd> to search the casebook.

A different symptom? Try [a mystery chime](https://a842869143-source.github.io/lastblip/#en/cases/mystery-chime), [headphones switching to speakers](https://a842869143-source.github.io/lastblip/#en/cases/headset-speakers) or [several USB devices dropping together](https://a842869143-source.github.io/lastblip/#en/cases/hub-burst). [Browse all 12](https://a842869143-source.github.io/lastblip/#en/cases) in English or Chinese. Every replay in the casebook is fictional.

<details>
<summary><strong>The game stayed minimized. Which case should I use?</strong></summary>

<p align="center">
  <a href="https://a842869143-source.github.io/lastblip/#en/cases/game-flash">
    <picture>
      <source media="(max-width: 640px)" srcset="https://a842869143-source.github.io/lastblip/images/case-mobile-en.svg">
      <img src="https://a842869143-source.github.io/lastblip/images/case-en.svg" width="100%" alt="F01. A game loses focus and returns 420 ms later. Open the interactive example.">
    </picture>
  </a>
</p>

**Did the game come right back?** Open [F01](https://a842869143-source.github.io/lastblip/#en/cases/game-flash) and choose **Not captured**. The default watch expects a return within two seconds. If you had to click the taskbar to get back, [F03](https://a842869143-source.github.io/lastblip/#en/cases/game-stays-out) shows how to catch the departure itself.

**Helping someone else?** Copy the case link or send a [QR image](docs/images/case-card-en.png). The checklist and image include the answer you chose. The link and QR open only the public example. Your device events stay out of all three. The same cases work [on Windows](docs/images/book-en.png) and in the [offline HTML reader](https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-Replay.html).

</details>

## Send just the focus change

Choose **Share safely**. Uncheck Sound, Output and USB to **reduce five events to two**. The selected track stays. LastBlip assigns fresh aliases, recalculates the summary and marks the excerpt as partial. Check **Preview copied text**. Searching or filtering the timeline only changes what you see.

| Goal | Choose **Save replay** on Windows | How to open it |
| --- | --- | --- |
| Send a replay someone can click through | Interactive HTML | Open a trusted file in a browser, even offline. The code stays in the file. |
| Attach a readable bug report | Markdown | Read the text or drop the .md into the reader to inspect the events. |
| Exchange a code | Plain text | Drop .txt into **Open reports** or the offline reader. Open up to eight compatible single clips together. |

**Just reading a report?** Ask for .txt or .md from unfamiliar senders and use your own reader. Drop a file onto LastBlip.exe or launch <code>LastBlip.exe --reader</code> to start with sensors off. Other running windows keep their current state. The public demo only uses fictional data. Both browser views can save .md and .txt.

<details>
<summary><strong>Share a pair for a second opinion</strong></summary>

**Does audio switch every time the game comes back?** [Open the pair](https://a842869143-source.github.io/lastblip/#en/repeat/460/4/pair/3/output/a). Both clips show a quick return. The output switched **460 ms later** in A. No switch appears in B. [Replace B with clip 1](https://a842869143-source.github.io/lastblip/#en/repeat/0/1/pair/3/output) and the output moves to the other side of zero. B’s change is now **1,180 ms earlier** relative to the return.

The examples are fictional. [Try a single event](https://a842869143-source.github.io/lastblip/#en/switch/0) to see the automatic summary and the [evidence](docs/images/evidence-en.png) behind it. Timing alone cannot establish cause.

1. In [Repeats](docs/images/repeats-en.png), choose a capture and a track. **A/B review** keeps this capture as B and suggests another one for A. With complete clips, the app looks for a capture with a different result on that track. You can [choose both yourself](docs/images/pair-en.png).
2. Check the [image](docs/images/pair-card-en.png) or **View Markdown**. Copy a PNG for a chat, or the Markdown table and LB3 code for a bug report. Both clips can include events from **all four tracks**. Their aliases start over separately. The code omits capture gaps, other clips, names and wall-clock times.
3. Paste the report into **Open reports** or the [offline HTML reader](https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-Replay.html) from v0.6 or later. No Windows app is needed to inspect the two clips in a browser.

Try this fictional pair, or paste **two older LB1 or LB2 codes** on separate lines with the same trigger type. Combining older codes drops the gaps. Keep demo and real captures separate.

```text
LB3RO:LB1DN1/-340FAB/0FBA/460OAB:LB1DN1/-420FAB/0FBA
```

[Compare all four fictional clips](https://a842869143-source.github.io/lastblip/#en/repeat/460/3) to see the wider pattern. The closest extra event on each track counts once per clip. A partial clip without a match reads **Unknown**. A complete one reads **None seen**.

</details>

<details>
<summary><strong>Share one clip with optional gaps</strong></summary>

Choose **Share safely** or **Share this clip** and [check the preview](docs/images/timing-en.png). The summary is regenerated from the masked clip. **Preview copied text** shows the exact report and code. Share text, a PNG or just the code. Include the intervals if they help. The other clips stay on your PC.

<p align="center">
  <a href="docs/images/timing-en.png">
    <picture>
      <source media="(max-width: 640px)" srcset="https://a842869143-source.github.io/lastblip/images/aliases-mobile-en.svg">
      <img src="https://a842869143-source.github.io/lastblip/images/aliases-en.svg" width="100%" alt="OrbitRacer and Overlay become App A and App B. The time between switches stays at 420 ms.">
    </picture>
  </a>
</p>

Paste this sample into **Open reports** or the [offline HTML reader](https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-Replay.html).

```text
LB23:600.599.601:LB1DN1/-420FAB/0FBA
```

The fourth switch lasted **420 ms**. The gaps between captures were **10:00**, **9:59** and **10:01**. [Replay the fourth clip](https://a842869143-source.github.io/lastblip/#en/repeat/0/4/one).

</details>

<details>
<summary><strong>Keyboard shortcuts and screenshots</strong></summary>

| Task | Controls | Windows preview |
| --- | --- | --- |
| Pin the last minute | Ctrl + Shift + F8 while observing | [Light](docs/images/demo-en.png) · [Dark](docs/images/night-en.png) |
| Find a command | Ctrl + K or Ctrl + Shift + P | [Light](docs/images/quick-en.png) · [Dark](docs/images/quick-night-en.png) |
| Find a case | Type a symptom in Quick actions. Move with ↑ ↓ and open with Enter. In a browser, press / | [Light](docs/images/quick-cases-en.png) · [Dark](docs/images/quick-cases-night-en.png) |
| Find an event | Ctrl + F, then Enter or Shift + Enter | [Search results](docs/images/search-en.png) |
| Measure two events | Shift + click a second event or Ctrl + M, then Alt + A or Alt + B | [Light](docs/images/interval-en.png) · [Dark](docs/images/interval-night-en.png) |
| Keep a masked clip | Ctrl + B, then Add clip | [Light](docs/images/shelf-en.png) · [Dark](docs/images/shelf-night-en.png) |
| Inspect several clips | In Group overview, move with the arrows and press Enter | [Light](docs/images/group-en.png) · [Dark](docs/images/group-night-en.png) |
| Share fewer events | Uncheck tracks in the single-clip preview | [Light](docs/images/reduced-en.png) · [Dark](docs/images/reduced-night-en.png) |
| Open multiple reports | Drop 2–8 compatible single clips into Open reports and press Ctrl + Enter | [Input](docs/images/read-reports-en.png) · [Compare](docs/images/reports-en.png) |

</details>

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
- The clip shelf holds up to eight explicit selections in memory. Each uses fresh aliases and keeps up to nine events within ±2 s, including hidden tracks. It drops the time between clips. Pausing, starting observation, clearing or quitting removes them.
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
node tests/handoff.cjs
```

The optional Node.js checks compare the browser reader with Windows exports. [Build and test guide](CONTRIBUTING.md)

</details>

## What did you find?

[Share a case](https://github.com/a842869143-source/lastblip/issues/new?template=case.yml) with the symptom and one thing you tested. A negative result helps too. Leave out private details. English and Chinese are welcome.

[Report a bug](https://github.com/a842869143-source/lastblip/issues/new?template=bug.yml) &nbsp;·&nbsp; [Contribute](CONTRIBUTING.md) &nbsp;·&nbsp; [Security](SECURITY.md) &nbsp;·&nbsp; [MIT license](LICENSE)
