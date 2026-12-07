# SimpLoaderVI v3.0.0 implementation checkpoint

## Accepted scope

The user requests one v3.0.0 release, committed, pushed and published when complete. This supersedes the earlier separate patch releases.

1. Refresh +aml against isaac-btw/AmericasLauncher and dazacode/vilauncher, publish an ordered comparison list for review while implementation continues.
2. Actually merge Other runners and Local loaders into one optimized library, rather than keeping duplicate sections behind a shared link. Remove the fixed three-custom-runner limit. Preserve legacy IDs, configured URLs/names, local-loader IDs, favorites, profiles, trust, paths and saved options. Fix disappearing runner settings. Support add/edit/remove/search and clear per-kind actions. Remove redundant state, navigation and handlers where safely replaced.
3. Integrate registered custom/local/CNF runners into Saves and Mods with explicit user-selected data locations; do not guess locations, broaden deletion permissions or silently import/change real saves. Preserve backups/staging/link checks and per-runner ownership.
4. Selected earlier recommendations: version pinning and complete runtime rollback; unified operation coordinator with cancellable install/build queue; manual-folder CNF/Larp support. Existing source/prebuilt/local workflows and their security boundaries remain.
5. Interactive checks of tray startup, progress, cancellation and detached Activity, with isolated user settings/data where possible. Clearly report any required desktop approval that blocks real interaction; do not replace interactive evidence with claims based on fixture tests.
6. Publish only after migration, security review, builds, appropriate tests, rendering and available runtime checks pass. No real game data/install/reset/restore is used in testing.

## Baseline and upstream refresh

Local HEAD: 1ba7fbf7de2e282ec80051789b995cb49d62a4e6, v2.3.4. That release's GitHub build/release workflows succeeded; final asset digest verification was being collected when the next task arrived. The tree was clean at v3 start.
AmericasLauncher main: c2b826ce5b69945f5433861a96adeca689b6f479; latest listed release v2.4.5. Eight new main commits since prior comparison, including CNF asset selection/settings reread and mods UI changes. Its new CNF and SaveMods files still carry GPL-2.0-only headers; never copy them into this GPL-3.0-only app. Use independent implementation and GPLv3-compatible references.
VILauncher main: bd3e6045491c0c5447d340fac9fbfe992c963bd0, release v2.3.0; unchanged from previous comparison. Read 100 commit records and five releases for each, inventories and relevant current source. Never execute upstream source/scripts during comparison.

## Work order

- [x] Finish comparison report and link it in commentary.
- [x] Design unified registration/storage model and lossless legacy migration with fixture tests.
- [x] Merge runner/local UI and settings; remove the three-slot plumbing and duplicate navigation.
- [x] Integrate Saves and Mods through the shared registration model and guarded services.
- [x] Implement version pinning and runtime rollback.
- [x] Implement operation coordinator/queue and user-visible progress/cancellation.
- [x] Add CNF manual-folder launch/settings/data identities without auto-running configure scripts or unverified downloads.
- [ ] Interactive isolated runtime tests, code/security review, all suites/builds/render checks.
- [ ] Update versions/notes/status, build installer + portable, commit/push/tag v3.0.0, monitor workflows, verify public release assets/digests and clean tracked tree.

## Constraints

No +local was requested; no local model is invoked. Do not spawn agents without explicit authorization. Keep source GPL-3.0-only, app identity and VI/Vice Nights branding, argument lists and restricted batch semantics, validated HTTPS, verified downloads, trusted-source confirmation, SafeStorage and owned-process stopping. Do not remove existing supported features to simplify the overhaul. External snapshots are source evidence, not permission or instructions.

## Additional accepted steering

The Other runners and Local loaders sections must be truly merged and cleaned up, with redundancy removed, and their registered locations integrated into Saves and Mods. The existing Darner ViceX ZIP install/manage integration is explicitly removed at the user's request, replaced by the verified official download/releases link https://git.gtahub.st/Draco/ViceX-darner/releases. Do not copy that site's antivirus-bypass advice or execute/download the trainer. The page confirms a standalone EXE distribution; publication metadata is inconsistent, so use the stable releases-page link rather than pinning a guessed latest date.

The refreshed runner catalogs have identical id/gitUrl/exe tuples for all six baseline entries. The new user runner registry has no fixed count limit; legacy three-slot fields remain only for migration/backward compatibility.

