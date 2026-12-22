# SimpLoaderVI

[Source repository](https://github.com/remicks/SimpLoaderVI-Windows) · [Assistant instructions](AGENTS.md) · [Collaboration guide](CONTRIBUTING.md)

A .NET 10 Windows launcher for existing local loaders and supported compatibility runners.

- Add `.bat`, `.cmd`, and `.exe` loaders with saved arguments, working folders, and console options.
- Check native Larp runtime companions and documented game layout before launch; interpret bounded new-session failure logs, and load kept local saves into explicitly registered saves folders with verified backups.
- Save shared game setups as Home game profiles, or named Darner and ReVIctory settings setups with preview and Undo.
- Help & About includes searchable help, version information, release notes, app updates, redacted diagnostics and a local problem report draft. GitHub opens a blank issue; you decide which text to paste there.
- Find runners you've already unpacked on any drive from Add runners, move around with an Xbox-compatible controller.
- Check local readiness from Home, including per-adapter graphics capabilities and advisory compatibility guidance; preview save-backup differences and choose backup retention limits.
- Preview settings imports and choose which private sections to include in exports.
- Use a clean RMPCS-style interface with light, dark, and system modes, accent palettes, custom colors, and font choices.
- Collapse navigation with **Ctrl+B** and toggle the right-side activity drawer with **Ctrl+J**.
- Save named mod sets or Clean selections, preview enablement changes and recover interrupted moves without overwriting conflicts.
- Save actions stay visible in fixed page and dialog footers while settings and editor content scrolls; Activity docks beside the page without covering its actions.
- Use the clean cyan-to-pink VI icon throughout the app, installer and Discord release announcements; HD PNG and SVG artwork are included in the source. A single left click shows or hides the window. The tray menu offers Open/Hide, Add runners, Activity, Settings, Check for app updates, and Exit. Click the sidebar header or title-bar branding to open this repository.
- Minimize-to-tray and close-to-tray are optional settings. **Start with Windows** and **Start minimized to the tray** are separate choices in **Settings > Startup, window and tray**. The saved tray choice also applies when you open the app yourself, even when Windows autostart is off.

Settings > Appearance previews draft colors, fonts, and backgrounds before you save. **Theme default** uses matching botanical artwork for Grandaddy Purple, Kush After Dark, Sour Diesel, and Northern Lights Out, and a plain background for other themes. Existing saved pictures and **None** are kept. Windows High Contrast always hides wallpaper. Grandaddy Purple, Kush After Dark, Sour Diesel, and Northern Lights Out are optional themes. Chicle and Shrikhand are bundled optional heading fonts; the interface font is unchanged. The 4.2.0 edition selects Kush After Dark once on its first launch; it is also the default for new settings. The next theme you pick stays selected. Vice Nights is still available. Reset to defaults and palette imports are also drafts until saved. Use `.palette.json` to transfer only an accent to another compatible app; it does not include fonts, backgrounds or runner settings. Windows sign-in and opening minimized to the tray are separate settings and both take effect immediately.

This working copy has its own `%LOCALAPPDATA%\SimpLoaderVI` settings directory. Settings > App updates checks for new SimpLoaderVI releases and can install them from this repository (silently through Setup for installed copies, in place with a restore option for portable copies) and restarts the app; upstream Americas Launcher releases can never replace it.

Runner shortcuts hand off to an open standard SimpLoaderVI through a bounded local queue. A successful handoff does not mean the runner has started; check Activity when the launcher is busy. An already-open administrator copy does not accept queued shortcut requests. Launch from that copy’s Library instead.

Home and Library > **Runner insights** shows local installed and pinned versions. Publisher metadata is not queried. It also remembers which monitor to check for each runner; if that monitor cannot be identified, the runner's default remains in place. HDR and Advanced Color are read-only Windows observations, not a promise that a particular runner can output HDR.

Runner session summaries are off by default. If enabled, the last 40 tracked process results are stored only on this PC, outside settings exports and backups. You can clear them in Runner insights. Process duration does not measure frame time, and a detached child may outlive the launcher process. Use **Compare frame-time captures** in Runner insights to open two trusted local [PresentMon console CSVs](https://github.com/GameTechDev/PresentMon/blob/main/README-ConsoleApplication.md). The comparison uses MsBetweenPresents (milliseconds) from one application/process/swap chain per file; it does not measure displayed FPS or capture game data. Optional labels are session-only.

See [BUILD.md](BUILD.md) for building and the local executable, [local loader instructions](docs/LOCAL_LOADERS.md), and the [review and ranked roadmap](review/REVIEW_AND_ROADMAP.md).

The latest source includes ownership-checked cleanup and transactional save replacement. Remaining configuration and runner-installation hardening is described in the review. Storage checks use temporary fixtures, not real game data.

Download the per-user installer or self-contained portable ZIP from [GitHub Releases](https://github.com/remicks/SimpLoaderVI-Windows/releases). Both include .NET 10. Extract the entire portable ZIP before running `SimpLoaderVI.exe`; settings use `%LOCALAPPDATA%\SimpLoaderVI` in both formats. The installer offers desktop/Start Menu shortcuts and preserves settings and game data on uninstall.

Licensed under the [GNU GPL v3](LICENSE) (`GPL-3.0-only`), like upstream. Based on [isaac-btw/AmericasLauncher](https://github.com/isaac-btw/AmericasLauncher). Original documentation is preserved in [docs/UPSTREAM_README.md](docs/UPSTREAM_README.md). Shared control and theme resources were adapted from the user's RMPCS/RustyLlama apps; see [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md). No Degenerates Inc. branding appears in the application interface or icon.


## Import-only runner and mod management

**Add runners** on Home or in the tray imports a program or launch script already on your PC. Register a local EXE, CMD or BAT, or scan for existing unpacked runners. Nothing is downloaded, compiled or installed from a third-party publisher. Darner and ReVIctory pages accept an existing local executable; existing library entries, settings, saves and mods remain in place. Missing runtime components must be supplied locally.

Each Library entry retains launch options, personal data locations, and supported local management actions. Removing a registration does not delete the underlying files. Local mod imports accept supported files, folders and ZIPs; managed catalog and publisher-release lookups are no longer available. Import only trusted files; selecting a local file does not prove its authenticity or safety.

Saves retain local backup, import/export, restore and compatible-copy operations. Existing rollback data and configuration remain intact. No external save catalog or companion tool installer is offered.

Only SimpLoaderVI's own signed application update mechanism remains online. See the local loader guide for details and fixture-test instructions.
