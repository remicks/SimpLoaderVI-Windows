# Working with multiple assistants

Use this repository as the shared source of truth. Start with `AGENTS.md` and `review/STATUS.md`. Give each assistant one focused task and a separate branch/worktree. Pull the latest changes before starting; compare recent commits before editing a file another assistant may own.

## Good first tasks

The review ranks data preservation ahead of new features. Suitable independent assignments include:

- Owned cleanup boundaries and reset behavior, with destructive tests restricted to disposable fixtures.
- Transactional save import/restore and archive validation.
- Configuration normalization, recovery, and nonfatal write failures.
- Runner kinds, Library membership, and accurate offline/update state.

Coordinate the first two tasks because they can both touch MainWindow handlers. Do not implement every roadmap feature at once.

## Branch and review workflow

Create a descriptive branch for the task, make a focused change, run relevant checks, and open a PR for integration. Avoid simultaneous direct edits on `main`. A useful handoff states:

1. The concrete failure and resulting behavior.
2. Files changed and any migration or compatibility effect.
3. Exact checks run, their results, and untested behavior.
4. Which review findings were resolved and which remain.

Keep `review/STATUS.md` and the review accurate. Do not claim a source-only review or isolated render was an interactive runtime test. Keep generated builds and review images out of Git; retain the icon source and ICO because they are application assets.

## Build and access

Build and run tests on Windows with the .NET 10 SDK, following `BUILD.md`. Code editing can happen elsewhere, but WPF/Windows process/tray checks need Windows for runtime validation.

Connect each assistant using the provider's normal GitHub authorization and grant only the repository access it needs. Do not paste account tokens into prompts, issues, source files, or logs. No collaborators or third-party integrations are automatically granted access by this upload.

The repository is public (the user changed its visibility on 2026-12-04). Do not change its visibility unless the user asks. Never commit anything that should not be public. Source hosting and local packaging do not authorize a public release, deployment, application installation, or automatic update rollout.
