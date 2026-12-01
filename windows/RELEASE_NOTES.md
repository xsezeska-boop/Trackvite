First native **Trackvite for Windows** alpha, built with WPF and .NET 10.

- Focus tasks with work apps, distractions, durations and daily schedules.
- Foreground app statistics, 60-second idle detection, lock/sleep handling and daily reset.
- Daily app allowances and immediate focus reminders. Apps are never terminated.
- Local JSON persistence with atomic replacement, previous-save backup and damaged-data protection.
- System tray controls, per-monitor DPI support and explicit tracking opt-in after launch.
- Portable, self-contained **Windows 11 x64 and ARM64** builds. No .NET installation or administrator access required.

Download the zip matching your processor, extract it fully, then open `Trackvite.exe`. Read `INSTALL.txt`; compare the zip with its SHA256 file. The app is **unsigned**, so Windows may show SmartScreen warnings.

### Validation

Both release packages must pass core regression checks and packaged WPF startup/rendering checks on native Windows x64 and ARM64 GitHub runners before this prerelease is published. Test screenshots and reports are available in the corresponding [Windows Alpha workflow run](https://github.com/xsezeska-boop/Trackvite/actions/workflows/windows.yml).

These checks do not replace hands-on testing on a physical PC: tray interaction, real foreground switching, idle transitions, lock/sleep and multiple displays still need manual feedback.

### Alpha scope

Website activity/blocking, OCR, file attachments, automatic login startup, an installer and macOS data import are not implemented. App restrictions are dismissible focus reminders, not a tamper-proof block. Apps are identified by executable filename. Tracking is off after launch; use **Start tracking**, **Start now** or **Resume schedules** explicitly. Schedules run only while the app is open and armed; overlapping tasks run one at a time.

All data stays in `%LOCALAPPDATA%\Trackvite`. No network requests or telemetry. No window titles, screenshots or keystrokes are collected during normal use. Data is not encrypted by Trackvite.

Report Windows version, CPU architecture and steps to reproduce. Do not post your `state.json` or private task/activity data.

Source-available under PolyForm Noncommercial 1.0.0; see the included LICENSE and NOTICE. macOS Beta 1.1 remains a separate release.
