# Source and asset notices

This project is derived from isaac-btw/AmericasLauncher. The upstream root LICENSE, source notices, translated documentation, and release-note history are retained. See LICENSE and docs/UPSTREAM_README.md.

ThemeStyles.xaml and ThemeCatalog.cs were adapted from the user's RustyLlama working copy, which shares the RMPCS control/theme system and carries a GNU GPL v3 root LICENSE. No fonts or company logos from those applications were copied. Windows fonts are referenced by family name with a Segoe UI fallback.

The current VI monogram is original geometric vector artwork refined from a generated design concept at the user's request. `art/vi-logo.json` defines its two outlined letterforms and Vice Nights gradient; `scripts/Build-Tray-Icon.ps1` renders every native size directly from that geometry. It also exports `art/vi-logo.svg`, a 4096px HD PNG and a 2048px circle-safe Discord avatar. This mark does not use a font. The generated reference concept is retained as `art/vi-logo-concept.png`.

The earlier puppy artwork remains available as an optional background. Its source master is `art/simp-loader-vi-puppy-hd.png`; `scripts/Build-Puppy-Background.ps1` builds the Sad Puppy background. It is not the current application, installer or announcement logo.

SimpLoaderVI is licensed under the GNU General Public License version 3 only (GPL-3.0-only); see LICENSE. Upstream AmericasLauncher replaced its GPL v2 LICENSE with GPL v3 on 2026-12-02 and states GPL-3.0-only in its README; its source files still carried GPL-2.0-only headers. SimpLoaderVI was derived after that change, and its source headers were updated to GPL-3.0-only on 2026-12-05 to match.

## Save Garage (not bundled)

[Save Garage](https://github.com/NotHGM/save-garage) by NotHGM and CoreyLyu76 is GPL-3.0 software with additional terms in its NOTICE. SimpLoaderVI contains none of its code: the Saves page downloads its official Windows release on request, checks it against the release's signed checksums, and runs it as a separate program. Its own licence and notices come with that download.

## Bundled fonts

The shared optional interface fonts (Barlow, Rajdhani, Atkinson Hyperlegible, Lato, Poppins, Hind, PT Sans, Oxygen, Outfit, Sora, IBM Plex Sans, Source Sans 3, Montserrat and Space Grotesk) use the SIL Open Font License 1.1. The binaries match the app-family bundle; source and SHA-256 records are in `src/SimpLoaderVI/assets/fonts/family-font-provenance.json`. Each family’s copyright and license ship in the corresponding `licenses/OFL-*.txt` file.

The heading fonts are bundled unmodified from the [Google Fonts repository](https://github.com/google/fonts) under the SIL Open Font License, Version 1.1. Each license, with its copyright and Reserved Font Names, is in `src/SimpLoaderVI/assets/fonts/OFL-*.txt` and is copied to `licenses/` beside the executable.

| Font | Copyright | License file |
|---|---|---|
| Bowlby One | Copyright (c) 2011 by vernon adams; Reserved Font Names "Bowlby", "Bowlby One" and "Bowlby One SC" | `OFL-BowlbyOne.txt` |
| Rubik Mono One | Copyright 2015 The Rubik Project Authors | `OFL-RubikMonoOne.txt` |
| Bungee | Copyright 2023 The Bungee Project Authors | `OFL-Bungee.txt` |
| Chicle | Angel Koziupa and Alejandro Paul; Reserved Font Name "Chicle" | [OFL-Chicle.txt](https://github.com/google/fonts/blob/99c71a05dd6b9e1224bd42d3ecef52ad91f72f65/ofl/chicle/OFL.txt) |
| Shrikhand | Copyright (c) 2015 Jonny Pinhorn | [OFL-Shrikhand.txt](https://github.com/google/fonts/blob/99c71a05dd6b9e1224bd42d3ecef52ad91f72f65/ofl/shrikhand/OFL.txt) |

Chicle and Shrikhand were obtained from Google Fonts commit `99c71a05dd6b9e1224bd42d3ecef52ad91f72f65`. SHA-256 for the exact bundled files:

- `Chicle-Regular.ttf`: `2c82494b86d3f03821284d60f2209a33218adde0dad7133ce3eb063b4363372b`
- `OFL-Chicle.txt`: `f27cbf1055db7b9dd80bce5cd12b462f2d9ed7313d84dd8bfef1ddd2b61bdfc5`
- `Shrikhand-Regular.ttf`: `8ba32f6d6a96fb8dbc92fc1acfbc4d2123d5348063d89b2c3dd784e7afcb81af`
- `OFL-Shrikhand.txt`: `325e890b8b26fe0a683c3ba24c506d902bdd7034d9c47bd7fa2bb72b5433b9c9`

## Theme artwork

The optional built-in botanical images for Grandaddy Purple, Kush After Dark, Sour Diesel, and Northern Lights Out are original generated artwork for SimpLoaderVI. They are stored locally as optimized 1920×1080 JPEG resources and are not fetched when the app runs.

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

Inter (static regular and bold) is bundled from [Inter 4.1](https://github.com/rsms/inter/releases/tag/v4.1), under the SIL Open Font License 1.1. See `assets/fonts/OFL-Inter.txt`.
