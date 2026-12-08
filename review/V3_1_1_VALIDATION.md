# v3.1.1 validation

The VI identity is rebuilt from geometric vector paths: straightened outlines, consistent spacing and a cyan/blue/pink vertical gradient. Exports include SVG, a true vector-rendered 4096px PNG, a circle-safe 2048px Discord PNG, 1024px app PNGs and the existing 11-frame application / 8-frame tray ICO families. The earlier puppy background remains optional. App, taskbar, tray, installer, sidebar and title-bar references use the revised artwork. Discord avatar/footer are pinned to immutable artwork commit 0d5a5e1b4bcc7931ea0baedc7dcaabb4a41377be.

Both sidebar branding and title-bar branding use a keyboard-focusable, theme-aware button opening the exact main repository URL through the existing browser-opening helper. Title-bar branding explicitly remains hit-testable inside WindowChrome. Caption buttons and navigation actions retain their existing handlers.

## Local evidence

- Release build: zero warnings/errors.
- 72 loader, 1661 shell and 507 storage checks passed (2240 app checks); 11 announcement safeguard tests passed after the artwork URL was pinned.
- New branding fixtures verify PNG dimensions/transparency, two vector letterforms, nonempty artwork and zero visible pixels outside the Discord circular safe area.
- Production-XAML renders check both repository buttons' accessible names/focusability and viewport fit across dark/light, minimum/default sizes and Activity states. Existing fixed Save/footer checks pass. The 168 rendered images include direct/script states.
- Windows icon frames load through the native icon API. The changed app PNG also replaces the unused legacy puppy-named resource image, reducing that PNG from 2.47MB to 65.5KB.
- These are isolated WPF rendering / fixture checks. An actual browser click, live tray interaction, installed-app upgrade, high-DPI multi-monitor and real-game integration were not exercised. No user installation, settings, saves or mods were changed.

## Publication

Published latest stable [v3.1.1](https://github.com/remicks/SimpLoaderVI-Windows/releases/tag/v3.1.1) from d452d6fb9e37ff4480b5bd80b07511a625d3bf3d. [Release workflow 47956715580](https://github.com/remicks/SimpLoaderVI-Windows/actions/runs/47956715580) passed 72 loader, 1661 shell and 518 storage checks (2251 app checks, including junction coverage), plus 11 announcement safeguards. The automatic Discord delivery step completed successfully using the pinned circle-safe VI artwork. No additional manual announcement was sent.

Fresh public package downloads matched SHA256SUMS.txt and GitHub asset digests/sizes; the manifest matched its own asset digest. Portable had 258 entries, embedded assembly version 3.1.1 and no user/review configuration. The public pinned avatar was independently downloaded and byte-hash matched to the approved local export. Neither package was installed against user data. Prior published release tags remain unchanged; later documentation commits only record this evidence.

| Asset | Bytes | SHA-256 |
| --- | ---: | --- |
| SHA256SUMS.txt | 213 | f65661e282e35a9b26bad74cdf983478af40b897317ce826dc7e8b4b88bb438f |
| Portable ZIP | 75122691 | 7afba51813102b10c39e2296501d848ee41b15684b4c4773ccfac21a62b4b406 |
| Setup EXE | 56302390 | 071e00d71753c5949eee72c8d7721da60785889f86b18d18a7b6dd148c3ca7db |
