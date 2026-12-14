# Upstream comparison and suggestions — December 13, 2026 (after SimpLoaderVI v4.0.2)

| Project | Compared from → to | Releases since last review |
|---|---|---|
| AmericasLauncher (AML) | `d59000a8efac` → [`9898e0bc0117`](https://github.com/isaac-btw/AmericasLauncher/commit/9898e0bc0117b096274e1ed4b321ea69afe1aeba), 214 commits | v3.0.3 – v3.2.2 |
| VILauncher (VIL) | `66e344a3ed68` → same, 0 commits | none (v2.5.0 is still the latest) |

- **What I read:** AML's commit list, the changed files of about 20 relevant commits, and both release feeds. I compared each candidate with SimpLoaderVI main at v4.0.2 (`0550d01`).
- **What I didn't do:** I didn't run any upstream code, change app code or download packages.
- **Licences:** AML's sources declare GPL-2.0-only, so its code and translation tables are not copied; any behaviour we take is rewritten. A few new AML files declare GPL-3.0-only (for example `MainWindow.CommandLine.cs`), but rewriting is still simpler than tracking per-file licences.
- **Where AML's work went:** most of the 214 commits are about:
  - Vodka and its runtime downloads, the MiniXS and truekeys integrations, and new mod installers (Menyoo, SumoNoir Achievements, a custom radio, the Portwatch catalog).
  - LarpCity phone photos and shader reports.
  - A Steam section, a cover-art redesign of runner pages, and translations.
  - The Jaxe runner, which was added and removed again.
- **What fits us:** a handful of small robustness fixes, plus a few features that suit our Library.

## Comparison: what can be brought in (most valuable and least risky first)

### 1. Git reads an empty file instead of `NUL` for the user's config (high value, tiny effort)
- **Problem:** `ProcessRunner` sets `GIT_CONFIG_GLOBAL=NUL` to keep the user's `~/.gitconfig` (and its credential helper) out of our git calls. On some PCs, git then stops every command with *fatal: unable to access 'NUL': Invalid argument*, so no source runner can be cloned or updated.
- **Upstream fix:** point `GIT_CONFIG_GLOBAL` at a real empty file in the app's data folder. Empty it again if something wrote to it, and fall back to `NUL` only if the file can't be made.
- **Source:** AML [7312b59f3c](https://github.com/isaac-btw/AmericasLauncher/commit/7312b59f3c) (`Services/ProcessRunner.cs`, test).
- **Local files:** `Services/ProcessRunner.cs` (line 28), plus a StorageChecks fixture.
- **Risk:** low. The file lives under `%LOCALAPPDATA%\SimpLoaderVI\git`, holds nothing, and is truncated before each use.

### 2. Builds: take stray quote marks out of PATH (high value, tiny effort)
- **Problem:** some installers write PATH entries with a stray `"` (for example an NVIDIA folder). `vcvars64.bat` then exits with code 255 before printing anything, so a source build fails on its first line with no reason given.
- **Upstream fix:** remove quote marks and empty entries from PATH for the processes the launcher starts, after any custom environment is applied. Log one line saying how many entries were cleaned. Windows' own PATH is not changed.
- **Source:** AML [1edec91f9f](https://github.com/isaac-btw/AmericasLauncher/commit/1edec91f9f) and [6395091cc7](https://github.com/isaac-btw/AmericasLauncher/commit/6395091cc7) (`ProcessRunner.cs`, `RunnerService.cs`).
- **Local files:** `Services/ProcessRunner.cs`, the build step in `Services/RunnerService.cs` (also the build script's own `set PATH`), and a pure check for the path cleaner.
- **Risk:** low. A quote is never part of a Windows folder name.

### 3. Refuse a 32-bit program or a runner as the game exe (medium value, small effort)
- **Problem:** `FindGameExe` (`MainWindow.xaml.cs` around line 2855) takes `game_scarlett_master.exe`, or *the only .exe* in the folder, whatever it is. Browse accepts any exe. Readiness only checks that the file exists. A 32-bit installer, a tool or a runner chosen by mistake is only discovered when a runner refuses it, as in Vodka's *expected PE32+, found PE32*.
- **Upstream fix:** read only the PE header (`System.Reflection.PortableExecutable`). Refuse a clearly 32-bit image, and a runner exe picked as the game, each with its own message. An unreadable header is let through.
- **Source:** AML [628924e014](https://github.com/isaac-btw/AmericasLauncher/commit/628924e014) (`Services/GamePaths.cs`, test).
- **Local files:**
  - `MainWindow.xaml.cs` (`FindGameExe`, `BrowseExe_Click`).
  - `Services/ReadinessService.cs` (its "Game executable" row).
  - The game profile dialog.
  - Fixture PE headers in ShellChecks, built the way AML's test does.
- **Risk:** low. The check reads the header only and never runs anything.

### 4. Settings: fall back to the last good settings file (medium value, small effort)
- **Today:** a damaged `settings.json` is copied aside (`.damaged-<time>`) and the defaults are used. The user loses every path, runner and preference until they restore the file by hand.
- **Upstream fix:** keep the file each save replaces as a backup. When the current file can't be read, set it aside and load the backup, so only the last change is lost.
- **Source:** AML [b61b5cc872](https://github.com/isaac-btw/AmericasLauncher/commit/b61b5cc872) (`Services/ConfigService.cs`).
- **Local files:** `Services/ConfigService.cs` and `Services/SettingsTransaction.cs` (the save is already transactional, so the backup has to be written inside the same transaction), plus StorageChecks for a damaged file with and without a backup.
- **Risk:** low to medium. The backup must never be written from a file that failed to load; AML deletes the bad file for that reason. Our "don't save over it" mode for unreadable files should stay.

### 5. Find the game automatically on first start (medium value, small effort)
- **What:** if no game folder is set, look for `game_scarlett_master.exe`, accepting only a 64-bit AMD64 image. Offer what's found in a "We found the game here, use it?" prompt, and add a **Find the game** button next to the folder picker in Settings.
- **Source:** AML [5f2a13a882](https://github.com/isaac-btw/AmericasLauncher/commit/5f2a13a882) (`Services/GameFinder.cs`, `MainWindow.GameFinder.cs`).
- **Local files:**
  - `Services/RunnerFinder.cs`, which already walks every fixed drive with folder limits and skips system folders. It would get a game-exe matcher.
  - `MainWindow.Startup.cs` (first start, only when the game folder is empty).
  - The Settings game card.
  - Uses the PE check from item 3.
- **Risk:** low. It reads folder listings and one header, runs in the background and can be cancelled. It only asks, and saves nothing until the user agrees.

### 6. Start a runner from a shortcut: `--play <runner>` (medium value, medium effort)
- **What:** `SimpLoaderVI.exe --play <runner> [--exit-on-close]` starts a Library runner the same way its Launch button does. It suits a desktop shortcut, or a non-Steam game in Steam for Big Picture and Remote Play. `--exit-on-close` closes SimpLoaderVI when the game exits, so Steam sees the session end.
- **Source:** AML [cc85cb9375](https://github.com/isaac-btw/AmericasLauncher/commit/cc85cb9375) (`MainWindow.CommandLine.cs`). AML also writes Steam's `shortcuts.vdf` directly ([29c463dea4](https://github.com/isaac-btw/AmericasLauncher/commit/29c463dea4)); that isn't recommended (see "Left out").
- **Local files:**
  - `App.xaml.cs` and `SingleInstance`. A second start must hand `--play` to the copy already running, not just bring it forward.
  - The tray launch path (`MainWindow.TrayLaunch.cs`), which already starts any Library runner by key.
  - The README.
- **Risk:** medium.
  - The runner key is data, never a path; unknown keys are only logged.
  - The self-updater must not run during a `--play` start.
  - `--exit-on-close` may only close after a game this app started has exited.

### 7. Play time per runner (medium value, small–medium effort)
- **What:** how long each runner has run in total, plus its last session. It would show on the runner's page and in the Library tooltip, and optionally on Home.
- **Source:** AML [abce6a6130](https://github.com/isaac-btw/AmericasLauncher/commit/abce6a6130) (`MainWindow.PlayTime.cs`, `AppConfig.cs`).
- **Local files:**
  - The process tracking that already knows when a runner we started exits (launch service and `RunnerPage`).
  - `Models/AppConfig.cs` (a small dictionary by Library key).
  - The runner page header.
- **Risk:** low. Times are local and never sent anywhere. A session should be saved when it ends, not on a timer.

### 8. Release lists when GitHub's API limit is used up (medium value, medium effort)
- **Today:** `ReleaseCache` reports when the limit resets, and update checks and version lists then fail until it does.
- **Upstream fix:** read releases from the public release pages when the API is out of requests. AML parses the HTML in 251 lines.
- **Source:** AML [dc8d748ea5](https://github.com/isaac-btw/AmericasLauncher/commit/dc8d748ea5) (`Services/GitHubReleasePages.cs`).
- **Suggested shape:** don't copy the HTML parsing.
  - For update badges, read `https://github.com/<owner>/<repo>/releases.atom`, a stable feed with no API limit.
  - Only for downloads, fall back to the release's asset list page.
  - Keep every existing check: same repository, https only, the checksum file or GitHub digest.
- **Local files:** `Services/ReleaseCache.cs`, `Services/DownloadService.cs`.
- **Risk:** medium. Scraped pages change without notice, so the fallback must fail closed: no badge rather than a wrong one, and never an unverified download.

### 9. Interface size (50–100 %) for TVs and high scaling (medium value, small effort)
- **What:** a Settings slider that scales the whole window's content, and keeps the window on screen. It helps a 4K TV at 300 % scaling, where the default layout doesn't fit, and pairs with 4.0.0's controller navigation.
- **Source:** AML [7fcb176331](https://github.com/isaac-btw/AmericasLauncher/commit/7fcb176331).
- **Local files:** `MainWindow.xaml` (the root grid's `LayoutTransform`), `MainWindow.Startup.cs`, `Models/AppConfig.cs`, the Settings Appearance card, and the minimum-size layout checks.
- **Risk:** low. Check fixed footers and the minimum window size at 50 %.

### 10. Custom repositories: install a published release instead of building (medium value, medium effort)
- **What:** for a custom repository that publishes Windows zips, offer **Install release** next to Build. MiniXS is an example: [Androtim/MiniXS](https://github.com/Androtim/MiniXS) ships `MiniXS.exe` with a `.sha256`.
- **Source:** AML [2221c5d060](https://github.com/isaac-btw/AmericasLauncher/commit/2221c5d060) (`Services/GitHubReleases.cs`, `MainWindow.CustomRelease.cs`) and [d47701f4bf](https://github.com/isaac-btw/AmericasLauncher/commit/d47701f4bf) (MiniXS with a SHA-256 check).
- **Local files:** `Services/NativePackages.cs`, which already installs verified release zips for CNF and Larp with staging, kept user files and rollback. It would be generalized behind repository detection, plus the Edit repository dialog.
- **Risk:** medium. Only offer files that can be verified: a `SHA256SUMS.txt` entry, a `<file>.sha256`, or GitHub's asset `digest`. AML installs some files without a hash; we shouldn't.

## Already in SimpLoaderVI (no action)
- **Keeping `options.ini` and other settings files on update** (AML [4a04858944](https://github.com/isaac-btw/AmericasLauncher/commit/4a04858944)): `RuntimePackages.IsMutable` already keeps every `.ini`, `.cfg`, `.toml` and settings file.
- **Keeping player files when a release install fails** (AML [0246042511](https://github.com/isaac-btw/AmericasLauncher/commit/0246042511)): our installs stage, keep user files and roll back through `SafeStorage` and `NativePackages`.
- **Automatic save backups** (AML [d792ece61e](https://github.com/isaac-btw/AmericasLauncher/commit/d792ece61e)): we already keep rotating per-title backups with a size budget.
- **Explaining failed game runs** (AML [b65ca4a672](https://github.com/isaac-btw/AmericasLauncher/commit/b65ca4a672)): `LaunchDiagnosis` and the per-runner crash advice from 3.3.3.
- **Using runner installs already on the PC** (AML [957642a317](https://github.com/isaac-btw/AmericasLauncher/commit/957642a317)): **Find runners on this PC** from 4.0.0 already covers this.
- **Doing less while idle** (AML [e24880f1c8](https://github.com/isaac-btw/AmericasLauncher/commit/e24880f1c8)): our controller polling already slows to once a second with no controller connected, and 4.0.2 dropped the constant translation pass.
- **Portable data beside the exe** (AML [8c52144a7d](https://github.com/isaac-btw/AmericasLauncher/commit/8c52144a7d)): our portable build and `PortableUpdate` already cover this.

## Left out, and why
- **Writing Steam's `shortcuts.vdf`** (AML's Settings > Steam): this edits another program's binary file while Steam may be running, and a mistake can lose the user's Steam shortcuts. Item 6 plus a desktop shortcut (S1) gives the same result safely: the user adds the shortcut to Steam once.
- **Runtime page and runtime downloads** (DLSS, Streamline, Agility SDK, MFG Unlocker from Vodka's script; AML [1f2f97e73f](https://github.com/isaac-btw/AmericasLauncher/commit/1f2f97e73f)): these are third-party DLLs fetched by a PowerShell script. We already handle the Agility SDK through `AgilityService` with our own checks. The rest needs a per-file source and hash policy first, and is worth revisiting only with Vodka.
- **Vodka, truekeys and MiniXS as built-ins:** Vodka still needs build steps (source patching, dxc) that we don't run. truekeys installs into the game folder. MiniXS can come through item 10 instead.
- **Portwatch catalog, Menyoo, SumoNoir Achievements, custom radio** (AML [69a848385d](https://github.com/isaac-btw/AmericasLauncher/commit/69a848385d) and others): these are about 2,500 lines and fetch a third-party feed (`portwatch-vi.xyz`), and several run the mod author's own installer. Our mod catalog would need a trust review of each source first.
- **LarpCity phone photos and shader heap reports:** too niche for the work involved.
- **Cover-art runner pages, home chips, sidebar badges and translations:** AML's design and GPL-2.0-only text.
- **Jaxe (AMD) runner:** added and removed again upstream ([47917808bb](https://github.com/isaac-btw/AmericasLauncher/commit/47917808bb)).

## Suggestions beyond upstream (+sug)

| # | Suggestion | Why it helps | Effort | Touches |
|---|---|---|---|---|
| S1 | **Create shortcut** on each runner page: a desktop or Start menu `.lnk` that runs `--play <runner>` (item 6) | One click to the game, and a clean way into Steam without editing Steam's files | Small (after item 6) | `Controls/RunnerPage.cs`, a shortcut helper (the new Setup already writes `.lnk` files) |
| S2 | **Build readiness row:** check Git, the Visual Studio tools, PATH quotes (item 2) and free disk space before a source build, on Readiness and before Build | Builds fail early with a clear fix instead of after minutes of output | Small | `Services/ReadinessService.cs`, `Services/RunnerService.cs` |
| S3 | **Verify custom downloads by GitHub's asset digest:** the API now returns `digest: sha256:…` for each asset; use it when a release has no checksum file | Lets item 10 install more releases without lowering our download checks | Small | `Services/NativePackages.cs`, `Services/DownloadService.cs` |
| S4 | **TV mode:** a preset that sets the interface size (item 9) and turns on controller navigation, with bigger focus outlines | Makes 4.0.0's controller support usable from a couch | Small (after item 9) | `MainWindow.Startup.cs`, `Themes/ThemeStyles.xaml` |
| S5 | **"Last played" and play time in the Library:** sidebar tooltip and Quick Play default to the runner you used last | Faster return to the usual runner | Small (after item 7) | `MainWindow.InstalledLibrary.cs`, Quick Play |
| S6 | **First-start checklist on Home:** game found (item 5), first runner added, first launch done | New users see what's left instead of an empty Library | Small–medium | Home card, `MainWindow.Startup.cs` |

Carried over and still open: building a chosen tag or commit (only "newest tag" exists today), a native settings and key-binding editor, a read-only save-slot browser, and Vodka / VIctory-Bogdy as built-ins.

## Suggested roadmap
1. **4.0.3 (small fixes):** items 1, 2, 3 and 4. All are low risk and fix failures users can hit today.
2. **4.1.0 (getting started and playing):** items 5, 6, 7 and 9, with S1, S2 and S4.
3. **4.2.0 (more sources):** items 8 and 10 with S3, plus S5 and S6.
