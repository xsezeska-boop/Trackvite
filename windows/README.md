# Trackvite for Windows · Alpha 0.1

A separate native Windows client. The SwiftUI/macOS app remains in `Sources/Tracker`.

## Build

Install the .NET 10 SDK on Windows, then from the repository root:

```powershell
./scripts/build-windows.ps1 -Runtime win-x64
# or, on Windows ARM64:
./scripts/build-windows.ps1 -Runtime win-arm64
```

The portable self-contained output is in `artifacts/`. Do not enable trimming: WPF uses reflection. No third-party runtime dependencies or NuGet packages are used.

## Checks

```powershell
dotnet run --project windows/Trackvite.Checks -c Release
./scripts/test-windows.ps1 -Executable artifacts/Trackvite-Alpha-0.1-Windows-win-x64/Trackvite.exe -OutputDirectory artifacts/smoke-local
```

Smoke checks launch the actual packaged app with an isolated state directory, exercise accounting, app policies, persistence and pause, invoke Win32 activity APIs, and render all pages, the task dialog and focus reminder to PNGs. `--smoke-test <new-directory>` is a developer mode that writes synthetic state and screenshots to that directory only, without touching normal user data. It does not simulate real foreground switching, lock, sleep, tray clicks or multiple monitors.

Core checks also run on macOS/Linux with .NET 10. UI compilation can be checked on macOS with `dotnet build windows/Trackvite.Windows`; running WPF requires Windows.

## Structure

- `Trackvite.Core`: validated data, scheduling, daily accounting, restriction policies and atomic storage.
- `Trackvite.Windows`: WPF UI, Win32 foreground/idle reader, session/power events and tray controls.
- `Trackvite.Checks`: standalone regression suite without test-framework dependencies.
- `../.github/workflows/windows.yml`: native x64 and ARM64 builds, checks, screenshots, checksums and tag-gated prerelease publishing.

See [INSTALL.txt](INSTALL.txt) for operation, privacy and limitations. Test on a real PC before treating this alpha as stable.
