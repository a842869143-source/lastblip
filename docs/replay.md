# LastBlip replay format 1

A code is one small line of ASCII. Paste it into **Read code** or the [standalone reader](../web/LastBlip-Replay.html). A full text report also works if the last non-empty line is the code. No network lookup is involved.

```text
LB1DN4/-1320K-A/-960OAB/-740P-S/-420FAB/0FBA
```

The example is fictional. It contains a USB removal, an output change, a system sounds meter rise and a 420 ms focus trip. Event 4, counting from zero, is the selected return.

## Header and entries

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
- The writer starts at the selected mark and expands toward the nearer adjacent event, preferring earlier rows on ties. The result is contiguous and centered on the selected event in time, even if the list is very busy. Truncation of the source buffer or the nine-row excerpt sets T. A still-running observation window may have no later events yet.
- Readers limit a line to 256 characters and a pasted report to 2,048. Codes are editable. A flag, an event sequence or an alias does not authenticate the report.

The Windows writer and reader are in [Slice.cs](../src/Core/Slice.cs). The [browser reader](../web/LastBlip-Replay.html) is self-contained. [Cross-runtime tests](../tests/reader.cjs) exercise 300 generated excerpts using both implementations.
