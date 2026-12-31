# LastBlip replay codes

A code is one small line of ASCII. Paste it into **Open reports** or the [standalone reader](../web/LastBlip-Replay.html). A full text report also works if the last non-empty line is the code. No network lookup is involved.

```text
LB1DN4/-1320K-A/-960OAB/-740P-S/-420FAB/0FBA
```

The example is fictional. It contains a USB removal, an output change, a system sounds meter rise and a 420 ms focus trip. Event 4, counting from zero, is the selected return.

Starting in 0.5, Windows and the single-file reader independently summarize parsed events. A code carries neither human commentary nor a machine diagnosis. For ordinary text reports, the reader uses the final code line. A summary can change when you select a different event or when the masked clip has less context than the original minute. An LB2 header cannot establish which other tracks changed in the omitted clips.

## Files and previews

The interchange format is still LB1, LB2 or LB3. Windows **Save replay** and browser **Save replay** both offer the first two text formats below. Only the Windows app builds a prefilled interactive page.

| Format | What is saved | How to open |
| --- | --- | --- |
| .txt | One code | Drop into **Open reports** or the project's offline reader. |
| .md | Regenerated report with a code on the final line | Read as text, or import like .txt. |
| .html | The standalone reader with a validated ASCII code and a language flag | Open a trusted copy in a browser. It can run scripts. The text importer rejects HTML. |

An imported file must be UTF-8, with or without a byte order mark. Each file is limited to 8,192 bytes and 2,048 UTF-16 code units after decoding. NULs and ambiguous code lines are rejected. A matching pair of single-clip files opens as A/B. Windows expects local files. The desktop reader ignores any prose before the accepted code when building a new export. [Implementation](../src/Core/ReplayFiles.cs) · [Round-trip checks](../tests/handoff.cjs)

To review a report without starting observation, use `LastBlip.exe --reader` or drop a report onto the executable. Existing sessions are independent. The desktop app never needs to open an HTML report. For an unfamiliar sender, request a text file and use your own copy of the reader. Opening a saved interactive HTML replay restores the embedded report even after you cleared an earlier view. Anyone who gets the file can extract its code.

**Single-clip sharing** retains the selected track. Removing another track discards all of its rows before generating the code, assigns aliases again and sets the existing partial flag. A whole track is removed at once to avoid inventing a round trip by deleting a focus transition. You can remove LB2 gaps independently. Ordinary timeline filters do not have this effect. A/B exports have their own preview and keep both sets of available tracks.

**Group overview** is a separate Markdown table of nearest offsets. It cannot be opened as a replay and contains no code, aliases, wall clock or gaps. A table can still reveal a timing pattern.

**Measure interval** exports a separate Markdown summary or PNG. The duration, order, event categories and counts cannot reconstruct the original excerpt. These exports carry no code and cannot be imported.

## Comparing several reports

Windows and the offline reader in 0.9 accept two to eight individual .md or .txt reports in one operation. Alternatively, paste one complete LB1 or LB2 code per line. Each file must represent one clip. A single LB3 report remains a pair and cannot be nested in a set. All clips need the same demo flag and inferred trigger. A focus return takes precedence over a departure. USB arrivals and unmatched anchors cannot be used for a comparison.

Two inputs open a pair. Three or more produce a [table](images/reports-en.png) in input order. Each row uses its own trigger at zero and independent aliases. Matching letters across clips do not establish identity. Capture gaps are dropped. Exact repeated clips stay visible. A dash means no extra event was seen on a complete clip. A question mark means incomplete evidence. The reader cannot verify the source or infer which reports belong together.

Select a cell to put that row in B and compare it with a suggested A on the chosen track. Only those two clips enter an exported LB3. Copy the table as Markdown to share offsets without replay codes. Import errors identify the input position without disclosing local paths. An invalid batch does not open a partial result.

## LB3 · Two independently masked clips

```text
LB3RO:LB1DN1/-340FAB/0FBA/460OAB:LB1DN1/-420FAB/0FBA
```

In [this example](https://a842869143-source.github.io/lastblip/#en/repeat/460/4/pair/3/output/a), A and B both return to the foreground. The time away is 340 ms in A and 420 ms in B. Only A contains a change in the default audio output, 460 ms after the return.

Windows 0.6 and the accompanying offline reader accept `LB3<anchor><track>:<A>:<B>`. The code contains exactly two complete LB1 strings. Both must carry the same demo or real flag. Each clip has a separate alias map, its own zero and its own completeness flag. The two codes can be identical. The grammar contains no device IDs, group labels or computer names. Readers cannot verify the data or prove a relationship between the clips.

| Letter | Anchor at zero |
| --- | --- |
| R | Return edge of two consecutive matching focus transitions within 2 seconds |
| D | Focus departure from an identified app, whether or not it returns |
| P | Playback level rise |
| O | Default output change |
| K | USB disconnect |

The track letter selects focus (`F`), sound (`S`), output (`O`) or USB (`U`). It sets the initial highlight. Each LB1 can contain events from **all four tracks**. Both inner codes must match the stated anchor. Nesting, extra fields, names, clocks and gaps have no representation. The longest legal line is under 200 characters.

1. Exclude the two centers. For R also exclude the corresponding departure in each clip. A D clip can still have a return event.
2. Take the closest retained extra event per track on each side. Ties use the earlier row. A missing match in a partial clip is unknown. An observed event in a partial clip could have a closer omitted neighbor.
3. Compare the offsets relative to each anchor. The reported difference is B minus A. Comparing duration away is a separate calculation. Neither calculation uses elapsed time between captures.

**Two older codes.** Paste two LB1 or LB2 lines together to compare the selected events. The reader strips both gap headers, infers the two anchor types and rejects a mismatch, unsupported anchor or mixed demo flags. On focus clips a matching return takes precedence over a departure. A clip alone cannot recover the original watch settings. A two-line paste whose first line begins with `LB` must validate both lines. For a Markdown report the reader uses only its final code line.

**Review and sharing.** A/B review freezes a masked snapshot of the available choices when it opens. Only the two selected clips go into the preview. Closing the window discards the snapshot. A PNG shows the chart and event rows. A Markdown report carries a timing table, a fixed link to the official release page and the LB3 code on its last line. The link contains no event data. Code and event order can be sensitive even without names. Check them before posting.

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

The Windows implementation is in [Slice.cs](../src/Core/Slice.cs), [ClipPair.cs](../src/Core/ClipPair.cs) and [Spacing.cs](../src/Core/Spacing.cs). The [browser reader](../web/LastBlip-Replay.html) is self-contained. [Cross-runtime tests](../tests/reader.cjs) compare 300 generated LB1 clips, 400 LB2 series and 64 LB3 pairs. They also check 3,200 combinations of legacy codes, including full bilingual reports for compatible pairs.
