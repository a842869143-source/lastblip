# What interrupted you?

[简体中文](cases.zh-CN.md) &nbsp;·&nbsp; [Download the offline reader](https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-Replay.html) &nbsp;·&nbsp; [Back to LastBlip](../README.md)

These are **public reports from Windows users** paired with **fictional LastBlip examples**. The posts describe the original symptoms. The examples illustrate what you could look for on your own PC. None of the authors supplied telemetry or endorsed LastBlip.

Open **Summary** to see an observation and a check you can try. Use **Evidence** to verify the relative times. **View preset** opens a form and leaves the decision to start the watch to you.

## A window flashes every ten minutes

A [Windows Help user](https://www.reddit.com/r/WindowsHelp/comments/pqp3rf/conhost_takes_window_focus/) saw a console flash too quickly to read. Another [Windows user](https://www.reddit.com/r/techsupport/comments/vbe8tv/windows_11_active_window_losing_focus_periodically/) described very short losses with inconsistent spacing.

**Try the example.** [Compare four fictional clips in your browser](https://a842869143-source.github.io/lastblip/#en/repeat). For the offline reader, paste this code.

```text
LB23:600.599.601:LB1DN1/-420FAB/0FBA
```

In the online demo, [clip 3](https://a842869143-source.github.io/lastblip/#en/repeat/460/3) has an output change 460 ms after the focus return. The fourth clip has none. The demo supplies four separate excerpts so you can compare them.

The gaps in this code are close to ten minutes. The shared clip shows App A → App B → App A in 420 ms. You have one excerpt and three intervals. The names and contents of the other three clips remain on the original PC.

**Check next.** Open **Repeats → Game loses focus**, then start the watch. Keep your usual app in front and avoid switching manually around the expected time. Use Ctrl+F on the timeline to find both ends of a switch by app name. In **Compare**, pick a track and look for a clip that breaks the pattern. Recurring helper names or scheduled activity are leads. A generic host process alone doesn't tell you which task ran.

**Check for a counterexample.** [Compare the third and fourth clips](https://a842869143-source.github.io/lastblip/#en/repeat/460/4/pair/3/output/a). The output change is 460 ms after the return in A. It is absent from B. A single nearby output change does not explain all four interruptions. Try this pair in the offline reader.

```text
LB3RO:LB1DN1/-340FAB/0FBA/460OAB:LB1DN1/-420FAB/0FBA
```

## A game stays minimized

A [Microsoft Q&A report](https://learn.microsoft.com/en-us/answers/questions/2814846/windows-10-losing-focus-periodically) describes a game returning to the desktop. The player needed the taskbar to get back.

**Why the default can miss it.** The normal trigger waits for a quick return. A one-way departure never completes that pair.

**Check next.** Open LastBlip normally. Switch to the game and back. In Repeats, choose **Game loses focus**, open the **Focus** menu, pick [**Any switch away from** the game](images/target-en.png) and start the watch. Hide LastBlip, return to the game and see which process came forward. If the game isn't listed, try the manual hotkey. Protected windows and changes inside one process can be invisible.

## The headset cuts out and audio moves to the speakers

In the offline reader, select the USB removal, then **Measure from selection**. The output change reads **+360 ms**. The plot keeps its original reference so you can still see what the sender selected.

One [Microsoft Q&A user](https://learn.microsoft.com/en-us/answers/questions/4250590/stop-windows-11-from-switching-to-usb-audio-when-p) reported that connecting a USB audio device changed the default output. In a [different case](https://www.reddit.com/r/techsupport/comments/i9ihkz/my_pc_mysteriously_makes_the_doodee_usb/), USBLogView helped the poster identify an unrelated joystick controller behind a disconnect sound.

**Try the example.** [Jump to the output switch at +360 ms](https://a842869143-source.github.io/lastblip/#en/usb/360) or paste this code into the offline reader.

```text
LB22:692.503:LB1DN0/0K-A/360OAB/1450J-A
```

In [this synthetic clip](images/disconnect-en.png), a USB interface disappears, the default output changes 360 ms later and a matching model reappears after 1.45 seconds. USB A and Output A use separate label sets.

**Check next.** Try [**Headset cuts out**](images/preset-headset-en.png) to catch either a USB removal or an output switch. Compare with **USB drops** for removals alone. Check the [app volume and output in Windows](https://support.microsoft.com/en-us/windows/hardware/audio/fix-app-audio-not-working-while-system-sounds-work-in-windows). Compare several clips. Does the route change every time? If it doesn't, keep that observation. The sound could come from a different device. Avoid unplugging storage devices during transfers.

## A chime has no visible notification

One [poster](https://www.reddit.com/r/techsupport/comments/n15hsv) heard a sound at roughly five-minute intervals. In a [separate report](https://www.reddit.com/r/techsupport/comments/1vpaq4o/mysterious_notification_sound_on_windows/) the user traced a chime to Steam.

**Try the example.** [Inspect the playback meter](https://a842869143-source.github.io/lastblip/#en/sound) or paste this code into the offline reader.

```text
LB23:38.82.144:LB1DN0/0P-A
```

The gaps vary from 38 to 144 seconds. Four captures alone don't establish a period.

**Check next.** Choose **Mystery chime** to enable **Playback level rises**. Check the named session in Volume mixer. If appropriate, temporarily mute one candidate inside its own settings, repeat the task and restore the setting. Record whether you still hear the sound. A meter may still move while muted. A missed peak or a stream on another output can leave this track empty.

---

[Contribute a case](https://github.com/a842869143-source/lastblip/issues/new?template=case.yml) with one observation and one follow-up check. Include a replay only after reviewing the relative timing. Please omit personal information and unmasked screenshots.
