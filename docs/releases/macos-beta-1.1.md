# Trackvite for macOS · Beta 1.1

**macOS 14+ · Apple Silicon (M-series) · SwiftUI · English interface**

Native focus tasks, Screen Time and daily app/site restrictions for macOS.

[Download macOS ZIP](https://github.com/xsezeska-boop/Trackvite/releases/download/v1.1.0-beta.1/Trackvite-Beta-1.1-macOS-arm64.zip) · [SHA256 checksums](https://github.com/xsezeska-boop/Trackvite/releases/download/v1.1.0-beta.1/SHA256SUMS.txt) · [macOS guide](https://github.com/xsezeska-boop/Trackvite/blob/main/docs/MACOS.md)

Looking for Windows? [Get Windows Alpha 0.1](https://github.com/xsezeska-boop/Trackvite/releases/tag/windows-v0.1.0-alpha.1).

### Package and requirements

- `Trackvite-Beta-1.1-macOS-arm64.zip`: ready-to-run app, installation instructions, license, required notice and corresponding source reference. No Xcode needed to use the packaged app.
- `SHA256SUMS.txt`: SHA-256 checksum for the ZIP.
- Requires **macOS 14+ on Apple Silicon (M-series)**. This is not an Intel/universal build.

### What's new

- Block apps and websites immediately, without a one-minute allowance.
- Discover browser handlers automatically; label embedded browsers such as ChatGPT.
- Save tasks, schedules, limits, preferences and usage in a bounded local JSON file, without a backend or database.
- Require Accessibility, Screen Recording and browser access before tracking or actual task activation.
- Add actionable in-app notifications and clear feedback when Start cannot proceed.

### Installation and beta limitations
Extract the ZIP and move Trackvite.app into Applications before granting permissions. Follow INSTALL.txt. Allow Accessibility and Screen Recording, then open a supported browser and authorize Automation using Connect.

**This testing build is ad-hoc signed and has no Developer ID signature or Apple notarization. macOS may block launch under its default security settings. Signing/notarization for a polished public distribution remains pending.** Permission grants can become stale after replacing an ad-hoc build.

Website blocking is reactive and requires compatible browser scripting; it is not a network filter. Saved summaries remain local. Website icons may make HTTPS requests; see README for privacy details.

### License and contributions
**PolyForm Noncommercial License 1.0.0** (`PolyForm-Noncommercial-1.0.0`). Noncommercial use, modification and redistribution are permitted under its terms. Commercial use is not granted. This is source-available software, not an OSI-approved open-source project. See LICENSE, NOTICE and CONTRIBUTING.md.

### Validation
[macOS source regression checks](https://github.com/xsezeska-boop/Trackvite/tree/main/Tests) cover task activation, permission gates, persistence, notifications, browser discovery and restrictions. ZIP integrity and code signature after extraction were verified. Every browser and end-user macOS permission flow has not been tested end-to-end.

Corresponding source: https://github.com/xsezeska-boop/Trackvite/tree/b404a53c3104a021e6adbdd74501ef19a85f2ac0
