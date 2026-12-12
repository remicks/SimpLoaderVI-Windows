# SimpLoaderVI Setup

Since this change, the installer is **SimpLoaderVI Setup** (`src/SimpLoaderVI.Setup`), SimpLoaderVI's own WPF setup app, built the same way as RustyLlama's and LootDrop's: a brand panel on the left (VI logo, Bowlby One wordmark, version, "No administrator rights needed") and Welcome, Options, Installing and Done pages in the app's Vice Nights look, with the sunset stripe and the app's own buttons and switches. It replaces the Inno Setup wizard used up to 4.0.1; Inno Setup is no longer needed to build a release.

What stays the same:

- Per-user install into `%LOCALAPPDATA%\Programs\SimpLoaderVI` by default, without administrator rights.
- Start menu shortcut on, desktop shortcut off by default; start with Windows off unless the user turns it on (it uses the same Run value as Settings).
- Settings, loaders and saves in `%LOCALAPPDATA%\SimpLoaderVI` and game folders are never touched; uninstall keeps them.
- Release asset names: `SimpLoaderVI-vX.Y.Z-Setup-win-x64.exe`, `SimpLoaderVI-vX.Y.Z-Portable-win-x64.zip`, `SHA256SUMS.txt`.
- The in-app updater runs Setup with `--silent --relaunch --log ...` (`SetupOptions.UpdateArguments`); Setup waits for SimpLoaderVI to close, installs and restarts it with `--after-update`. 4.0.1 and earlier pass the old installer's `/VERYSILENT ... /AUTOUPDATE /LOG=...`, which Setup still accepts, so they update to this Setup in one step.

What's new:

- Setup takes over an install made by the old Inno installer in place: it removes `unins000.*` and the old `{61A74670-915D-47F0-94CC-A2AA03670C7E}_is1` Installed apps entry, so there is one entry, `HKCU\...\Uninstall\SimpLoaderVI`.
- Installed apps uninstalls with `SimpLoaderVI.exe --uninstall` (`--quiet` for no questions). Only the program files Setup installed (listed in `.simploadervi-files.json`) are removed.
- `SimpLoaderVI-Setup.exe --ui-test <folder>` walks every page, takes over a fake Inno install, installs, updates quietly and uninstalls the embedded payload using test registry keys (`HKCU\Software\SimpLoaderVI-Tests`) and folders only, saves `setup-*.png` pictures of the pages and writes `setup-ui-result.txt`. `scripts/Build-Release.ps1` runs it and fails the build unless it passes; the Build workflow uploads the pictures.

`ReleaseInfo.txt` is copied into the portable ZIP and therefore also into installed copies.
