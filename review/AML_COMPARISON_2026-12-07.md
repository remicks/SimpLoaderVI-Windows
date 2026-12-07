# Upstream comparison after SimpLoaderVI v3.0.0 — December 7, 2026

## Snapshot and scope

Local source: main d24b696 (v3.0.0 release tag 359253a; subsequent changes record validation only). Read-only comparison; no application implementation, build, release, real installation or game-data operation was performed. No upstream code, scripts, binaries or trainers were executed. No local model or sub-agents were used.

| Project | Reviewed main | Latest listed release | Change since previous comparison |
|---|---|---|---|
| [AmericasLauncher](https://github.com/isaac-btw/AmericasLauncher) | [bff610d51c](https://github.com/isaac-btw/AmericasLauncher/commit/bff610d51cc824c815f93b01aaf4fbf74e34fd82) | [v2.4.6](https://github.com/isaac-btw/AmericasLauncher/releases/tag/v2.4.6) | Four main-history records after c2b826ce: release notes, independent CNF save targets, per-release build variants/renaming, and the package-selection merge. |
| [VILauncher](https://github.com/dazacode/vilauncher) | [bd3e604549](https://github.com/dazacode/vilauncher/commit/bd3e6045491c0c5447d340fac9fbfe992c963bd0) | [v2.3.0](https://github.com/dazacode/vilauncher/releases/tag/v2.3.0) | Main SHA and latest listed release unchanged. Repository push timestamps alone do not establish new main features. |

Read 40 recent commit records and five release records per repository, both complete recursive inventories, focused current source/README/license files, and the individual four newer AML commit responses. Checked local registration, native launch, Auto Save/default save, registered data, version controls, mod catalog and World Smith code. This is a focused comparison, not an exhaustive security audit or runtime compatibility test.

## Already shipped; do not propose again

v3.0.0 has one runner/local library, unlimited custom registrations, explicit save/mod folders, verified registered-save snapshots/import/export, runtime rollback, installed-version pins, an operation queue, manual native Larp profiles and curated mod discovery. Earlier releases already added progress parsing, exit explanations, bounded metadata caching/backoff, conservative Git certificate retry/lock guidance and per-adapter graphics diagnostics.

Important distinctions: pinning an installed version is not choosing an arbitrary source commit to build; ZIP import is not Xbox connected-storage import; registering a saves folder is not exposing that registration in Auto Save's install picker; local Larp registration is not managed CNF package installation.

## Licensing and source boundaries

AML's repository LICENSE is GPLv3, but the inspected CNF, CNF community/settings, AutoSave and WorldSmith files begin with GPL-2.0-only headers. Treat those as an unresolved code-reuse gate. Independently implement behavior and factual metadata; do not copy affected source into this GPL-3.0-only project without clarification.

VILauncher declares GPL-3.0-or-later in README, src-tauri/Cargo.toml and LEGAL.md. Its version picker, Larp, Xbox-save and overlay modules credit XSEmu. GPLv3-compatible adaptation is a candidate subject to per-file/dependency review and preserved attribution, not blanket permission for all code, shaders, artwork or packages.

## Ordered recommendations

The order balances benefit with implementation risk. These are recommendations only; none is newly authorized for implementation.

### 1. Validate native Larp's complete runtime before launch

**Status / benefit:** Partial implementation; high priority. The adapter already supplies console/frame rate and isolated data/cache with inherited LARP_ variables removed. It does not validate replacement shaders or model explicit shader/DLSS/FSR paths. A user-selected working folder may differ from the expected runtime root. Add a bounded read-only preflight, clear missing-file feedback and a first-run compilation explanation before adding optional advanced switches.

**Evidence:** VILauncher [launch_profile.rs](https://github.com/dazacode/vilauncher/blob/bd3e6045491c0c5447d340fac9fbfe992c963bd0/src-tauri/src/launch_profile.rs), [df25d282a8](https://github.com/dazacode/vilauncher/commit/df25d282a82bd7efdb8cf8c3265c8adad3d9899b). Primary Larp-AMD [setup guide](https://github.com/iceboerg00/larp-amd/blob/main/docs/setup-and-quickstart.md) documents the full runtime layout and additional environment paths. Its [environment reference](https://github.com/iceboerg00/larp-amd/blob/main/docs/environment-variables.md) documents explicit run/console/stream-budget switches. Treat its behavioral claims as project documentation, not local proof.

**Local scope:** Services/LocalLoaderService.cs; Models/LocalLoader.cs; MainWindow.LocalLoaders.cs; native fields in MainWindow.xaml; readiness service and LocalLoaderChecks.

**Effort / risk / license:** Medium; low risk for read-only checks, medium for launch changes. Independently validate each supported runtime/version rather than assuming every larp.exe has the same features. Preserve explicit paths and no-link boundaries. Do not download replacement shaders from VILauncher's third-party package, auto-run configure scripts, change driver profiles, or clear caches. VIL source is a GPLv3 adaptation candidate; AML CNF code is behind the reuse gate.

### 2. Connect stored Auto Save choices to registered runners

**Status / benefit:** Partial implementation; high priority. Registered runners have ZIP import, backups and explicit saves folders, but AutoSaveInstall_Click still builds only Darner/VIctory/ReVIctory checkboxes, and the built-in default-save controls are hidden for registered entries. Offer compatible registrations as explicit destinations and allow loading an already-kept save without downloading it again.

**Evidence:** AML [33cdc7d41e](https://github.com/isaac-btw/AmericasLauncher/commit/33cdc7d41e596b11551e5721c244155ee1421cb6), MainWindow.AutoSave.cs: separate Community CNF-Larp and Larp-AMD targets replace dependence on the currently selected CNF page.

**Local scope:** MainWindow.AutoSave.cs; MainWindow.SaveDefaults.cs; MainWindow.RunnerData.cs; Services/SaveLibrary.cs; Services/FolderSnapshots.cs; save UI/config and storage fixtures.

**Effort / risk / license:** Medium; medium data-integrity risk. Generate choices from stable IDs with valid registered folders, show the exact destination, keep all replacements behind verified backup plus staging/swap, revalidate after dialogs and never fall back to another runner. Do not assume save-format compatibility. The Larp-AMD setup guide says its migration needs both saves and storage: implement any future multi-folder transfer as an explicitly versioned provider operation, not by silently widening the generic saves folder. Independent implementation required for AML's GPL-2.0-only source.

### 3. Add a source commit/tag version picker

**Status / benefit:** Partial implementation; medium-high priority. Current Versions pins installed versions and restores provider payloads; some providers already have older-release pickers. Custom source runners still lack a reviewed list of commit/tag choices that can be built on request.

**Evidence:** VILauncher [version_pick.rs](https://github.com/dazacode/vilauncher/blob/bd3e6045491c0c5447d340fac9fbfe992c963bd0/src-tauri/src/launcher/version_pick.rs), [910af7adfa](https://github.com/dazacode/vilauncher/commit/910af7adfa8842a1aaab63e1d6b6b1bcf0caaef5). Its install action accepts only an ID in the previously displayed list and routes installation through normal machinery.

**Local scope:** MainWindow.Operations.cs; MainWindow.RunnerLibrary.cs; Services/RunnerService.cs; Services/RuntimePackages.cs; version metadata/config and storage checks.

**Effort / risk / license:** Medium-large; medium risk. Resolve the selected ref to an immutable commit, rebuild in isolated staging, retain current working runtime and data, refuse unsafe source/local-edit conflicts, recheck queued definitions and respect existing pins. Never use a forced checkout/reset to discard user edits. GPLv3-compatible adaptation candidate with VILauncher/XSEmu notices if source is adapted.

### 4. Expand World Smith's verified version and target selection

**Status / benefit:** Partial implementation; medium priority. Current managed installation supports the latest DLL and three built-in destinations. Add an older-release picker first; extend to explicitly registered native-Larp mods folders only when that variant's mod-loader support is documented.

**Evidence:** AML [MainWindow.WorldSmith.cs](https://github.com/isaac-btw/AmericasLauncher/blob/bff610d51cc824c815f93b01aaf4fbf74e34fd82/src/AmericasLauncher/MainWindow.WorldSmith.cs), earlier [d15a650d54](https://github.com/isaac-btw/AmericasLauncher/commit/d15a650d54c560426ade3bb97614c6bbcdf9d524). The current [World Smith installation instructions](https://github.com/worldsmithh/WorldSmithTrainerVI#install) distinguish native Larp's mods folder from CNF Larp's separate loader.

**Local scope:** MainWindow.WorldSmith.cs; MainWindow.ModCatalog.cs; Services/ModCatalog.cs; registered target resolution; digest and replacement fixtures.

**Effort / risk / license:** Medium; medium risk. Every selected asset must retain official-URL and mandatory-digest checks, explicit target preview, backup and staged DLL replacement. Do not treat all larp.exe variants as mods-folder compatible, run injector scripts, or adopt upstream security-warning bypass advice. Independently implement AML behavior; retain applicable World Smith attribution if adapting its code or methods. No mod binary is bundled by this proposal.

### 5. Add a small native-Larp settings editor with conflict-safe refresh

**Status / benefit:** New editor beyond existing launch fields; medium priority. Start with documented picture/display settings, including ultrawide options where supported. Refresh displayed values after the owned game exits so settings changed in-game do not leave stale UI.

**Evidence:** AML [MainWindow.CNF.Settings.cs](https://github.com/isaac-btw/AmericasLauncher/blob/bff610d51cc824c815f93b01aaf4fbf74e34fd82/src/AmericasLauncher/MainWindow.CNF.Settings.cs), [cdbf144a01](https://github.com/isaac-btw/AmericasLauncher/commit/cdbf144a0129fe02bf3f5ddcdc8272ad3c856a2b) and ultrawide change 4cfe98d4c6. Larp-AMD documents settings.ini but support varies by distribution/version.

**Local scope:** New bounded INI adapter; MainWindow.LocalLoaders.cs; local settings view/model; owned-process exit hook and config conflict fixtures.

**Effort / risk / license:** Medium-large; medium risk. Select title/data identity explicitly; preserve comments, unknown keys and current unsaved edits, use atomic writes and require conflict resolution for concurrent changes. Observe only tracked process exit; do not copy AML's broader process-name watcher. Independent implementation required for GPL-2.0-only files.

### 6. Add verified CNF/Larp package management with explicit Windows/GPU variants

**Status / benefit:** New managed provider beyond manual registration; medium priority, conditional. Avoid sending users to the wrong AMD/NVIDIA or update-only archive; preserve independent data identities when switching runtime variants.

**Evidence:** AML [81e983e05c](https://github.com/isaac-btw/AmericasLauncher/commit/81e983e05cd1da67b2023a0c8629c2a720065369) and [60930c9c3b](https://github.com/isaac-btw/AmericasLauncher/commit/60930c9c3beec6adaf7660138fdd4bb901f1886a); current [community resolver](https://github.com/isaac-btw/AmericasLauncher/blob/bff610d51cc824c815f93b01aaf4fbf74e34fd82/src/AmericasLauncher/MainWindow.CNF.Community.cs) lists Windows FULL, explicit Windows NVIDIA FULL, Windows AMD FULL and Linux FULL assets.

**Local scope:** New provider resolver; RunnerRegistry/provider metadata; download service; OperationCoordinator; RuntimePackages; version UI; digest/layout fixtures.

**Effort / risk / license:** Large; high integration risk. Ship only after direct publisher endpoint, redistribution conditions, package layout and verifiable hashes/signatures are confirmed. Use a unique matching Windows asset, not the first ZIP; exclude Linux packages from install actions in this Windows app. Separate variant IDs/storage; preserve saves/mods/settings, stage/verify complete payload and keep rollback. No automatic configure scripts or silent GPU changes. AML code must be independently implemented. Direct gamingwithhomie/larp README retrieval failed during this review, so that distribution's current package provenance remains unresolved; no automatic installer is ready to recommend shipping.

### 7. Import a user-selected Xbox connected-storage copy

**Status / benefit:** New save format; medium priority after save integration. List available slots from a local folder copy, preview their destination and import a chosen slot without cloud/account access.

**Evidence:** VILauncher [save_wgs.rs](https://github.com/dazacode/vilauncher/blob/bd3e6045491c0c5447d340fac9fbfe992c963bd0/src-tauri/src/save_wgs.rs), [14c6da4d2e](https://github.com/dazacode/vilauncher/commit/14c6da4d2ece7eeb321c272ff420032a4ab4ee17): index format 14, container format 4, bounded counts/bytes/depth, skipped cloud-only slots.

**Local scope:** New bounded parser and preview; MainWindow.RunnerData.cs; SaveLibrary/SaveBackups/FolderSnapshots/SafeStorage integration; malformed-format fixture suite.

**Effort / risk / license:** Large; high data-integrity sensitivity. Read only the selected copy, reject links/traversal/unsupported formats, never decrypt or fetch cloud data, make verified backups and stage replacements. Do not equate a successful parse with game compatibility. GPLv3-compatible VILauncher/XSEmu adaptation candidate with attribution review.

### 8. Offer an explicit per-executable GPU preference

**Status / benefit:** New convenience; lower priority, mainly for multi-GPU/laptop users. Capability diagnostics and an AMD/NVIDIA preset do not choose the physical adapter.

**Evidence:** VILauncher [platform/windows.rs](https://github.com/dazacode/vilauncher/blob/bd3e6045491c0c5447d340fac9fbfe992c963bd0/src-tauri/src/platform/windows.rs) contains the per-executable Windows preference handling.

**Local scope:** Readiness guidance, optional preference service/settings UI and tracked executable identities.

**Effort / risk / license:** Small-medium; medium settings-change risk. Prefer guidance first; any write must be explicit, preserve existing choices, be reversible and remain per-executable without elevation or driver/global changes. No promised FPS gain. GPLv3-compatible source candidate after attribution/per-file review.

### 9. Optional in-game launcher bar

**Status / benefit:** New, low priority. Show runner/time, bring the launcher forward and stop the owned game without searching for the tray.

**Evidence:** VILauncher [ingame_bar.rs](https://github.com/dazacode/vilauncher/blob/bd3e6045491c0c5447d340fac9fbfe992c963bd0/src-tauri/src/ingame_bar.rs), [8b24b8ffd2](https://github.com/dazacode/vilauncher/commit/8b24b8ffd22974f65f527c3cf75f3dcb2a17804e).

**Local scope:** New non-activating WPF window; owned-game lifecycle, shell and opt-in settings.

**Effort / risk / license:** Medium-large; medium-high UI/integration risk. Off by default, no injection, focus theft or uploads; show only with the tracked foreground game and test fullscreen/DPI/multiple monitors. Stop obeys existing ownership rules. GPLv3-compatible adaptation candidate with VILauncher/XSEmu attribution.

## Catalog, URLs and exclusions

AML's six baseline id/gitUrl/exe tuples match the local catalog: three legacy custom templates, Darner at git.gtahub.st/TrustNo1/Darner.git, Leila at tshadofr/Leila.git and SandBar at SandBar-developer/VIctory-SandBar.git. Do not reintroduce a three-slot limit or fixed duplicates. Its newer CNF sources are separate provider logic: gamingwithhomie/larp and iceboerg00/larp-amd. Larpcity (Community) is a display rename, not evidence that a repository URL or stable identity changed; preserve user-assigned names.

The source-tree save-ZIP inventory remains available from AML's saves directory; SimpLoaderVI already reads that list dynamically with escaped paths. No save ZIP was downloaded/converted and no new hardcoded save feed is needed.

VILauncher still uses VIPortLive/PortWatch project feeds and ViL-mods plus gta6-mods-catalog mod feeds in brand.rs. These are candidate metadata sources, not trusted runner providers or proof of mod compatibility. The local curated catalog is already present, so do not propose discovery itself as new. Remote catalog expansion could be revisited separately with bounded schemas, official links and reviewed runtime compatibility; no automatic feed import or new external integration is proposed here.

Do not adopt Linux/Proton paths, broad drive searches, automatic global fixes, lock deletion, automatic prebuilt fallback, upstream branding/self-update identity, broad reset deletion, injector-script execution or third-party replacement-shader packages. Manual external links do not authorize launching downloaded programs.

## Suggested release sequence and validation

Subsequent user selection: items 1 and 2 were explicitly authorized together with +cpr and implemented independently for v3.0.1. See STATUS.md for final coverage/publication state. Other items remain recommendations only. The sequence below records the original proposed split.

1. **3.0.1 — native launch readiness:** item 1, first-run guidance and focused missing-runtime/path fixtures.
2. **3.0.2 — save destinations and recovery:** item 2; optionally item 4's older-version picker if its digest/recovery checks remain focused.
3. **3.0.3 — source version choices:** item 3 through the existing queue/runtime recovery; add item 5 only after its runtime/title schema is established.
4. **Later, separately selected:** item 6 only after provenance/hash gates; item 7 with a dedicated malformed-input suite; items 8-9 only if useful to the user.

Versions are illustrative, following the patch-number preference; these changes are not scheduled or implemented. For implementation, test only disposable fixtures, run affected suites plus a Release build, and do live modal/queue/launch checks without touching real saves. No tests were rerun for this read-only comparison. The v3.0.0 live-test limitations (physical tray click, maximized tray transition, mixed DPI and real game/installer flows) still stand.

