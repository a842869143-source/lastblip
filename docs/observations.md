# What LastBlip observes

## Scope and time

The desktop app starts observing when opened normally. Launch with `--demo` for a fictional timeline with all sensors off. Launch with `--reader` or drop a text report on the EXE for a separate reader with sensors off. Opening a demo or a received code from a running session leaves the live buffer running in the background. The toolbar indicates that state. **Pause & clear** tears down observation and discards the local pin, preview and live records.

The live view holds at most 512 changes over 60 seconds, plus one intentionally pinned snapshot. All tracks use [system uptime](https://learn.microsoft.com/en-us/windows/win32/api/sysinfoapi/nf-sysinfoapi-gettickcount64). A button or hotkey pin captures events delivered so far. Selecting a live row pins the view as displayed. The main display refreshes about every third of a second. Delayed events and changes after the pin can be absent. Re-pin to include later observations.

The ±2 s window is a limit on which observed rows are included. It does not guarantee two full seconds of observation on either side. Timestamps are shown in milliseconds for comparison. Windows clock resolution, polling, scheduling and driver delays make them approximate. The two events closest in time need not be causally related.

## Find an action or a case

Press **Ctrl+K** or **Ctrl+Shift+P** while the main window is active. The list contains available actions and fictional cases, with aliases in English and Chinese. It does not search the event buffer. Typing a track name ranks its own cases ahead of keyword matches. Type a symptom, use the arrow keys, then press Enter to choose or Esc to cancel. Opening a preset still requires a separate decision to start a watch.

## Searching the minute

Ctrl+F searches the current minute or received excerpt. It matches part of an app or device label on either side of a change, the displayed description and track names in English and Chinese. Received clips can only match their aliases and event descriptions. Searches ignore case, use no regular expressions and never use internal subject keys. They narrow the list and dim marks. Track counts reflect matching rows. Hover and zoom work on the original time scale.

Typing leaves live observation running. Enter first pins the displayed frame in live mode. Subsequent Enter and Shift+Enter follow the event list and wrap. Esc clears the query. Switching to Repeats, re-pinning via the global shortcut, changing previews, hiding, minimizing, clearing or pausing also clears it. Text-box undo is disabled. The app does not save or export search terms. Focus analysis and sharing use the unfiltered frame. Review the masked excerpt, which can include events hidden by a search or track filter.

## Measuring an interval

Select a row, then Shift+click another row or mark. **Ctrl+M** opens both selectors. The measurement uses the underlying snapshot, including tracks hidden from the list. Only events strictly between A and B enter the four counts. Other events with the same timestamp as either endpoint are counted separately. Two events in the same millisecond have no known order. Swapping A and B reverses the sign without changing the counts.

A measurement [card](images/interval-card-en.png) and Markdown use endpoint categories, interval, order, counts and demo or partial indicators. They omit event names, absolute times, intermediate offsets and replay codes. Review a timing pattern before sharing. A full minute can contain events that will fall outside a short replay.

## Saving a few examples in memory

**Ctrl+B** opens the Windows shelf. **Add clip** makes a new masked LB1 excerpt around the selected event, with up to nine rows from all tracks within ±2 s. It drops any capture gaps. Each entry has its own aliases. The shelf has eight slots. Remove an entry to make space. Adding an excerpt lets it outlive the current minute. Starting observation, pausing, clearing or exiting discards the shelf. It does not monitor the clipboard, save a file or restore clips after restart.

**Match** selects the same inferred trigger and demo status. Reviewing two entries opens a pair. Three to eight open the [report table](replay.md#comparing-several-reports). Shelf order determines the row numbers.

## How a summary is built

Selecting a mark runs [local rules](../src/Core/Brief.cs). There is no account, web request, external model or downloaded knowledge base. **Summary** separates a recorded timing relationship, one check you can try and a limitation. **Evidence** shows up to nine rows from all tracks within ±2 s of the selected event. Under load the selected edge, its partner and the rows used for the observation take priority. The full minute stays available in the event list.

- A quick return can be selected at either edge. The timing in the observation is relative to the selected edge. The duration range counts matching foreground pairs in the available view, which can span more than the nearby evidence rows.
- For USB and default output events the summary prefers the other of those two tracks. Otherwise it takes the nearest event on another track, breaking ties toward the earlier record. Equal timestamps carry no order. After a USB removal it also checks the next later record with the same model key for an arrival. That label cannot identify an individual unit.
- A group summary uses the nearest extra event on the chosen track per retained clip. When matches fall on both sides it reports each count, including clips without matches. When matches consistently fall on one side it can give the measured range. Missing evidence in a partial clip is unknown.
- A shared summary is recomputed after masking and clipping. The code contains no prose. The offline reader recomputes the explanation from its parsed rows even when pasted text claims something different. Gaps cannot supply a missing clip.

## Case suggestions and sharing

The **Casebook** opens a public example from the [built-in catalog](guide-data.js). A selected foreground trip leads to a quick-return case, or the interval case for regularly spaced returns. A single departure opens the no-return check. On Sound, a nearby USB removal takes priority over the generic sound cases. On Output, a removal or arrival selects the corresponding route check. Several USB removals suggest checking shared connections. An unmatched removal suggests checking the larger window. These are reading suggestions from event types, order and aliases. The app does not decide which answer to select.

- Each case is a fictional LB1 or LB2 sample. Click a row or the ruler to inspect the relative times. A view with gaps includes only one actual example. Missing data stays unknown.
- **Open sample** puts the example in Windows replay mode. An existing live minute continues behind it. **Use preset** opens Repeats and resets trigger choices. It cannot replace a watch with retained captures. For F03, choose the game by name before starting the watch.
- **Copy case link** and the QR encode a public address containing the language and case slug. The Markdown and portrait PNG include the current answer when one is selected. None of these exports use the user's event stream, application names, clipboard contents, entered search or pasted reports. Check which answer you are sharing. The separate replay-sharing controls still include masked event data.
- The offline HTML file can open a suggested case and return to the previous input. No server is needed to search, render or save a case. Opening a public link or scanning a QR with a browser requires a connection. The website’s optional GitHub contribution link pre-fills only the public case number. Review and submit the issue yourself if you want to publish it.

## Scenario presets

Choose a profile in **Repeats** or open the suggested one from **Summary**. Selecting a profile resets the Focus menu to quick returns and replaces the checkboxes. Editing them is allowed. A named app makes the setup custom. **Preview example** uses fictional input with the chosen triggers. It never starts monitoring. A previously running live minute continues in the background.

| Preset | Quick focus return | USB removal | Default output | Meter rise |
| --- | :---: | :---: | :---: | :---: |
| General | Yes | Yes | Yes | — |
| Game loses focus | Yes | — | — | — |
| Mystery chime | — | — | — | Yes |
| USB drops | — | Yes | — | — |
| Headset cuts out | — | Yes | Yes | — |

The [browser rehearsal](https://a842869143-source.github.io/lastblip/#en/usb) highlights matching events in **one fictional clip**. It has no named-app mode, sensor access or capture history. A count of matching events is not a prediction of the number of distinct clips retained in a full hour.

## Optional one-hour watch

Open **Repeats** and start a watch explicitly. The default selection catches quick returns, USB removals and default output changes. You can also opt in to playback meter rises. Unchecking a trigger does not turn off that sensor. All four tracks can supply context. No pin, earlier event, demo or replay is fed into a new watch.

- **Focus.** Quick returns match disjoint pairs of consecutive foreground changes with the same process IDs. The trigger is the return. Alternatively, choose a recently observed executable in the Focus menu to catch departures even without a return. The menu uses up to 24 distinct names from recent foreground events. It refreshes on opening. The selected name is kept for the watch. Switching to LastBlip itself breaks the chain.
- **Grouping.** A series groups the same trigger type and direction. Apps use the case-insensitive executable basename when available and fall back to the process key. A restarted helper can match again, and unrelated processes with the same basename can be grouped together. USB uses the model key and routing uses the output pair. A USB arrival alone cannot trigger a clip.
- **Timing.** The watcher orders up to 512 pending events and normally waits about 2.5 seconds after a trigger, allowing for two seconds of later context and some late callbacks. Late arrivals can be missed. Clips around the beginning and end of a watch can be partial. Each clip holds up to nine events, including both edges of a quick return when available. Dense intervals may omit intervening rows.
- **Counting.** A trigger within four seconds of the last matching trigger is merged into the same burst. The four-second quiet period starts again at every match. Only the first clip in a burst is kept. The display shows retained captures, not a count of every event. Changed groups are sorted by clip count and then by the latest retained clip.
- **Bounds.** Each of up to 12 groups keeps its latest eight clips. When full, the oldest singleton is evicted first, then the group with the oldest retained last clip. The UI warns about losses. Intervals cover only the remaining captures. They can reflect ordinary use, missed events or coincidental spacing.
- **End of watch.** Stop keeps clips and leaves the rolling minute live. The watch stops after one hour or on receipt of a [Windows suspend notification](https://learn.microsoft.com/en-us/windows/win32/power/pbt-apmsuspend). Clips expire one hour after stopping, including while in the tray. Clear clips to start another watch and keep the separate manual pin. The main **Clear**, **Pause & clear** and exit discard both. Time limits are enforced as the process runs and on resuming. An already opened export preview is a separate masked copy.

The interval label is descriptive. At least three whole-second gaps must fall within 10% of their rounded median, with a median of at least ten seconds. Two captures show only their distance. Three show two gaps. There is no probability estimate, forecast, blame assignment or background action. See [replay format](replay.md) and [example investigations](cases.md).

## Reading an aligned group

Compare becomes available at the second retained clip. Every row has a four-second window centered on its own trigger. A focus return uses the moment the original app comes back. A named-app departure uses the moment it leaves. The focus band spans only the two observed edges of a quick return.

The selected track contributes at most one extra event per row. The trigger and any departure required for that trigger are excluded. Among the remaining events on that track, the displayed one is closest to zero in absolute time. When distances tie the earlier timestamp wins. Events at the same timestamp retain their stored order. By default, a track with the most matching clips is shown, with preference for a different track from the trigger on ties. You can select any track.

**None seen** means no eligible event was retained. A star marks a partial clip. If a partial clip has no eligible event, its row reads **Unknown**. A visible event in a partial clip could have a closer, missing neighbor. A late callback or an unavailable sensor can also leave a gap. Counts describe these excerpts only. Events on a track can involve different apps or devices. Select **One clip** to inspect the actual rows and gaps.

**Share this clip** includes one excerpt and optional rounded gaps. [A/B review](replay.md) separately offers two chosen excerpts without gaps. The first suggested A favors a clip with a contrasting match on the selected track when both clips are complete. If both have matches, a larger difference in offset ranks higher. Remember that choosing contrasting clips introduces selection bias. The remaining clips stay local. [The public demo](https://a842869143-source.github.io/lastblip/#en/repeat) provides four independent fictional LB2 examples. It cannot infer four excerpts from one code.

**Group overview** shows all four tracks together. The nearest extra change on each track is relative to the trigger for that row. Select a time to open its event. Only the current group's timing table and caveats appear in the Markdown. A question mark means no match in a partial clip. A delayed callback that falls inside a closed clip's window marks that clip incomplete. It does not rewrite the retained events or mark unrelated windows.

## Four sources

| Track | Source | Boundaries |
| --- | --- | --- |
| Focus | [SetWinEventHook](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-setwineventhook), out of context, only EVENT_SYSTEM_FOREGROUND | Uses the event tick, foreground PID and executable basename. An inaccessible or exited process may have no name. Same-process changes are folded. Our own window breaks the chain. No window titles or keyboard hooks. |
| Sound | [Core Audio session enumeration](https://learn.microsoft.com/en-us/windows/win32/api/audiopolicy/nf-audiopolicy-iaudiosessionmanager2-getsessionenumerator), [session notifications](https://learn.microsoft.com/en-us/windows/win32/api/audiopolicy/nf-audiopolicy-iaudiosessionmanager2-registersessionnotification) and [peak readings](https://learn.microsoft.com/en-us/windows/win32/api/endpointvolume/nf-endpointvolume-iaudiometerinformation-getpeakvalue) | Polls active render sessions at a target 30 ms interval. A normalized peak at least 0.004 starts an event after at least 800 ms without another qualifying reading for that app. The first observed peak may be ongoing audio. Short or quiet sounds can be missed. |
| Output | [GetDefaultAudioEndpoint](https://learn.microsoft.com/en-us/windows/win32/api/mmdeviceapi/nf-mmdeviceapi-immdeviceenumerator-getdefaultaudioendpoint), render / multimedia | Checks roughly every 400 ms. Establishes a baseline before reporting changes. Very fast switches, per-app routes and other roles can be missed. |
| USB | [CM_Register_Notification](https://learn.microsoft.com/en-us/windows/win32/api/cfgmgr32/nf-cfgmgr32-cm_register_notification) for [GUID_DEVINTERFACE_USB_DEVICE](https://learn.microsoft.com/en-us/windows-hardware/drivers/install/guid-devinterface-usb-device) | Reports interface arrival or removal, including some resets and virtual devices. Model lookup is best effort. Devices with the same VID and PID share a label. Other interface classes and Bluetooth-only changes can be absent. |

[Multi-process sessions](https://learn.microsoft.com/en-us/windows/win32/api/audiopolicy/nf-audiopolicy-iaudiosessioncontrol2-getprocessid) get a generic shared label. System sounds are kept distinct. The meter path looks at up to 128 sessions on the default playback endpoint. Missing session support may show a partial status. A level is not proof of audibility. The app never opens an audio capture stream.

A quick return requires consecutive foreground transitions A → B and B → A within 2,000 ms. Interleaved non-focus events are allowed. Repeat counts are for the visible time window. User intent, which app requested activation, device faults and causal relationships are not inferred. Protected desktops, overlays, very short-lived windows and windows sharing a process can limit visibility. There is no compatibility guarantee for particular games or anti-cheat systems.

## Data boundaries

- The program transiently inspects a process image path to extract a basename. A USB interface string may include a serial component during model lookup. The rolling event model retains neither full path nor serial field. The current playback endpoint ID is needed to detect switches. Local device names can themselves contain identifying text.
- No screenshot, title text, clipboard monitoring, keyboard logging, microphone access, raw playback recording, telemetry, network client, startup task, service, device modification or automatic activity file is part of the desktop app. [RegisterHotKey](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-registerhotkey) listens for one chord while watching.
- Export builds a new [bounded code](replay.md), parses it and draws the card from that parsed code. It does not capture the window. Copying or saving is explicit. Check the preview. Event patterns can still reveal context.
- Clearing releases application references. It is not secure erasure. OS-managed memory, crash reports, clipboard history, copies saved elsewhere and files the user exported are outside the buffer.
- Single-clip sharing can exclude entire tracks, keeping the selected track. A reduced code is marked partial. A/B includes all available tracks from both clips. [File formats and limits](replay.md) cover interactive HTML, Markdown and plain text. A saved HTML replay carries its code, even after clearing the visible input. Treat the file as a copy of your data.
- The HTML reader parses locally, does not fetch data and uses no app storage. Its GitHub link opens the project only if clicked. Your browser or extensions may have their own behavior.

[Source](../src) · [Validation](../CONTRIBUTING.md) · [Home](../README.md)
