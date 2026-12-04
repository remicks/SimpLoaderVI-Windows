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

The current checks pass: **56 local-loader checks and 141 shell checks**. The inherited unawaited Leila refresh warning has been corrected. The source builds and packages successfully on .NET 10. Isolated page/Keybinds renders are described in the review; they are not full interactive app/game verification.

## Interface and artwork

Use **Settings > Appearance and tray** to choose theme/accent/font and optional minimize/close-to-tray behavior, then save those settings. **Ctrl+B** toggles navigation; **Ctrl+J** toggles activity. The puppy icon is used by the app and system tray. Its 1254x1254 source PNG is `src/AmericasLauncher/assets/simp-loader-vi.png`; use `scripts/Build-Icon.ps1` to regenerate its eight ICO sizes after an approved artwork change.

Settings live in `%LOCALAPPDATA%\SimpLoaderVI`. The app does not import another launcher's settings automatically. Launcher self-update remains disabled until an appropriate SimpLoaderVI release source/distribution design is configured. A private GitHub source repository alone does not enable anonymous self-update.

## Current development limits

Read `review/REVIEW_AND_ROADMAP.md` before exercising inherited save import/restore, cache deletion, or Cool Start on real data. Those operations have unresolved data-loss risks. Validation used disposable fixtures; no real installation/game files/saves were modified.

Start other assistant sessions with `AGENTS.md`, `CONTRIBUTING.md`, and `review/STATUS.md`. Both GitHub workflows run the loader and shell checks before packaging; the release workflow runs only on a version tag, which requires separate authorization.
