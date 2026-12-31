# Releases

## 0.9.0

- [Measure between two events](https://a842869143-source.github.io/lastblip/#en/switch/0?measure=1-5) on Windows, in the public demo or in the offline reader. Change either endpoint, swap A and B, count events between them and export a PNG or Markdown summary without names, clock times or replay codes. A tie has no inferred order.
- Press **Ctrl+M** or **Shift+click** a second row or mark on Windows. **Ctrl+B** opens the clip shelf. Add up to eight masked excerpts by hand and select similar clips for comparison. Starting observation, pausing, clearing or quitting removes the shelf.
- Open **2–8** compatible single-clip reports together on Windows or in the offline reader. Two open as a pair. Three or more align in a table by trigger. Pick any cell to compare that row against a suggested example. Duplicates and missing evidence are marked. Errors point to the input to fix.
- Updated the Windows toolbar, light and dark views, mobile layout, keyboard actions, bilingual examples and 12-second walkthroughs. Existing LB1, LB2 and LB3 codes still work. Public measurement links refer only to fictional data.

## 0.8.0

- [Compare a group](https://a842869143-source.github.io/lastblip/#en/repeat/0/4/group) of two to eight retained clips. Select a time to inspect the event, or copy a four-track Markdown table without sharing a replay code. Partial clips distinguish missing evidence from a clean miss.
- Press **Ctrl+K** or **Ctrl+Shift+P** on Windows for [actions and cases](docs/images/quick-cases-en.png). Open a suggested case from the summary. The public and offline casebooks support keyboard search, result navigation and both themes.
- [Choose the tracks to share](docs/images/handoff-en.png) in a single clip. The selected track stays, omitted events are dropped, aliases are rebuilt and a reduced excerpt is marked partial. A/B retains both complete sets of available tracks with separate aliases.
- On Windows, save a self-contained interactive HTML replay, a Markdown report or a plain code. Start with `--reader` or drop reports on the EXE to read without starting new sensors. Windows and the standalone reader accept up to two matching text files. The browser views can export Markdown and plain codes. Existing LB1, LB2 and LB3 still work.
- Fixed late events being mistaken for complete capture windows and refined USB case suggestions. Improved small-screen controls, reduced-motion fallbacks and dark mode. Public links still open only fictional examples.

## 0.7.0

- [Windows casebook](https://a842869143-source.github.io/lastblip/#en/cases) brings twelve searchable, bilingual troubleshooting examples to [Windows](docs/images/book-en.png), the public demo and the single-file offline reader. Pick an event and check the relative times. Each question has separate guidance for a match, a different result and missing evidence.
- Follow a local suggestion from an interruption. **Open sample** previews fictional events. **Use preset** prepares Repeats without starting a watch. A current capture session is protected. Search and answers stay in the casebook.
- Send a public case link, a Markdown checklist or a [portrait PNG](docs/images/case-card-en.png). The last two include the selected answer. The QR code points only to the public example. No local events, identities, queries or replay codes are added. No extra service, account, capture sensor or new replay format.
- Updated the bilingual homepages, illustrated case links, high-contrast replay rulers, mobile navigation, dark theme and 12-second Windows tours. Existing scenario, A/B and preset URLs remain supported.

## 0.6.0

- **Review a pair.** Choose a track and open [A/B review](docs/images/pair-en.png) from a group of two or more. Pin both events at zero, change the reference, or swap A and B. A recommendation favors a complete example with a different result. An empty partial clip stays unknown.
- **Send two excerpts.** Preview the masked [image](docs/images/pair-card-en.png) or Markdown table, then copy a report, an [LB3 code](docs/replay.md), or a PNG. Each side has its own aliases. The code omits capture gaps and other clips. Single-clip sharing still offers LB1 and LB2.
- **Compare existing reports.** Windows and the offline HTML reader can also pair two compatible LB1 or LB2 codes pasted on separate lines. The HTML reader lets you inspect either side and measure from any event.
- **Try it in a browser.** [Change the selected pair](https://a842869143-source.github.io/lastblip/#en/repeat/460/4/pair/3/output/a) and copy a link to that view. Only built-in fictional clips are available on the hosted page.

## 0.5.0

- **Read the selected moment.** A [local summary](docs/images/demo-en.png) shows timing, a suggested check and what the evidence cannot establish. Switch to [Evidence](docs/images/evidence-en.png) to inspect the nearby rows. Group summaries show duration ranges, differences in order and incomplete evidence.
- **Start with a symptom.** [Repeats](docs/images/preset-headset-en.png) has four editable scenarios plus General. Preview a fictional example first. Selecting a preset never starts the one-hour watch.
- **Check the outgoing text.** Both the PNG and the copied report use the masked clip. Preview the exact text, with or without gaps. The single-file reader regenerates the summary locally. Existing LB1 and LB2 codes remain compatible.
- **Rehearse a preset online.** [Try the headset example](https://a842869143-source.github.io/lastblip/#en/usb). Toggle triggers, jump from a match to the event that would start a clip, or copy a link with those selections. The public demo uses only published examples.

The sensors, memory bounds and retention times are unchanged. No external model, sign-in or telemetry was added. The portable Windows executable remains unsigned.

## 0.4.0

- **Find an interruption.** Press Ctrl+F in the [timeline](docs/images/search-en.png) to find apps, devices, tracks or replay aliases. Enter and Shift+Enter follow the displayed sort order. The first Enter in live mode pins the visible minute. Esc clears the search.
- **Compare 2–8 clips.** [Align each trigger at zero](docs/images/repeats-en.png). Choose a track and inspect the nearest extra change in each clip. Selected clips, short focus returns and incomplete excerpts have separate visual cues. Switch to [One clip](docs/images/individual-en.png) for the gaps and local event list.
- **Share a moment.** [Compare four fictional clips online](https://a842869143-source.github.io/lastblip/#en/repeat/460/3) or send a link to one of them. The offline reader can show the time difference between any two events in a code.
- **Read the same chart across views.** Windows, the offline reader and the web demo now share a dark timeline with consistent track colors and shapes. Both window themes and the English and Chinese interfaces remain available.

Capture rules and retention limits are unchanged. Searches only affect the view. An export may include nearby rows hidden by filters. It contains one masked clip and optionally the intervals, with no search terms. Existing LB1 and LB2 codes remain compatible. The portable executable is unsigned.

## 0.3.0

- Switch between a [one-minute timeline](docs/images/demo-en.png) and [two seconds on each side of a selection](docs/images/zoom-en.png). Choosing a live mark pins the minute. Inspect nearby changes without losing the surrounding event list.
- Filter four tracks in the sidebar. Hover over a row to locate it on the timeline, or reverse the order while keeping the selection.
- Compare the time away and the gaps between [repeated focus changes](docs/images/repeat-night-en.png) in one view.
- Use a [dark](docs/images/night-en.png) or light window. On launch LastBlip reads the Windows app theme. A manual switch lasts until exit. No settings are written.
- Preview a new masked PNG with the selected capture highlighted. The offline reader supports both themes, clickable marks and Ctrl + Enter. Existing LB1 and LB2 codes still work.

The portable executable remains unsigned. Capture rules, retention limits and the replay format are unchanged.

## 0.2.0

- Choose **Repeats** to retain short clips for a one-hour watch. Trigger on a quick focus return, a switch away from a selected app, a USB disconnect, a default output change or an optional playback level rise.
- Compare up to eight captures in a group. Inspect the gaps and the duration range of quick returns. Review coincident output changes across USB clips. No periodicity or cause is guaranteed.
- Keep one manual pin alongside the watch. Stop to keep clips for an hour, or clear clips independently. Pause, clear all or exit to release the session.
- Share one masked example with optional intervals. PNGs include the replay code. Both the Windows app and the offline HTML reader accept LB1 and LB2. Uncheck the gaps for a v0.1-compatible code.
- Try a sensor-off repeat demo, four browser examples and the [bilingual casebook](docs/cases.md).

Still portable and unsigned. The [capture limits](docs/observations.md) describe timing, retention and possible misses.

## 0.1.0

Initial Windows x64 release.

- Pin the previous minute with Ctrl + Shift + F8 without bringing a window forward.
- Inspect foreground apps, playback peaks, default output changes and USB interface changes on one timeline.
- Detect quick focus returns, count repeats and compare events within two seconds of a selected mark.
- Preview a name-free excerpt as text, a PNG or a short replay code. Read it in the app or in the standalone offline HTML file.
- Switch between English and Simplified Chinese and try fictional cases without starting sensors.

Current limits include sampled playback meters, default multimedia output only, same-model USB grouping and an unsigned executable. Read the [observation notes](docs/observations.md) for details.
