# v3.0.3 UI consistency validation

## Scope

- Unified the six fixed page action bars using shared themed footer button/status styles. Save/Stop/launch buttons have consistent 44 px minimum height, padding, type and gaps; the original action handlers and enablement bindings remain.
- FoxHound navigation selects the shared Runners Activity log and has a Show log action. Its settings heading matches the other runner pages.
- Attached Activity remains in its own column even when the window cannot grow, rather than covering page actions.
- Removed rigid widths from FoxHound paths, Darner upscale information, save selectors and appearance switches. Build/backup explanations in Settings sit below their switches.
- Home stacks release notes below Quick Play when two readable columns do not fit; it uses the full width if no release notes exist. The moved preset tooltip was corrected across all eight translation tables.

## Local checks

- Release build: succeeded, zero warnings/errors.
- Loader checks: 72 passed, including actual disposable EXE/BAT/CMD fixtures.
- Shell checks: 854 passed. Production-XAML layout checks now include all ten pages, dark/light, 1024x620 and 1360x860, Activity closed/docked, and top/bottom renders: 160 images. All runner footer actions are checked for matching heights, visible page bounds, non-scrolling ancestry and unchanged positions after scrolling. Targeted path/save fields fit beside Activity; Home stacks at narrow widths. Existing Darner lock and oversized-dialog Save checks remain.
- Storage checks: 441 passed. Local junction checks could not run because mklink /J is unavailable; CI result is recorded below after publication.
- Visually inspected representative dark/light minimum-width and regular-width runner, Home, Settings, Saves, Mods, Sources, Port Status and library renders. The harness strips code-behind events and initializes view/tab selection explicitly; the library calls its production resize helper. These are isolated WPF renders, not a native interactive session.

## Limits

Real user installations/settings/saves were not changed. Interactive tray/popups, live runner/game behavior, installer upgrade/uninstall, and mixed-DPI/multi-monitor behavior were not exercised. FoxHound navigation/log routing and Activity docking were checked in source; the render harness does not invoke the real navigation handler.

## Publication

Published December 7, 2026: https://github.com/remicks/SimpLoaderVI-Windows/releases/tag/v3.0.3.

- Source/tag commit: `e13ff813b630b275a115542ed81156789ce6c26d`.
- Release workflow [47915143019](https://github.com/remicks/SimpLoaderVI-Windows/actions/runs/47915143019) passed build job 146962842902 and publish job 146964820478.
- CI: 72 loader + 854 shell + 452 storage = **1,378 passed**. CI junction cases passed; local total was 1,367.
- Public stable release has exactly the expected three assets. Fresh downloads matched the package manifest, GitHub asset digests and byte sizes; the manifest matched its own GitHub digest. Latest stable resolves to v3.0.3.
- Portable archive contains 258 entries, without review markers or user config.json. Packages were inspected without installing or launching them.

| Asset | Bytes | SHA-256 |
|---|---:|---|

| SHA256SUMS.txt | 213 | `4ab85ae74360c269cf9e981b6aac95d491c6e116c830f967b1bae4fdc1a57147` |
| SimpLoaderVI-v3.0.3-Portable-win-x64.zip | 77419458 | `dd7dfbbdee78388e80071c08d2fb502a5fb5d160970261fa63995df8e7eed687` |
| SimpLoaderVI-v3.0.3-Setup-win-x64.exe | 58509182 | `bc31605ca17b5659a51c74bb97c77fceb2cc96ef62f8624e292a76fac9536ae6` |

Follow-up: GitHub reports that the currently pinned Actions use deprecated Node 20 targets and are being forced onto Node 24. The run passed; review newer pinned action revisions in a separate maintenance update.
