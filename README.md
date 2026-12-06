# SimpLoaderVI

[Source repository](https://github.com/remicks/SimpLoaderVI-Windows) · [Assistant instructions](AGENTS.md) · [Collaboration guide](CONTRIBUTING.md)

A .NET 10 Windows launcher for existing local loaders and supported compatibility runners.

- Add `.bat`, `.cmd`, and `.exe` loaders with saved arguments, working folders, and console options.
- Pin runners and local loaders as Home favorites; save named game setups for runners that use the shared game paths.
- Check local readiness from Home, including per-adapter graphics capabilities and advisory compatibility guidance; preview save-backup differences and choose backup retention limits.
- Preview settings imports and choose which private sections to include in exports.
- Use a clean RMPCS-style interface with light, dark, and system modes, accent palettes, custom colors, and font choices.
- Collapse navigation with **Ctrl+B** and toggle the right-side activity drawer with **Ctrl+J**.
- Use the Bowlby One "VI" application/tray icon throughout the app and installer. The tray menu offers Show/Hide, Local Loaders, Activity, Check for updates, and Exit.
- Minimize-to-tray and close-to-tray are optional settings; save them in **Settings > Appearance and tray**.

This working copy has its own `%LOCALAPPDATA%\SimpLoaderVI` settings directory. Settings > Check for updates installs new SimpLoaderVI releases from this repository (silently through Setup for installed copies, in place with a restore option for portable copies) and restarts the app; upstream Americas Launcher releases can never replace it.

See [BUILD.md](BUILD.md) for building and the local executable, [local loader instructions](docs/LOCAL_LOADERS.md), and the [review and ranked roadmap](review/REVIEW_AND_ROADMAP.md).

The latest source includes ownership-checked cleanup and transactional save replacement. Remaining configuration and runner-installation hardening is described in the review. Storage checks use temporary fixtures, not real game data.

Download the per-user installer or self-contained portable ZIP from [GitHub Releases](https://github.com/remicks/SimpLoaderVI-Windows/releases). Both include .NET 10. Extract the entire portable ZIP before running `SimpLoaderVI.exe`; settings use `%LOCALAPPDATA%\SimpLoaderVI` in both formats. The installer offers desktop/Start Menu shortcuts and preserves settings and game data on uninstall.

Licensed under the [GNU GPL v3](LICENSE) (`GPL-3.0-only`), like upstream. Based on [isaac-btw/AmericasLauncher](https://github.com/isaac-btw/AmericasLauncher). Original documentation is preserved in [docs/UPSTREAM_README.md](docs/UPSTREAM_README.md). Shared control and theme resources were adapted from the user's RMPCS/RustyLlama apps; see [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md). No Degenerates Inc. branding appears in the application interface or icon.
