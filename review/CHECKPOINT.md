# Paused development checkpoint

Work is paused at the user's request. No push or release publication was requested.

## Current source

- Working copy: SimpLoaderVI-Windows; derived from AmericasBase with the previously added local-loader support.
- .NET 10 target; WPF plus Windows Forms for the native tray icon.
- Local .bat/.cmd/.exe loaders, saved launch configuration, validation, and owned-process stop controls.
- Shared RMPCS/RustyLlama theme/control approach, system/light/dark modes, accent palettes and font choices; no Degenerates Inc. application branding.
- Collapsible navigation (Ctrl+B), right activity drawer (Ctrl+J), responsive settings/save/mod pages.
- Pink/blue sad plush puppy icon reading SimpLoader VI, Miami lettering with cyan-to-pink TOP-TO-BOTTOM gradient. Source PNG is 1254x1254; ICO contains 8 resolutions, including 16/32/256px. Applied to application and tray.
- Tray Show/Hide, Local Loaders, Activity, Check for updates, Exit; minimize/close to tray are opt-in.
- Separate SimpLoaderVI settings root. Upstream launcher self-update is disabled until this app has its own release repository.
- Atomic configuration saves, localization excludes logs/user names, and the inherited unawaited Leila refresh warning was corrected.

## Verified

- 56 local-loader checks passed, including real .exe/.bat/.cmd fixture execution.
- 141 shell checks passed, including theme contrast, actual template text inheritance, expander headers, data identity, update guard, and native icon loading.
- Source built successfully on .NET 10. A framework-dependent executable was produced earlier, but the build/win-x64-final folder may PRECEDE the latest expander/save-layout fixes. Rebuild before handing out an executable.
- Isolated WPF renders cover main screens at large/minimum sizes, light-mode samples, and the activity/navigation layout. This is not a full interactive application/tray/game test.
- No real game files, saves, installations, or remote releases were changed.

## Resume next

1. Collect/review the latest isolated render run and inspect updated Saves, Home, Settings, and the activity drawer. Review renderer is temporary at C:\workspace\americas-review; evidence is in review/evidence (ignored by Git).
2. Finish review/REVIEW_AND_ROADMAP.md with the comprehensive +opt findings and +sug recommendations. The file currently contains this checkpoint summary, not a completed review.
3. Rebuild/publish locally after the final source state, validate the final output, and consolidate the older build output folders. Keep the full output directory with the exe.
4. Update BUILD.md and docs/LOCAL_LOADERS.md to reflect the final SimpLoaderVI name, independent data root, tray/UI changes, and final validation results. Some documentation still describes the earlier Americas Launcher working copy.

## Important unresolved review findings

- HIGH: Custom cache deletion accepts arbitrary selected folders; Cool Start also deletes shared victory/darner trees containing saves. Require owned-directory boundaries and preserve game saves by default. MainWindow.xaml.cs: BrowseCustomCacheDir_Click, DeletePipelineCache_Click, CoolStart_Click; RunnerService.DeleteDirectorySafe.
- HIGH, reproduced on temporary data using the actual method: ReplaceSavesFolder accepts a ZIP without saves/ files and replaces current saves with an empty folder. Validate contents and use a rollback-capable swap before deleting anything. MainWindow.AutoSave.cs:279. Traversal entries were correctly rejected and preserved current saves.
- Save restore deletes current saves before moving the backup; saves.old is only the first backup; title detection chooses the newest title directory. Add transactional replacement and explicit title selection.
- Configuration accepts JSON null collections (including local-loader Arguments); UI SequenceEqual can throw. Corrupt config fallback does not preserve the original, and I/O errors are not recovered gracefully.
- Downloads: Darner/FoxHound lack artifact digest verification; unknown Leila releases only log a hash; self-update checksum verification is optional in its retained backend. FoxHound deletes its working installation before validating/staging the replacement.
- Offline health can be classified Broken; Leila is incorrectly routed through source/Git health/Quick Play update logic.
- UI busy states do not guard every cross-page action. Shared temporary build/archive names and launch-options .tmp can race across instances; source update resets local edits with git reset --hard.
- Logs have bounded visual retention but unbounded incoming queues and game.log growth. Existing process lifecycle code lacks complete disposal/cancellation cleanup; Leila attaches exit handling after start.
- New UI strings need localization. Some inherited table keys are duplicated; do not remove generated/interface/reflection methods simply because text search finds one occurrence.
- Licence resolved on 2026-12-05: GPL-3.0-only throughout (root LICENSE and every source header), matching upstream's GPL v3 relicense of 2026-12-02. See THIRD-PARTY-NOTICES.md.
- No third-party NuGet packages were listed. Live vulnerability feeds, third-party runner source/dependencies, real game launch, installer testing, and full tray/keyboard/DPI interaction were not verified.

## Suggested roadmap to finish ranking

Safety first: bounded cleanup + transactional save import/restore + config recovery + staged verified downloads. Then unify runner kinds/offline states and lifecycle coordination. Feature candidates: timestamped save snapshot history (partial existing backup), local-loader Quick Play/favorites integration (partial existing features), read-only preflight diagnostics (partial dependency checks), per-game profiles (new), redacted diagnostic export (new), and versioned preset import/export (new). For each, finish benefit/status/effort/risk/priority before proposing implementation. No new feature proposals are authorized for implementation solely by +sug.