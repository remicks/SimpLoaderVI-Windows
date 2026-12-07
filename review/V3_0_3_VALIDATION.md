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

Pending the tag-triggered Windows release workflow and public download verification.
