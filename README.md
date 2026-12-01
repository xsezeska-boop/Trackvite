<p align="center">
  <img src="Resources/AppIcon.png" width="112" alt="Trackvite icon">
</p>

<h1 align="center">Trackvite</h1>
<p align="center">Make room for focus. See where your time goes.</p>
<p align="center">
  <a href="https://github.com/xsezeska-boop/Trackvite/releases/tag/v1.1.0-beta.1"><img src="https://img.shields.io/badge/macOS-Beta_1.1-7C83FD" alt="macOS Beta 1.1"></a>
  <a href="https://github.com/xsezeska-boop/Trackvite/releases/tag/windows-v0.1.0-alpha.1"><img src="https://img.shields.io/badge/Windows-Alpha_0.1-F2B86B" alt="Windows Alpha 0.1"></a>
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-PolyForm_Noncommercial-8BBDA5" alt="PolyForm Noncommercial license"></a>
</p>
<p align="center">
  <a href="#downloads">Downloads</a> · <a href="#macos">macOS</a> · <a href="#windows">Windows</a> · <a href="#compare-the-platforms">Compare platforms</a> · <a href="#privacy">Privacy</a> · <a href="#build-from-source">Build from source</a>
</p>

Trackvite is a native desktop focus and screen-time app. Plan a task, choose your work apps, reduce distractions and review your activity. There are two separate native clients: **SwiftUI for macOS** and **WPF for Windows**, both with an English interface and local data storage.

## Downloads

Choose your operating system and processor. These are early testing releases; the Windows alpha has fewer features than the macOS beta.

