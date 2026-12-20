# What LastBlip observes

## Scope and time

The desktop app starts observing when opened normally. Launch with `--demo` for a fictional timeline with all sensors off. Opening a demo or a received code from a running session leaves the live buffer running in the background. The toolbar indicates that state. **Pause & clear** tears down observation and discards the local pin, preview and live records.

The live view holds at most 512 changes over 60 seconds, plus one intentionally pinned snapshot. All tracks use [system uptime](https://learn.microsoft.com/en-us/windows/win32/api/sysinfoapi/nf-sysinfoapi-gettickcount64). A button or hotkey pin captures events delivered so far. Selecting a live row pins the view as displayed. The main display refreshes about every third of a second. Delayed events and changes after the pin can be absent. Re-pin to include later observations.

The ±2 s window is a limit on which observed rows are included. It does not guarantee two full seconds of observation on either side. Timestamps are shown in milliseconds for comparison. Windows clock resolution, polling, scheduling and driver delays make them approximate. The two events closest in time need not be causally related.

## Optional one-hour watch

Open **Repeats** and start a watch explicitly. The default selection catches quick returns, USB removals and default output changes. You can also opt in to playback meter rises. Unchecking a trigger does not turn off that sensor. All four tracks can supply context. No pin, earlier event, demo or replay is fed into a new watch.

- **Focus.** Quick returns match disjoint pairs of consecutive foreground changes with the same process IDs. The trigger is the return. Alternatively, choose a recently observed executable in the Focus menu to catch departures even without a return. The menu uses up to 24 distinct names from recent foreground events. It refreshes on opening. The selected name is kept for the watch. Switching to LastBlip itself breaks the chain.
- **Grouping.** A series groups the same trigger type and direction. Apps use the case-insensitive executable basename when available and fall back to the process key. A restarted helper can match again, and unrelated processes with the same basename can be grouped together. USB uses the model key and routing uses the output pair. A USB arrival alone cannot trigger a clip.
- **Timing.** The watcher orders up to 512 pending events and normally waits about 2.5 seconds after a trigger, allowing for two seconds of later context and some late callbacks. Late arrivals can be missed. Clips around the beginning and end of a watch can be partial. Each clip holds up to nine events, including both edges of a quick return when available. Dense intervals may omit intervening rows.
- **Counting.** A trigger within four seconds of the last matching trigger is merged into the same burst. The four-second quiet period starts again at every match. Only the first clip in a burst is kept. The display shows retained captures, not a count of every event. Changed groups are sorted by clip count and then by the latest retained clip.
- **Bounds.** Each of up to 12 groups keeps its latest eight clips. When full, the oldest singleton is evicted first, then the group with the oldest retained last clip. The UI warns about losses. Intervals cover only the remaining captures. They can reflect ordinary use, missed events or coincidental spacing.
- **End of watch.** Stop keeps clips and leaves the rolling minute live. The watch stops after one hour or on receipt of a [Windows suspend notification](https://learn.microsoft.com/en-us/windows/win32/power/pbt-apmsuspend). Clips expire one hour after stopping, including while in the tray. Clear clips to start another watch and keep the separate manual pin. The main **Clear**, **Pause & clear** and exit discard both. Time limits are enforced as the process runs and on resuming. An already opened export preview is a separate masked copy.

The interval label is descriptive. At least three whole-second gaps must fall within 10% of their rounded median, with a median of at least ten seconds. Two captures show only their distance. Three show two gaps. There is no probability estimate, forecast, blame assignment or background action. See [replay format](replay.md) and [example investigations](cases.md).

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
- The HTML reader parses locally, does not fetch data and uses no app storage. Its GitHub link opens the project only if clicked. Your browser or extensions may have their own behavior.

[Source](../src) · [Validation](../CONTRIBUTING.md) · [Home](../README.md)
