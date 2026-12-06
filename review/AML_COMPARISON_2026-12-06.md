# +aml comparison — December 6, 2026

This comparison records the v2.3.2 baseline and its recommendations. No upstream code was executed during the comparison. The user subsequently selected items 1–4 for v2.3.3; see the implementation note below.

## Snapshots and coverage

| Project | Snapshot inspected | Release context |
|---|---|---|
| SimpLoaderVI | `21058f846a295c408d9c907f4ff29afa271bc50e`, v2.3.2 | Published installer refresh and expanded +aml policy |
| AmericasLauncher | [`9400da9078`](https://github.com/isaac-btw/AmericasLauncher/commit/9400da9078f9092a4fbfb18c5974b85da5d8a446) | Latest listed release v2.4.2; current main also includes later manual-install/save-card/readme changes |
| vilauncher | [`bd3e604549`](https://github.com/dazacode/vilauncher/commit/bd3e6045491c0c5447d340fac9fbfe992c963bd0) | Latest listed release v2.3.0 |

Read both repositories' 100 most recent commit records, five recent release records each, recursive source inventories and focused current source files for the candidates below. This is source inspection, not a full security audit of either repository or of every external runner/feed. Direct runner downloads, binaries, configuration scripts, external catalogs and game compatibility were not executed or validated. Code-to-feature comparisons and effort/risk estimates below are reviewer judgments.

## Licensing gate

- SimpLoaderVI is GPL-3.0-only. VILauncher declares GPL-3.0-or-later in [Cargo.toml](https://github.com/dazacode/vilauncher/blob/bd3e6045491c0c5447d340fac9fbfe992c963bd0/src-tauri/Cargo.toml#L7) and [LEGAL.md](https://github.com/dazacode/vilauncher/blob/bd3e6045491c0c5447d340fac9fbfe992c963bd0/LEGAL.md). GPLv3-compatible adaptation appears possible, with per-file/dependency checks and retained VILauncher/Mandyhub/XSEmu notices where applicable; this is not a blanket approval of all code or artwork.
- AmericasLauncher's [README](https://github.com/isaac-btw/AmericasLauncher/blob/9400da9078f9092a4fbfb18c5974b85da5d8a446/README.md#L165) says GPL-3.0-only, but its new [CNF code](https://github.com/isaac-btw/AmericasLauncher/blob/9400da9078f9092a4fbfb18c5974b85da5d8a446/src/AmericasLauncher/MainWindow.CNF.cs#L1), [community code](https://github.com/isaac-btw/AmericasLauncher/blob/9400da9078f9092a4fbfb18c5974b85da5d8a446/src/AmericasLauncher/MainWindow.CNF.Community.cs#L1), settings model and [Thai table](https://github.com/isaac-btw/AmericasLauncher/blob/9400da9078f9092a4fbfb18c5974b85da5d8a446/src/AmericasLauncher/Services/Localizer.Th.cs#L1) carry GPL-2.0-only headers. Treat this as unresolved, rather than assuming a template error grants GPLv3 reuse. Do not copy those files until clarified; independent implementation of behavior/factual metadata remains a separate option.
- GNU's [compatibility FAQ](https://www.gnu.org/licenses/gpl-faq.html#v2v3Compatibility) explains why GPLv2-only and GPLv3 code cannot simply be combined. All VILauncher adaptation proposals below remain subject to the attribution/per-file gate above; CNF also has the AML-specific gate.

## Ranked list

| Rank | Candidate | Existing state | Effort | Priority / risk |
|---|---|---|---|---|
| 1 | Explain game exits and likely causes | New post-launch diagnosis | Small–medium | High; Low if advisory only |
| 2 | Real progress for clone, build and shader preparation | Partial: file downloads already report bytes/total | Medium | High; Low–medium |
| 3 | Shared release-response cache and rate-limit feedback | New shared cache/backoff layer | Medium | High; Low–medium |
| 4 | Targeted Git certificate retry and lock diagnostics | New targeted recovery | Small–medium | High; Medium |
| 5 | Graphics-capability checks before install/play | New extension to readiness. Existing GPU choices/recommended settings and Agility checks do not query these capabilities. | Medium–large | High; Medium |
| 6 | Native CNF/Larp family support | New native integration. A user can already register a batch/executable loader manually, but there are no CNF-specific pages, managed settings, save routing or launch profiles. | Large | High benefit; conditional; High integration risk until provider and licensing checks pass |
| 7 | One version picker for source commits and release builds | Partial: Darner/FoxHound/ReVIctory/Leila already offer older releases | Medium–large | Medium–high; Medium |
| 8 | Cancellable queue for installs and source builds | The operation coordinator is already a follow-up in this project's review | Large | Medium–high; Medium–high because operation coordination is cross-cutting |
| 9 | Import saves from a local Xbox connected-storage copy | New format reader | Large | Medium; High data-integrity sensitivity |
| 10 | Read-only mod discovery with compatibility and offline cache | New discovery layer | Medium | Medium; Medium due to a new remote-data trust boundary |
| 11 | Opt-in high-performance GPU preference for a runner | New | Small–medium | Medium–low; Medium because it changes a Windows preference |
| 12 | Optional in-game launcher bar | New | Medium–large | Low / later; Medium–high UI/integration risk |

### 1. Explain game exits and likely causes

**Priority:** High. **Effort:** Small–medium. **Risk:** Low if advisory only.

**Adds/helps:** Turn generic exit/error logs into useful explanations for device removal, uncaught C++ exceptions, access violations and missing runtime files. Helps users avoid changing unrelated launch settings.

**Current state:** New post-launch diagnosis; the existing readiness report is a pre-launch check.

**Source evidence:** [dazacode/vilauncher: src-tauri/src/diagnose.rs](https://github.com/dazacode/vilauncher/blob/bd3e6045491c0c5447d340fac9fbfe992c963bd0/src-tauri/src/diagnose.rs#L1380). Relevant commits: [`747bacf649`](https://github.com/dazacode/vilauncher/commit/747bacf649688df923c587916b9bcb7db05d6307), [`1cf0535601`](https://github.com/dazacode/vilauncher/commit/1cf053560155eb36491e46a1bfe879b24f794aa9).

**Local scope:** `Services/LaunchService.cs`, `Services/LogRelay.cs`, `MainWindow.xaml.cs`, `MainWindow.Safety.cs`; new `Services/LaunchDiagnosis.cs`.

**Required safeguards / tradeoffs:** Normalize signed Windows exit codes to their unsigned hexadecimal representation; combine bounded log evidence with the code. A device-loss category is not proof that the driver or hardware is faulty. Show evidence and advice; do not automatically change registry, shader settings or runtime DLLs. Reapply Redact before sharing.

### 2. Real progress for clone, build and shader preparation

**Priority:** High. **Effort:** Medium. **Risk:** Low–medium.

**Adds/helps:** Show phase, percentage or completed/total counts for Git, Cargo and supported shader/pipeline output. Explain first-run shader work instead of leaving the user guessing whether Play froze.

**Current state:** Partial: file downloads already report bytes/total; generic work uses indeterminate progress and text logs.

**Source evidence:** [dazacode/vilauncher: src-tauri/src/progress.rs](https://github.com/dazacode/vilauncher/blob/bd3e6045491c0c5447d340fac9fbfe992c963bd0/src-tauri/src/progress.rs#L1). Relevant commits: [`3664815fb7`](https://github.com/dazacode/vilauncher/commit/3664815fb72d55f1b1639eb75b43f67d231c2e25).

**Local scope:** `Services/ProcessRunner.cs`, `Services/RunnerService.cs`, `Services/LogRelay.cs`, `MainWindow.Activity.cs`, `MainWindow.xaml`; new bounded progress parser/state type.

**Required safeguards / tradeoffs:** Parse carriage-return updates without growing logs, retain the independent bounded relay, throttle UI refreshes, and use indeterminate progress when totals are unknown. Never invent a percent or time estimate. Retain XSEmu attribution when adapting its derived parsers.

### 3. Shared release-response cache and rate-limit feedback

**Priority:** High. **Effort:** Medium. **Risk:** Low–medium.

**Adds/helps:** Reduce repeated release requests across Darner/FoxHound/ReVIctory/Leila and show when a rate limit can be retried. Keep cached information explicitly marked as stale/offline.

**Current state:** New shared cache/backoff layer; bounded streaming API reads already exist.

**Source evidence:** [dazacode/vilauncher: src-tauri/src/github.rs](https://github.com/dazacode/vilauncher/blob/bd3e6045491c0c5447d340fac9fbfe992c963bd0/src-tauri/src/github.rs#L1). Relevant commits: [`063686b60c`](https://github.com/dazacode/vilauncher/commit/063686b60cf3bf560b48725499d69d4570967e7d).

**Local scope:** `Services/DownloadService.cs`, `Services/LauncherUpdateService.cs`, `MainWindow.FoxHound.cs`, `MainWindow.ReVIctory.cs`, `MainWindow.Leila.cs`, `MainWindow.NvidiaVersions.cs`; new `Services/ReleaseCache.cs`.

**Required safeguards / tradeoffs:** Use bounded entries/bytes and TTLs, conditional requests, per-host Retry-After/reset handling, cancellation and a manual refresh. Preserve artifact hash/digest requirements. Do not add login/token storage or assume anonymous 304 responses never consume quota. GitHub documents the quota exemption for correctly authorized conditional requests. Avoid HTML scraping as the initial implementation.

### 4. Targeted Git certificate retry and lock diagnostics

**Priority:** High. **Effort:** Small–medium. **Risk:** Medium.

**Adds/helps:** Explain stale shallow/index locks and certificate-store failures instead of only reporting that fetch/clone failed.

**Current state:** New targeted recovery; current updates already preserve edits and require fast-forward merges.

**Source evidence:** [dazacode/vilauncher: src-tauri/src/git_locks.rs](https://github.com/dazacode/vilauncher/blob/bd3e6045491c0c5447d340fac9fbfe992c963bd0/src-tauri/src/git_locks.rs#L1); [dazacode/vilauncher: src-tauri/src/platform/windows.rs](https://github.com/dazacode/vilauncher/blob/bd3e6045491c0c5447d340fac9fbfe992c963bd0/src-tauri/src/platform/windows.rs#L11). Relevant commits: [`8765dde176`](https://github.com/dazacode/vilauncher/commit/8765dde176f0a3ad3d2a2382a4db1367b280f222).

**Local scope:** `Services/RunnerService.cs`, `Services/ProcessRunner.cs`, `Services/ReadinessService.cs`; optionally a shared Git command helper.

**Required safeguards / tradeoffs:** For a recognized certificate-chain failure, offer one command-scoped Windows Schannel retry where supported; never set sslVerify=false or modify global Git configuration. VILauncher's lock cleanup uses a ten-second age threshold. Do not copy that deletion rule: another program may still own the repository. Begin with read-only diagnostics and a conservative recovery explanation.

### 5. Graphics-capability checks before install/play

**Priority:** High. **Effort:** Medium–large. **Risk:** Medium.

**Adds/helps:** Check mesh shaders, shader model, upload heaps and relevant Windows/runtime information for runners with verified requirements. Distinguish unsupported from unknown so users can make an informed runner choice.

**Current state:** New extension to readiness. Existing GPU choices/recommended settings and Agility checks do not query these capabilities.

**Source evidence:** [dazacode/vilauncher: src-tauri/src/platform/d3d12.rs](https://github.com/dazacode/vilauncher/blob/bd3e6045491c0c5447d340fac9fbfe992c963bd0/src-tauri/src/platform/d3d12.rs#L1); [dazacode/vilauncher: src/lib/hardware.ts](https://github.com/dazacode/vilauncher/blob/bd3e6045491c0c5447d340fac9fbfe992c963bd0/src/lib/hardware.ts#L24). Relevant commits: [`2a87a64859`](https://github.com/dazacode/vilauncher/commit/2a87a6485993290e2a6580e2431c35ed05ed8d4e), [`a1056db70a`](https://github.com/dazacode/vilauncher/commit/a1056db70a940008b69fd4d995b927a05a8c3d23).

**Local scope:** `Services/ReadinessService.cs`, `Models/RunnerProfile.cs`, `MainWindow.Diagnostics.cs`, `MainWindow.xaml`; new Windows graphics-capability service and reviewed per-runner requirements.

**Required safeguards / tradeoffs:** Run bounded background probes and dispose COM resources. Retain unknown on failed probes and account for the adapter actually chosen on multi-GPU PCs. Do not hard-block on GPU-name guesses or claim a missing upload heap alone proves the runner cannot launch. Verify requirements against each supported runner/version rather than treating the imported table as permanent truth.

### 6. Native CNF/Larp family support

**Priority:** High benefit; conditional. **Effort:** Large. **Risk:** High integration risk until provider and licensing checks pass.

**Adds/helps:** Add Original CNF, Community CNF-Larp and Larp-AMD with separate installation/data/settings locations; Series S/X launch; safe updates; first-run shader feedback; manual-install recognition and optional ultrawide settings.

**Current state:** New native integration. A user can already register a batch/executable loader manually, but there are no CNF-specific pages, managed settings, save routing or launch profiles.

**Source evidence:** [isaac-btw/AmericasLauncher: src/AmericasLauncher/MainWindow.CNF.cs](https://github.com/isaac-btw/AmericasLauncher/blob/9400da9078f9092a4fbfb18c5974b85da5d8a446/src/AmericasLauncher/MainWindow.CNF.cs#L15); [isaac-btw/AmericasLauncher: src/AmericasLauncher/MainWindow.CNF.Community.cs](https://github.com/isaac-btw/AmericasLauncher/blob/9400da9078f9092a4fbfb18c5974b85da5d8a446/src/AmericasLauncher/MainWindow.CNF.Community.cs#L13); [isaac-btw/AmericasLauncher: src/AmericasLauncher/Models/CnfSettings.cs](https://github.com/isaac-btw/AmericasLauncher/blob/9400da9078f9092a4fbfb18c5974b85da5d8a446/src/AmericasLauncher/Models/CnfSettings.cs#L1); [dazacode/vilauncher: src-tauri/src/launch_profile.rs](https://github.com/dazacode/vilauncher/blob/bd3e6045491c0c5447d340fac9fbfe992c963bd0/src-tauri/src/launch_profile.rs#L1). Relevant commits: [`60b2b1413c`](https://github.com/isaac-btw/AmericasLauncher/commit/60b2b1413cfaf175f95277ce44cafedcb350b86c), [`7a827c28ee`](https://github.com/isaac-btw/AmericasLauncher/commit/7a827c28ee719263fbdee498ac252b45997ac132), [`4973bcd068`](https://github.com/isaac-btw/AmericasLauncher/commit/4973bcd0685db21d43e3c704e80807bf43d232c7), [`df25d282a8`](https://github.com/dazacode/vilauncher/commit/df25d282a82bd7efdb8cf8c3265c8adad3d9899b).

**Local scope:** New CNF provider/model/UI files; `MainWindow.xaml`, `Models/AppConfig.cs`, `Services/SaveLibrary.cs`, `Services/SaveBackups.cs`, `Services/SafeStorage.cs`, `Services/ReadinessService.cs` and centralized launch routing.

**Required safeguards / tradeoffs:** Do not paste the AmericasLauncher files: their GPL-2.0-only headers conflict with its GPL-3.0-only README. Clarify the grant or implement the behavior independently using compatible sources. Verify each provider and its download metadata before enabling managed installation. Prefer a manual-folder first milestone. Stage updates with verified backups; preserve data/mods/settings and unknown files. Select GPU-appropriate FULL assets explicitly: current AML CommunityFullUrl prefers NVIDIA when both FULL archives exist. Treat larp.exe as a distinct runtime; isolate its environment, data and cache. Inspect/limit configuration-script behavior and require explicit user launch/trust boundaries; do not silently run downloaded scripts. Any supplemental shader package needs a trusted source, an expected hash, strict extraction and a clear failure path.

### 7. One version picker for source commits and release builds

**Priority:** Medium–high. **Effort:** Medium–large. **Risk:** Medium.

**Adds/helps:** Let a user intentionally pin a known working source commit or release and keep that selection through later update checks.

**Current state:** Partial: Darner/FoxHound/ReVIctory/Leila already offer older releases; generic source runners have previous-build restore but no arbitrary commit/tag picker.

**Source evidence:** [dazacode/vilauncher: src-tauri/src/versions.rs](https://github.com/dazacode/vilauncher/blob/bd3e6045491c0c5447d340fac9fbfe992c963bd0/src-tauri/src/versions.rs#L1); [dazacode/vilauncher: src-tauri/src/launcher/version_pick.rs](https://github.com/dazacode/vilauncher/blob/bd3e6045491c0c5447d340fac9fbfe992c963bd0/src-tauri/src/launcher/version_pick.rs#L1). Relevant commits: [`910af7adfa`](https://github.com/dazacode/vilauncher/commit/910af7adfa8842a1aaab63e1d6b6b1bcf0caaef5).

**Local scope:** `Services/RunnerService.cs`, `Models/AppConfig.cs`, `MainWindow.NvidiaVersions.cs`, release-provider partials and a new common version-picker service/dialog.

**Required safeguards / tradeoffs:** Cache lists on demand; show origin, exact revision, prerelease status and pin state. Build a selected revision in a separate owned checkout/staging area; never add reset --hard to the current clone. Preserve local edits and known-good artifacts. Extend rollback to the complete runtime payload when DLLs/data are version-coupled, rather than assuming that restoring only an EXE is enough.

### 8. Cancellable queue for installs and source builds

**Priority:** Medium–high. **Effort:** Large. **Risk:** Medium–high because operation coordination is cross-cutting.

**Adds/helps:** Queue compatible requested work instead of making the user wait and click again. Serialize resource-heavy builds, show what is waiting, and permit removing a pending item.

**Current state:** The operation coordinator is already a follow-up in this project's review; the reorderable queue is a new workflow extension.

**Source evidence:** [dazacode/vilauncher: src-tauri/src/launcher/bulk.rs](https://github.com/dazacode/vilauncher/blob/bd3e6045491c0c5447d340fac9fbfe992c963bd0/src-tauri/src/launcher/bulk.rs#L1); [dazacode/vilauncher: src-tauri/src/build_activity.rs](https://github.com/dazacode/vilauncher/blob/bd3e6045491c0c5447d340fac9fbfe992c963bd0/src-tauri/src/build_activity.rs#L1). Relevant commits: [`4236374937`](https://github.com/dazacode/vilauncher/commit/4236374937c8eecf4ee9b6e9899adb1dd29ae210).

**Local scope:** New operation coordinator/queue; `MainWindow.xaml.cs` busy guards, `Services/RunnerService.cs`, download/save/install handlers and Activity UI.

**Required safeguards / tradeoffs:** Recheck paths, trust, disk space, cancellation and current state when a job starts, not only when it is queued. Do not queue destructive reset/restore/uninstall as part of the first increment. Preserve one-game and save/storage reservations, stop only owned processes, and handle shutdown without abandoning file swaps.

### 9. Import saves from a local Xbox connected-storage copy

**Priority:** Medium. **Effort:** Large. **Risk:** High data-integrity sensitivity.

**Adds/helps:** List locally available slots, dates and sizes from a user-selected connected-storage copy and import a selected compatible slot into a runner/save profile.

**Current state:** New format reader; checked backups, backup browser, title selection and transactional replacement already exist and should be reused.

**Source evidence:** [dazacode/vilauncher: src-tauri/src/save_wgs.rs](https://github.com/dazacode/vilauncher/blob/bd3e6045491c0c5447d340fac9fbfe992c963bd0/src-tauri/src/save_wgs.rs#L1). Relevant commits: [`14c6da4d2e`](https://github.com/dazacode/vilauncher/commit/14c6da4d2ece7eeb321c272ff420032a4ab4ee17).

**Local scope:** New bounded connected-storage reader; `MainWindow.AutoSave.cs`, `MainWindow.SaveMods.cs`, `Services/SaveLibrary.cs`, `Services/SaveBackups.cs` and `Services/SafeStorage.cs`.

**Required safeguards / tradeoffs:** Read only the selected copy; do not fetch cloud data, decrypt, repair or guess missing blobs. Validate supported index/container versions, traversal/links, counts and sizes. Preview slot and destination title, make a verified backup, then stage/swap. ReVIctory should receive an explicit new save profile where appropriate. Test malformed/truncated/linked/oversized/cloud-only fixtures before real-data use. Preserve XSEmu attribution.

### 10. Read-only mod discovery with compatibility and offline cache

**Priority:** Medium. **Effort:** Medium. **Risk:** Medium due to a new remote-data trust boundary.

**Adds/helps:** Browse descriptions, author links and supported runtimes without treating every available mod as installable or safe. Keep the last validated list for offline browsing.

**Current state:** New discovery layer; existing ViceX/World Smith installers, own-mod import, enable/disable and runner-specific mod folders are already present.

**Source evidence:** [dazacode/vilauncher: src-tauri/src/mod_catalog.rs](https://github.com/dazacode/vilauncher/blob/bd3e6045491c0c5447d340fac9fbfe992c963bd0/src-tauri/src/mod_catalog.rs#L1); [dazacode/vilauncher: src-tauri/src/brand.rs](https://github.com/dazacode/vilauncher/blob/bd3e6045491c0c5447d340fac9fbfe992c963bd0/src-tauri/src/brand.rs#L1). Relevant commits: [`eca9682de5`](https://github.com/dazacode/vilauncher/commit/eca9682de50ee71bed7c0c1a31368017bd096d5e).

**Local scope:** New bounded catalog client/cache, optional Mods discovery view, `MainWindow.SaveMods.cs` and existing link-validation/import helpers.

**Required safeguards / tradeoffs:** Start with descriptions and author links only, matching VILauncher's reader module rather than inventing one-click downloads. Validate URLs, schema, size and cache age; do not execute metadata, copy third-party artwork without rights, or treat a verification grade as a security guarantee. Any later installer must separately verify origin/hash, dependencies, destination and rollback.

### 11. Opt-in high-performance GPU preference for a runner

**Priority:** Medium–low. **Effort:** Small–medium. **Risk:** Medium because it changes a Windows preference.

**Adds/helps:** Help multi-GPU/laptop users select the intended adapter for the specific runner executable.

**Current state:** New; manual GPU preset selection is a different existing capability.

**Source evidence:** [dazacode/vilauncher: src-tauri/src/platform/windows.rs](https://github.com/dazacode/vilauncher/blob/bd3e6045491c0c5447d340fac9fbfe992c963bd0/src-tauri/src/platform/windows.rs#L1008).

**Local scope:** `Services/LaunchService.cs`, relevant runner launch partials, Settings UI and a new per-executable GPU-preference helper.

**Required safeguards / tradeoffs:** Unlike the source's automatic write on Play, make this an explicit opt-in action. Preserve existing user choices, record only app-authored changes, explain the exact executable, avoid elevation, and provide a reversible restore. Never change global GPU or driver/security settings. Validate actual adapter selection rather than promising an FPS gain.

### 12. Optional in-game launcher bar

**Priority:** Low / later. **Effort:** Medium–large. **Risk:** Medium–high UI/integration risk.

**Adds/helps:** An optional small bar can show the active runner/time and offer Show launcher/Stop without hunting for the tray.

**Current state:** New; the existing Activity drawer, tray actions and window controls are not an in-game overlay.

**Source evidence:** [dazacode/vilauncher: src-tauri/src/ingame_bar.rs](https://github.com/dazacode/vilauncher/blob/bd3e6045491c0c5447d340fac9fbfe992c963bd0/src-tauri/src/ingame_bar.rs#L1). Relevant commits: [`8b24b8ffd2`](https://github.com/dazacode/vilauncher/commit/8b24b8ffd22974f65f527c3cf75f3dcb2a17804e).

**Local scope:** New non-activating overlay window/service; tracked launch lifecycle, `MainWindow.Shell.cs`, Settings and owned-process stop routing.

**Required safeguards / tradeoffs:** Off by default, no process injection, no focus theft, only the owned game's foreground display, and immediate cleanup on exit. Test exclusive/borderless/fullscreen, keyboard access, mixed-DPI and multi-monitor cases. Stop must obey existing ownership and confirmation rules. Do not combine it with automatic benchmark uploading.

## Runner/provider details

The six entries in the existing AML runner JSON describe the same custom slots, Darner, Leila and SandBar as the local catalog; no changed repository URL was identified there. Hardcoded Darner, FoxHound, ReVIctory and Leila provider identities also match. Native CNF support is in separate upstream partials, not new entries in that JSON.

| Candidate family | Source identifier observed | Proposed treatment |
|---|---|---|
| Original CNF | `https://git.gtahub.st/recklessfish/CNF-Larp` | Separate runtime/provider, with manual-folder support first and managed downloads gated by verification |
| Community CNF-Larp | `https://github.com/gamingwithhomie/larp` | Explicit AMD/NVIDIA FULL selection; reject incremental/update-only archives for a full installation |
| Larp-AMD | `https://github.com/iceboerg00/larp-amd` | Separate install/data/settings/save identity; validated full asset selection |

These are source-reported provider identifiers, not proof of current artifact safety, licensing, availability or performance. VILauncher additionally reads changing VIPortLive/PortWatch project feeds; this review does not turn every feed entry into an approved runner or automatic installer. AnyXboxSeries, scarlett-layer, FurrVI and VIctory-LITE are further leads mentioned in its source/release material, not vetted additions in this report.

## Duplicates excluded and changes not recommended as-is

- Already present locally: verified timestamped backups, retention/backup browser, transactional save import/restore, favorites, per-game profiles, report redaction, Windows backslash ZIP-path normalization, older releases for the dedicated providers, previous-build restore, source-edit preservation and owned-process cancellation. Do not resell these as new features. The version-picker recommendation extends source revision selection and payload completeness rather than adding rollback from scratch.
- Existing download byte progress is retained; the progress proposal adds Git/build/shader phase parsing.
- Preserve SimpLoaderVI's theme, fonts, VI branding and update repository. Do not replace the UI wholesale with AML's new dark-only design or VILauncher's React/Tauri shell.
- Do not import AML's expanded reset behavior for CNF/ReVIctory game homes without this app's existing data-preservation boundaries, verified backups and explicit destructive-operation review.
- Do not automatically delete repository locks merely because they are old, expand trusted Git directories broadly, install from undeclared mirrors, silently choose a prebuilt release after a failed reviewed source build, run downloaded configuration scripts, or relax hash/TLS checks.
- Source-to-prebuilt fallback is a useful later provider capability: offer it explicitly after a failed build, name the source/version/asset, require verification and staging, and retain the old build. A generic automatic fallback is not recommended now because provider identity, multi-EXE selection, shaders/DLLs and provenance differ. Source: [release selection](https://github.com/dazacode/vilauncher/blob/bd3e6045491c0c5447d340fac9fbfe992c963bd0/src-tauri/src/release.rs) and [fallback commit](https://github.com/dazacode/vilauncher/commit/c3587f42a44430efcd10722adc89a536c4d7938b).
- Thai and Persian/RTL are useful accessibility/localization follow-ups. Thai direct reuse has the AML license-header issue; Persian needs translated-label coverage, an appropriate licensed font and selective RTL so paths, arguments and logs stay readable. No automatic localization import is proposed.
- Linux/Proton, macOS/CrossOver, AI-agent control endpoints, broad drive scans, benchmark uploads and large developer/harness suites are outside this Windows-focused comparison's first increments. They add significant scope or trust/performance costs.

## Suggested increments (proposals, no version bump)

1. **Diagnostic and network reliability:** items 1, 3 and the non-destructive portions of 4. Fixture-test exit normalization, unknown causes, 403/429/backoff, bounded stale caches, certificate retry scoping and locks owned by another process.
2. **Visible work and readiness:** items 2 and 5; use bounded output fixtures and real adapter probes before claiming runtime validation.
3. **CNF pilot:** item 6 after the licensing/provider gates. Start with a manually selected installation and independent per-runner settings/data. Add verified managed installation only after source/package and save-preservation tests.
4. **Version and operation model:** item 7, then item 8 after coordinator invariants are stable. Avoid combining this broad refactor with first-time save-format import.
5. **Save/data and optional conveniences:** item 9 behind validated fixtures, then individually chosen items 10–12. Keep mod discovery read-only initially and GPU/overlay features opt-in.

## Primary documentation checks

- [Git configuration: TLS backend and certificate verification](https://git-scm.com/docs/git-config#Documentation/git-config.txt-httpsslBackend): a Windows trust-store retry must preserve certificate validation and remain command-scoped.
- [GitHub REST best practices](https://docs.github.com/en/rest/using-the-rest-api/best-practices-for-using-the-rest-api#use-conditional-requests): the documented primary-quota exemption for a 304 response requires correct Authorization. Do not copy VILauncher's broader comment as a guarantee for this app's anonymous requests.
- [GitHub REST rate limits](https://docs.github.com/en/rest/using-the-rest-api/rate-limits-for-the-rest-api): respect response headers, backoff and bounded retries.
- [Microsoft DXGI errors](https://learn.microsoft.com/en-us/windows/win32/direct3ddxgi/dxgi-error): an error category supports a diagnostic, not a guaranteed root-cause diagnosis.

No builds/tests were run for this report because no implementation changed and upstream execution is prohibited by +aml. Future implementation validation is specified per item. No commits, releases or user-installation changes were made by this comparison.


## Selected implementation: v2.3.3

Items 1–4 were selected by the user and implemented independently in C#, preserving the existing WPF shell and app identity. No source files or artwork were copied from either comparison project.

- `LaunchDiagnosis` normalizes Windows exit statuses, gives advisory explanations and retains only two bounded graphics-error evidence flags per run. It never changes game data or graphics configuration. Launcher, Darner, ReVIctory, Leila, FoxHound and local-loader exits use the explanations.
- `OperationProgress` parses supported Git percentages, Cargo build counts and shader/pipeline fractions. Unknown totals remain indeterminate. The shared Activity label follows the detached panel, UI updates are throttled, CR tool output uses the bounded reader, and busy guards now use operation state rather than the progress animation.
- `ReleaseCache` uses a two-minute memory-only TTL, ETag revalidation, 32-entry / 8 MiB retained-text budgets, bounded response reads and host cooldowns. Manual refresh revalidates while respecting cooldowns. Failed requests never silently return stale metadata. The self-updater uses its own cache with its original restricted HTTP transport; download verification is unchanged. Anonymous 304 responses are not assumed quota-free.
- `GitRecovery` diagnoses lock files without deleting them. Recognized certificate-chain failures get one Windows Schannel retry for fetch/ls-remote, or clone only when its failed destination no longer exists. Partial clones, user edits and TLS verification are preserved. Readiness includes lock guidance.

Fixture validation covers signed exit codes and bounded evidence, real child-process CR/long output/exit status, certificate retry arguments and preserved locks, TTL/ETag/manual refresh/cancellation, host cooldowns and expiration, entry/byte eviction, oversized metadata, extreme retry delays and rejection of stale fallback. Real game crashes, corporate certificate environments and live rate limits were not exercised. The remaining candidates are recommendations, not implemented features.
