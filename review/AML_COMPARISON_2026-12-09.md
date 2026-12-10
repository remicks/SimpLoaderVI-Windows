# Upstream comparison and suggestions after SimpLoaderVI v3.2.1 — December 9, 2026

## Scope

| Project | Compared from → to | Releases since last review |
|---|---|---|
| SimpLoaderVI | main after v3.2.1 (merge `f3b4903`) | 3.1.4 – 3.2.1 |
| AmericasLauncher (AML) | `26b5bf1763a3` → [`94ee84ab7b02`](https://github.com/isaac-btw/AmericasLauncher/commit/94ee84ab7b02f91555b4b8466051092eaddbb427), 74 commits | v2.5.4 – v2.6.4 |
| VILauncher (VIL) | `81d7970aa5b4` → [`ab333308ce8d`](https://github.com/dazacode/vilauncher/commit/ab333308ce8dd8785692ad65cac3b53f547c1607), 9 commits | none (2.4.0 is still untagged) |

How this was checked:
- I read the commit list, the changed files of the relevant commits, and the live release feeds.
- I didn't run any upstream code, change any local code, or download any game or mod files.
- Licence gates are unchanged from the December 8 report. Several AML files still declare GPL-2.0-only, so their behaviour must be written independently rather than copied. VIL is GPL-3.0-or-later, so adapting its code is compatible as long as its notices are kept.

## Comparison: what can be brought in (most valuable and least risky first)

### 1. World Smith Trainer VI moved to git.gtahub.st, and our install is broken now (high value, small effort)
- **Status:** the old GitHub repository `worldsmithh/WorldSmithTrainerVI` now returns 404, so Check and Install on the World Smith card fail for every user. The project's releases are now on Gitea at `git.gtahub.st/WorldSmith/WorldSmithTrainerVI`; the newest is v2026.12.09.4, which includes `worldsmith.dll`.
- **Source:** AML [37c02b13a3](https://github.com/isaac-btw/AmericasLauncher/commit/37c02b13a3) (`MainWindow.WorldSmith.cs`), which only swaps the three URLs.
- **Local files:**
  - `MainWindow.WorldSmith.cs`: `WorldSmithApi`, `WorldSmithPage`, and the download-URL check, which allows only `github.com/worldsmithh/...`.
  - `Services/ModCatalog.cs`: the catalog link.
  - The project link in `MainWindow.xaml`.
- **Risk to resolve:** our installer requires a SHA-256 digest, which GitHub supplies for each release file. The Gitea API has no digest field, and the release notes don't contain one either. Options, safest first:
  - (a) Use the new page and keep install blocked until the project publishes a checksum. Users get an "open the project page" message instead of an error.
  - (b) Trust on first use: download over HTTPS from the pinned host and path, then show the computed hash and file size and ask the user to confirm. This is weaker, but it is still better than AML, which doesn't check anything.
  - (c) Ask the World Smith author to attach a `SHA256SUMS` file to each release.

  I recommend shipping (a) now and doing (c) in parallel. Don't relax the host and path check to "any https".

### 2. Git still able to show a credential window (high value, tiny effort)
- **Status:** `Services/ProcessRunner.cs` already clears `credential.helper` through `GIT_CONFIG_COUNT`. AML found that Git Credential Manager can still show passkey or SSH sign-in prompts through the system and global git config. Their fix adds `GIT_CONFIG_NOSYSTEM=1` and `GIT_CONFIG_GLOBAL=NUL`.
- **Source:** AML [ca60656be7](https://github.com/isaac-btw/AmericasLauncher/commit/ca60656be7) (`Services/ProcessRunner.cs`, +2 lines).
- **Local files:** `Services/ProcessRunner.cs` `NoGitPrompts`, plus a ShellChecks assertion on the environment.
- **Risk:** low. Skipping the global config also skips a user's `url.insteadOf` and proxy settings for these clones. That is acceptable for public clones, but say so in the release note. Write it independently (one-line environment variables, so there's no licence issue in practice).

### 3. Clone a chosen branch for custom runners (high value, small–medium effort)
- **Status:** AML's new VIctory-bogdy runner lives on branch `engine/v1`. Our custom runners always clone the default branch, so users can't register it, or any other fork that ships from a branch. There's no branch field locally.
- **Source:** AML [1f26417753](https://github.com/isaac-btw/AmericasLauncher/commit/1f26417753) (`Models/RunnerProfile.cs` `Branch`, `RunnerService.UpdateSourceAsync` `--branch`).
- **Local files:**
  - `Models/RunnerProfile.cs`
  - `Services/RunnerService.cs` (clone, plus the fetch/reset path that update uses)
  - the Custom Runner registration UI and `RepositoryDetection`
  - `SettingsTransfer` / setup profiles
- **Rules:** pass the branch as its own argument in the argument list, not as a string to quote. Validate it as a ref name (`git check-ref-format`-style: no `..`, no leading `-`, no spaces or control characters). Changing the branch must re-clone safely, the way a URL change does today. This also covers part of December 8 item 6, building a selected tag or commit.

### 4. Larp repository moved to larpcity/larp (medium value, small effort)
- **Status:** `gamingwithhomie/larp` now redirects to `larpcity/larp`. Our native-package reader checks that each download URL starts with `/<registered repo>/releases/download/`. A user who registered the old name would see every asset skipped as soon as releases return under the new owner. Right now larpcity/larp has no releases at all, which is also worth a clear empty-state message.
- **Source:** AML [1e34f04a25](https://github.com/isaac-btw/AmericasLauncher/commit/1e34f04a25) (URL swap, plus host-aware "could not connect" errors).
- **Local files:**
  - `Services/NativePackages.cs`: read the repository's canonical `full_name` from the API once, and use it for the path check.
  - `Services/RepositoryDetection.cs`
  - the native page's message for a repository with no releases.
- **Risk:** low. Accept the canonical owner only when the API itself reports it, never from the release body.

### 5. Say which site failed, and keep HTTP errors honest (medium value, small effort)
- **Status:** network failures locally produce generic text. AML now separates "could not connect to `<host>`" (blocked or down) from HTTP answers like 403 rate limit or 404, which keep their real message.
- **Source:** AML [1e34f04a25](https://github.com/isaac-btw/AmericasLauncher/commit/1e34f04a25) (`CnfReadError`, `IsNetworkError` in `MainWindow.CNF.cs`). That file is GPL-2-only, so write this independently.
- **Local files:** `Services/DownloadService.cs` (one shared `Explain(Exception, Uri)`), and its callers in Leila, ReVIctory, World Smith, Native and the Auto Save list. Add translations.
- **Risk:** none for data. Watch out for leaking full URLs that contain tokens; we don't use any, but redact query strings anyway.

### 6. Don't offer an "update" that is older than what's installed (medium value, small effort)
- **Status:** AML stopped prompting when the installed build is newer than the latest stable one, for example a preview or a manually placed build that has its own BUILD.txt. Our native entries show the update status as Unknown, and the planned update badges (Dec 8 item 5) would hit this case.
- **Source:** AML [61ffffb74a](https://github.com/isaac-btw/AmericasLauncher/commit/61ffffb74a) and [45ac1dd605](https://github.com/isaac-btw/AmericasLauncher/commit/45ac1dd605) (`MainWindow.CNF.cs`).
- **Local files:** `Services/NativePackages.cs` and `Services/RuntimePackages.cs` (version compare), and `MainWindow.NativeRepositories.cs`.
- **Risk:** version strings aren't strictly SemVer. When neither order is clear, fall back to "different" rather than "newer".

### 7. Block installs until the game folder and exe are set (medium value, small effort)
- **Status:** AML now refuses runner installs until Game Folder and Game Exe are set, and offers a styled dialog that opens Settings. We have runner readiness checks, and Setup asks for the game folder; an install-time gate with a "Go to Settings" button needs a check.
- **Source:** AML [e25e86f1b6](https://github.com/isaac-btw/AmericasLauncher/commit/e25e86f1b6) and [f7e400fef7](https://github.com/isaac-btw/AmericasLauncher/commit/f7e400fef7).
- **Local files:** `MainWindow.Operations.cs` (queue entry), `Services/RunnerReadiness.cs`, and the dialog helpers.
- **Risk:** low. Don't block installs that don't need the game, such as ReVIctory or tool-only installs.

### 8. Folder pickers start in the right place (low value, tiny effort)
- **Status:** some of our `OpenFolderDialog`s (game folder and the generic picker in `MainWindow.xaml.cs` around lines 390, 2640 and 2655) open with no starting folder.
- **Source:** AML [8ea5edc3df](https://github.com/isaac-btw/AmericasLauncher/commit/8ea5edc3df).
- **Local files:** `MainWindow.xaml.cs`. Set `InitialDirectory` to the current value if it exists, otherwise to its nearest existing parent.

### 9. Controller (XInput) navigation (medium value, medium effort, later)
- **Source:** AML [e66396624a](https://github.com/isaac-btw/AmericasLauncher/commit/e66396624a) and its follow-ups [98a8bf2b4a](https://github.com/isaac-btw/AmericasLauncher/commit/98a8bf2b4a), [f01b6d0a37](https://github.com/isaac-btw/AmericasLauncher/commit/f01b6d0a37) and [5c740bd21d](https://github.com/isaac-btw/AmericasLauncher/commit/5c740bd21d). Each follow-up fixed a focus or priority bug, which is a sign this is harder than it looks.
- **Use:** couch play and handheld PCs. Poll only while the window is active, never take input away from the keyboard or mouse, and make confirmation dialogs work. This is a new P/Invoke surface (`xinput1_4.dll`) with no data risk.

### Not brought in
- **VIctory-bogdy as a built-in runner:** with item 3, users can register it themselves. Its build script needs `powershell.exe -ExecutionPolicy Bypass`, and our runner policy doesn't add script-execution bypasses to fixed definitions.
- **Auto Save "Delete removes local saves only"** ([4665b1e754](https://github.com/isaac-btw/AmericasLauncher/commit/4665b1e754)): our saved-zip library already deletes only its own copy through `SaveLibrary`. Nothing is missing.
- **Discord Rich Presence "Show Build", the sidebar redesign, the Folders page, Buy me a coffee links and runner renames:** these are AML identity and UI choices. The sidebar and Folders ideas are covered under suggestions below, in our own form.
- **VIL Mods tab rebuilt over Vice Mods VI, with its catalog removed:** VIL now depends on an external app's presets. Our own mod sets (v3.0.6, lighter backups in v3.2.1) and the curated catalog cover this without that dependency. Keep the Vice Mods VI link guidance only.
- **VIL runtime-specific advice for the "commit memory" and "lost device" fixes** ([69ff114bb5](https://github.com/dazacode/vilauncher/commit/69ff114bb5), [6e215ea563](https://github.com/dazacode/vilauncher/commit/6e215ea563)): our `LaunchDiagnosis` gives generic DEVICE_REMOVED advice. Refining it per runtime (Darner pipeline workers, Series S profile) is worth doing, but only as advice; see suggestion S4.
- **VIL Linux builds of VIctory workspaces:** out of scope for this Windows app.

## Suggestions (+sug), ranked by value against effort

Already shipped and excluded: Library and queue, pins, mod sets, setup profiles, readiness, diagnosis, graceful-close proposals and so on (see STATUS.md). Items still open from December 8 are folded in where they fit.

| # | Idea | Why it helps | Effort | Touches |
|---|---|---|---|---|
| S1 ⚡ | **Release-feed health on Readiness.** When a project moves or vanishes (World Smith today, Larp yesterday), show "the project page moved or has no releases" with the new link, instead of a raw error. | This failure has hit twice in two days, and users currently see a 404. | Small | DownloadService, RunnerReadiness, World Smith, Native |
| S2 ⚡ | **Signed SHA256SUMS** (on hold by your choice) | Closes the last item from the review. The updater and Save Garage already verify Ed25519. | Small | release.yml, LauncherUpdateService |
| S3 ⚡ | **Folders overview** on the Library page: each runner's install, data, mods and saves folders, with Open / Copy path, and "Not installed" or "Folder not found" states. | AML's new Folders page shows people want this. Our data is spread over runner pages. | Small–medium | RunnerLibrary, Paths, RunnerPage |
| S4 | **Runtime-aware crash advice:** tie the DEVICE_REMOVED, out-of-memory and page-file hints to the runner that actually ran (Darner pipeline workers, Series S profile, page-file size). | Turns generic warnings into the one setting that matters. | Medium | LaunchDiagnosis, RunnerReadiness |
| S5 | **Graceful stop before force-stop** (Dec 8 item 3, still open) | Lets runtimes save their pipeline cache and state on Stop. | Medium | LocalLoaders, StopGame, ProcessRunner |
| S6 | **Update badges per channel**, using item 6's "installed is newer" rule (Dec 8 item 5) | Shows what's outdated at a glance, without auto-installing. | Medium | NativePackages, RunnerService, InstalledLibrary |
| S7 | **Build a chosen tag or commit** (Dec 8 item 6), on top of item 3's branch field | Reproducible builds and a way to roll back to a known-good source. | Medium–large | RunnerService, RuntimePackages |
| S8 | **Native game settings and bindings editor** (Dec 8 item 4) | The most-requested runner-page feature upstream. | Large | new INI adapter, RunnerPage |
| S9 | **Controller navigation** (item 9 above) | Couch and handheld use. | Medium | MainWindow input, dialogs |
| S10 | **Read-only save-slot browser** (Dec 8 item 9) | Shows which slot is newest before copying saves. | Large | SaveLibrary, a new parser |

### Suggested next releases
1. **3.2.2, urgent fixes:** items 1, 2, 4 and 8, plus S1. These are small and fix things that are broken now.
2. **3.2.3:** items 3, 5, 6 and 7 (custom runner branch, clearer network errors, no false updates, install gate).
3. **3.3.0:** S3 Folders overview, S4 runtime-aware advice, S5 graceful stop.
4. **Later:** S6–S10, plus S2 whenever you want signing.

These are proposals only; nothing here is implemented or scheduled.
