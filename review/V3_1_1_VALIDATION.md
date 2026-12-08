# v3.1.1 validation

The VI identity is rebuilt from geometric vector paths: straightened outlines, consistent spacing and a cyan/blue/pink vertical gradient. Exports include SVG, a true vector-rendered 4096px PNG, a circle-safe 2048px Discord PNG, 1024px app PNGs and the existing 11-frame application / 8-frame tray ICO families. The earlier puppy background remains optional. App, taskbar, tray, installer, sidebar and title-bar references use the revised artwork. Discord avatar/footer will be pinned to the immutable artwork commit before the release tag is pushed.

Both sidebar branding and title-bar branding use a keyboard-focusable, theme-aware button opening the exact main repository URL through the existing browser-opening helper. Title-bar branding explicitly remains hit-testable inside WindowChrome. Caption buttons and navigation actions retain their existing handlers.

## Local evidence

- Release build: zero warnings/errors.
- 72 loader, 1661 shell and 507 storage checks passed (2240 app checks); 11 announcement safeguard tests will be repeated after the artwork URL is pinned.
- New branding fixtures verify PNG dimensions/transparency, two vector letterforms, nonempty artwork and zero visible pixels outside the Discord circular safe area.
- Production-XAML renders check both repository buttons' accessible names/focusability and viewport fit across dark/light, minimum/default sizes and Activity states. Existing fixed Save/footer checks pass. The 168 rendered images include direct/script states.
- Windows icon frames load through the native icon API. The changed app PNG also replaces the unused legacy puppy-named resource image, reducing that PNG from 2.47MB to 65.5KB.
- These are isolated WPF rendering / fixture checks. An actual browser click, live tray interaction, installed-app upgrade, high-DPI multi-monitor and real-game integration were not exercised. No user installation, settings, saves or mods were changed.

## Publication

Release workflow, public asset verification and automated Discord delivery will be recorded after publication. Prior published release tags remain unchanged.
