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

The first v3.1.0 release pipeline (47947780053, source 3748a2f) was cancelled before publication after final inspection found that damaged runtime metadata could throw from the new installed-library projection. No v3.1.0 release/assets were published; v3.0.7 remained latest. The unreleased candidate tag is corrected only after the added corrupt/missing-runtime fixtures pass. Published prior release tags stay unchanged.

## Release verification

Publication and asset hashes will be recorded after the tag workflow completes. Remaining prioritized review findings are in OPT_REVIEW_2026-12-07.md.