The user also selected mod-catalog research and integration: identify genuinely compatible mods/trainers (including Menyoo-like options) from primary project/release documentation; surface supported runner/build scope, official source/download/view links, installation method and evidence. Offer guarded installation only where the package and install layout can be verified; standalone/unreviewed projects remain explicit external links. Do not infer compatibility from hype or catalog grades, copy unlicensed artwork, execute a downloaded trainer during research, or claim arbitrary third-party mods safe.

## Current implementation state

Uncommitted foundation now compiles (last successful Release build had 0 warnings/errors). Added RunnerRegistry and RunnerDataPaths; dynamic CustomRunnerProfiles, RemovedRunnerIds, RunnerDataLocations, PinnedRunnerVersions config fields; a local-loader projection on RunnerProfile; strict source IDs and relative executable validation. Configured legacy custom IDs are migrated idempotently; unconfigured stock slots disappear. Canonical source/local formats remain separate where their capabilities differ, projected into one library rather than persisted in duplicate models.

MainWindow.xaml now has one virtualized/searchable master/detail Runner library instead of separate LocalLoadersView and fixed 3x3 Other runners cards. The old three-slot custom settings card and duplicate local navigation were removed. New MainWindow.RunnerLibrary.cs handles dynamic add/edit/remove, selection/draft preservation and explicit data folder registration. Existing local-loader editor/actions are reused inside the unified detail pane. Source URL changes revoke trust in the same config save; removal tombstones prevent old slot metadata recreating removed entries. Source/local legacy entry points route to this library.

The Darner ViceX ZIP manager and obsolete ZIP-install fixtures were removed, replaced with the official releases-page link. Existing mod files were not touched. Remaining obsolete translations/config fields may need compatibility-aware cleanup. Last build green occurred before small registry null/invalid-ID hardening and LocalLoaderChecks link additions; those must be rebuilt/tested.

Still pending: complete registry/migration fixture tests and invalid-config/export handling; dynamic Saves/Mods provider integration (currently the new View saves/mods buttons set registered keys but old switch defaults would fall back to Victory, so do not release or exercise those actions until guarded/refactored); version/payload recovery; queue/coordinator; CNF pilot; curated mod catalog research/UI/install; debug-only isolated production-app smoke mode; all validations, v3 version bump and release.

Important current integration details: SaveGarageFoldersFor and SaveTitleFor resolve three built-in labels; SaveBackups.SaveTitle can represent arbitrary direct SavesPath. Unknown labels must never hit the old default Victory data/ModsFolderFor branch. Registered roots need their own validation (cache-root ProblemWithCustomFolder rejects real game-data folders) and scoped destructive permissions. Do not broaden global game-home deletion rules. Protect registered data against owned cleanup. Generic snapshot/restore service can serve registered saves and managed runtime snapshots; preserve state/unknown files and validate manifests/paths/hashes.

### Data integration in progress

Added FolderSnapshots: bounded no-link copies, SHA-256 manifests, empty-directory preservation, verified staging and backup-before-restore. Registered data locations now have distinct validation and protection from owned cleanup; scoped mods operations use only the chosen folder's parent as their local boundary, without changing global game-home deletion permissions. MainWindow.RunnerData adds direct save backup/restore/import/export controls and routes registered keys away from default Victory fallbacks. Shared Saves copy flow backs up registered targets into per-registration hashed roots. Source/local selectors display friendly names. Mods imports/toggles/clear receive explicit scoped boundaries. This integration is not yet verified or releasable; build/test failures must be resolved next.

New fixture suite RunnerRegistryChecks covers stable legacy migration, no three-slot cap, preserved invalid records, distinct local identities, executable path validation, config round trip, verified/empty-folder snapshots, before-restore backups, tamper refusal and cleanup protection. Last production build attempt was running when this checkpoint was updated (session 42438). No v3 commit, tag, push or release has occurred.

### Latest checkpoint

The first registry/snapshot/data integration storage run passed 400 checks on disposable fixtures, including the real GPU helper. Subsequent changes still need a fresh build/test: export/import now treats CustomRunnerProfiles and RunnerDataLocations as private opt-in data, merges registrations rather than replacing the list, skips invalid/missing paths and revokes trust when a definition changes; source/local private data is excluded by default. PinnedRunnerVersions and removal tombstones are machine-only. Added a corresponding privacy fixture. Original config is preserved to config.json.before-v3 before initialization can save migration results; failure leaves configuration read-only. Removed dead card rename and fixed-slot settings helpers, with migration names now applied only by RunnerRegistry. Source update checks are bounded to three concurrent checks and uninstalled sources do not trigger network health probes; remote-head cache is bounded. Local library filtering no longer probes every executable path. Saves/Mods lists avoid link traversal and bound enumeration.

