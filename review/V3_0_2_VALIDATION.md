# v3.0.2 validation and publication

Published December 7, 2026: https://github.com/remicks/SimpLoaderVI-Windows/releases/tag/v3.0.2. Source tag: 15c6e942a4ef36ec0f45f8c0bdf27e53e2397245.

## Scope

MainWindow.xaml places original Save buttons in non-scrolling page action bars: Darner, FoxHound, ReVIctory, local-loader editing, Appearance/presets and Home profiles. Original handlers, references and validation are retained; Darner/ReVIctory saves bind explicitly to their settings bodies' enabled state. Navigation already loads runner settings before these page actions can be used. Local actions follow the selected local entry/draft's visibility. Status text is bounded with full-text tooltips so long feedback cannot displace Save.

MainWindow.Setup.cs keeps popup preset saving in the fixed action row alongside Save and close/finish. The shared DialogLayout footer wraps buttons instead of placing them in scrolling content. Existing backup-settings, profile, repository and text-entry Save dialogs already use this layout; OS file-save dialogs keep their native actions.

## Validation

- Release build succeeded without warnings/errors. Local checks: 72 loader, 434 shell and 441 storage (947 total); local junction fixtures were unavailable.
- SaveActionLayoutChecks adds 101 checks using production XAML/styles/bindings: Save geometry at 1024x620 and 1360x860 in dark/light, no scrolling ancestor, stable positions after scrolling to the bottom, inherited Darner lock behavior, and fixed dialog Save with an oversized body.
- Twenty-four offscreen renders were generated for all six affected pages. Representative minimum-size ReVIctory, Settings and local-editor renders were visually inspected. The fixture removes event handlers and never starts the real App/MainWindow or reads user settings.
- [Release workflow 47907114237](https://github.com/remicks/SimpLoaderVI-Windows/actions/runs/47907114237) passed all suites (72 + 434 + 452 = 958, including junction fixtures), both package builds, checksum verification and publication. A redundant manually dispatched build was canceled after the tag-triggered release run was confirmed active.
- Native popup clicking, mixed-DPI/multi-monitor behavior, real installer/update operation and game integration were not tested for this patch. No real user installation or data was changed by tests.

## Public packages

| File | Bytes | SHA-256 |
|---|---:|---|
| SimpLoaderVI-v3.0.2-Setup-win-x64.exe | 58514300 | 7ac527e81b47d19fe296481400cec3ac0e037ea11faa69894bdbbb1fb5a6c9d6 |
| SimpLoaderVI-v3.0.2-Portable-win-x64.zip | 77418963 | 8a6a9e034f9d9a9877aebae79c5cb3cf7b6d93572b445976c8cfb8bde7c64b76 |

Both public downloads matched SHA256SUMS.txt, GitHub's asset digests and recorded sizes. The manifest matched its own GitHub digest. The portable archive has 258 entries and no review marker or user config.json. The latest endpoint resolves to public, stable v3.0.2. Neither package was installed or executed during verification.
