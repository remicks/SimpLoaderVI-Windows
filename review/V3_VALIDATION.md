# v3.0.0 validation record

## Published release verification

Published December 7, 2026 as the latest stable, non-draft, non-prerelease: https://github.com/remicks/SimpLoaderVI-Windows/releases/tag/v3.0.0. Tag commit: 359253a58a50969bf059c459206391cb6c0ce329. Release workflow https://github.com/remicks/SimpLoaderVI-Windows/actions/runs/47898499559 completed successfully, including all three check suites and both build/publish jobs.

Both public packages were downloaded and their SHA-256 hashes and sizes verified against SHA256SUMS.txt and GitHub's asset metadata. The checksum manifest itself also matched its GitHub digest. These CI-built package hashes differ from the historical local builds below.

| Published file | Bytes | SHA-256 |
|---|---:|---|
| SimpLoaderVI-v3.0.0-Setup-win-x64.exe | 58516879 | 78560ca7f8c059b09d951d0a9b976d1d03f35a63000b4adfaba1b9d673c178d7 |
| SimpLoaderVI-v3.0.0-Portable-win-x64.zip | 77414854 | 0d6ade64c85ed0655029270ff544409b23a5f51716c3632b87fae7e090b4c976 |

The published portable ZIP has 258 entries and no isolated-review marker or user config.json. The latest-release endpoint resolves to v3.0.0. No package was installed or executed during download verification. Native/game/installer validation limits remain as described below.

## December 7 native review and publishing authorization

The user opened the prepared isolated Debug executable. Native desktop inventory confirmed that exact executable path and its review controller. The controller reported initial main visible=False, nativeHandle=0 and tray=True; normal show/hide was observed through its production tray handler. This verifies the handler and native visibility, not a physical click on the notification-area icon.

Live production UI checks passed: Activity opened; synthetic cancellable work displayed increasing progress and logs; detached Activity retained progress and cancellation; cancelling cleared the running state and disabled cancellation; redocking retained logs/controls. Three synthetic jobs exercised waiting selection, moving down/up (selected row followed the move), removal (two waiting rows became one), cancellation and advancement to the remaining job, and final cancellation to idle.

The custom-source settings dialog saved, reopened and cancelled without losing its borrowed controls. Local-name edits triggered the unsaved-changes prompt on source selection; declining preserved the draft and selection, and Save Loader updated the list with success feedback. The library was resized natively to 1024x620: toolbar wrapped and lists/details scrolled; lower data-folder controls remained reachable. Maximization was observed, but the user stopped Computer Use with Escape before the maximized hide/show check completed. No further UI input was sent.

The user then explicitly requested +cpr. Proceed with publication while retaining the limits: physical tray click, maximized tray transition, mixed-DPI/multi-monitor behavior, real game/mod/CNF compatibility, installer upgrade/uninstall and end-to-end self-update were not tested. All edited settings and synthetic work belonged to the disposable review root; no real game/storage operation or startup-registry write was exercised. Earlier native-launch blockers and hold instructions below are historical and are superseded by this observed review and the user's publication request.

## Implemented behavior and source locations

- RunnerRegistry / RunnerLibrary: migrate configured legacy IDs only, retain raw invalid entries for recovery, hide unused stock templates, unlimited GUID registrations, single virtualized projection, search/filter, draft protection, explicit metadata removal without file deletion. MainWindow.Setup restores borrowed settings controls in finally.
- RunnerData / FolderSnapshots / SafeStorage: explicit registered data locations, scoped mod mutation, bounded hashed backups, backup before restore/import, staged swaps, registered-data protection in cleanup and storage selection, retention of recognized snapshots only. No generic registered identity falls through to another runner's data.
- RuntimePackages / RunnerService / PrebuiltRollback: migrate a legacy output to an isolated runtime before updating source/building, publish EXE plus DLLs/assets with ownership metadata, preserve current mutable/untracked data, verify restore hashes/entry point, retain undo, and publish the previous-version pointer only after successful replacement. Single-file release providers snapshot exactly that executable in shared game folders. Invalid custom storage roots block writes.
- OperationCoordinator / MainWindow.Operations: one active writer, bounded pending queue with per-entry deduplication, remove/reorder, cancellation with context-scoped ownership, metadata/download propagation, failure recovery and definition/storage checks before starting. External UI callbacks cannot inherit an operation lease. Source/build and provider/catalog installers share it; destructive restores/cleanup remain immediate guarded actions.
- LocalLoaderService: native larp.exe only for the adapter; explicit argument list, game path, console and frame-rate checks, separate data/cache outside runtime/system/user roots, no inherited LARP_ overrides, no shell/setup scripts. Generic local .exe and restricted .bat/.cmd semantics remain.
- ModCatalog / MainWindow.ModCatalog: curated official compatibility evidence, explicit requirements, source/download links, reviewed Kerosene layout and mandatory GitHub digest, backup/staging before installation, manual proxy/standalone/SDK workflows. HttpsRedirectHandler prevents downgrades and redirect loops. Compatibility claims come from projects and are not game-tested certification.

