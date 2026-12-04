# Source and asset notices

This project is derived from isaac-btw/AmericasLauncher. The upstream root LICENSE, source notices, translated documentation, and release-note history are retained. See LICENSE and docs/UPSTREAM_README.md.

ThemeStyles.xaml and ThemeCatalog.cs were adapted from the user's RustyLlama working copy, which shares the RMPCS control/theme system and carries a GNU GPL v3 root LICENSE. No fonts or company logos from those applications were copied. Windows fonts are referenced by family name with a Segoe UI fallback.

The pink-and-blue puppy icon was generated for this project at the user's direction and revised to use more realistic video-game-style features and Bowlby One-style lettering. The icon lettering is generated raster artwork; the application separately bundles the actual Bowlby One font for its UI. The full-resolution PNG is in src/AmericasLauncher/assets/simp-loader-vi.png. scripts/Build-Icon.ps1 packages the image into Windows ICO frames for 16, 20, 24, 32, 48, 64, 128, and 256 pixels.

The upstream root LICENSE and GPL-2.0-only source headers differ. Preserve these notices and verify upstream provenance before preparing redistribution notices; this work does not resolve that inconsistency.

## Bundled fonts

The heading fonts are bundled unmodified from the [Google Fonts repository](https://github.com/google/fonts) under the SIL Open Font License, Version 1.1. Each license, with its copyright and Reserved Font Names, is in `src/AmericasLauncher/assets/fonts/OFL-*.txt` and is copied to `licenses/` beside the executable.

| Font | Copyright | License file |
|---|---|---|
| Bowlby One | Copyright (c) 2011 by vernon adams; Reserved Font Names "Bowlby", "Bowlby One" and "Bowlby One SC" | `OFL-BowlbyOne.txt` |
| Rubik Mono One | Copyright 2015 The Rubik Project Authors | `OFL-RubikMonoOne.txt` |
| Bungee | Copyright 2023 The Bungee Project Authors | `OFL-Bungee.txt` |
