# Building SimpLoaderVI on Windows

SimpLoaderVI targets .NET 10 with WPF and the Windows Forms tray component. The project filename and namespace retain AmericasLauncher for source compatibility; the executable, application identity, and settings root are SimpLoaderVI. This repository retains the upstream license/source notices and original documentation.

## Build

On Windows with the .NET 10 SDK:

```powershell
dotnet build src/AmericasLauncher/AmericasLauncher.csproj -c Release
dotnet run --project tests/LocalLoaderChecks/LocalLoaderChecks.csproj -c Release
dotnet run --project tests/ShellChecks/ShellChecks.csproj -c Release
dotnet run --project tests/StorageChecks/StorageChecks.csproj -c Release
dotnet publish src/AmericasLauncher/AmericasLauncher.csproj -c Release -r win-x64 --self-contained false -o build/SimpLoaderVI-win-x64
```

The framework-dependent output is `build/SimpLoaderVI-win-x64/SimpLoaderVI.exe`. Keep the full output directory together, including `SimpLoaderVI.dll`, the runtime/dependency JSON files, and `Data/runners.json`. It requires the .NET 10 Desktop Runtime. Local publication creates files; it does not install the app, create a release/tag, or publish a website. Build output is ignored by Git.

The latest local checks passed: **56 local-loader checks, 168 shell checks and 45 storage checks**. Junction-specific checks were skipped because `mklink /J` is unavailable in this session (the upstream run recorded 52 storage checks with junctions). The source builds and packages successfully on .NET 10. Isolated page/Keybinds renders are described in the review; they are not full interactive app/game verification.

## Installer and portable release packages

On Windows with .NET 10 SDK and Inno Setup 6.7 or newer, run `./scripts/Build-Release.ps1 -Version 2.2.3`. The script creates a fresh `build/release-v2.2.3` directory containing the self-contained Windows x64 installer, portable ZIP and `SHA256SUMS.txt`. It refuses to overwrite an existing release output; use `-OutputDirectory` for a fresh rebuild location. `-PackageSource` accepts an explicit offline package feed when all required runtime packs are already cached (NuGet audit is unavailable in that mode). Both formats include .NET; the installer installs per user and offers desktop/Start Menu shortcuts. The portable app still saves settings to `%LOCALAPPDATA%\SimpLoaderVI`. Neither package enables startup automatically. The installer uses the Vice Nights palette, puppy artwork and an RMPCS-inspired stage sidebar. Package compilation does not install the app. The tag-triggered release workflow uses this same script after all three check suites pass.

## Interface and artwork

Use **Settings > Appearance and tray** to choose theme/accent/font and optional minimize/close-to-tray behavior, then save those settings. **Ctrl+B** toggles navigation; **Ctrl+J** toggles activity. The window, taskbar, executable, installer and tray icons are a Bowlby One "VI" (`simp-loader-vi.ico` and `simp-loader-vi-tray.ico`); `scripts/Build-Tray-Icon.ps1` rebuilds both, and the 1024 px PNG, from the bundled font. The title bar and sidebar show the text-free `simp-loader-vi-puppy.png`, and the installer art uses the lettered `simp-loader-vi.png`. `scripts/Build-Puppy-Background.ps1` rebuilds the Sad Puppy background from `art/simp-loader-vi-puppy-hd.png`.

Settings live in `%LOCALAPPDATA%\SimpLoaderVI`. The app does not import another launcher's settings automatically. The in-app updater installs releases of remicks/SimpLoaderVI-Windows only, and only from a release folder: copies run from `bin\Debug` or `bin\Release` open the release page instead. A release must carry the Setup exe, the portable zip and `SHA256SUMS.txt` named as `scripts/Build-Release.ps1` makes them.

## Current development limits

Read `review/REVIEW_AND_ROADMAP.md` before exercising storage operations on real data. The latest source adds ownership checks and transactional saves; additional runner-download and configuration hardening remains. Validation used disposable fixtures; no real installation/game files/saves were modified. The installer compiled successfully; full interactive visual, upgrade/uninstall and multi-monitor DPI verification remains outstanding because the desktop automation connection is unavailable.

Start other assistant sessions with `AGENTS.md`, `CONTRIBUTING.md`, and `review/STATUS.md`. Both GitHub workflows run the loader and shell checks before packaging; the release workflow runs only on a version tag, which requires separate authorization.
