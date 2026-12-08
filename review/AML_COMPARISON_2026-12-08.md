# Upstream comparison after SimpLoaderVI v3.1.3 — December 8, 2026

## Scope and snapshots

Local main: `ccf59eb` (v3.1.3 application release commit `df2b3d6`). This comparison reads source and documentation only. No upstream application, tests, installers, setup scripts, native runtimes or game code were executed. Application code, user settings and real installations were not changed. No build/test rerun or publication was needed for this comparison; only this report and the comparison index were written.

| Project | Immutable main snapshot | Latest published release | Changes since December 7 comparison |
|---|---|---|---|
| AmericasLauncher | [26b5bf1763a3](https://github.com/isaac-btw/AmericasLauncher/commit/26b5bf1763a39d4f650546aa9b147768bc42bd65) | [v2.5.3](https://github.com/isaac-btw/AmericasLauncher/releases/tag/v2.5.3) | 67 commit records ahead of bff610d51c; main includes two records after v2.5.3, for idle translation throttling. |
| VILauncher | [81d7970aa5b4](https://github.com/dazacode/vilauncher/commit/81d7970aa5b47c02f90bb9147439af03220e6ead) | [v2.3.0](https://github.com/dazacode/vilauncher/releases/tag/v2.3.0) | 25 commit records ahead of bd3e604549; current Cargo/CHANGELOG call the new work 2.4.0, but no 2.4.0 release is published. |

Read the 30 latest commits and 10 latest release records per repository, both full source inventories/snapshots (164 and 916 files), compare responses since the previous review, and focused current implementation, tests-as-source, metadata and license files. This is not an exhaustive audit or proof of runtime compatibility. New VIL 2.4.0 behavior below is main-branch work, not a claim of a tested stable release. AML's idle optimization is also newer than its latest published release.

Local current source and STATUS take precedence over older roadmap wording. Several early roadmap rows still describe features as missing that later releases implemented.

## Already present and excluded from new recommendations

SimpLoaderVI already has complete verified GitHub CNF/Larp ZIP installation, explicit GPU/preview selection, intact CMD/helper/shader layouts, configure.cmd reuse, runtime preflight, per-runner Library pages and icons, fixed Save actions, Favorites, queue/retry/history, version pins and full-runtime recovery, registered Auto Save destinations, kept saves, save ZIP import/export/copy, verified backups, mod sets/catalog discovery and standalone setup profiles.

AML's percent-encoded Auto Save URL fix is already present locally: MainWindow.AutoSave.cs escapes each path component. Its original six id/gitUrl/exe catalog tuples still match the local six baseline records. Dynamic custom registrations must not be replaced with its three old custom slots. Generic crash explanations exist locally, but native session-log interpretation does not. Pin/restore and the new native release picker do not provide a source commit/tag picker.

## Licensing rules for the recommendations

AML's repository LICENSE is GPLv3, but Localizer.cs, CNF/settings/controls/update-dot and MFG installer files inspected here still declare GPL-2.0-only. Do not copy these implementations into this GPL-3.0-only app without resolving that mismatch; independently implement the behavior and factual metadata. This gate does not prohibit developing the feature independently.

The new Localizer.Ca.cs, Localizer.Gl.cs and Localizer.ZhHant.cs explicitly declare GPL-3.0-only and are candidates for compatible adaptation with attribution and translation review. VILauncher declares GPL-3.0-or-later in Cargo.toml and legal/source notices. Its relevant modules credit Ignition (MIT), Larp (GPL-3.0-or-later), or XSEmu (GPL-3.0-or-later). Adaptation is a candidate subject to preserving relevant notices and checking each file/dependency; this is not blanket permission for artwork, binaries, shaders or mod packages.

## Ordered recommendations

### 1. Reduce background translation work

**Benefit/status:** High priority, small effort; a new performance refinement. Localizer currently walks all windows every 300 ms in a translated language, including hidden/minimized windows. Skip invisible/minimized windows, slow inactive-visible refreshes, and refresh immediately on activation or language change. Preserve dynamic labels, open dialogs and UserContent exclusions. This directly reduces unnecessary tree walks; no local CPU/FPS gain was measured in this comparison. Upstream's CPU figures are not measurements of SimpLoaderVI.

**Source:** AML [56548cd8f6](https://github.com/isaac-btw/AmericasLauncher/commit/56548cd8f63ed752cefcbea8277ec8605476dc28); [src/AmericasLauncher/Services/Localizer.cs](https://github.com/isaac-btw/AmericasLauncher/blob/26b5bf1763a39d4f650546aa9b147768bc42bd65/src/AmericasLauncher/Services/Localizer.cs) (OnTick, AnyWindowShown, activation refresh).

**Local scope:** Services/Localizer.cs; tests/ShellChecks translation/window-state checks. Compare active/inactive/tray scenarios before claiming a performance gain.

**Risk/license:** Low-medium UI correctness risk: stale dynamic text or missed dialog activation. Independent implementation required for the GPL-2.0-only file. No new dependency or background service.

### 2. Explain native CNF/Larp failures from the current session

**Benefit/status:** High priority, medium effort; an improvement to existing readiness and exit explanations, especially useful after the recent installation problems. Add bounded checks for documented game-layout omissions and read only new session content in the selected runner's play/crash logs. Explain evidence such as AMD shader-compiler frames, missing package/texture data, unsupported output settings and watchdog stops. Retain generic/unknown explanations when evidence does not match. Installation validity is different from a complete game installation or successful rendering.

**Source:** VIL [70e5713ef5](https://github.com/dazacode/vilauncher/commit/70e5713ef550f6a8d83aff68af10c36aeb0c5e31) and ac4aa3c7f914; [src-tauri/src/diagnose.rs](https://github.com/dazacode/vilauncher/blob/81d7970aa5b47c02f90bb9147439af03220e6ead/src-tauri/src/diagnose.rs); [src-tauri/src/launcher.rs](https://github.com/dazacode/vilauncher/blob/81d7970aa5b47c02f90bb9147439af03220e6ead/src-tauri/src/launcher.rs) captures starting crash-log sizes before play. Cross-checked with [Larp's own troubleshooting guide](https://github.com/larpcity/larp/blob/main/docs/troubleshooting-and-crashes.md), fetched in this review.

**Local scope:** Services/LaunchDiagnosis.cs; Services/RunnerReadiness.cs; MainWindow.NativeRepositories.cs; MainWindow.LocalLoaders.cs; Services/LocalLoaderService.cs; support-info redaction and focused fixtures.

**Risk/license:** Medium: stale logs and title-specific crash offsets can misdiagnose. Bind evidence to runtime/title identity and session boundaries, cap bytes/lines, reject links and redact paths. Detached CMD exit success is not game success; offer explicit inspection when ownership cannot establish a session. Advice stays advisory. Do not automatically delete caches, alter drivers/page files, download game files or run NVIDIA profile tools. GPLv3-compatible VIL/Larp adaptation candidate with attribution.

### 3. Prefer a graceful close before force-stopping owned games

**Benefit/status:** High-medium priority, medium effort; a lifecycle improvement. Current Stop paths force-kill tracked process trees. Where a tracked game/window supports it, request a normal close first and show a bounded stopping state so the runtime can flush pipeline caches and its own state. Preserve a force-stop path for a hung owned process. VIL's new quit-hotkey work reinforces this use case; a global hotkey is not needed for the first increment.

**Source:** VIL [d91b11fa87](https://github.com/dazacode/vilauncher/commit/d91b11fa87f20f5b97e4105698233932fced99a2); [src-tauri/src/quit_hotkey.rs](https://github.com/dazacode/vilauncher/blob/81d7970aa5b47c02f90bb9147439af03220e6ead/src-tauri/src/quit_hotkey.rs); [src-tauri/src/platform/windows.rs](https://github.com/dazacode/vilauncher/blob/81d7970aa5b47c02f90bb9147439af03220e6ead/src-tauri/src/platform/windows.rs) stop_program (normal request, bounded wait, force fallback). Its graceful-stop helper predates the new hotkey; this is an unadopted behavior, not all-new upstream functionality.

**Local scope:** MainWindow.LocalLoaders.cs; MainWindow.xaml.cs StopGame/owned process paths; Services/ProcessRunner.cs or a dedicated owned-process service; lifecycle fixtures.

**Risk/license:** Medium: PID reuse, wrapper scripts, detached children and unresponsive windows. Retain handles/identity, act only on this app's owned processes, and never adopt VIL's separate stop_programs_under directory-wide sweep. Do not close arbitrary matching executable names. Optional hotkeys would require a separate foreground/ownership design. GPLv3-compatible VIL candidate; preserve Ignition MIT notice if adapting hotkey code.

### 4. Put native game settings and bindings on each runner's page

**Benefit/status:** High-medium priority, large effort, previously proposed editor now backed by substantially expanded upstream source. Local native pages edit launcher paths/console/FPS, not the runtime's settings.ini/options.ini/controls.ini. Start with package frame cap/stream budget and documented picture/upscaling settings. Later add controller presets, alternative key bindings, per-binding Revert and collapsed controls groups. Preserve the game's F10 settings and display which package overrides actually win. Optional direct-launch DLSS model, FSR exposure and shader-wait controls must be enabled only for supported runtime versions; DLSS choices do not apply to the user's AMD GPU.

**Source:** AML cd37bd59769b, 98ed38f38ee3, 1e73db153b79, 0d97d18e91c0 and [25768e04c4](https://github.com/isaac-btw/AmericasLauncher/commit/25768e04c4985d97a177a0491f3bb2d86aac88d2); [src/AmericasLauncher/MainWindow.CNF.Settings.cs](https://github.com/isaac-btw/AmericasLauncher/blob/26b5bf1763a39d4f650546aa9b147768bc42bd65/src/AmericasLauncher/MainWindow.CNF.Settings.cs), [src/AmericasLauncher/MainWindow.CNF.Controls.cs](https://github.com/isaac-btw/AmericasLauncher/blob/26b5bf1763a39d4f650546aa9b147768bc42bd65/src/AmericasLauncher/MainWindow.CNF.Controls.cs), [src/AmericasLauncher/Services/CnfIni.cs](https://github.com/isaac-btw/AmericasLauncher/blob/26b5bf1763a39d4f650546aa9b147768bc42bd65/src/AmericasLauncher/Services/CnfIni.cs), [src/AmericasLauncher/Models/LarpCityBindings.cs](https://github.com/isaac-btw/AmericasLauncher/blob/26b5bf1763a39d4f650546aa9b147768bc42bd65/src/AmericasLauncher/Models/LarpCityBindings.cs). VIL [b09ba87739](https://github.com/dazacode/vilauncher/commit/b09ba87739c675b01de5036aa29cdc724dceb4cf) and [0f02db48b0](https://github.com/dazacode/vilauncher/commit/0f02db48b0ea6d41c33bd7cd7f73653474094b6a); [src-tauri/src/larp_settings.rs](https://github.com/dazacode/vilauncher/blob/81d7970aa5b47c02f90bb9147439af03220e6ead/src-tauri/src/larp_settings.rs) and [src-tauri/src/launch_profile.rs](https://github.com/dazacode/vilauncher/blob/81d7970aa5b47c02f90bb9147439af03220e6ead/src-tauri/src/launch_profile.rs).

**Local scope:** New bounded INI/settings adapter and native settings model; Controls/RunnerPage.cs; MainWindow.NativeRepositories.cs; Models/LocalLoader.cs; Services/LocalLoaderService.cs; standalone setup adapter only after its schema is defined; shell/storage fixtures.

**Risk/license:** Medium-high data integrity and UI scope. Resolve the selected package/title/data identity explicitly; preserve comments, unknown keys and existing custom values. Compare the read snapshot before atomic replacement and refuse concurrent/game-running edits. Keep Save/Revert fixed outside scrolling and retain unsaved drafts on refresh. Treat INI comments as untrusted display metadata, never instructions. Refuse edits when a detached/external session cannot be safely excluded. Do not bundle automatic NVIDIA driver-heap changes, global HDR changes or automatic memory tuning. Reimplement AML's GPL-2-only behavior; VIL's GPLv3-compatible parser/editor is an adaptation candidate with Larp/Ignition attribution.

### 5. Add channel-aware native update status and badges

**Benefit/status:** Medium priority, medium effort; a refinement of v3.1.3 package management. Native entries currently report update status Unknown and open an explicit package picker. Remember the selected platform/GPU release channel and preview policy, then show a cached, read-only update badge for that same channel. Keep installation manual and pins respected. Preserve offline launch and display Unknown when the channel cannot be established.

**Source:** AML [b4f13e111c](https://github.com/isaac-btw/AmericasLauncher/commit/b4f13e111c98a1798a4de3f4e84ae0c7c4683bda) / [src/AmericasLauncher/MainWindow.UpdateDots.cs](https://github.com/isaac-btw/AmericasLauncher/blob/26b5bf1763a39d4f650546aa9b147768bc42bd65/src/AmericasLauncher/MainWindow.UpdateDots.cs); 0a1222a74b6a / [src/AmericasLauncher/MainWindow.CNF.Community.cs](https://github.com/isaac-btw/AmericasLauncher/blob/26b5bf1763a39d4f650546aa9b147768bc42bd65/src/AmericasLauncher/MainWindow.CNF.Community.cs) stable-release preference.

**Local scope:** Services/NativePackages.cs manifest/channel metadata; Services/RunnerService.cs; MainWindow.NativeRepositories.cs; MainWindow.InstalledLibrary.cs; existing metadata caching/backoff and queue-definition checks.

**Risk/license:** Medium: a latest-stable filter can silently choose NVIDIA when the AMD channel is a preview. Do not port AML's global stable preference unchanged. No automatic GPU switch, first-ZIP choice, unverified package or UPDATE-only install. Limit startup requests and retain cached results. Independent implementation required for AML GPL-2-only files.

### 6. Select an immutable source commit/tag to build

**Benefit/status:** Medium priority, medium-large effort; carried forward from the previous comparison and still absent. Let custom source runners choose a listed tag/commit rather than only updating to current source or restoring the last runtime. This complements existing installed-version pins and native release choices.

**Source:** VIL [src-tauri/src/launcher/version_pick.rs](https://github.com/dazacode/vilauncher/blob/81d7970aa5b47c02f90bb9147439af03220e6ead/src-tauri/src/launcher/version_pick.rs) and versions.rs at 81d7970aa5b4; previously introduced in 910af7adfa. The install action accepts only an entry from the displayed version list and runs normal installation machinery.

**Local scope:** Services/RunnerService.cs; MainWindow.Operations.cs; MainWindow.RunnerLibrary.cs; Services/RuntimePackages.cs; version metadata and build/conflict fixtures.

**Risk/license:** Medium-high build/state risk. Resolve refs to immutable SHAs, build in isolated staging, preserve current runtime and user edits, revalidate queued definitions and keep the last working payload. Respect pins instead of forcibly resetting a live workspace. GPLv3-compatible VIL/XSEmu adaptation candidate with notices.

### 7. Extend language coverage without losing the current UI

**Benefit/status:** Medium-low priority, small-medium effort for wiring, larger translation-review effort. New upstream Traditional Chinese, Catalan and Galician tables are absent locally. First fill translations for current Library/native dialogs, then add selected languages with English fallback and placeholder checks. Do not silently change an existing user's chosen language.

**Source:** AML [accc05b797](https://github.com/isaac-btw/AmericasLauncher/commit/accc05b7977e09b6b123733d7c2f3d5b75725e85); [src/AmericasLauncher/Services/Localizer.ZhHant.cs](https://github.com/isaac-btw/AmericasLauncher/blob/26b5bf1763a39d4f650546aa9b147768bc42bd65/src/AmericasLauncher/Services/Localizer.ZhHant.cs), [src/AmericasLauncher/Services/Localizer.Ca.cs](https://github.com/isaac-btw/AmericasLauncher/blob/26b5bf1763a39d4f650546aa9b147768bc42bd65/src/AmericasLauncher/Services/Localizer.Ca.cs), [src/AmericasLauncher/Services/Localizer.Gl.cs](https://github.com/isaac-btw/AmericasLauncher/blob/26b5bf1763a39d4f650546aa9b147768bc42bd65/src/AmericasLauncher/Services/Localizer.Gl.cs).

**Local scope:** Services/Localizer.cs and new partial tables; Settings language choices, ConfigService normalization where needed, and ShellChecks language/key/placeholder switching tests.

**Risk/license:** Low-medium usability risk from untranslated new strings, truncation or wrong fallback. These three inspected table files explicitly declare GPL-3.0-only, compatible candidates with preserved attribution. This does not resolve older GPL-2-only Localizer implementation headers. Human translation review remains necessary.

### 8. Refresh mod compatibility guidance before adding installers

**Benefit/status:** Lower priority, small effort for curated links; medium-large for any future managed integration. Add accurate MFG Unlocker and Vice Mods VI guidance to the existing catalog, including which component starts/deploys mods and how it relates to clean/native launches. MFG runtime switches already exist locally for Darner; that is not a managed DLL installer. Do not call mod discovery itself a new feature.

**Source:** AML [c0d21d5cac](https://github.com/isaac-btw/AmericasLauncher/commit/c0d21d5cac842885995b1db9a1e1806899fabaf7) / [src/AmericasLauncher/MainWindow.MfgUnlocker.cs](https://github.com/isaac-btw/AmericasLauncher/blob/26b5bf1763a39d4f650546aa9b147768bc42bd65/src/AmericasLauncher/MainWindow.MfgUnlocker.cs); VIL d9218bc2e844 / [src-tauri/src/vice_mods.rs](https://github.com/dazacode/vilauncher/blob/81d7970aa5b47c02f90bb9147439af03220e6ead/src-tauri/src/vice_mods.rs). Checked [MFG's current README](https://github.com/dashdogy/MFG-Unlocker): DLSS MFG is NVIDIA-specific, while experimental standalone XeMFG also mentions AMD/Intel. That is not evidence of compatibility with this user's Larp/game combination.

**Local scope:** Services/ModCatalog.cs; MainWindow.ModCatalog.cs; related help/tooltips. Optional later app detection/deep-link integration would need its own bounded, validated adapter and explicit user action.

**Risk/license:** Low risk for verified factual links, high risk for proxy-DLL replacement or mod deployment. Existing winmm.dll/dxgi.dll may belong to another mod. Do not copy AML's installer as-is: the inspected implementation does not supply this app's mandatory verified-download/ownership design. Keep links first, no automatic setup/custom-URI execution, and require digest, compatibility, backup and ownership checks before considering managed installs. AML implementation needs independent code; VIL is a GPLv3-compatible candidate with additional third-party permission/notices. Mod binaries have separate licenses.

### 9. Add a slot-aware save browser and explicit native save/storage transfer

**Benefit/status:** Lower priority after native settings/launch reliability, large effort; new format-aware functionality beyond existing whole-folder ZIP/copy/backup tools. VIL now reads slot manifests, identifies newest complete versions, previews embedded pictures and renames a slot through a new version. A later provider-specific import could copy the matching saves plus storage from a user-selected launcher folder. A generic saves-folder copy must not silently widen into other folders.

**Source:** VIL [922019df24](https://github.com/dazacode/vilauncher/commit/922019df2481bd84886c9d1baaab652894c720dc); [src-tauri/src/save_transfer.rs](https://github.com/dazacode/vilauncher/blob/81d7970aa5b47c02f90bb9147439af03220e6ead/src-tauri/src/save_transfer.rs); [src-tauri/src/launcher/save_import.rs](https://github.com/dazacode/vilauncher/blob/81d7970aa5b47c02f90bb9147439af03220e6ead/src-tauri/src/launcher/save_import.rs). Existing save_wgs.rs remains a separate Xbox connected-storage parser proposal, not the same feature.

**Local scope:** New bounded native save/manifest parser and preview; MainWindow.RunnerData.cs; Services/SaveLibrary.cs; Services/FolderSnapshots.cs; Services/SafeStorage.cs; a recoverable multi-folder provider transaction and malformed-format fixtures.

**Risk/license:** High data integrity sensitivity. Start read-only; select a folder explicitly, do not scan accounts/drives, reject links/traversal/oversized manifests and image payloads. Validate title/schema compatibility and never copy settings/cache with saves. Storage and saves need independent verified backups and coordinated rollback before writes. No mutation while the game is running. GPLv3-compatible VIL/Ignition adaptation candidate with preserved notices; do not assume the upstream IO implementation satisfies our transaction rules.

## Useful ideas to defer or exclude

- **Incremental UPDATE ZIPs:** AML's 49af8a66946e saves bandwidth for an existing matching NVIDIA installation. Keep our complete-archive path until the just-fixed provider is proven in real use; incremental merging needs an exact base/channel and verified rollback. Do not weaken v3.1.3's FULL-first policy.
- **ReShade:** VIL c46ae4bd5375 has a careful opt-in manager, but it introduces DLL proxy ownership, effect-package provenance and performance/fullscreen compatibility work. It can conflict with Menyoo/other dxgi.dll users. A separate future proposal, not part of native launch repair.
- **Discord Rich Presence:** Both projects now have it. This is different from our release announcements, but it needs our own Discord application identity, opt-in privacy behavior and private-runner-name redaction. Lower benefit than native reliability; never reuse upstream's identity or enable it by default.
- **NVIDIA shader heap/HDR:** Useful diagnostic information, but not automatic changes. This user's Radeon configuration does not benefit from NVIDIA profile modification. Windows HDR/display defaults should be read-only suggestions until explicitly selected and tested.
- **World Smith:** Its older-version picker and registered native target support remain prior unimplemented proposals. Current local installer is latest-only and built-in-target-only; changes still need explicit compatible target/digest/recovery checks.
- **Broad process sweeps/global fixes:** Do not adopt stop-by-directory/name, unattended driver/profile operations, automatic cache removal, security-exclusion scripts or blanket Git trust/reset behavior.
- **Upstream app branding, icons, self-updater repository and installer paths:** Retain SimpLoaderVI's own identity and update source. Linux/Wine/Proton paths are outside this Windows app's scope.

## Metadata and feed check

The six baseline runner identities/URLs/executable paths match AML. No new fixed runner slot or renamed user registration is warranted. AML's live source-tree saves remain our dynamic source and are already URL-escaped; local archives/import/export exist. No save ZIPs were downloaded or transformed in this comparison.

VIL's source still names VIPortLive (`viportlive.com/api/launcher`), PortWatch tracker (`portwatch-vi.xyz/data/tracker.json`), ViL-mods and gta6-mods-catalog feeds. These are source metadata, not approved executable providers. Our Port Status uses PortWatch community.json, which has a different purpose/schema; do not replace it blindly with tracker.json. Current curated mod metadata stays curated. Feed payload schemas/availability were not integration-tested, and no runtime links/binaries from them were installed.

## Suggested increments

1. **Native troubleshooting and lighter idle operation:** items 1 and 2; stage item 3 separately if process-lifecycle coverage would make the patch too large. Measure translation work locally and test session-log bounds/rotation/stale content/unknown crashes.
2. **Native settings:** item 4 in two steps: conflict-safe graphics/package options, then bindings/presets and accessibility. Keep persistent footer actions and fork/version-specific capability checks.
3. **Release visibility and selected source versions:** item 5, then item 6, preserving channels/pins and staged runtime recovery.
4. **Optional follow-ups:** selected languages, catalog guidance and finally read-only slot browsing before any multi-folder save migration.

These are ranked proposals, not scheduled or authorized implementations. No automatic +cpr follows +aml. Future implementation needs appropriate Release builds, fixture checks, production-XAML renders and explicitly scoped interactive validation; source inspection here does not prove upstream performance, game compatibility or destructive-operation safety.

## Subsequent user selection

Items 1, 2 and 8 were explicitly selected with commit/push/publish authorization for v3.1.4. Other recommendations remain unselected. See STATUS.md and V3_1_4_VALIDATION.md for implementation and validation evidence.
