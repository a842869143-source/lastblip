# Security and privacy reports

For sensitive reports, use [GitHub private vulnerability reporting](https://github.com/a842869143-source/lastblip/security/advisories/new) if available. If that form is unavailable, open a minimal issue asking for a private reporting channel. Keep private details out of the public issue.

Please include the affected release, a minimal synthetic example, the expected result and the observed impact. A screenshot of the live window may contain application or device names. Check the [data boundaries](docs/observations.md) before sharing.

Published EXEs are unsigned. Download from this repository's releases or build from source. SHA-256 comparisons check that the file matches the published bytes. A checksum alone cannot vouch for a publisher. Never run a helper's unknown EXE just to read a report. For a report from someone you do not know, ask for .txt or .md. Import it with your own copy of the [standalone reader](https://github.com/a842869143-source/lastblip/releases/latest/download/LastBlip-Replay.html) or the Windows app. HTML files can run scripts. Open only HTML you trust.

A measurement card or Markdown table omits names and codes. The timing and event categories may still identify a situation. The in-memory clip shelf can include nearby events hidden by filters. Use the preview and check what you intend to send.

A saved interactive replay embeds its code. Clearing the visible view leaves the underlying file intact. Even a masked code or table can expose a recognizable timing pattern. Keep sensitive reports out of public issues. Use a synthetic example when reporting a parser, rendering or privacy problem.
