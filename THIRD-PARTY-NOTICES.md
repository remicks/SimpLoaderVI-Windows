# Source and asset notices

This project is derived from isaac-btw/AmericasLauncher. The upstream root LICENSE, source notices, translated documentation, and release-note history are retained. See LICENSE and docs/UPSTREAM_README.md.

ThemeStyles.xaml and ThemeCatalog.cs were adapted from the user's RustyLlama working copy, which shares the RMPCS control/theme system and carries a GNU GPL v3 root LICENSE. No fonts or company logos from those applications were copied. Windows fonts are referenced by family name with a Segoe UI fallback.

The pink-and-blue puppy icon was generated for this project at the user's direction and revised to use more realistic video-game-style features and Bowlby One-style lettering. The icon lettering is generated raster artwork; the application separately bundles the actual Bowlby One font for its UI. The full-resolution PNG is in src/SimpLoaderVI/assets/simp-loader-vi.png and is used as the installer art.

Inside the app, the title bar and sidebar show src/SimpLoaderVI/assets/simp-loader-vi-puppy.png, a 512x512 copy of the same puppy without lettering, cut from a 1254x1254 master made for this project at the user's direction. That master is kept as art/simp-loader-vi-puppy-hd.png; scripts/Build-Puppy-Background.ps1 draws it on a Vice Nights sky with a horizon grid for the "Sad Puppy" window background (src/SimpLoaderVI/assets/backgrounds/13-sad-puppy.jpg).

The notification-area (tray) icon is a plain "VI" drawn from the real Bowlby One glyph outlines (SIL OFL 1.1, see Bundled fonts) with a cyan #4FF0F5 to pink #FF4FAE gradient and a #120822 outline. scripts/Build-Tray-Icon.ps1 renders it from the bundled font into src/SimpLoaderVI/assets/simp-loader-vi-tray.png (1024 px), simp-loader-vi-tray.ico (16 to 256 px, eight sizes) and simp-loader-vi.ico (the same plus 40, 72 and 96 px). simp-loader-vi.ico is the window, taskbar, executable and installer icon.

SimpLoaderVI is licensed under the GNU General Public License version 3 only (GPL-3.0-only); see LICENSE. Upstream AmericasLauncher replaced its GPL v2 LICENSE with GPL v3 on 2026-12-02 and states GPL-3.0-only in its README; its source files still carried GPL-2.0-only headers. SimpLoaderVI was derived after that change, and its source headers were updated to GPL-3.0-only on 2026-12-05 to match.

## Save Garage (not bundled)

[Save Garage](https://github.com/NotHGM/save-garage) by NotHGM and CoreyLyu76 is GPL-3.0 software with additional terms in its NOTICE. SimpLoaderVI contains none of its code: the Saves page downloads its official Windows release on request, checks it against the release's signed checksums, and runs it as a separate program. Its own licence and notices come with that download.

## Bundled fonts

The heading fonts are bundled unmodified from the [Google Fonts repository](https://github.com/google/fonts) under the SIL Open Font License, Version 1.1. Each license, with its copyright and Reserved Font Names, is in `src/SimpLoaderVI/assets/fonts/OFL-*.txt` and is copied to `licenses/` beside the executable.

| Font | Copyright | License file |
|---|---|---|
| Bowlby One | Copyright (c) 2011 by vernon adams; Reserved Font Names "Bowlby", "Bowlby One" and "Bowlby One SC" | `OFL-BowlbyOne.txt` |
| Rubik Mono One | Copyright 2015 The Rubik Project Authors | `OFL-RubikMonoOne.txt` |
| Bungee | Copyright 2023 The Bungee Project Authors | `OFL-Bungee.txt` |

## Background pictures

The window backgrounds (Settings > Appearance > Background) are in `src/SimpLoaderVI/assets/backgrounds`. Each was cropped and resized to 1920x1080; the four marked "graded" were also recoloured with a violet-to-pink gradient map to match the Vice Nights palette.

| File | Source | Licence |
|---|---|---|
| `01-neon-grid-sunset.jpg` | [Neon Lights 80s Tron Scene Front Sunset](https://commons.wikimedia.org/wiki/File:Neon_Lights_80s_Tron_Scene_Front_Sunset.png), Wikimedia Commons | CC0 1.0 |
| `02-retro-cloudy-sunset.jpg` (graded) | [Retro cloudy sunset](https://commons.wikimedia.org/wiki/File:Retro_cloudy_sunset_(27717422803).jpg), Wikimedia Commons | CC0 1.0 |
| `03-retro-sunrise-lake.jpg` (graded) | [Retro Sunrise over lake](https://commons.wikimedia.org/wiki/File:Retro_Sunrise_over_lake_(28333272325).jpg), Wikimedia Commons | CC0 1.0 |
| `04-sunset-3.jpg` (graded) | [Sunset 3](https://commons.wikimedia.org/wiki/File:Sunset_3_(27717445273).jpg), Wikimedia Commons | CC0 1.0 |
| `05-retro-car-sunset.jpg` (graded) | [Retro Car At Sunset](https://commons.wikimedia.org/wiki/File:Retro_Car_At_Sunset_(Unsplash).jpg), Wikimedia Commons | CC0 1.0 |
| `06-tropical-beach.jpg` | [rawpixel 3294981](https://www.rawpixel.com/image/3294981/free-photo-image-sea-arecaceae-beach), rawpixel public-domain collection | CC0 1.0 |
| `07-palms-purple.jpg` | [rawpixel 3300420](https://www.rawpixel.com/image/3300420/free-photo-image-tropical-palm-tree-arecaceae), rawpixel public-domain collection | CC0 1.0 |
| `08-evening-palms.jpg` | [rawpixel 3303880](https://www.rawpixel.com/image/3303880/free-photo-image-palm-tree-tree-silhouette-nature), rawpixel public-domain collection | CC0 1.0 |
| `09-sunset-grid.jpg`, `10-neon-skyline.jpg`, `11-palm-coast.jpg`, `12-wireframe-mountains.jpg` | Drawn for SimpLoaderVI (generated with WPF drawing code) | Same as this project |
| `13-sad-puppy.jpg` | The project's text-free puppy (art/simp-loader-vi-puppy-hd.png) on a drawn Vice Nights sky, built by scripts/Build-Puppy-Background.ps1 | Same as this project |

## Release announcement automation

The reusable Discord workflow and announcement preflight/layout were adapted from [remicks/RMPCS-Windows](https://github.com/remicks/RMPCS-Windows), licensed under GNU GPL v3. Source blob references and setup instructions are in `.github/ANNOUNCEMENTS.md`. The pinned GitHub-to-Discord action runs only in GitHub Actions; no webhook URL or notification dependency is bundled with the desktop app.
