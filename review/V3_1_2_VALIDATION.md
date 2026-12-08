# SimpLoaderVI v3.1.2 validation

## Changes

- Dedicated Library pages replace navigation into the Add runners editor. Stable per-runner identities own drafts, checkpoints, expansion and scrolling. Footer Save/Revert/Launch/owned Stop remain outside scrolling, including long error states. Favorites and tray launches resolve explicit runner targets.
- Icon choices use theme-aware selected/focus tiles; checkbox and switch templates present visual content correctly. Dark/light isolated production-XAML checks cover all eleven page layouts at minimum/default window sizes with Activity open/closed.
- Ordinary ReVIctory Save reuses the recoverable settings adapter with a separate, per-target journal. Failed second writes restore both originals. Incomplete saves recover before editing/launch, committed records do not undo successful saves, and external edits refuse recovery rather than being overwritten. Named-setup Undo records stay independent. Unknown settings, game executable selection and save-profile selection remain preserved.
- Setup Apply/Undo/Keep recheck busy state after all confirmation dialogs; target mappings are rechecked before asynchronous writes.
- Native validation and readiness capture UI values before background inspection. Validation holds the file-work guard, offers Cancel check only on the target runner, and rechecks saved identity/busy state after awaiting. Cancellation is cooperative at shader entries; the two-minute validation and 30-second advisory-readiness budgets cannot interrupt an individual blocked OS filesystem call. No process starts and no configuration is saved on a canceled validation step.
- Four unreferenced private helpers were removed after checking source, XAML, scripts and reflective/native entry points. The sole application GetMethod use refreshes a framework ComboBox; native entry points are graphics probe DLL imports. No candidate helpers were referenced there.

## Local checks

- Release compilation completed without code warnings/errors before package restoration.
- 75 local-loader checks passed, including actual disposable .exe/.bat/.cmd processes, cancellation and native-package validation.
- 2,033 shell checks passed, including independent drafts, refreshed checkpoints, owned Stop/Cancel, checkbox visual labels and themed icons, minimum-size/scrolling footer checks and long error text.
- 517 storage checks passed. Ten new ordinary-save checks exercise second-write rollback, independent named Undo, committed/interrupted recovery, external-edit conflicts and externally removed settings.
- All 11 Discord preparation safeguards passed; no manual test announcement was sent.
- A 1,001-shader local fixture took approximately 2.3 seconds to inspect. This is a local storage measurement, not a startup/FPS benchmark or a claim that total validation IO became faster.
- The tracked-text scan found zero private-key/GitHub-token patterns and zero permissive TLS callbacks. Pattern matching is not a complete secret/security audit.

## Packages and publication

Self-contained Windows x64 installer and portable ZIP compiled successfully with `Build-Release.ps1 -Version 3.1.2`. Portable assembly version is 3.1.2.0. All 258 ZIP files were compared by SHA-256 with the published local payload; no user configuration/review marker was included. Both package hashes matched SHA256SUMS.txt.

Local package evidence (CI-built public packages are checked separately below):

| File | Bytes | SHA-256 |
|---|---:|---|
| Setup | 56,281,587 | `13d1eb6245e913b719cd7b6599d9fa0c393480655a9b40ace75914f553ab04af` |
| Portable | 75,128,401 | `ac752b5d555cfbb26cd9e4818cf2defb7caa106f66bfdeb05c6ff8efe0f09332` |

Package restoration initially reported NU1900 because the shared vulnerability HTTP cache was inaccessible. Re-running the vulnerability query with a task-local writable HTTP cache completed successfully and reported no vulnerable packages. This is a package-source query, not an audit of downloaded runners or platform runtime components.

Published as latest stable [v3.1.2](https://github.com/remicks/SimpLoaderVI-Windows/releases/tag/v3.1.2) from `c3ba778ab54df8455b77a9b6680b634e49c64a53`. [Release workflow 47967167690](https://github.com/remicks/SimpLoaderVI-Windows/actions/runs/47967167690) succeeded: 75 loader, 2,033 shell and 528 storage checks (2,636 app checks, including junction fixtures), plus 11 announcement safeguards. Main build 47967159069 also succeeded. The automatic Discord release announcement completed successfully with the VI avatar; no extra test message was dispatched.

Fresh public downloads matched all three GitHub asset digests/sizes and both checksum-manifest entries. Portable assembly version was independently read as 3.1.2.0; its 258 file paths contained no user config/review markers. The tag resolves to the exact release workflow source commit above.

| Public asset | Bytes | SHA-256 |
|---|---:|---|
| Setup | 56,301,877 | `5446832aa2107106a55a581c00675f562da29d9d754ff2e8544a162dfd82f024` |
| Portable | 75,135,725 | `83f7ee871639de5c258490f517039c6501d044a6a30284470d7bd0e297e38078` |
| SHA256SUMS.txt | 213 | `3e2d7728ea8d5a662de94042afabce30dfba7d5f654a81feeb88334eb4a27e45` |

CI emitted Node.js 20 deprecation annotations for existing pinned Actions that GitHub ran under Node.js 24. All jobs passed; workflow pin updates were not included in this application patch.

## Remaining limits

Tests use disposable fixtures and isolated WPF renders. No real saves/mods/loader registrations or actual installation were modified. Native interactive game, tray/keyboard, installer upgrade/uninstall, high DPI and multiple-monitor testing remain unperformed. Eleven junction fixtures cannot execute on this local host; the Windows CI runner exercises them. English fallback text still needs human translation review. Releases remain unsigned; hashes verify package consistency, not an independently trusted publisher identity.