## Completed checks

Release build: zero warnings/errors. Suites passed sequentially: LocalLoaderChecks 67; ShellChecks 333; StorageChecks 431, including the failed-provider-update rollback regression. All file mutations and executions use disposable fixtures. New tests cover 128 custom registrations, migration/tombstones/trust/versions, privacy defaults, complete runtime DLL/assets rollback with current data preserved, executable renames, tampering and cancellation, single-file provider rollback/undo, queue reordering/cancellation/failure/removal/lease isolation, native argument/environment isolation, catalog variant/digest/URL/layout checks, HTTPS redirect downgrades/loops, and snapshot retention boundaries. Junction checks were skipped locally because mklink /J was unavailable; existing other link/ownership checks ran.

Offscreen WPF review: 60 page states across English/Spanish, dark/light and 1360x860/1024x620; four additional local-runner detail states; six production readiness panels. Reviewed library and catalog images for clipping, contrast, navigation and control layout. These are rendered production XAML/control checks without native event handlers and do not count as interactive verification.

NuGet vulnerability query: no vulnerable packages reported by configured sources. No new external package dependencies. git diff --check: passed.

## Native review blocker and next action

A Debug-only isolated review mode redirects launcher and runner homes to a validated disposable C:/workspace/SimpLoaderVI-review-<guid> tree, disables startup-registry access and quiet startup network checks, uses a separate single-instance identity, and exposes a controller for production tray toggling plus a synthetic cancellable progress job. Its marker, root override and controller are compiled out of Release packages.

Desktop-control launch approval timed out after 300 seconds. The alternate node helper failed with 'Managed execution requires a usable CODEX_CLI_PATH'. The prepared app was not launched, and a later window inventory showed no SimpLoaderVI review window. The user was asked to open src/SimpLoaderVI/bin/Debug/net10.0-windows/SimpLoaderVI.exe and reply ready. Do not bypass that launch approval or substitute offscreen rendering for these requested checks.

Observe before public release: initial main window hidden with no native main-window surface and tray present; show/hide including saved maximized bounds; progress and cancellation in docked/detached Activity; queued order/remove/cancel; close/redock preserving logs/controls; repeated runner settings open/save/cancel; source/local selection with unsaved drafts; narrow layouts. Game-specific mod/CNF compatibility is not exercised without an explicitly disposable game installation.

## Publishing state

Version files and release notes target 3.0.0. Build installer/portable artifacts, commit and push the review branch, and record exact results here. Hold the public v3.0.0 tag/release pending the requested native checks; user authorization to commit/push/publish already exists and should not be requested again. Main and the last public stable v2.3.4 remain unchanged until that final validation is resolved.


## Built and pushed checkpoint

Code commit: 5338e35babd44ff295883d0f3767e58804567eef, pushed to feat/3.0.0-runner-library. Main remains at 1ba7fbf7de2e282ec80051789b995cb49d62a4e6. Fresh GitHub Build dispatched for the code commit: https://github.com/remicks/SimpLoaderVI-Windows/actions/runs/47758344555 (success: build, all suites, installer/portable packaging and artifact upload).

Final local suites: 67 + 333 + 431 = 831 checks passed. The additional provider regression confirms that an identical backup from a failed replacement does not hide the older working payload. Local Release and isolated Debug builds have zero warnings/errors. Native checks remain pending user launch.

Local packages built with scripts/Build-Release.ps1 -Version 3.0.0 under build/release-v3.0.0, without installing them:

| File | Bytes | SHA-256 |
|---|---:|---|
| SimpLoaderVI-v3.0.0-Setup-win-x64.exe | 58484055 | 23608769d87c427cfa19c2e2752f14e91a70adfc5fe81f9b6ca5b019aaad5586 |
| SimpLoaderVI-v3.0.0-Portable-win-x64.zip | 77405482 | ac73feb37e32efd202e99df9a22c6eedb853e2450b400ffd5c11d6ef7d1f1ed4 |

Both package hashes match SHA256SUMS.txt. Portable inventory has 258 entries and no review marker/controller data or user config.json; the required .NET runtimeconfig.json is present. Assembly file version is 3.0.0.0. Binary inspection confirms no OpenReviewController method name or .simploader-review override marker in Release. The rebuilt Debug copy retains its validated isolated fixture marker.


GitHub Build 47758344555 completed successfully in 2m38s: build, all three check suites, installer compiler, packaging and artifact upload passed. The existing pinned-action Node 20 deprecation notice is informational; GitHub ran those actions on Node 24. No release/tag was published by this build-only workflow.
