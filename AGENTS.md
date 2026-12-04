# SimpLoaderVI contributor instructions

## Project and priorities

- This is a Windows-only .NET 10 WPF app with Windows Forms used for the notification-area icon. The product/executable is **SimpLoaderVI**. The source folder, project filename, and namespace still use AmericasLauncher; do not rename them as incidental cleanup.
- Prioritize security, preservation of user data, stability, and measured performance. Read `review/REVIEW_AND_ROADMAP.md` before changing cleanup, saves, installation, configuration, or process management.
- Keep application settings separate in `%LOCALAPPDATA%\SimpLoaderVI`. Preserve upstream source/license notices. The UI and artwork must not include Degenerates Inc. branding.
- This is private source collaboration, not an authorization to publish releases, deploy, alter real installations, change repository visibility, or grant another service access. Existing explicit user authorization still applies within its scope.

## Start and collaborate safely

1. Read `README.md`, `BUILD.md`, the review/roadmap, and `review/STATUS.md`.
2. Inspect `git status` and the latest commits. Preserve work made by the user or another assistant. Never reset, clean, stash, or overwrite unrelated changes to get a clean tree.
3. For simultaneous work, use a separate branch/worktree per assistant and a focused task. Coordinate file ownership before overlapping changes. Do not spawn agents or offload work unless the user or applicable instructions explicitly authorize that for the current request.
4. Describe the problem, final change, checks run, and remaining limitations in the handoff/PR. Update `review/STATUS.md` when a major finding is resolved or a check's coverage changes.

## Local-model and review aliases

- Invoke a local LLM only when the user's current prompt explicitly activates standalone `+local`, anywhere in the prompt. Definitions, quoted text, code, and logs do not activate it. Without activation, do not call or offload to a local model.
- With `+local`, use only the user's intended local endpoint/model, verify capabilities, use focused bounded tasks, exclude secrets, and review/verify every result. Do not silently substitute a remote provider, change/download models, or reconfigure a model server. If unavailable, ask the user to start/connect it and continue independent useful work.
- `+opt` requests a comprehensive accessible code/UI review for dead/duplicate code, security, stability, performance, maintainability, accessibility, and loading/error/empty/cancellation states. Verify bindings/reflection/generated/native/interface uses before declaring code unused. Implement fixes only when requested or already authorized; otherwise report actionable findings and limitations.
- `+sug` requests source-informed, nonduplicate recommendations with benefit, current status, effort, risks/dependencies, priority, and a ranked release roadmap. It does not independently authorize implementing the proposals.
- When combined, complete `+opt` before deriving `+sug` recommendations. Alias scope is the current request and its continuation. Explicit user instructions take precedence over this summary.

## Implementation boundaries

- Never exercise delete/reset/save-import/restore/install/update code against real game data during testing. Use uniquely named disposable fixtures and verify cleanup boundaries. Some inherited operations remain unsafe; do not infer safety from a method named `DeleteDirectorySafe`.
- Only stop processes owned/tracked by this app. Handle startup failure, instant exit, cancellation, detached children, and disposal. Do not kill unrelated processes by name.
- Keep arguments as data. Executable loaders use `ArgumentList`; batch loaders deliberately restrict shell-sensitive argument values and use the system interpreter with AutoRun/delayed expansion off. Keep validation before saving and before launch.
- Never commit credentials, private keys, personal logs, environment files, model files, build output, or real saves. A private repository is not a secret store. Use official existing provider authentication; never ask for pasted tokens/passwords when a sign-in flow is available.
- Prefer framework APIs and existing services over new dependencies. Preserve cancellation/error handling. Avoid speculative optimizations and implementation-mirroring tests.
- Keep themes in `Themes/ThemeStyles.xaml` and the theme services. Validate light/dark contrast and keyboard focus. Do not hardcode a new isolated control palette or translate user names/log data.
- The icon is a sad pink-and-blue puppy with more realistic fur and features in a stylized video-game rendering, with Bowlby One-style **SimpLoader VI** block lettering; the lettering gradient is cyan at the top and pink at the bottom. Preserve the artwork unless the user asks for a change. Rebuild ICO frames with `scripts/Build-Icon.ps1` after artwork changes.
- `ProductInfo.UpdateRepository` remains unset until a distribution design is requested. Creating a private GitHub source repository does not make anonymous self-updates work and does not authorize enabling them.

## Validation and handoff

Run appropriate checks on Windows using the .NET 10 SDK:

```powershell
dotnet build src/AmericasLauncher/AmericasLauncher.csproj -c Release
dotnet run --project tests/LocalLoaderChecks/LocalLoaderChecks.csproj -c Release
dotnet run --project tests/ShellChecks/ShellChecks.csproj -c Release
```

Use `BUILD.md` for a framework-dependent local package. Do not create a release/tag or push unless the user has authorized it. Clearly distinguish code inspection, fixture execution, isolated WPF renders, actual interactive app/tray tests, and real game integration. Passing fixture checks do not prove the remaining destructive features safe.
