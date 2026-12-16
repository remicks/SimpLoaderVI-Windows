# SimpLoaderVI

[Source repository](https://github.com/remicks/SimpLoaderVI-Windows) · [Assistant instructions](AGENTS.md) · [Collaboration guide](CONTRIBUTING.md)

A .NET 10 Windows launcher for existing local loaders and supported compatibility runners.

- Add `.bat`, `.cmd`, and `.exe` loaders with saved arguments, working folders, and console options.
- Check native Larp runtime companions and documented game layout before launch; interpret bounded new-session failure logs, and load kept or downloaded Auto Saves into explicitly registered saves folders with verified backups.
- Save shared game setups as Home game profiles, or named Darner and ReVIctory settings setups with preview and Undo.
- Help & About under Port status includes searchable help, version information, release notes, app updates, redacted diagnostics and a local problem report draft. GitHub opens a blank issue; you decide which text to paste there.
- Find runners you've already unpacked on any drive from Add runners, move around with an Xbox-compatible controller, and let source runners follow their newest tagged version.
- Check local readiness from Home, including per-adapter graphics capabilities and advisory compatibility guidance; preview save-backup differences and choose backup retention limits.
- Preview settings imports and choose which private sections to include in exports.
- Use a clean RMPCS-style interface with light, dark, and system modes, accent palettes, custom colors, and font choices.
- Collapse navigation with **Ctrl+B** and toggle the right-side activity drawer with **Ctrl+J**.
- Save named mod sets or Clean selections, preview enablement changes and recover interrupted moves without overwriting conflicts.
- Save actions stay visible in fixed page and dialog footers while settings and editor content scrolls; Activity docks beside the page without covering its actions.
- Use the clean cyan-to-pink VI icon throughout the app, installer and Discord release announcements; HD PNG and SVG artwork are included in the source. A single left click shows or hides the window. The tray menu offers Open/Hide, Add runners, Activity, Settings, Check for app updates, and Exit. Click the sidebar header or title-bar branding to open this repository.
- Minimize-to-tray and close-to-tray are optional settings. **Start with Windows** and **Start minimized to the tray** are separate choices in **Settings > Startup, window and tray**. The saved tray choice also applies when you open the app yourself, even when Windows autostart is off.

Settings > Appearance previews draft colors and fonts before you save. Grandaddy Purple, Kush After Dark, Sour Diesel, and Northern Lights Out are optional themes. Chicle and Shrikhand are bundled optional heading fonts; the interface font and default Vice Nights look are unchanged. Reset to defaults and palette imports are also drafts until saved. Use `.palette.json` to transfer only an accent to another compatible app; it does not include fonts, backgrounds or runner settings. Windows sign-in and opening minimized to the tray are separate settings and both take effect immediately.

This working copy has its own `%LOCALAPPDATA%\SimpLoaderVI` settings directory. Settings > App updates checks for new SimpLoaderVI releases and can install them from this repository (silently through Setup for installed copies, in place with a restore option for portable copies) and restarts the app; upstream Americas Launcher releases can never replace it.

Runner shortcuts hand off to an open standard SimpLoaderVI through a bounded local queue. A successful handoff does not mean the runner has started; check Activity when the launcher is busy. An already-open administrator copy does not accept queued shortcut requests. Launch from that copy’s Library instead.

Home and Library > **Runner insights** compares installed and pinned versions with publisher metadata on request. Remote release descriptions and signature or digest indicators do not verify a downloaded package. It also remembers which monitor to check for each runner; if that monitor cannot be identified, the runner's default remains in place. HDR and Advanced Color are read-only Windows observations, not a promise that a particular runner can output HDR.

Runner session summaries are off by default. If enabled, the last 40 tracked process results are stored only on this PC, outside settings exports and backups. You can clear them in Runner insights. Process duration does not measure frame time, and a detached child may outlive the launcher process. Use **Compare frame-time captures** in Runner insights to open two trusted local [PresentMon console CSVs](https://github.com/GameTechDev/PresentMon/blob/main/README-ConsoleApplication.md). The comparison uses MsBetweenPresents (milliseconds) from one application/process/swap chain per file; it does not measure displayed FPS or capture game data. Optional labels are session-only.

See [BUILD.md](BUILD.md) for building and the local executable, [local loader instructions](docs/LOCAL_LOADERS.md), and the [review and ranked roadmap](review/REVIEW_AND_ROADMAP.md).

The latest source includes ownership-checked cleanup and transactional save replacement. Remaining configuration and runner-installation hardening is described in the review. Storage checks use temporary fixtures, not real game data.

Download the per-user installer or self-contained portable ZIP from [GitHub Releases](https://github.com/remicks/SimpLoaderVI-Windows/releases). Both include .NET 10. Extract the entire portable ZIP before running `SimpLoaderVI.exe`; settings use `%LOCALAPPDATA%\SimpLoaderVI` in both formats. The installer offers desktop/Start Menu shortcuts and preserves settings and game data on uninstall.

Licensed under the [GNU GPL v3](LICENSE) (`GPL-3.0-only`), like upstream. Based on [isaac-btw/AmericasLauncher](https://github.com/isaac-btw/AmericasLauncher). Original documentation is preserved in [docs/UPSTREAM_README.md](docs/UPSTREAM_README.md). Shared control and theme resources were adapted from the user's RMPCS/RustyLlama apps; see [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md). No Degenerates Inc. branding appears in the application interface or icon.


## Add runners and Library (v3.5)

The **Library** in the sidebar holds only the runners you add. A new installation starts empty, with an **Add runner** entry in its place; updating from an older version keeps every runner that was already installed. **Add runners** on Home (also in the tray menu, and Port Status's **Add runner**) is a guided setup: choose Darner, ReVIctory, a built-in runner built from source, a repository on GitHub, git.larpcity.xyz or git.gtahub.st, or a `.exe`/`.cmd`/`.bat` already on this PC, then optionally install it straight away. **Remove from Library** on a built-in runner's page (or its sidebar context menu) hides it again and deletes nothing. Home also has **Versions** and **Folders**, which cover every runner. Each entry offers **Choose icon** in its context menu, with a saved choice from the built-in icon set. Each Library entry opens its own named runner page with installation/status, settings and saves/mods sections, following the standalone runner layout. Local pages keep independent unsaved drafts and scroll/section state, with Save, Revert, Launch and owned-process Stop actions in a fixed footer. Home keeps Add runners, Quick Play, game profiles and release notes. Each runner page has **Open repository**, which replaces the old Sources page. Edit a repository or local runner from its own page. New repositories can inspect Cargo manifests through the public GitHub or git.gtahub.st API to distinguish VIctory from CNF/Larp, with explicit manual choices on unknown, offline or mixed repositories. Detection is read-only and never bypasses source trust approval. CNF/Larp repositories install verified complete Windows release ZIPs with their CMD/EXE launchers; source builds remain optional and require full runtime companions. Existing configured custom slots retain their IDs, source folders, trust and launch settings. Removing an entry keeps its files. A pre-v3 settings copy is retained before migration saves.

Choose an entry's actual saves and mods subfolders to use them in **Saves** and **Mods**. Registered saves support verified backups, restore with a before-restore backup, ZIP import/export and copying; copying does not convert incompatible save formats. Mods support existing file/folder import and enable/disable controls. No generic custom entry silently uses another runner's data folder.

**Versions** pins installed versions until explicitly unpinned. Source builds publish owned runtime bundles containing their executable, companion DLLs and assets; rollback preserves current mutable data and untracked files. Darner and ReVIctory download a single executable and back up/restore that release payload without snapshotting the surrounding game folder. Old EXE-only backups remain readable. Runtime snapshots are bounded and hash-verified; unknown external writes and independently detached game processes cannot be controlled by the launcher.

**Activity > Operations** serializes runner installs/builds and managed catalog installs. Queue another entry, move/remove waiting operations, or cancel the active job. Queued definitions and storage roots are rechecked before execution. Cancellation stops owned processes/downloads and uncommitted staging; completed atomic swaps remain committed. Destructive cleanup and restore actions are never queued.

For **CNF / Larp**, choose a complete Windows release ZIP matching your GPU in **Install / Update**. The app preserves the package folder layout and exposes its CMD/EXE launchers on the runner's Library page. Run **configure.cmd** once when the package requires it; configured scripts already know the game path. No build is needed for a complete ZIP. Advanced direct `larp.exe` mode remains optional with separate game/data/cache settings. See [native installation details](docs/LOCAL_LOADERS.md#github-cnf--larp-installation).

Translated interface refreshes skip hidden/minimized windows and slow down while inactive; showing or activating a window refreshes its labels immediately.

**Mods > Discover mods** lists project-documented compatibility, requirements and official links. Kerosene's managed install targets the documented Darner/VIctory package and requires its GitHub SHA-256 digest; existing mods are backed up before staged replacement. World Smith requires its official DLL digest. Menyoo-DX12 proxy DLLs, Chiev VI, ScriptHook VI and standalone ViceX use project/download instructions. Catalog compatibility is not a claim of local game testing or a security certification. See [catalog provenance](review/MOD_CATALOG.md).

MFG Unlocker and Vice Mods VI have curated compatibility/instruction entries, with official links only. No external app, setup or proxy DLL is installed from those entries. Native log diagnostics are advisory: replaced/shortened logs are marked incomplete, and a finished launcher script does not confirm a detached game started.
