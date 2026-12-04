# Current handoff

## Implemented and verified

- SimpLoaderVI .NET 10 Windows source, independent data identity, and an upstream-update guard.
- Local .bat/.cmd/.exe loaders with saved arguments/working folders and validation.
- RMPCS/RustyLlama-style controls and themes, appearance/tray preferences, collapsible navigation, and right-side activity.
- Pink/blue sad puppy artwork with more realistic video-game-style features and Bowlby One-style block SimpLoader VI lettering; cyan-to-pink vertical gradient. The 1254x1254 PNG and eight-size ICO are source assets.
- **P0 fixes (2026-12-04):** ownership-checked cleanup and transactional save import/restore via `Services/SafeStorage.cs`; storage operations are refused while a game, loader, install or save job is active. Details in `REVIEW_AND_ROADMAP.md`.
- **Default look is now Vice Nights:** an 80s Miami night theme (deep violet surfaces, hot-pink accent with glow, neon-cyan nav marker, sunset title stripe, cyan-to-pink brand lettering, horizon glow). Dark and light variants pass the contrast checks. Existing configs keep their saved preset. Release notes now use theme brushes (they were unreadable in light mode).
- **Heading fonts:** Settings > Appearance > Heading font offers Bowlby One (default), Rubik Mono One, Bungee, or the interface font, for page titles and the brand lettering. The fonts are bundled from Google Fonts under the SIL OFL 1.1 with their licenses (THIRD-PARTY-NOTICES.md). The sidebar brand shrinks to fit wide fonts. All three were rendered in isolation; saved configs with an unknown heading font fall back to Bowlby One.
- 56 loader checks, 168 shell checks and 52 storage checks passed (storage checks use disposable fixtures under %TEMP%, including real junctions). The source and final Windows x64 framework-dependent package build successfully.
- Main pages and Keybinds XAML were rendered in isolation. Full interactive app/tray, real game behavior, multi-monitor DPI, and real Windows high-contrast switching remain unverified.

## Start here next

1. Address the P1 items: configuration recovery, operation coordination, verified/staged runner downloads (FoxHound still deletes its install before extracting), explicit save-title selection, and runner-kind/offline state.
2. Interactively confirm the new Cool Start/cache/save dialogs and the Vice Nights look in the running app (only isolated renders were checked).
3. Complete interactive Windows validation, then work through the ranked feature roadmap only when the user authorizes implementation.

Keep native process/IO tests confined to disposable fixtures. Do not run destructive checks against actual saves/mods/cache roots. Build outputs and rendered evidence are ignored; regenerate them locally when needed.

## Collaboration and source hosting

Read `../AGENTS.md` and `../CONTRIBUTING.md`. Use separate branches/worktrees for simultaneous assistant work and preserve unrelated changes. The initial local checkpoint is commit `8dcc19e`.

Private source repository: [remicks/SimpLoaderVI-Windows](https://github.com/remicks/SimpLoaderVI-Windows). Repository identity and private visibility were verified before the source upload. No release/tag/public deployment or additional integration access has been authorized. The app's update source remains disabled regardless of private source hosting.

`CHECKPOINT.md` is the historical pause snapshot; this file and the completed review supersede its pending-review/build instructions.
