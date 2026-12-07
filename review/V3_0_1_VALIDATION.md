# v3.0.1 validation and publication

Published December 7, 2026: https://github.com/remicks/SimpLoaderVI-Windows/releases/tag/v3.0.1. Tag source: 180a04c18e1e86e2bf3ee9ec8c03d6fb306bb19d.

## Implementation

- LocalLoaderService validates known native-Larp package locations without running scripts: nonempty compiled replacement shaders, SDL3.dll, bounded traversal and no-link checks. Shader/upscaler paths are explicit; first-run guidance explains possible compilation/input delay. Presence checks do not authenticate binaries or establish game compatibility.
- Auto Save lists registered destinations by stable identity and explicit existing saves folder, selects the current runner initially, checks for overlapping destinations and revalidates registrations before replacement. Load kept save uses the same registered install path without networking.
- RegisteredSaveInstall validates/stages archives, creates a verified original snapshot and swaps through SafeStorage. Failed archive/backup steps keep current saves. Retention preserves the fresh backup. Only the selected saves tree is replaced; sibling storage is not inferred, converted or copied. Restore backup remains the recovery action.

## Checks and limits

Local: Release build zero warnings/errors; 72 loader + 333 shell + 441 storage checks. The self-contained local packages compiled and matched their manifest; local publish emitted NU1900 audit-data access warnings. No new external dependencies were added.

CI: [Build 47901461676](https://github.com/remicks/SimpLoaderVI-Windows/actions/runs/47901461676), manually dispatched at v3.0.1, succeeded on the exact tag commit. Zero build warnings/errors; 72 loader + 333 shell + 452 storage checks (857 total). Junction tests unavailable in the local sandbox ran successfully on CI. Installer compilation, self-contained packaging and artifact upload passed.

Eight isolated production-XAML renders cover registered saves/local details in dark/light at minimum and normal sizes. Representative saves views and minimum local details were inspected; a misleading Save Garage heading over registered controls was corrected. Events were removed and real App/MainWindow startup was not used. New native dialogs, actual Larp/game integration, real save installs, installer upgrade/uninstall and self-update were not exercised. Storage/process tests used disposable fixtures only.

## Published assets

The tag-triggered release workflow did not create a run. The existing Build workflow was explicitly dispatched against the tag; its successful artifacts were downloaded and checked against SHA256SUMS.txt. All three files were attached to a draft and their GitHub digests/sizes checked before publication. No release workflow changes or tag rewriting were used.

| File | Bytes | SHA-256 |
|---|---:|---|
| SimpLoaderVI-v3.0.1-Setup-win-x64.exe | 58507671 | 7ee2ec0d77bcac99c866726a327756eae50f3bbe15c9f0104c28da8a99925abb |
| SimpLoaderVI-v3.0.1-Portable-win-x64.zip | 77418128 | ac751329591af7c0cb7934271420bfead70d2ea83d0e35e445e79d74d00782a0 |

The public installer and ZIP were downloaded again and matched SHA256SUMS.txt, GitHub digests and sizes. The manifest matched its own GitHub digest. The portable archive has 258 entries and no review marker or user config.json. GitHub's latest-release endpoint resolves to the public, non-prerelease v3.0.1. No downloaded package was executed or installed.
