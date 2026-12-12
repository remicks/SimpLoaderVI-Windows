# Building SimpLoaderVI on Windows

SimpLoaderVI targets .NET 10 with WPF and the Windows Forms tray component. The project (`src/SimpLoaderVI/SimpLoaderVI.csproj`), namespace, executable, application identity, and settings root are SimpLoaderVI. This repository retains the upstream license/source notices and original documentation.

## Build

On Windows with the .NET 10 SDK:

```powershell
dotnet build src/SimpLoaderVI/SimpLoaderVI.csproj -c Release
dotnet run --project tests/LocalLoaderChecks/LocalLoaderChecks.csproj -c Release
dotnet run --project tests/ShellChecks/ShellChecks.csproj -c Release
dotnet run --project tests/StorageChecks/StorageChecks.csproj -c Release
dotnet publish src/SimpLoaderVI/SimpLoaderVI.csproj -c Release -r win-x64 --self-contained false -o build/SimpLoaderVI-win-x64
```

The framework-dependent output is `build/SimpLoaderVI-win-x64/SimpLoaderVI.exe`. Keep the full output directory together, including `SimpLoaderVI.dll`, the runtime/dependency JSON files, and `Data/runners.json`. It requires the .NET 10 Desktop Runtime. Local publication creates files; it does not install the app, create a release/tag, or publish a website. Build output is ignored by Git.

Current validation results and limitations are in `review/STATUS.md`. Run all three check projects sequentially to avoid competing writes to the shared application build output.

## Installer and portable release packages

On Windows with the .NET 10 SDK, run `./scripts/Build-Release.ps1 -Version 4.0.1`. The script creates a fresh `build/release-v4.0.1` directory containing the self-contained Windows x64 Setup exe, portable ZIP and `SHA256SUMS.txt`. It refuses to overwrite an existing release output; use `-OutputDirectory` for a fresh rebuild location. `-PackageSource` accepts an explicit offline package feed when all required runtime packs are already cached (NuGet audit is unavailable in that mode). Both formats include .NET. The installer is SimpLoaderVI Setup (`src/SimpLoaderVI.Setup`), a themed WPF setup app built like RustyLlama's: the script publishes it as one self-contained exe with the portable ZIP embedded (`-p:AppZip=`), then runs `SimpLoaderVI-Setup.exe --ui-test` against test registry keys and folders and fails unless it passes; see `installer/README.md`. Inno Setup is no longer needed. Setup installs per user and offers Start menu and desktop shortcuts; the portable app still saves settings to `%LOCALAPPDATA%\SimpLoaderVI`. Neither package enables startup unless the user turns it on in Setup. The tag-triggered release workflow uses this same script after all three check suites pass.

## Interface and artwork

Use **Settings > Appearance and tray** to choose theme/accent/font and optional minimize/close-to-tray behavior, then save those settings. **Ctrl+B** toggles navigation; **Ctrl+J** toggles activity. The window, taskbar, executable, installer and tray icons are a clean geometric "VI" (`simp-loader-vi.ico` and `simp-loader-vi-tray.ico`); `scripts/Build-Tray-Icon.ps1` rebuilds both, the 1024px app PNG, 2048px Discord avatar, 4096px HD PNG and SVG master, from `art/vi-logo.json` vector geometry. The title bar, sidebar and installer use `simp-loader-vi-tray.png`, the approved 1024 px VI master. The Sad Puppy background remains optional. `scripts/Build-Puppy-Background.ps1` rebuilds the Sad Puppy background from `art/simp-loader-vi-puppy-hd.png`.

Settings live in `%LOCALAPPDATA%\SimpLoaderVI`. The app does not import another launcher's settings automatically. The in-app updater installs releases of remicks/SimpLoaderVI-Windows only, and only from a release folder: copies run from `bin\Debug` or `bin\Release` open the release page instead. A release must carry the Setup exe, the portable zip, `SHA256SUMS.txt` named as `scripts/Build-Release.ps1` makes them, and `SHA256SUMS.txt.sig`. The release workflow builds a draft; `./Sign-Release.ps1 -Version <x.y.z>` on the maintainer's PC checks the draft, signs `SHA256SUMS.txt` with the offline release key in `%USERPROFILE%\.release-signing`, uploads the signature and publishes. Since 3.5.1 the updater refuses a release whose signature is missing or doesn't verify against the public key in `src/SimpLoaderVI/Services/UpdateSignature.cs`.

## Current development limits

Read `review/REVIEW_AND_ROADMAP.md` before exercising storage operations on real data. The latest source adds ownership checks and transactional saves; additional runner-download and configuration hardening remains. Validation used disposable fixtures; no real installation/game files/saves were modified. SimpLoaderVI Setup's install, Inno takeover, quiet update and uninstall are exercised by its `--ui-test` in every CI build; multi-monitor DPI verification remains outstanding.

Start other assistant sessions with `AGENTS.md`, `CONTRIBUTING.md`, and `review/STATUS.md`. Both GitHub workflows run the loader and shell checks before packaging; the release workflow runs only on a version tag, which requires separate authorization.
