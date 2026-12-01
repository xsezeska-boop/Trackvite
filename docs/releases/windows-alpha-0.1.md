# Trackvite for Windows · Alpha 0.1

**Windows 11 · x64 / ARM64 · WPF / .NET 10 · English interface**

First native Windows alpha: focus tasks, foreground app activity and daily app allowances. The two portable packages include the .NET runtime.

| Your PC | Download | Verify |
| --- | --- | --- |
| Intel / AMD x64 | [Windows x64 ZIP](https://github.com/xsezeska-boop/Trackvite/releases/download/windows-v0.1.0-alpha.1/Trackvite-Alpha-0.1-Windows-win-x64.zip) | [SHA256](https://github.com/xsezeska-boop/Trackvite/releases/download/windows-v0.1.0-alpha.1/Trackvite-Alpha-0.1-Windows-win-x64.zip.sha256) |
| ARM64 | [Windows ARM64 ZIP](https://github.com/xsezeska-boop/Trackvite/releases/download/windows-v0.1.0-alpha.1/Trackvite-Alpha-0.1-Windows-win-arm64.zip) | [SHA256](https://github.com/xsezeska-boop/Trackvite/releases/download/windows-v0.1.0-alpha.1/Trackvite-Alpha-0.1-Windows-win-arm64.zip.sha256) |

[Installation and troubleshooting](https://github.com/xsezeska-boop/Trackvite/blob/main/windows/INSTALL.txt) · [Windows source and checks](https://github.com/xsezeska-boop/Trackvite/blob/main/windows/README.md) · [macOS Beta 1.1](https://github.com/xsezeska-boop/Trackvite/releases/tag/v1.1.0-beta.1)

### Included in this alpha

- Focus tasks with work apps, distractions, durations and daily schedules.
- Foreground app statistics, 60-second idle detection, lock/sleep handling and daily reset.
- Daily app allowances and immediate focus reminders. Apps are never terminated.
- Local JSON persistence with atomic replacement, previous-save backup and damaged-data protection.
- System tray controls, per-monitor DPI support and explicit tracking opt-in after launch.
- Portable, self-contained **Windows 11 x64 and ARM64** builds. No .NET installation or administrator access required.

Download the zip matching your processor, extract it fully, then open `Trackvite.exe`. Read `INSTALL.txt`; compare the zip with its SHA256 file. The app is **unsigned**, so Windows may show SmartScreen warnings.

### Validation

Both release packages passed **32 core regression checks** plus packaged WPF startup, theme contrast, task form validation/submission, page/dialog rendering, native API, persistence and pause checks on **native Windows x64 and ARM64 runners**. Downloaded release ZIPs also passed SHA256, ZIP integrity and EXE architecture verification.

[Successful release run and test evidence](https://github.com/xsezeska-boop/Trackvite/actions/runs/46649522205). Screenshots use synthetic test data.

These checks do not replace hands-on testing on a physical PC: tray interaction, real foreground switching, idle transitions, lock/sleep and multiple displays still need manual feedback.

### Alpha scope

Website activity/blocking, OCR, file attachments, automatic login startup, an installer and macOS data import are not implemented. App restrictions are dismissible focus reminders, not a tamper-proof block. Apps are identified by executable filename. Tracking is off after launch; use **Start tracking**, **Start now** or **Resume schedules** explicitly. Schedules run only while the app is open and armed; overlapping tasks run one at a time.

All data stays in `%LOCALAPPDATA%\Trackvite`. No network requests or telemetry. No window titles, screenshots or keystrokes are collected during normal use. Data is not encrypted by Trackvite.

Report Windows version, CPU architecture and steps to reproduce. Do not post your `state.json` or private task/activity data.

Source-available under PolyForm Noncommercial 1.0.0; see the included LICENSE and NOTICE. macOS Beta 1.1 remains a separate release.
