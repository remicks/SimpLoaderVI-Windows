# Current handoff

## Implemented and verified

- SimpLoaderVI .NET 10 Windows source, independent data identity, and an upstream-update guard.
- Local .bat/.cmd/.exe loaders with saved arguments/working folders and validation.
- RMPCS/RustyLlama-style controls and themes, appearance/tray preferences, collapsible navigation, and right-side activity.
- Pink/blue sad puppy artwork with more realistic video-game-style features and Bowlby One-style block SimpLoader VI lettering; cyan-to-pink vertical gradient. The lettered 1254x1254 PNG is the installer art; the text-free 1254x1254 master is in art/.
- In-app brand image (title bar, sidebar): the text-free 512x512 puppy, assets/simp-loader-vi-puppy.png. Tray icon: Bowlby One "VI" in the cyan-to-pink gradient, assets/simp-loader-vi-tray.ico (embedded as SimpLoaderVI.TrayIcon, eight sizes, built by scripts/Build-Tray-Icon.ps1). ShellChecks loads both icons' frames natively.
- **P0 fixes (2026-12-04):** ownership-checked cleanup and transactional save import/restore via `Services/SafeStorage.cs`; storage operations are refused while a game, loader, install or save job is active. Details in `REVIEW_AND_ROADMAP.md`.
- **Default look is now Vice Nights:** an 80s Miami night theme (deep violet surfaces, hot-pink accent with glow, neon-cyan nav marker, sunset title stripe, cyan-to-pink brand lettering, horizon glow). Dark and light variants pass the contrast checks. Existing configs keep their saved preset. Release notes now use theme brushes (they were unreadable in light mode).
- **Heading fonts:** Settings > Appearance > Heading font offers Bowlby One (default), Rubik Mono One, Bungee, or the interface font, for page titles and the brand lettering. The fonts are bundled from Google Fonts under the SIL OFL 1.1 with their licenses (THIRD-PARTY-NOTICES.md). The sidebar brand shrinks to fit wide fonts. All three were rendered in isolation; saved configs with an unknown heading font fall back to Bowlby One.
- **Hardening pass after 2.2.1 (uncommitted at time of writing):** all downloads go through `DownloadService` (https only, size limit, stall timeout, Cancel download, unique `.part` files, SHA-256 when known); FoxHound installs into a staging folder and is swapped in; custom runner URLs are validated and git gets argument lists; download/install/save work and running games are guarded in each handler and on exit; a damaged `config.json` is copied aside and null values are defaulted; every interface string is in all eight translation tables; theme brushes replace fixed colours.
- **2.2.2:** 12 selectable window backgrounds (Settings > Appearance > Background; sources in THIRD-PARTY-NOTICES.md) under a scrim that ShellChecks proves keeps text at 4.5:1 or better in every palette and mode.
- **2.2.3:** the title bar and sidebar show the text-free puppy, and the notification-area icon is a Bowlby One "VI" in the Vice Nights gradient (scripts/Build-Tray-Icon.ps1). The window, taskbar and installer icon is unchanged.
- **2.2.4 (port of upstream AmericasLauncher 2.2.4):** XCL and CGBJ runners removed (XCL is under a DMCA takedown, the CGBJ repo is gone); log box undo memory fix; language switch-back fix; Darner settings path (DARNER_MENU_FILE / DARNER_HOME) with a 2 s file watcher; top-level-only mods lists; "Check manually added exe" (SHA-256 against Darner releases); Reflex, Series S output and nine more Darner settings; get-dlss/get-fsr buttons and the Upscale box; the ViceX-Darner Auto Mod Installer (staged unpack, limits, only vicex.dll and vicex/); Clear all mods and Delete everything about darner through `SafeStorage.DeleteGameData`. Unverified: live ViceX download, get-dlss/get-fsr runs, the manual exe lookup against the live API, and every destructive action in the running app (fixtures only).
- **2.2.5 (port of upstream AmericasLauncher 2.2.5–2.2.7, plus own work):** Darner (`nvidia`) is the default runner; ReVIctory moved from the runner list to its own Launch sub-page (`MainWindow.ReVIctory.cs`: victory.exe into the chosen game exe's folder via `DownloadService` with the GitHub SHA-256, started with an argument list, log and input in Activity tab 2); World Smith Trainer VI in the Auto Mod Installer (`MainWindow.WorldSmith.cs`, worldsmith.dll only, replaced and deleted through `SafeStorage.DeleteGameData`, a hand-placed copy counts as installed); a Recommended runners card on Home; own-mod import on both mods cards (`MainWindow.ModImport.cs`: Add mods / Add folder / drag and drop, copied through a staging folder, links refused or skipped, replace only after asking). Also: tray Exit crash fix, regrouped Darner/FoxHound pages, TextBox padding fix, the HD "VI" app icon and the Sad Puppy background. Not ported: upstream's update-check rate-limit fallback (our self-updater is off, and the fallback skips the SHA-256 check). New busy flags `_reviBusy`, `_reviRunning`, `_wsBusy`, `_modsImportBusy` are in `FileWorkActive`/`StorageWorkActive`. Unverified: live ReVIctory and World Smith downloads, running victory.exe, drag and drop and every destructive action in the running app (fixtures and isolated renders only).
- 60 loader checks, 255 shell checks and 87 storage checks passed (storage checks use disposable fixtures under %TEMP%, including real junctions, a fixture settings file and own-mod import). The source builds with 0 warnings.
- Main pages and Keybinds XAML were rendered in isolation. Full interactive app/tray, real game behavior, multi-monitor DPI, and real Windows high-contrast switching remain unverified.

## Start here next

1. Remaining review items: explicit save-title selection and timestamped backups, one operation coordinator instead of separate busy flags, runner-kind/offline state, a single-instance guard, refusing `git reset --hard` on an edited source, game-log rotation, and a policy for Darner/FoxHound releases that publish no digest.
2. Interactively confirm the new dialogs, Cancel download, the exit prompts, context menus and keyboard focus in the running app (only isolated renders and fixture checks were done).
3. Complete interactive Windows validation, then work through the ranked feature roadmap only when the user authorizes implementation.

Keep native process/IO tests confined to disposable fixtures. Do not run destructive checks against actual saves/mods/cache roots. Build outputs and rendered evidence are ignored; regenerate them locally when needed.

## Collaboration and source hosting

Read `../AGENTS.md` and `../CONTRIBUTING.md`. Use separate branches/worktrees for simultaneous assistant work and preserve unrelated changes. The initial local checkpoint is commit `8dcc19e`.

Private source repository: [remicks/SimpLoaderVI-Windows](https://github.com/remicks/SimpLoaderVI-Windows). Repository identity and private visibility were verified. The user authorized syncing main, preserving the new puppy icon, and committing/pushing/publishing installer and portable formats on 2026-12-04. Repository visibility stays private and the app's update source remains disabled.

## Installer and portable packaging (2.2.1)

- `scripts/Build-Release.ps1` publishes Windows x64 self-contained output, creates the portable ZIP, compiles `installer/SimpLoaderVI.iss`, and writes SHA-256 checksums. Runtime and license files are included in both formats.
- The installer uses Vice Nights colors and puppy artwork with an RMPCS-inspired persistent stage rail, folder choice, optional shortcuts, progress and opt-in launch. Installation is per-user; uninstall preserves configuration, loader targets and game data.
- Current local checks: 56 loader, 168 shell, 45 storage passed. Junction cases were skipped because `mklink /J` is unavailable here. Installer visual/interactive, upgrade/uninstall and DPI testing remain unverified: both available desktop automation entry points failed to connect. No real installation was changed during validation.
- The self-contained 2.2.1 app and themed installer compiled successfully. All 480 files in the portable ZIP were checked against the published payload by SHA-256; assembly version and embedded 2.2.1 release notes were verified. Setup and portable checksums are supplied with the release. Builds are unsigned.

`CHECKPOINT.md` is the historical pause snapshot; this file and the completed review supersede its pending-review/build instructions.
