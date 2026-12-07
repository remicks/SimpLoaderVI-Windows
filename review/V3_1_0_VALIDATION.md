# v3.1.0 validation

## Local checks - December 7, 2026

- Release build: zero warnings/errors.
- LocalLoaderChecks: 72 passed, including actual disposable EXE/BAT/CMD execution; no real game launched.
- ShellChecks: 1334 passed. Includes installed projection/icon persistence/import, repository manifest/URL/fallback/native-launch guards, corrupt/incomplete runtime evidence, compact-selector binding, script/direct-mode helpers, theme contrast and 168 production-XAML images (160 page/scroll combinations plus eight direct-Larp variants).
- StorageChecks: 507 passed. Includes old-export private-metadata preservation and cross-runner mods.disabled/save-folder conflict fixtures. Junction fixtures skipped locally because mklink /J is unavailable; release CI runs those checks.
- NuGet dependency audit: no known vulnerable packages reported against nuget.org. Tracked-text private-key/GitHub-token pattern scan: zero matches.
- Live read-only Cargo metadata checks: larpcity/larp and iceboerg00/larp-amd -> CNF/Larp; SandBar-developer/VIctory-SandBar -> VIctory. Only public JSON manifests inspected; no foreign source/build script executed.
- Desktop automation could not initialize (managed runtime missing a usable CODEX_CLI_PATH). Layout checks use isolated production-XAML rendering and explicit helper/binding execution, not an interactive user installation. No real settings, saves, mods or installations were changed.

The final small navigation-scroll and post-import protection-refresh additions were inspected and rebuilt; release CI repeats every check suite on the tagged source. Full native keyboard/tray, high-DPI/multi-monitor, installer upgrade/uninstall, actual CNF/VIctory builds and game integration remain untested.

The first v3.1.0 release pipeline (47947780053, source 3748a2f) was cancelled before publication after final inspection found that damaged runtime metadata could throw from the new installed-library projection. No v3.1.0 release/assets were published; v3.0.7 remained latest. After the added corrupt/missing-runtime fixtures passed locally, the unpublished candidate tag was corrected to 5c3226f519b9e93be35d04ea08eebf7f8743719f. Published prior release tags stay unchanged.

## Release verification

Published as latest stable at https://github.com/remicks/SimpLoaderVI-Windows/releases/tag/v3.1.0 from source 5c3226f519b9e93be35d04ea08eebf7f8743719f. Release workflow 47948681687 completed successfully. Tagged-source CI passed 72 loader + 1334 shell + 518 storage checks = 1924, including the junction fixtures unavailable locally.

Fresh public downloads matched both SHA256SUMS.txt and each GitHub release-asset digest/size. The manifest itself also matched its GitHub digest. Portable contained 258 entries, the required self-contained runtime/catalog/licenses, assembly version 3.1.0 and no user configuration/review markers. Neither package was installed or launched against real user data.

| Asset | Bytes | SHA-256 |
| --- | ---: | --- |
| SHA256SUMS.txt | 213 | 4bd39b8089182d14f4e1c90905f2e0f27a1cf5dd03c86b3ae7a3fe942f995b6f |
| Portable ZIP | 77469902 | fd33709038a6edc96a9018108b6459ad2b81e66296906560cd2366dacb17a5aa |
| Setup EXE | 58553349 | 5cab2e248d14f630ba581fb5398e65bc29e18fd6b0b65cf31e3efac34bcae0ca |

The published v3.1.0 tag remains on this source commit; subsequent documentation commits only record verification. Remaining prioritized review findings are in OPT_REVIEW_2026-12-07.md.
