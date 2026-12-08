# VI identity artwork

- `vi-logo.json`: authoritative geometric paths and cyan/blue/pink palette.
- `vi-logo.svg`: scalable transparent vector export.
- `vi-logo-hd.png`: 4096 x 4096 transparent HD export, rendered directly from the vector geometry.
- `vi-logo-concept.png`: generated design reference; the final shipped mark is the clean vector refinement.
- `../src/SimpLoaderVI/assets/simp-loader-vi-discord.png`: 2048 x 2048 transparent avatar, with safe margins for Discord's circular crop.
- App/tray PNGs and multi-resolution ICOs are in `../src/SimpLoaderVI/assets`.

Rebuild with `./scripts/Build-Tray-Icon.ps1` on Windows. Each native size is rendered from geometry, not enlarged from a small image. The ICOs preserve 11 application sizes and 8 tray sizes, including 16-256 px and intermediate display-scaling frames. UI heading fonts remain unchanged and are independent from this custom logo.
