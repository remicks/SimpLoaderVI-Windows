# Completed six-recommendation rollout

All six recommendations were authorized for implementation and commit/push/publish on December 7, 2026, and shipped in four independent patch releases. Published tags were not moved; later documentation commits only record verification.

| Release | Scope | Source commit | Successful release workflow | CI checks |
|---|---|---|---|---:|
| [v3.0.4](https://github.com/remicks/SimpLoaderVI-Windows/releases/tag/v3.0.4) | Save feedback and remembered pages | `2dcd4dc52439d1776fce4cdc2e436de082e3efeb` | [47930899947](https://github.com/remicks/SimpLoaderVI-Windows/actions/runs/47930899947) | 1546 |
| [v3.0.5](https://github.com/remicks/SimpLoaderVI-Windows/releases/tag/v3.0.5) | Selected readiness and operation history/retry | `61c21362865f15bde48efa5683a4c3e2827bdd15` | [47932859707](https://github.com/remicks/SimpLoaderVI-Windows/actions/runs/47932859707) | 1557 |
| [v3.0.6](https://github.com/remicks/SimpLoaderVI-Windows/releases/tag/v3.0.6) | Named mod sets, backups and recovery | `4829777dda39356ce6bab7b4e69fc645ca3dbcb3` | [47935734414](https://github.com/remicks/SimpLoaderVI-Windows/actions/runs/47935734414) | 1581 |
| [v3.0.7](https://github.com/remicks/SimpLoaderVI-Windows/releases/tag/v3.0.7) | Standalone runner setup profiles | `46843932228a0d3e81b89e9b2bc259c9bb06b628` | [47938498948](https://github.com/remicks/SimpLoaderVI-Windows/actions/runs/47938498948) | 1605 |

## Final validation

- Final Release build: zero warnings/errors. Local suites: 72 loader, 1028 shell, 494 storage = 1594 passed. CI additionally passed the junction fixtures unavailable locally: 505 storage, 1605 total.
- Actual disposable EXE/BAT/CMD execution; isolated WPF editor checkpoints/Revert; invalid UI-memory normalization; bounded persisted/redacted history; failed outcome propagation and changed retry definition refusal; read-only target readiness.
- Mod fixtures cover verified backups, intact file/folder moves, no-overwrite rollback, interrupted change recovery, unaffected/new mods, traversal/missing/duplicate boundaries, cancellation, unsafe backup roots, invalid journals and a conflict introduced after backup.
- Linked-path refusals in the new adapters were inspected in source; the underlying storage helpers also passed CI junction fixtures.
- Standalone adapter fixtures cover known-key-only capture, defaults, no-op behavior, exact-byte/hash-checked Undo, corrupt-before-data refusal, partial-write rollback, later external edits, metadata-only Keep current, missing-file recovery, unsafe keys/newlines/executable targets, profile migration and prevention of generic launching.
- Production-XAML layout matrix: all ten pages, dark/light, 1024x620 and 1360x860, Activity open/closed, top/bottom renders. Fixed save/revert actions and targeted fields remain within their page; shared six-action footer geometry passes with oversized content. Representative renders were visually inspected.
- Real user settings/game data/installed software were not used as fixtures. Native tray/dialog interactions, real provider/game integrations, mixed-DPI/multi-monitor behavior and installed upgrade/uninstall remain untested. Offscreen renders strip native events; they are not interactive acceptance tests.
- Retry callbacks remain session-only. History persists result metadata without arguments/environment snapshots. Readiness checks do not install, download or launch.
- Mod sets manage enablement only; they do not assert load order or compatibility. External removals/conflicts may require manual backup recovery. Standalone setups accept UTF-8 text/INI settings only and never launch automatically. Game-library v2 files are preserved read-only by older builds rather than silently overwritten.

## Public downloads

Fresh downloads of every release matched its SHA256SUMS.txt, GitHub asset digests and byte sizes. Each manifest matched its own digest. Each portable ZIP contained 258 entries, without a user config.json or review marker. Latest stable was confirmed as v3.0.7 after its publication; earlier versions were confirmed latest at the time they shipped. Packages were inspected without installing them.

| Release asset | Bytes | SHA-256 |
|---|---:|---|
| v3.0.4 / SHA256SUMS.txt | 213 | `eddad787a7ddf4cd62b831998d4d7bea6c015a60051e18a8ceaaeee071bd8a90` |
| v3.0.4 / SimpLoaderVI-v3.0.4-Portable-win-x64.zip | 77426833 | `360427c638436993c7ba43958821c58a33126cfe00713761a26ad53674ba6875` |
| v3.0.4 / SimpLoaderVI-v3.0.4-Setup-win-x64.exe | 58514629 | `551b5806ba1f4d12443b521fc1694e78de894cf1c330fb815a0d49823c85db88` |
| v3.0.5 / SHA256SUMS.txt | 213 | `cb4da7ba6b8d3a767fa0e66a6c815a85cdc52176c64febf0b50df26897f29963` |
| v3.0.5 / SimpLoaderVI-v3.0.5-Portable-win-x64.zip | 77434856 | `8384f1e1757b45ed1176f6a61903576e7a48b6864b5a6e1f26dddbaf0c908bc2` |
| v3.0.5 / SimpLoaderVI-v3.0.5-Setup-win-x64.exe | 58531728 | `5b1f5ba2d418b51b6249ed0c12ebec33bce9cfb2894fa21bbfb0652925a204e6` |
| v3.0.6 / SHA256SUMS.txt | 213 | `8cef5974322182019442885dbc7b09b2cc07256dbf7395f79a4ca2fc2f09b70e` |
| v3.0.6 / SimpLoaderVI-v3.0.6-Portable-win-x64.zip | 77443957 | `b4d8ec057d464b1a5e06739b74667721de628136a19a8ce5c118b31caf66cb26` |
| v3.0.6 / SimpLoaderVI-v3.0.6-Setup-win-x64.exe | 58529939 | `79673d05394d06c691caf15fa1e81862994b9c151d2b42cbb9c5a7e3aa78003c` |
| v3.0.7 / SHA256SUMS.txt | 213 | `1fde34c7294d42f21b16847a1298ad3c4c8cc2a1be42764d70d32fef94fce3b4` |
| v3.0.7 / SimpLoaderVI-v3.0.7-Portable-win-x64.zip | 77454637 | `f1b9e590faf29d324c11e51fdb6c0209f224c05ffb13f228ad60e7038c1a12cb` |
| v3.0.7 / SimpLoaderVI-v3.0.7-Setup-win-x64.exe | 58541183 | `0ffd0a4d88d5e44db9b35cc1b7a73119b8eb62a0a5d23d6e379d4232c6904902` |

Maintenance follow-up: the pinned GitHub Actions report Node 20 deprecation while the runner forces Node 24. All release workflows passed; review newer pinned revisions separately. Credentials were not committed or removed. No agent/local-model delegation was used.
