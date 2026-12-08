# Runner pages and pre-publication review — December 7, 2026

Initial local review checkpoint, followed by the user-authorized v3.1.2 hardening and publication. See [v3.1.2 validation](V3_1_2_VALIDATION.md) for final results. No real game data or installation was changed during testing.

## Requested corrections

| Change | Implementation and evidence |
|---|---|
| Independent Library pages | `Controls/RunnerPage.cs`, `MainWindow.RunnerPages.cs`, `MainWindow.InstalledLibrary.cs`, `MainWindow.xaml`: each stable runner key gets its own page instance, title, icon, settings, data-folder actions and fixed footer. Local editors, checkpoints, expansion and scrolling are separate. Source pages use the existing guarded install/build/options/launch handlers. Add runners keeps registration/discovery. Component fixtures verify independent Series S/X drafts and source/local page types; the production shell layout matrix includes the dedicated page. |
| Readable icon choices | `MainWindow.InstalledLibrary.cs`, `Themes/ThemeStyles.xaml`: themed selection tiles explicitly color both glyph and label, with checked and keyboard-focus borders. The tests render the actual production choice factory and check text/glyph contrast in dark and light modes. |
| Real checkbox content | `Themes/ThemeStyles.xaml`: CheckBox and SettingSwitch now present their original content instead of forcing it through a text template. Fixtures verify that a TextBlock remains the displayed visual, inherits the foreground, and never becomes its type name. Existing string content and access-key recognition remain supported. |
| Consistent runner sections and actions | Theme-aware section headers prevent black text inside a header toggle. Empty status/version lines collapse. Local Save and Launch use the shared primary footer style; launch explicitly says Save and launch while dirty. Footer layout is checked at narrow widths and after scrolling. |

## Additional regressions prevented during review

- `MainWindow.LocalLoaders.cs`: saved definitions are compared by stable ID and checkpoint before either save or launch. A dirty editor cannot overwrite another editor's newer definition; clean dedicated pages reload newer saved settings. Legacy Revert reloads the current saved definition. Configuration-save failure restores the previous list. These are source-reviewed integration paths, supported by independent draft/checkpoint fixtures; no full-window fault injection is claimed.
- `MainWindow.RunnerPages.cs`, `MainWindow.Editors.cs`, `MainWindow.Shell.cs`: Ctrl+S targets the visible local page, exit/import include its drafts, and a hidden window is restored before asking about them. Stop targets only the tracked owner and sends its feedback to that page. Source Launch rechecks the busy guard instead of accidentally using the legacy button's Stop behavior. Nested expanders cannot overwrite the outer section's saved state.
- `MainWindow.TrayLaunch.cs`, `MainWindow.GameLibrary.cs`: installed source launches and local favorites open the intended Library page directly. The Add runners filter/selection no longer supplies that target. Returning to Add runners refreshes its own source controls; inactive source pages stop observing the shared legacy status controls.
- `MainWindow.RunnerLibrary.cs`: shared folder selection and repository removal recheck busy state after the modal dialog. Existing registered-folder/disabled-mod overlap checks and rollback remain. Local removal uses stable IDs and keeps all runner files. The obsolete navigation rollback field was removed after checking all source references.

## Review scope

The inventory covered 123 accessible application C#/XAML files and tracked scripts, workflows, installer, tests and documentation. A tracked-text pattern/reference scan covered 235 files (40,949 lines at scan time). Manual inspection concentrated on changed navigation/editor/process paths, asynchronous version results, operation guards, configuration transfer, archive/deletion boundaries, HTTPS redirects, runtime swaps, updater validation, redaction, tray lifecycle, installer permissions and release automation. This is a risk-based source review, not a claim that every line received the same manual depth.

All eleven production page layouts were exercised with isolated production XAML in dark/light, 1024×620 and 1360×860, Activity open/closed, and top/bottom scrolling. Dedicated local/source controls were also laid out at 340 and 850 pixels with independent drafts, busy/owned-Stop states, themed headers and fixed actions. Icon choices and both checkbox templates were rendered separately. Other dynamically built dialogs, tray and installer states received source inspection and the existing shared-footer checks; they were not clicked interactively.

No direct recursive deletion was found in application code outside the storage boundary; scan hits were disposable test cleanup. Archive extraction remains in SafeStorage. Process-stop sites target tracked process instances. The limited tracked-text scan found no private-key/GitHub-token patterns or permissive TLS-validation callbacks. This does not prove absence of all secrets or security defects. The source updater still refuses edited runner worktrees, and settings transfer still keeps private mod-set/search metadata local. No speculative startup/FPS optimization or performance gain is claimed.

## Validation

- Release build: zero warnings/errors.
- Local loader checks: 72 passed, including actual disposable .exe/.bat/.cmd execution.
- Shell checks: 2,031 passed, including new per-runner, icon, checkbox and production-layout coverage.
- Storage checks: 507 passed. Eleven junction-related cases remain unavailable locally because junction creation is blocked; CI includes them.
- Discord announcement safeguards: all 11 Node tests passed; no webhook was called.
- NuGet vulnerability query, including transitive packages: no known vulnerable packages reported by the configured NuGet source. The app has no third-party PackageReference dependencies; this does not audit downloaded runners or bundled platform components.
- Render evidence: ignored `build/save-action-review/InstalledRunnerView-*.png` and `tests/ShellChecks/bin/Release/net10.0-windows/runner-page-review/`.

## Initial prioritized findings

The four code findings below were subsequently resolved for v3.1.2: ordinary-save recovery, final setup busy checks, background/cancellable runtime validation and verified private-helper cleanup. The final row records remaining verification/translation limitations, not a demonstrated runtime defect.

| Priority | Finding and location | Next step / risk |
|---|---|---|
| P2 | Ordinary ReVIctory Save writes launcher.txt before overlay.txt (`MainWindow.ReVIctorySettings.cs`, `ReviSaveSettings_Click`). The second write can fail after the first succeeds. This is a pre-existing source finding. | Reuse or extract a recoverable multi-file transaction; inject a second-write failure in disposable fixtures. Medium effort/risk because ordinary Save and standalone-profile recovery must preserve one another's undo semantics. |
| P2 | Standalone setup Apply/Undo/Keep can enter modal confirmation after an earlier busy check (`MainWindow.StandaloneSetups.cs`). Tray work can make that earlier check stale. This is a pre-existing source-interleaving finding, not a reproduced live tray race. | Add a final busy recheck/operation lease after every confirmation and before mutation. Small effort, then test the interleaving. |
| P3 | Native runtime validation on save/launch and Add runners readiness can still scan companions on the dispatcher (`MainWindow.LocalLoaders.cs`, `MainWindow.RunnerReadiness.cs`). New dedicated-page readiness already runs off the dispatcher. | Measure large/slow package fixtures before moving remaining checks to cancellable background work; recheck target and busy state after awaiting. |
| P3 | Private helper candidates still have only declaration references in source (`OfferProblemReport`, `FileListText`, `ViceXPage_Click`, `OpenRunnerSettings_Click`). | Recheck generated/reflection/event entry points before removing them. No unrelated helper cleanup was made in this change. |
| P3 | Interactive keyboard/tray, high DPI/multiple monitors, actual runner launch, installer upgrade/uninstall and all native-dialog states remain unverified. New English text can fall back to English where a translation is absent. | Complete an interactive disposable-profile smoke pass and translation review before describing these areas as runtime-verified. |

Recommended order: the two P2 data/operation fixes, then interactive Windows validation, measured native validation responsiveness and small verified cleanup. No real user saves, mods, loader registrations or installations were modified during validation.
