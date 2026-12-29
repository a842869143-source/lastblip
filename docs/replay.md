# LastBlip replay codes

A code is one small line of ASCII. Paste it into **Read code** or the [standalone reader](../web/LastBlip-Replay.html). A full text report also works if the last non-empty line is the code. No network lookup is involved.

```text
LB1DN4/-1320K-A/-960OAB/-740P-S/-420FAB/0FBA
```

The example is fictional. It contains a USB removal, an output change, a system sounds meter rise and a 420 ms focus trip. Event 4, counting from zero, is the selected return.

Starting in 0.5, Windows and the single-file reader independently summarize parsed events. A code carries neither human commentary nor a machine diagnosis. The reader ignores all lines above the final code. A summary can change when you select a different event or when the masked clip has less context than the original minute. An LB2 header cannot establish which other tracks changed in the omitted clips.

## LB2 · One clip with optional gaps

```text
LB23:600.599.601:LB1DN1/-420FAB/0FBA
```

This example describes four captures, roughly ten minutes apart. Only the fourth clip is included. App B was in front for 420 ms. The 0 ms event, the return to App A, anchors the gaps.

An LB2 line is `LB2`, a zero-based capture index, a colon, one to seven dot-separated integer gaps in seconds, another colon and one complete LB1 line. Index 3 selects the fourth of four retained captures. The inner LB1 index still selects the event at zero inside that one clip. There is no nesting.

- Gaps run from the oldest capture to the newest. Each is between 4 and 3,600 seconds and uses ASCII digits without leading zeros. The capture index ranges from zero to the number of gaps. Counts include only retained clips.
- The writer rounds each positive gap to the nearest whole second with halves rounded up. The source span is at most 3,600 seconds. The reader allows a rounded sum up to 3,600 plus half the gap count rounded down.
- The reader rounds the median of those whole-second gaps to the nearest second, with halves rounded up. It describes similar spacing only with three or more gaps, a median of at least ten seconds and every gap within 10% of that median. A single outlier suppresses this label. Observed gaps cannot prove that an event is periodic.
- Sharing a different event from the received clip drops the gaps. Clearing **Include gaps** also produces LB1, which works with v0.1. No name of the watched app, content from the other clips, wall-clock time, device identifier or tracking key is added.

The offline reader can calculate offsets relative to a selected row. This changes only the list. Its chart, the stored timestamps and the gaps keep the original zero. Two events at the opposite ends of the excerpt can be 4,000 ms apart. A comparison of multiple clips requires the actual excerpts. Gaps contain no other event details.

## LB1 · Header and entries

The header is `LB1`, followed by `D` for demo or `R` for a regular report, `T` for trimmed or `N` for no known truncation, and a single zero-based index. One to nine entries follow, separated by `/`. Each entry contains a signed decimal offset in milliseconds, one type letter and exactly two subject slots.

| Type | Meaning | First slot | Second slot |
| --- | --- | --- | --- |
| F | Foreground change | Previous app or `-` | Next app |
| P | Meter rose | `-` | App, `S` for system sounds or `X` for a shared session |
| O | Default multimedia output | Previous output or `-` | Next output or `-` |
| J | USB interface arrived | `-` | USB model |
| K | USB interface left | `-` | USB model |

- Aliases A through R are assigned in encounter order, separately for apps, outputs and USB models. Focus and sound use the same app namespace. USB A and Output A do not imply the same hardware. Each new excerpt gets its own aliases.
- Slots cannot be identical. A dash means no subject in that position. Codes carry no executable names, text fields, IDs, absolute times, instructions or links.
- Offsets are nondecreasing integers from −2000 through 2000. The indexed row must be at zero. Multiple events can have the same timestamp. Positive offsets have no plus sign. There are no leading zeroes or negative zero.
- The writer starts at the selected mark and expands toward the nearer adjacent event, preferring earlier rows on ties. The result is contiguous within the source frame. A watch clip may already be shortened to retain both edges of a quick return. Truncation of the source buffer or the nine-row excerpt sets T, as can a watch boundary. A still-running observation window may have no later events yet.
- Readers limit a line to 256 characters and a pasted report to 2,048. Codes are editable. A flag, an event sequence or an alias does not authenticate the report.

The Windows implementation is in [Slice.cs](../src/Core/Slice.cs) and [Spacing.cs](../src/Core/Spacing.cs). The [browser reader](../web/LastBlip-Replay.html) is self-contained. [Cross-runtime tests](../tests/reader.cjs) compare 300 generated LB1 clips and 400 LB2 series.
