# SimpLoaderVI

[Private source repository](https://github.com/remicks/SimpLoaderVI-Windows) · [Assistant instructions](AGENTS.md) · [Collaboration guide](CONTRIBUTING.md)

A .NET 10 Windows launcher for existing local loaders and supported compatibility runners.

- Add `.bat`, `.cmd`, and `.exe` loaders with saved arguments, working folders, and console options.
- Use a clean RMPCS-style interface with light, dark, and system modes, accent palettes, custom colors, and font choices.
- Collapse navigation with **Ctrl+B** and toggle the right-side activity drawer with **Ctrl+J**.
- Use the pink-and-blue puppy application/tray icon. The tray menu offers Show/Hide, Local Loaders, Activity, Check for updates, and Exit.
- Minimize-to-tray and close-to-tray are optional settings; save them in **Settings > Appearance and tray**.

This working copy has its own `%LOCALAPPDATA%\SimpLoaderVI` settings directory. Launcher self-updates stay unavailable until a release repository for SimpLoaderVI is configured; upstream Americas Launcher releases cannot replace this app automatically.

See [BUILD.md](BUILD.md) for building and the local executable, [local loader instructions](docs/LOCAL_LOADERS.md), and the [review and ranked roadmap](review/REVIEW_AND_ROADMAP.md).

The inherited save import, reset, and cache deletion features have unresolved data-loss risks described in the review. Those functions were inspected and tested only with temporary fixtures, not real game data. This is a local development build, not a published release.

Based on [isaac-btw/AmericasLauncher](https://github.com/isaac-btw/AmericasLauncher). Original documentation is preserved in [docs/UPSTREAM_README.md](docs/UPSTREAM_README.md). Shared control and theme resources were adapted from the user's RMPCS/RustyLlama apps; see [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md). No Degenerates Inc. branding appears in the application interface or icon.