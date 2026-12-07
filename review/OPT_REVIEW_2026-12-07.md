# SimpLoaderVI review - December 7, 2026

Repository-wide source/reference and sensitive-pattern inventory, focused manual review of download/redirect, archive/storage, runner build/launch, updater, configuration transfer and new workflow boundaries, plus all ten production page layouts. This review does not claim that fixture checks prove destructive operations safe for real installations.

## Reproduced and fixed for v3.1.0

1. **P1 - Registered saves could overlap disabled mods.** `MainWindow.RunnerLibrary.cs`, `Services/SafeStorage.cs`, `MainWindow.SaveMods.cs`: the old direct saves/mods comparison accepted saves at `mods.disabled`, including a different runner's registration. The old clear-mods path would delete its contents after a mod-only confirmation. Disposable fixture confirmed both folder acceptance and deletion eligibility. Registration/import now compare every registered saves root against mods and its derived disabled sibling, including ancestor/descendant relationships. Existing registrations are protected again at clear, toggle, import, mod-set, catalog restore/install and World Smith operation boundaries. Conflicts refuse work while preserving registrations/files for correction.
2. **P2 - Preferences transfer exposed/erased private metadata.** `Services/SettingsTransfer.cs`: fixture proved default export included a private search string and mod filename, and importing empty preferences replaced a saved mod-set library with an empty list. Named mod sets and library search/selection history are now local-only for export/import, including old exports. New icon preferences merge by stable ID instead of deleting unrelated choices.

## Requested UI/workflow changes

`MainWindow.xaml`, `MainWindow.InstalledLibrary.cs`, `Services/RunnerIcons.cs`: cleaned Home, remembered Favorites expansion, Add runners navigation below Home, actual local installation evidence in Library, saved allowlisted font icons (no external image loading). Built-in install pages remain available even on first run. Narrow layouts use a compact selector and a shared scrolling content area; Save remains in fixed page/dialog footers. Switching installed entries retains the existing local draft-discard guard. Per-entry installation evidence treats malformed manifests/missing managed executables as unavailable, so one broken runtime cannot break the new navigation. Explicit corrupt/missing/null-entrypoint fixtures cover this.

`Services/RepositoryDetection.cs`, `MainWindow.RunnerLibrary.cs`: bounded HTTPS Cargo inspection on supported hosts, at most three manifest requests with one 15-second cancellation budget; package evidence instead of repository-name guessing; ambiguity/error/manual fallback; only fixed local build recipes, existing trust checks retained. Live read-only metadata checks identified larpcity/larp and iceboerg00/larp-amd as Larp, and SandBar-developer/VIctory-SandBar as VIctory. No external repository code was run. Native source entries cannot accidentally enter the generic VIctory launch service.

`MainWindow.LocalLoaders.cs`: configured scripts use their existing setup, no duplicate game/data fields; direct `larp.exe` launch is optional, labelled and unavailable for scripts. Full runtime companion/path checks remain in direct mode. Documentation updated accordingly.

## Prioritized remaining work

1. **P2 - Transactional ordinary ReVIctory Save.** `MainWindow.ReVIctorySettings.cs`, `ReviSaveSettings_Click`: launcher.txt is atomically replaced before overlay.txt. Failure of the second write leaves the first committed. The new standalone-profile service has recovery, but ordinary Save does not share its multi-file transaction. Source finding; no real settings modified and no interactive fault injection claimed. Add a shared two-file transaction with disposable second-write-failure fixtures.
2. **P2 - Recheck busy state after modal confirmations.** `MainWindow.StandaloneSetups.cs`: Apply/Undo can display draft-discard/confirmation dialogs after the busy guard. A tray launch while a dialog is open can make the earlier guard stale. Add a final guard/operation lease after all dialogs. Source-interleaving finding; no live tray race reproduction claimed.
3. **P3 - Move selected Larp readiness scanning off the dispatcher.** `MainWindow.RunnerReadiness.cs` invokes companion checks synchronously; shader scan is bounded at 20,000 entries/depth 8, but slow storage can still pause the UI. Measure with realistic package/storage fixtures, then add cancellable background inspection. No startup/game-FPS improvement is claimed.
4. **P3 - Small unused-helper candidates.** Only declarations were found for private `OfferProblemReport`, `FileListText`, `ViceXPage_Click`, `OpenRunnerSettings_Click` across source, XAML, tests and scripts. No removal was made; recheck reflection/generated/native surfaces before cleanup. The removed Home promotional card also leaves its old navigation helper as a cleanup candidate.

## Evidence and limits

- Baseline Release build, 72 loader/1028 shell/494 storage checks passed before changes. NuGet reported no known vulnerable packages; this is not an audit of downloaded runners or bundled Windows/.NET runtime components.
- Tracked-text scan found zero private-key/GitHub-token pattern matches. It is a limited pattern scan, not a guarantee of absence of all secrets.
- Post-change results and published asset verification are recorded in `V3_1_0_VALIDATION.md`.
- UI checks render production XAML with code-behind events stripped, plus explicit production layout/mode helpers and selection-binding fixtures. They cover dark/light, 1024x620 and 1360x860, Activity open/closed, top/bottom scrolling and direct/script Larp states. They do not prove live keyboard/tray, high DPI, multi-monitor or game integration behavior.
- Native desktop automation initialization failed because the managed runtime lacked a usable CODEX_CLI_PATH. No actual game launch, user settings import, installed-app upgrade/uninstall or real save/mod mutation was performed. Local junction creation is unavailable; CI includes those fixtures.

Follow-up order: transactional Save and post-dialog busy checks first; measured readiness responsiveness next; verified small cleanup last.