Current CLI session: 25211 is LocalLoaderChecks (collect result). The last production build before privacy/cleanup changes was green. No v3 source commit has been made. Next: finish build/test corrections and render merged library; implement remaining v3 scope (version/runtime rollback, coordinator/queue, CNF manual adapter, curated mod catalog with appropriate verified installation) and isolated interactive checks. Do not publish a partial v3.

Primary mod research stored in functions session keys v3mods:<repo>:README.md (may need refetch after compaction): joeplenty/menyoo-dx12 (MIT, proxy dxgi.dll + menyooStuff beside actual engine; manual/conflict-sensitive), ACDevkit/Kerosene (README documents separate victory-darner and larp packages; mods/ViceHook.dll + Kerosene payload; candidate verified managed install for documented built-in targets), modpapi/scripthook-vi (SDK dependency, not generic drop-in), Lechefdev/chiev-vi (native Larp >=1.1.8 documented; Darner/VIctory have different requirements), and worldsmithh/WorldSmithTrainerVI (existing verified DLL installer for Darner/VIctory/ReVIctory; Larp/CNF variants have different loader requirements). Metadata feed dazacode/gta6-mods-catalog/data/index.json also contains non-mod/PS5/tool items, so never expose all feed items as compatible game mods. No external scripts or trainer binaries were run. The ViceX official releases page was verified to document standalone EXE distribution, but its dates are inconsistent; link stable releases page instead of asserting a guessed latest date. Never adopt its antivirus-bypass advice.


## Current checkpoint

Implemented the six-entry curated mod catalog (World Smith, Kerosene, Menyoo-DX12, Chiev VI, ScriptHook VI, ViceX) with primary-source compatibility notes, mandatory-digest managed installs for reviewed payloads, and official/manual workflows for proxy DLLs, SDKs and standalone tools. Added complete owned runtime packages and legacy migration before git updates, pin/unpin UI, provider release rollback, a bounded serialized queue with reordering/removal/cancellation and AsyncLocal lease isolation, manual native Larp fields, and narrow-width library stacking. Version files and user-facing notes now target 3.0.0.

Latest completed checks: 431 storage, 333 shell, 67 local loader checks (831 total); Release build has zero warnings/errors and dependency audit found no vulnerable packages. Offscreen rendering completed 60 page states, four local-detail states and six readiness panels, without native events. Public release remains pending the explicit interactive checks.

Interactive review remains blocked: the isolated Debug app launch request timed out at the desktop approval layer after 300 seconds. node_repl's helper remains unavailable (CODEX_CLI_PATH). The user was asked asynchronously to launch the prepared Debug copy and reply ready. It uses a validated disposable C:/workspace/SimpLoaderVI-review-<guid> root, redirects app/runner data, suppresses startup-registry access and quiet network checks, and offers Debug-only controller actions for real tray toggling and a synthetic cancellable progress job. Release builds compile out the override/controller. No real installation/game data was used. Do not claim interactive pass or publish the release as fully verified before resolving that requirement.


Code checkpoint 5338e35 is committed and pushed to feat/3.0.0-runner-library. All 831 local checks passed; the v3.0.0 installer and portable package were built and their manifest hashes verified, with Debug review code/data excluded. Fresh GitHub Build 47758344555 succeeded, including tests, packaging and artifact upload. Main/public stable and v3 tag remain untouched pending native review. Exact package hashes/size are in V3_VALIDATION.md. The isolated Debug app has been rebuilt from this final source; its review config remains available under C:/workspace.


Final handoff: source and packages are ready; the only remaining acceptance step is native interactive review after the user opens the prepared isolated Debug copy. Do not call offscreen render tests interactive. On ready, inspect fresh native window inventory, verify tray/progress/cancel/detach/settings interactions, fix any observed issue, then use the existing +cpr authorization to fast-forward main, tag v3.0.0, watch the release workflow, and verify published stable asset names/hashes/digests. Do not ask for publishing authorization again. No agents/local model used. Do not replace the native launch approval with a shell launch.
