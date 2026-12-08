# SimpLoaderVI v3.1.4 validation

## Authorized scope and implementation

The user selected items 1, 2 and 8 from the December 8 upstream comparison and authorized commit/push/publish. Other recommendations remain unselected. The prior comparison report/index are retained with the selection recorded.

- **Translation scheduling:** independent implementation in Services/Localizer.cs. Language changes still refresh all windows once. Recurring translation skips hidden/minimized windows, uses 2 seconds for inactive visible windows and 300 ms for an active window, and applies new/shown/activated windows immediately. Window event subscriptions use weak-key tracking; log/user-content exclusions and binding-preserving translations remain. No source was copied from AML's GPL-2-only implementation.
- **Native preflight:** Services/NativeRunDiagnostics.cs resolves explicitly selected direct Larp profiles or documented package CMD layouts. Script game selection comes from the package's game-dir.txt; no duplicate path is requested. Known game layouts check appdata0.rpf and, when its parent exists, the texture database path. Unknown executable layouts remain advisory. configure.cmd and the package launcher GUI remain usable for setup. Checks read paths only, not multi-gigabyte game-file contents.
- **Native session evidence:** capture known play/crash-log boundaries before launch; parse only new data at the owned wrapper's exit. Per log: at most 128 KiB, 2,000 lines and 8,192 characters per interpreted line. UTF-8 and BOM-marked UTF-16 are supported. Prefix/end continuity samples and creation identity reject shortened/replaced files as incomplete, historical errors are ignored, partial old lines are discarded, and unknown title images do not receive known-offset advice. The service reports evidence without raw log excerpts or private paths. Missing/locked/changed logs cannot trigger repairs or runtime execution.
- **Detached launchers:** a script's exit is not game success. Inspect native logs on the runner page passively rereads new evidence since the same baseline, including after a wrapper detached its game. At most 64 matching baselines remain in memory for this app session; changed settings/restart require a new launch. There is no process-name discovery, stopping, upload or persistent diagnostic export. Automatic inspection retains the existing owned-process guard until the bounded read completes.
- **Mod guidance:** MFG Unlocker and Vice Mods VI are manual HTTPS catalog entries, retaining World Smith as the default selection. Descriptions distinguish NVIDIA DLSS MFG from experimental XeMFG, proxy-DLL conflicts, Darner switches from DLL installation, and external mod deployment from SimpLoader launches. No installer, custom URI, remote feed or external app execution was added. Provenance is in MOD_CATALOG.md.

The diagnostic behaviors follow the primary Larp troubleshooting guide and the comparison's VIL source analysis; algorithms/UI code are independently implemented. No upstream runtime, scripts, tests, artwork, shader package or mod binary was executed/copied. Existing Stop behavior was not changed (item 3 is unselected).

## Validation

- Initial and release compilation passed without code warnings/errors.
- Local-loader suite passed 75 checks using generated executable/batch fixtures.
- Shell suite passed 2,117 checks after the Inspect native logs action was added. Checks include hidden/minimized/restored/shown fixture windows, English timer shutdown, language switching, manual-only mod links/default selection, production-XAML mod text wrapping beside Activity and fixed runner footer bounds. Isolated dark/light renders were inspected. The OS declined activation of the offscreen fixture on this host, so the active-window activation/cadence branch remains source-inspected locally; the harness reports this explicitly and conditionally verifies activation when the host permits it.
- Native/storage checks cover missing documented files, no data-folder creation, configured-script/GUI separation, historical/new/other-image logs, benign DLL loads, UTF-16, bounded large logs, partial lines, cancellation and replaced/shortened logs. A generated harmless CMD actually runs and emits evidence read through the production launch/diagnostic services. Vendor/game code is never executed. The final storage suite passed 566 checks.
- Eleven announcement safeguards passed. A writable-cache NuGet query reported no vulnerable packages (no third-party PackageReferences). The tracked/new text scan matched no checked private-key/GitHub-token patterns; this is a limited pattern scan, not a complete security audit.

## Remaining limitations

No real game, user installation, saves, mods or registration was modified. Actual game/driver compatibility, interactive setup/diagnostic dialogs, physical tray activation, high DPI/multiple monitors and installer upgrade/uninstall remain unverified. New guidance uses English fallback pending human review. No local CPU/FPS gain is claimed: scheduling tests establish reduced translation work, not a measured gameplay gain. Individual blocked OS filesystem calls cannot be interrupted by a managed cancellation token; byte/path/count bounds do not guarantee a responding drive.

Only the current app-session baseline is used. Reset/rotated logs are incomplete, custom scripts/data overrides outside documented layouts are not inferred, and concurrent external writers cannot be proven to belong to the tracked launch. Recognized crash clues remain advisory. Package hashes check consistency, not an independently trusted publisher identity; releases remain unsigned.

## Local packages

The final verified self-contained installer/portable build used Build-Release -Version 3.1.4 with a fresh verified output directory after the final diagnostics changes. All 258 portable files matched the payload byte-for-byte by SHA-256 with an identical file set; both artifact hashes matched SHA256SUMS.txt. Portable assembly version was independently read as 3.1.4.0. Earlier local packaging iterations were superseded and are not publication evidence.

| Local artifact | Bytes | SHA-256 |
|---|---:|---|
| SimpLoaderVI-v3.1.4-Setup-win-x64.exe | 56,293,941 | `ec3a651f114b074d582fecc1bc122512689eaf62f8c666385d0a9a1093fad0f1` |
| SimpLoaderVI-v3.1.4-Portable-win-x64.zip | 75,154,756 | `6a3afc15dcb8dfbffb59322dbf70981ee71ea575cb5aa23822ccf681398e7302` |

## Published release

Published latest stable [v3.1.4](https://github.com/remicks/SimpLoaderVI-Windows/releases/tag/v3.1.4) from `2b837838fb8f2c980f082391bb7cea799d946507`. [Release workflow 48183921039](https://github.com/remicks/SimpLoaderVI-Windows/actions/runs/48183921039) passed 75 loader, 2,119 shell and 577 storage checks (2,771 app checks), plus 11 announcement safeguards. The two additional shell assertions establish offscreen activation/active cadence in CI; its junction fixtures also ran. Main build 48183906708 succeeded. Automatic Discord release delivery completed successfully with the existing VI artwork; no manual test announcement was sent.

Fresh public assets matched all three GitHub digests/sizes and both manifest entries. Public portable assembly version is 3.1.4.0, with 258 checked file paths and no user config/native ownership/review markers. The release workflow source SHA matches the immutable tag source above.

| Public asset | Bytes | SHA-256 |
|---|---:|---|
| SHA256SUMS.txt | 213 | `c99b574ec232fb8a93e251b67229130288fe1dda5acd7125e9827a4fd44fe234` |
| SimpLoaderVI-v3.1.4-Portable-win-x64.zip | 75,161,672 | `d768390b9774861b708d3a6e78e89c05d0fd75aace18e656b6ecf053c9d86e1e` |
| SimpLoaderVI-v3.1.4-Setup-win-x64.exe | 56,328,775 | `dd03fedbdb18c7a6785db4ef72a2ac9bf64f45bf0c58415e1ed4738fa5070444` |

Existing pinned Actions emitted Node.js 20 deprecation annotations while GitHub ran them under Node.js 24; all jobs succeeded. No workflow pin changes were included in this application patch.
