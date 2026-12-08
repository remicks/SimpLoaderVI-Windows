# SimpLoaderVI v3.1.3 validation

## Findings and changes

The repository installer previously treated CNF/Larp as an executable-only Cargo build. That omitted the release ZIP's CMD launchers, PowerShell helpers, compiled shaders and distribution-specific DLLs. Its launch action also redirected users to a separate local registration instead of using a complete managed runtime. Requiring SDL3.dll unconditionally rejected statically linked builds.

`Services/NativePackages.cs` now selects verified complete Windows ZIPs from the selected public GitHub repository. GPU channels/previews are explicit, with no default selection; UPDATE-only, source/non-Windows packages and assets without SHA-256 digests are excluded. Downloads are rechecked against live release metadata, bounded and hashed, extracted through SafeStorage into staging, inspected for a Windows x64 PE and shader/runtime companions, and published without executing archive code. Wrapped Larp/bin and root bin layouts are retained. Executable import inspection determines whether SDL3.dll is required.

Each native repository page owns saved launch settings, a fixed Save/Revert/Launch/owned Stop footer, packaged-launcher selection, explicit configure.cmd action and runtime-folder access. Series S/X scripts use their own working folder and configured game-dir.txt; missing setup or missing packaged files fails before launch. Generic direct larp.exe mode remains separate. Readiness includes complete runtime/setup checks. Shell arguments and owned-process restrictions remain unchanged; maintenance, admin and Defender exclusion scripts are not offered as launchers.

Updates preserve mutable and untracked data through bounded staging, reject edited packaged scripts, conflicting untracked files and changed package-home layouts, and keep installed runtime/data roots out of broad source/cache cleanup even after entry removal. Designated runtime data/mods/cache subfolders remain registerable. Advanced direct data defaults outside app settings. Native launch paths are excluded from preferences exports and preserved locally on same-origin imports. Source compilation remains an explicit fallback and cannot publish a bare EXE missing runtime companions; native EXE-only rollback is disabled.

## Real archive inspection in disposable fixtures

Official GitHub asset metadata and full archives were retrieved, size/digest checked, and passed through the production safe extractor/installer under a temporary test root. No downloaded CMD, PowerShell or native executable was run.

| Repository / release | Archive bytes | Extracted runtime | Launcher choices |
|---|---:|---|---|
| larpcity/larp, v1.2.4-amd | 134,599,582 | Larp/bin/larp.exe | Series S / Series X CMD, direct EXE |
| iceboerg00/larp-amd, amd-4.6 | 127,010,396 | bin/larp.exe | launcher.cmd, Series S / Series X CMD, direct EXE |

SHA-256 values: LarpCity `d56efbc2227550fd5305aadf0507444b41afcb8b1161fd2e6b8d1e7165da64c6`; larp-amd `a8f9c2b57d41147a440cc2aa4217c815f78dd9d48d56d27da0259304f5351a1b`.

Both actual executables import no SDL3.dll; one archive includes a spare SDL DLL, which is not proof of a dynamic dependency. A disposable copy's PE import name is altered without executing it to verify rejection of a missing imported SDL3. Missing packaged DLLs, unconfigured Series launchers and configured-script working directories are also inspected. A generated harmless CMD is actually executed from an installed fixture path containing spaces and its exit code/current directory verified. This distinguishes actual CMD execution from static inspection of vendor launchers.

## Checks and limitations

Local loader and shell suites passed (75 and 2,083 checks). The shell suite includes isolated native runner-page renders in light/dark at 340px/850px, fixed footer bounds while scrolling, dirty checkpoints, controls, icons and long error text. The NuGet vulnerability query with a writable cache reported no vulnerable packages; the app has no third-party PackageReferences. Eleven announcement safeguards passed. Tracked/new text matched no private-key/GitHub-token patterns; this is a limited pattern scan.

The final storage run passed 555 checks, including 13 checks using the two real archives in disposable fixtures. Package results are recorded below. CI additionally runs junction fixtures unavailable on this host. No real loader registrations, runtime installations, game paths, saves or mods were modified. Real game startup, GPU compatibility, detached launcher lifecycle, interactive configure prompts, external Rust/C++ compilation, full interactive installer/upgrade/uninstall and multi-monitor/high-DPI behavior remain unverified. Complete official ZIPs require no source build. The app intentionally stops incomplete source output instead of claiming it is ready. Package hashes check consistency, not publisher independence; releases remain unsigned.

## Local packages

Build-Release compiled the self-contained installer and portable ZIP. Assembly version is 3.1.3.0; all 258 ZIP files matched the local payload by SHA-256, with identical file sets and no user config/native ownership/review markers. Both artifacts matched SHA256SUMS.txt. Compilation produced no code warnings/errors.

| File | Bytes | SHA-256 |
|---|---:|---|
| SimpLoaderVI-v3.1.3-Setup-win-x64.exe | 56,288,324 | `55f91b91d2b663b9ae1225d6941e63420d974f03eb5ea9b189dddd4ed18fc8e7` |
| SimpLoaderVI-v3.1.3-Portable-win-x64.zip | 75,146,233 | `4ac87a773e396659fcacac1722c0ebd735a0dccf533ae44cea40feb948f413c8` |

## Published release

Published latest stable [v3.1.3](https://github.com/remicks/SimpLoaderVI-Windows/releases/tag/v3.1.3) from `df2b3d612bdb22cfbce4b076266752d7a61296be`. [Release workflow 47984061547](https://github.com/remicks/SimpLoaderVI-Windows/actions/runs/47984061547) passed 75 loader, 2,083 shell and 553 storage checks (2,711 app checks, including the CI junction fixtures), plus 11 announcement safeguards. Main build 47984050951 also succeeded. The automatic Discord announcement completed successfully with the existing VI artwork; no separate test announcement was sent.

Fresh public downloads matched all three GitHub asset digests/sizes and both checksum-manifest entries. The public portable assembly reports 3.1.3.0, and its 258 file paths contain no user config/native ownership/review markers. The tag resolves to the exact release-build source commit above.

| Public asset | Bytes | SHA-256 |
|---|---:|---|
| SHA256SUMS.txt | 213 | `bd6dd945cc65f38f530495301b822bc7c2cf148a4e3ed15fab9c5bd4f57ac74c` |
| SimpLoaderVI-v3.1.3-Portable-win-x64.zip | 75,152,887 | `155c7485e11e6157b064745bca8fcadf03ce51bbee08d4a3802bee4c2bcc6372` |
| SimpLoaderVI-v3.1.3-Setup-win-x64.exe | 56,318,329 | `221bf21ac562449126340f3184cc3cdb358b30f2624012185f5f8b8308141aa8` |

Existing pinned Actions emitted Node.js 20 deprecation annotations while GitHub ran them under Node.js 24; all jobs succeeded. Workflow pin changes were outside this application patch.
