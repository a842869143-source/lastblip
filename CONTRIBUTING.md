# Working on LastBlip

Questions, small documentation fixes and reports in English or Chinese are welcome. The most useful report describes one reproducible interruption, what should have appeared, which tracks were available, and whether the next attempt behaved the same way. A reviewed code is optional. Avoid unredacted screenshots or system logs.

The [casebook](docs/cases.md) separates public symptom reports, fictional replays and follow-up checks. For a community submission use the [case form](https://github.com/a842869143-source/lastblip/issues/new?template=case.yml). Respect the contributor's permission choice. Re-create any example with invented labels and times. Keep negative results visible.

## Browser demo

Open [docs/index.html](docs/index.html) in a browser to preview the four fictional timelines or open the casebook. The published page uses the same samples as the offline reader. Use the URL fragment to open a case at a specific time, for example [the USB output switch at +360 ms](https://a842869143-source.github.io/lastblip/#en/usb/360). Copying a link always uses the public site address, even from a local checkout. A non-default trigger selection adds an allowlisted fragment suffix like `?on=usb` or `?on=usb,output,sound`. A link never carries a replay code. Both link buttons include the time and switches. Copying the sample code is independent of those switches.

The README images use this repository's Pages URLs so GitHub can cache them through its image proxy. Keep the files in `docs/images/` and link to the published URL, never to a generated proxy URL. The Node.js checks resolve each image back to its source, including filename case.

Keep this page limited to demo cases. Private codes belong in the offline reader. Run the Node.js checks below after changing either set of samples. Check narrow screens, keyboard navigation, playback, language switching and the manual copy fallback in a browser.

The event summary runs in [C#](src/Core/Brief.cs) and [plain JavaScript](docs/brief.js). Keep the JavaScript section embedded in the offline reader identical to that file so the reader stays self-contained. The Node test checks the embedded source and compares the observation, suggested check and limitation in both languages with Windows output. To test the browser's preset preview, try USB drops and Headset cuts out on the same USB example. Expect one and two matches respectively. Check that editing a checkbox changes the matches without changing the copied code.

## Contributing a troubleshooting case

For a symptom report, [open the case form](https://github.com/a842869143-source/lastblip/issues/new?template=case.yml) and add a case number if one fits. A negative follow-up or a missed capture is useful. Avoid sharing private names or raw screenshots. If you want maintainers to adapt the story, check the permission box. We use fictional data for all shipped examples.

For a code contribution, add a stable lowercase slug and case number to [guide-data.js](docs/guide-data.js). Keep the English and Chinese steps equivalent. Include a valid fictional LB1 or LB2 code, a source for background, an observation supported by the rows, a question, three different follow-ups and a related case. Use the smallest useful trigger preset. Never insert user content into a link. Keep published slugs stable so old images continue to work.

- Add the entry to both [English](docs/cases.md) and [Chinese](docs/cases.zh-CN.md) indexes. Adjust the catalog counts and recommendation checks in the Windows and Node tests. Test a search miss, no match, missed capture, keyboard use, a mobile layout and both themes.
- Run `node tools/make-case-qr.cjs <path-to-qrcode-terminal>` when adding or moving a URL. The optional generator uses [qrcode-terminal 0.12.0](https://github.com/gtanner/qrcode-terminal) to pack public URL matrices. Neither runtime loads this package. Keep the [four-module margin](https://www.qrcode.com/en/howto/code.html) clear. Scan both languages after exporting PNGs.
- The desktop build embeds the catalog. Run `node tools/sync-reader.cjs` after changes to shared data, logic or styles. The reader stays one file. A test build emits cross-platform Markdown fixtures. Run `build\Checks.exe --render --cards` after a test build to export all the example PNGs under `build/guide-cards`.
- Open a fictional case, try each answer and inspect the Markdown and image before sharing. Check that the QR opens only the language and case id. Verify that existing pins and capture groups are still available after leaving the example.

## Local build

Use a 64-bit Windows 10 or 11 system with .NET Framework 4.8 or newer. The PowerShell build calls the framework compiler, compiles the WPF resources into the application and generates its icon from vector geometry. No package manager is required.

| Command | Result |
| --- | --- |
| `.\build.ps1` | `build\LastBlip.exe` |
| `.\build.ps1 -Test` | Synthetic edge cases, privacy checks, generated replay fixtures |
| `.\build.ps1 -Render` | The above plus off-screen WPF layout and interaction checks in both languages and themes |
| `node tests/reader.cjs` | Browser codec, casebook and group table parity checks after a test build, Node.js 20+ |
| `node tests/handoff.cjs` | File limits, track masks, prefilled HTML and Windows/browser Markdown parity |
| `node tools/story.cjs --check` | Check the responsive four-clip README artwork. Omit the flag to regenerate it. |
| `.\build.ps1 -Probe` | Optional local check with live Windows interfaces and a three-second digital silence stream |
| `.\build.ps1 -Package` | Allowlisted ZIP, individual EXE, offline HTML and SHA-256 checksums under `build\dist` |
| `.\tools\media.ps1` | After `-Render`, create light and dark demo GIFs plus two silent MP4 files with FFmpeg |
| `blender -b --factory-startup -t 8 -P tools/cover.py -- light` | Optional Blender 5.2 render of the README cover. Use `dark` for the other theme. Append `mobile` for the narrow layout or `pad` for the transparent Pages artwork. |

The cover script uses Segoe UI Semibold and Consolas Bold from Windows. Use `dark social` for the 1280 × 640 link preview. Add `preview` to any of these commands to write a quick draft to `build/` without replacing a published image. The small timeline diagrams in `docs/images/trace*.svg` show the focus example in `docs/demo.js`. Keep the times, labels and README links in sync with the sample.

The optional probe does not play a tone, toggle mute, change volume, switch devices or print local names. With no default playback device, its playback check is skipped. A pass confirms registration and meter reads where available. Physical USB changes, actual audible peaks and game-specific behavior need separate testing.

## Where to look

- [Core](src/Core) holds events, the one-minute buffer, selection and pin state, quick returns, the export boundary and localized explanations.
- [Windows](src/Windows) holds foreground, USB and Core Audio interfaces. Only the playback worker runs a periodic meter loop.
- [UI](src/UI) holds the WPF layout, interactive tracks, tray controls and isolated share rendering.
- [Web](web) holds the standalone reader and its embedded report-table sources. Keep it free of dependencies and avoid parsing input as HTML.

## Before opening a pull request

Run the synthetic tests and the web codec check. Add a regression case for behavior changes. For UI work, inspect both language renders. Keep shared examples fictional, preserve the sensor-off demo and describe where a change can miss or misinterpret events.

For manual verification, start in demo mode. Open ±2 s and return to 60 s. Reverse the event order, resize the window, and check that the selected mark stays in view in both themes. Search for `Overlay` and check six matches, then filter to USB and check that an empty result cannot be shared. Clear the search and change tracks. Open Repeats, compare captures 1 and 4, then switch to One clip and share. Toggle the intervals and verify that the code switches between LB2 and LB1. In the offline reader, check the original timestamps and the offsets from a selected event. Paste the code back into Windows, exit preview and confirm that observation is still off. In live mode, test the shortcut and tray, switch between two ordinary apps, select a recent app, stop the watch and verify that clearing clips keeps the manual pin. Pause and clear the rest. For hardware changes, note whether the display tracked a known operation and the relevant device class, without posting device IDs.

### Measurement and multi-report checks

Run `node tools/sync-reader.cjs` after editing shared sources such as `docs/interval.js`, `docs/interval.css` or `web/report-set.js`. Commit the regenerated standalone reader. Public Pages must continue to accept only fictional examples. Keep personal reports out of URLs, snapshots and fixtures.

Use [the same return](https://a842869143-source.github.io/lastblip/#en/switch/0?measure=1-5) to check both 1,320 ms and 420 ms. Swap A and B and test same-millisecond events. PNG and Markdown must omit aliases, clock times and codes. In the Windows demo, use Ctrl+B and Add clip, then verify that clearing removes the shelf. Open reports → Try 4 clips → Ctrl+Enter should show +360, +220, −180 and unknown on Output. Open the same inputs in the HTML reader. Check an invalid middle item, duplicate clips, mixed demo flags, two or eight valid items and an over-limit set.

### Two-clip checks

Open A/B review from Repeats. Use captures 3 and 4 from the demo. Verify that only A shows a +460 ms output change. Swap the clips, review the Markdown and reopen the final LB3 line in Windows and in the offline reader. Check both languages and both themes. For an incomplete clip with no matching extra event, expect Unknown. Compare two older codes on separate lines and reject mismatched anchors. After editing `docs/brief.js`, `docs/pair.js` or `docs/pair.css`, run `node tools/sync-reader.cjs` from the repository root. Commit the updated HTML reader alongside the sources. `node tests/reader.cjs` verifies the shared files and compares the reports from both readers.

### File and navigation checks

Start `build\LastBlip.exe --demo --zh`. Press Ctrl+K, search for `F03`, open the case and close it with Esc. Open its suggested preset and verify a watch requires a separate click on **Watch for 1 hour**. Check Ctrl+F still searches events. In the group overview, inspect the third output offset, then copy the table. It should contain no replay code or capture interval.

Open the five-event example and share only Focus. Expect two events, a partial marker and the same selected return. Save .html, .md and .txt. Open your own HTML offline. Its embedded code should match the text files. After clearing the view, reopen the original file to see the report again. Drop two compatible reports onto the EXE and confirm sensors stay off. Repeat in the offline reader. Check that a malformed second file cannot replace the first with a partial comparison.

Run `node tools/sync-reader.cjs` before compiling if shared web assets changed. Leave both prefill fields empty in `web/LastBlip-Replay.html`. Keep the public site restricted to fictional examples. Check both languages, narrow layouts, forced colors, keyboard-only navigation and clipboard fallback. Share no local file names, real app labels, search queries or pasted data in page URLs, illustrations or fixtures.
