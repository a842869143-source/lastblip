# What LastBlip observes

## Scope and time

The desktop app starts observing when opened normally. Launch with `--demo` for a fictional timeline with all sensors off. Opening a demo or a received code from a running session leaves the live buffer running in the background. The toolbar indicates that state. **Pause & clear** tears down observation and discards the local pin, preview and live records.

A session holds at most 512 live changes over 60 seconds, plus one intentionally pinned snapshot. It uses [system uptime](https://learn.microsoft.com/en-us/windows/win32/api/sysinfoapi/nf-sysinfoapi-gettickcount64) rather than the wall clock. A button or hotkey pin captures events delivered so far. Selecting a live row pins the view as displayed. The main display refreshes about every third of a second. Delayed events and changes after the pin can be absent. Re-pin to include later observations.

The ±2 s window is a limit on which observed rows are included. It does not guarantee two full seconds of observation on either side. Timestamps are shown in milliseconds for comparison. Windows clock resolution, polling, scheduling and driver delays make them approximate. The two events closest in time need not be causally related.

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
