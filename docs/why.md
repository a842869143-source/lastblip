# Why a short timeline?

Suppose your game loses focus, a sound plays and your headset disappears. Opening three logs after the interruption leaves you to align different clocks and decide what is safe to post. LastBlip keeps a small window of changes from four Windows interfaces on one clock. Choose one moment or two excerpts for a helper to examine.

## What led to the design

- A [Windows Help report](https://www.reddit.com/r/WindowsHelp/comments/1vp7jr1/windows_11_every_leftclick_steals_focus/) describes a fast switch away from an app and straight back. The [PowerToys discussion](https://github.com/microsoft/PowerToys/issues/65) also shows interest in preventing interruptions. LastBlip measures the trip and leaves focus alone.
- A [Super User question](https://superuser.com/questions/1858748/is-there-a-way-to-find-all-programs-that-produced-a-sound-in-the-last-x-minutes) asks how to identify a sound that has already stopped. The useful clue is the earlier playback session, even when a meter now sits at zero.
- [A USB troubleshooting report](https://www.reddit.com/r/techsupport/comments/i9ihkz/my_pc_mysteriously_makes_the_doodee_usb/) illustrates how hard it can be to tie a chime to a particular device. Comparing changes is useful even when the default endpoint changes a little later.

These are individual reports. They motivated a workflow and say little about how often the problems occur.

## Why offer a casebook?

A person helping in chat may only need to ask whether the game came back by itself. If it stayed on the taskbar, waiting for a quick return could miss the whole incident. [F03](https://a842869143-source.github.io/lastblip/#en/cases/game-stays-out) shows how to capture a departure. This question can be answered before anyone shares a trace.

We borrowed the short, example-led approach of [tldr](https://github.com/tldr-pages/tldr) and the searchable, categorized reference model of [cheat](https://github.com/cheat/cheat). Each entry adds an event timeline and a separate path for missing evidence. A helper can send the question and the next check as an image, a link or a Markdown checklist. The fictional replay remains the same for every recipient.

## Why save short clips?

A [console flash report](https://www.reddit.com/r/WindowsHelp/comments/pqp3rf/conhost_takes_window_focus/) describes interruptions ten minutes apart. A minute of history is too short to compare them. A separate [game report](https://learn.microsoft.com/en-us/answers/questions/2814846/windows-10-losing-focus-periodically) mentions having to bring the game back from the taskbar. A quick-return detector alone would miss that departure.

Those two cases led to a one-hour opt-in watch, a specific-app departure option and a replay with **one selected example plus the gaps**. A helper can ask whether the timing matches an expected task without asking for the names or the other clips. [Try four cases](cases.md).

## What to compare

In a [WSLg report](https://github.com/microsoft/wslg/issues/894), users identified a process with a foreground logger. If you have a suspected name, searching both sides of each switch is a quick way to see when it arrived and when it left. The [Perfetto UI](https://perfetto.dev/docs/visualization/perfetto-ui) offers track filtering and navigation. LastBlip keeps the other events in context so a filter cannot create a spurious focus return.

[Grafana Explore](https://grafana.com/docs/grafana/latest/visualizations/explore/get-started-with-explore/) can synchronize time across views. For an event that happens minutes apart on one PC, an elapsed-time comparison is useful. In [this fictional example](https://a842869143-source.github.io/lastblip/#en/repeat/460/3), lining up four returns reveals a difference that interval labels alone would hide. The audio output changes before two returns, after another and is absent in the fourth clip.

## Sharing a difference

[Perfetto](https://perfetto.dev/docs/visualization/perfetto-ui) keeps important tracks in view. [Sentry breadcrumbs](https://docs.sentry.io/product/issues/issue-details/breadcrumbs/) offer relative times. [PowerToys](https://github.com/microsoft/PowerToys/blob/main/doc/devdocs/tools/bug-report-tool.md) documents redaction in its bug report tool. [ShareX](https://github.com/ShareX/ShareX#custom-workflows-and-hotkeys) lets the user decide what happens after capture.

For an intermittent Windows problem, a useful question is “Did the output also change the other time?” In LastBlip the person asking for help can select two captures, inspect the masked events and copy one small [comparison](replay.md). A helper can open the two excerpts offline without the original logs. If the difference disappears when the person picks a different pair, that is also worth reporting. Two selected examples cannot establish how common a pattern is.

## From a symptom to a check

[Windows Performance Recorder](https://learn.microsoft.com/en-us/windows-hardware/test/wpt/built-in-recording-profiles) offers scenario-specific recording profiles. LastBlip borrows the idea of starting with a problem someone recognizes. The profiles here are editable trigger selections. They never install a trace provider or alter the four sensors.

A [game focus report in PowerToys](https://github.com/microsoft/PowerToys/issues/16410) illustrates why it helps to keep the departure, return and other nearby changes together. A quick round trip might be intentional. You can check the individual timestamps and repeat the test without manually switching windows.

The [Windows audio guide](https://support.microsoft.com/en-us/windows/hardware/audio/fix-app-audio-not-working-while-system-sounds-work-in-windows) distinguishes app volume and per-app output from system settings. That is why a meter rise prompts a mixer check and an output switch prompts a routing check. The headset preset explicitly accepts either a USB removal or a default output change. A quiet application can leave neither trace.

## How to make a handoff smaller

The [Windows Terminal palette](https://learn.microsoft.com/en-us/windows/terminal/command-palette) and [PowerToys Command Palette](https://learn.microsoft.com/en-us/windows/powertoys/command-palette/overview) let people look up actions by name. In LastBlip a search for a symptom can also land on an example. The local picker has no shell commands or plugins. Typing a track name puts its own cases first.

[lnav](https://github.com/tstack/lnav) brings different logs onto a common timeline. [Perfetto](https://perfetto.dev/docs/visualization/perfetto-ui) makes it easy to open a local trace and explore its tracks. The problem here is comparing different occurrences of the same interruption. Each row gets its own zero. In the [four-clip example](https://a842869143-source.github.io/lastblip/#en/repeat/0/4/group) the order reverses and one clip has no observed output change. An average delay would hide both facts.

[Firefox Profiler](https://github.com/firefox-devtools/profiler/blob/main/docs-user/guide-getting-started.md#share-a-profile) provides choices about data to exclude before sharing. In LastBlip a sender can remove entire tracks from one clip, inspect the result and save a local file. A helper who needs only the timing pattern can receive the group's Markdown table. If they need to see both events, a two-row text code can be enough. Public links are reserved for fictional examples.

## How far apart were two changes?

[PowerToys Screen Ruler](https://learn.microsoft.com/en-us/windows/powertoys/screen-ruler) makes a measurement a shortcut away. [Perfetto's area selection](https://perfetto.dev/docs/visualization/perfetto-ui) lets you inspect activity across tracks. LastBlip uses two recorded events as handles. Move the start from the [loss of focus](https://a842869143-source.github.io/lastblip/#en/switch/0?measure=4-5) to the [USB disconnect](https://a842869143-source.github.io/lastblip/#en/switch/0?measure=1-5). The end stays fixed. The interval changes from 420 to 1,320 ms.

[CopyQ](https://github.com/hluk/CopyQ) lets you browse and reuse saved items. LastBlip keeps only the clips you add to the shelf during a session. It never monitors the clipboard. [Grafana Explore](https://grafana.com/docs/grafana/latest/explore/get-started-with-explore/) offers side-by-side investigation. Here you choose a cell in a group to compare two excerpts, then decide whether a timing table alone will answer the question.

## When another tool fits better

This comparison uses the linked project descriptions. It is not a head-to-head accuracy or performance test.

| If you want to… | Consider | What LastBlip adds for an interruption |
| --- | --- | --- |
| Find the process in front | [FocusLogger](https://github.com/JocysCom/FocusLogger) | Quick-return duration, repeat counts and surrounding playback and USB events. |
| Filter suspected focus stealing with input heuristics | [tlk-wsmf](https://github.com/Talkdedsec/tlk-wsmf) | An explicit choice between quick returns and exits from a particular application, with no user-input heuristic. |
| Actively counter unwanted focus changes | [NoFocusSteal](https://github.com/BoazCohenJ/NoFocusSteal) | Read-only observation when you want to diagnose before changing behavior. |
| Investigate sounds with configurable alerts and CSV history | [Windows Sound Tracker](https://github.com/IronAdamant/windows_sound_tracker) | Compare nearby signals and share the intervals without sending a session log. |
| Inspect individual USB details | [USBLogView](https://www.nirsoft.net/utils/usb_log_view.html) | A model-level clue plus an excerpt that does not contain a hardware identifier. |
| Watch selected devices in a browser | [Device Radar](https://deviceradar.app/) | A Windows tray shortcut and a separate offline browser reader that needs no sensor permissions. |

## How to help someone with a code

1. Open the [offline reader from the project release](https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-Replay.html) or use **Open reports** in the Windows app. Ask for the replay code in plain text.
2. Paste a report. The selected event is at zero. Pick another row to examine it. The chart keeps the original zero. In the offline reader, **Measure from selection** changes the list offsets so you can read the difference directly.
3. Ask what the person noticed, then propose one reversible check. For a focus trip, see whether it recurs without manual switching. For an output change, compare Windows Sound settings with the app's selected output.
4. If that check makes no difference, keep the negative result. Nearby changes may be unrelated.

[Back to LastBlip](../README.md)