| Platform | Requirements | Download | Release notes | SHA256 |
| --- | --- | --- | --- | --- |
| **macOS · Beta 1.1** | macOS 14+, Apple Silicon (M-series) | [Download macOS ZIP](https://github.com/xsezeska-boop/Trackvite/releases/download/v1.1.0-beta.1/Trackvite-Beta-1.1-macOS-arm64.zip) | [macOS release](https://github.com/xsezeska-boop/Trackvite/releases/tag/v1.1.0-beta.1) | [Checksums](https://github.com/xsezeska-boop/Trackvite/releases/download/v1.1.0-beta.1/SHA256SUMS.txt) |
| **Windows · Alpha 0.1** | Windows 11, Intel / AMD x64 | [Download Windows x64 ZIP](https://github.com/xsezeska-boop/Trackvite/releases/download/windows-v0.1.0-alpha.1/Trackvite-Alpha-0.1-Windows-win-x64.zip) | [Windows release](https://github.com/xsezeska-boop/Trackvite/releases/tag/windows-v0.1.0-alpha.1) | [Checksum](https://github.com/xsezeska-boop/Trackvite/releases/download/windows-v0.1.0-alpha.1/Trackvite-Alpha-0.1-Windows-win-x64.zip.sha256) |
| **Windows · Alpha 0.1** | Windows 11, ARM64 | [Download Windows ARM64 ZIP](https://github.com/xsezeska-boop/Trackvite/releases/download/windows-v0.1.0-alpha.1/Trackvite-Alpha-0.1-Windows-win-arm64.zip) | [Windows release](https://github.com/xsezeska-boop/Trackvite/releases/tag/windows-v0.1.0-alpha.1) | [Checksum](https://github.com/xsezeska-boop/Trackvite/releases/download/windows-v0.1.0-alpha.1/Trackvite-Alpha-0.1-Windows-win-arm64.zip.sha256) |

**macOS:** the download is ad-hoc signed, without Developer ID or notarization; macOS may block launch. No Intel/universal package is provided. **Windows:** the portable app is unsigned; SmartScreen may warn. The .NET runtime is included, and administrator access is not required. Extract the complete ZIP and read its `INSTALL.txt` before launching.

## macOS

**Beta 1.1 · macOS 14+ · Apple Silicon download · SwiftUI**

Focus tasks, app and website activity, daily app/site limits and optional on-device screen-text recognition.

<p align="center">
  <a href="docs/screenshots/tasks.png"><img src="docs/screenshots/tasks.png" width="100%" alt="Trackvite for macOS showing a focus task, app usage and a website restriction notification"></a>
  <br><sub>macOS · Focus tasks and live app statistics.</sub>
</p>

<table>
  <tr>
    <td width="50%"><a href="docs/screenshots/screen-time.png"><img src="docs/screenshots/screen-time.png" width="100%" alt="macOS Screen Time with app and website usage"></a></td>
    <td width="50%"><a href="docs/screenshots/restrictions.png"><img src="docs/screenshots/restrictions.png" width="100%" alt="macOS app and website restrictions"></a></td>
  </tr>
</table>

- Create tasks with durations, work apps, attached files/folders, scheduled starts and daily repeats.
- Review cumulative task statistics and independent Screen Time totals, including active browser websites.
- Set daily app and website allowances, or block immediately while tracking is on.
- Discover browsers automatically and use compatible browser scripting to close verified blocked active tabs.
- Save tasks, rules, preferences and activity locally in a versioned JSON snapshot.

**Get started:** extract the app, move `Trackvite.app` to Applications, then grant Accessibility, Screen Recording and Automation for a supported browser in Settings. All three access categories are required for tracking. Create a task or start Screen Time.

Website restrictions are reactive and depend on browser compatibility. Restricted apps display a focus screen; they are not terminated. Signing and permission grants need care when replacing builds.

[macOS installation, permissions, privacy and build guide](docs/MACOS.md) · [Beta 1.1 release notes](https://github.com/xsezeska-boop/Trackvite/releases/tag/v1.1.0-beta.1)

## Windows

**Alpha 0.1 · Windows 11 · x64 / ARM64 · WPF / .NET 10**

A separate native Windows client with focus tasks, app activity, daily app allowances and system tray controls.

<p align="center">
  <a href="docs/screenshots/windows-screen-time.png"><img src="docs/screenshots/windows-screen-time.png" width="100%" alt="Trackvite for Windows showing a focus timer and foreground app statistics"></a>
  <br><sub>Windows · App activity and focus timer, rendered on a Windows runner with synthetic test data.</sub>
</p>

- Create focus tasks with work apps, distractions, durations and daily schedules.
- Track foreground apps; exclude idle time after 60 seconds, lock, sleep and closed periods.
- Set daily app allowances or immediate focus reminders. Apps are never terminated.
- Keep controls in the system tray, pause everything or exit explicitly.
- Save locally with atomic replacement, a previous-save backup and damaged-data protection.

**Get started:** choose x64 for Intel/AMD or ARM64 for an ARM PC, extract the entire ZIP and run `Trackvite.exe`. Create a task and select **Start now**, or use **Resume schedules**. **Start tracking** enables general Screen Time and daily limits. Tracking is off after every launch. Closing the window keeps the app in the tray by default; use the tray menu to exit.

Website activity/rules, OCR, attachments, an installer and macOS data import are not implemented. App restrictions are dismissible reminders. Schedules run only while the app is open and tasks are armed; overlapping tasks run one at a time.

**Validation:** both release packages passed 32 core checks plus packaged startup, theme, form interaction, page rendering, persistence and pause checks on native Windows x64 and ARM64 runners. Downloaded ZIPs were verified for integrity, SHA256 and EXE architecture. Physical-PC interaction, tray clicks, lock/sleep and multiple displays still need manual testing.

[Windows installation and troubleshooting](windows/INSTALL.txt) · [Windows build and checks](windows/README.md) · [Alpha 0.1 release notes](https://github.com/xsezeska-boop/Trackvite/releases/tag/windows-v0.1.0-alpha.1) · [Release validation run](https://github.com/xsezeska-boop/Trackvite/actions/runs/46649522205)

## Compare the platforms

| Capability | macOS Beta 1.1 | Windows Alpha 0.1 |
| --- | --- | --- |
| Focus tasks, work apps and daily schedules | Available | Available |
| Foreground app statistics and idle handling | Available | Available |
| Daily app allowances | Focus/limit screen | Dismissible focus reminder |
| Website activity and daily website limits | Available; browser-dependent | Not implemented |
| Blocked active browser tab closing | Compatible Safari/Chrome scripting | Not implemented |
| Optional on-device screen-text recognition | Available; permissions required | Not implemented |
| Files and folders attached to tasks | Available | Not implemented |
| Local persistence | Versioned JSON | Versioned JSON with previous-save backup |
| Packaged architectures | Apple Silicon | x64 and ARM64 |
| Accounts or cloud sync | None | None |

Both clients are voluntary focus tools. They are not tamper-proof parental controls or network filters. Data is not synced or imported between platforms.

## Privacy

No accounts, analytics backend or cloud sync. Neither client records keystroke contents or saves screenshots during normal use. Saved data is **not encrypted by Trackvite**.

| | macOS | Windows |
| --- | --- | --- |
| Local data | `~/Library/Application Support/Trackvite/state.json` | `%LOCALAPPDATA%\Trackvite\state.json` |
| Saved activity | App/window titles and sanitized website addresses may be included | Executable names and durations; no window titles or URLs |
| Network access | Missing website icons can trigger HTTPS requests, including to external icon hosts | No app network requests |
| Save timing | About every 30 seconds, on normal exit or sleep | Every 15 seconds, on changes, lock, suspend and exit |

A crash can lose the last unsaved interval. Damaged, oversized or unsupported saved files are preserved. See the [macOS privacy details](docs/MACOS.md#privacy-and-network-access) and [Windows data instructions](windows/INSTALL.txt) before sharing logs or backups.

## Build from source

### macOS · Xcode Command Line Tools or Xcode

```sh
bash scripts/build.sh
open dist/Trackvite.app
```

See the [macOS guide](docs/MACOS.md) for signing, permission identity and Swift checks.

### Windows · .NET 10 SDK

```powershell
./scripts/build-windows.ps1 -Runtime win-x64
# On an ARM64 Windows PC:
./scripts/build-windows.ps1 -Runtime win-arm64
```

See the [Windows guide](windows/README.md) for core checks and packaged UI checks. The [Windows Alpha workflow](https://github.com/xsezeska-boop/Trackvite/actions/workflows/windows.yml) builds and tests both architectures; release tags publish only after both succeed.

## Feedback and contributions

[Report an issue](https://github.com/xsezeska-boop/Trackvite/issues) with your **operating system, OS version, processor architecture, app version**, steps to reproduce and expected behavior. For macOS browser or permission problems, also include the browser and affected permission category. Remove private task titles, app/window titles, website addresses and screen contents from screenshots and logs. Do not post `state.json` publicly.

Contributions are welcome; see [CONTRIBUTING.md](CONTRIBUTING.md). The macOS source is in `Sources/Tracker`; the Windows source is in `windows/`.

## License

Trackvite is **source-available for noncommercial use** under [PolyForm Noncommercial 1.0.0](LICENSE), SPDX `PolyForm-Noncommercial-1.0.0`. Noncommercial use, modification and redistribution are permitted under its terms. Commercial use is not granted. Keep [LICENSE](LICENSE) and [NOTICE](NOTICE) with redistributed copies. This is not an OSI-approved open-source license.
