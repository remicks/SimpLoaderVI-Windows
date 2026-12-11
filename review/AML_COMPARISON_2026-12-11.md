# Upstream comparison and suggestions — December 11, 2026 (after SimpLoaderVI v3.5.3)

| Project | Compared from → to | Releases since last review |
|---|---|---|
| AmericasLauncher (AML) | `2a91a6240cdf` → [`d59000a8efac`](https://github.com/isaac-btw/AmericasLauncher/commit/d59000a8efac7feebbfffb8ee292e92c77327397), 122 commits | v2.7.0 – v3.0.2 |
| VILauncher (VIL) | `a299d240dbbf` → [`66e344a3ed68`](https://github.com/dazacode/vilauncher/commit/66e344a3ed68047abddfeb5e3e1ac24c595b5861), 23 commits | v2.5.0 |

- I read the commit lists, the changed files of the relevant commits and the release feeds. I checked that AML's `saves/index.json` and LarpCity's error guide page respond.
- I didn't run any upstream code, change app code or download packages.
- Licences: AML's sources declare GPL-2.0-only, so code and translation tables are not copied; their behaviour is rewritten. VIL and Vodka are GPL-3.0.
- Most of AML's 122 commits are a UI redesign (Home art, sidebar rail, Port Status leaderboard, page-by-page restyling), translations, and work on Vodka and VIctory-Bogdy. FoxHound and Leila are also gone upstream now, which matches our 3.5.0.

## Comparison: what can be brought in (most valuable and least risky first)

### 1. Auto Save list from a static index (high value, tiny effort)
- **Problem:** Auto Save lists the save zips with GitHub's Contents API (`api.github.com/repos/isaac-btw/AmericasLauncher/contents/saves`). That API allows 60 unauthenticated requests an hour per IP, shared with everything else the app asks GitHub, so the list can fail with a rate-limit error.
- **Upstream fix:** AML now publishes `saves/index.json` and reads it from raw.githubusercontent.com, which has no such limit.
- **Source:** AML [626e3febc3](https://github.com/isaac-btw/AmericasLauncher/commit/626e3febc3) (`MainWindow.AutoSave.cs`, `saves/index.json`).
- **Local files:** `MainWindow.AutoSave.cs` (read the index, build each URL with our existing `AutoSaveRawRoot` and escaping), plus a fixture check for names with a literal `%`.
- **Risk:** low. Same host we already download the zips from; keep the existing zip checks. Fall back to the Contents API if the index is missing.

### 2. Don't create a runner's mods folder just by opening the Mods page (medium value, small effort)
- **Problem:** `RefreshModsPage` calls `Directory.CreateDirectory` on the runner's mods folder, for example `%LOCALAPPDATA%\victory\mods`. Viewing the page for a runner that isn't installed creates its data folder, which can make later checks think the runner has data.
- **Upstream fix:** AML only shows the path and enables Open when the folder exists; the folder is created by the runner or by an install/import.
- **Source:** AML [2b4640057d](https://github.com/isaac-btw/AmericasLauncher/commit/2b4640057d).
- **Local files:** `MainWindow.SaveMods.cs` (around line 313). Own-mod import and catalog installs keep creating it through their existing staged paths.
- **Risk:** low. Check that import, catalog install and Mod sets still create the folder when they need it.

### 3. LarpCity error guide button (medium value, tiny effort)
- **What:** an "Error guide" button on LarpCity runner pages that opens `https://larpcity.xyz/wiki/errors.html`. It's also worth linking from our crash advice for LarpCity runners.
- **Source:** AML [e6e8fbf8f7](https://github.com/isaac-btw/AmericasLauncher/commit/e6e8fbf8f7).
- **Local files:** `Controls/RunnerPage.cs`, `MainWindow.RunnerPages.cs`, `Services/LaunchDiagnosis.cs` (crash advice), labels.
- **Risk:** none (an https link opened in the browser). Show it only for repositories on larpcity.xyz / larpcity on GitHub.

### 4. Reset ERRORLEVEL before each build command (low–medium value, tiny effort)
- **Problem:** after `call vcvars64.bat`, ERRORLEVEL can stay non-zero. If a build command doesn't reset it, the build is reported as failed (exit 255).
- **Source:** AML [ed9cdbbca1](https://github.com/isaac-btw/AmericasLauncher/commit/ed9cdbbca1): one `ver >NUL` line before the command.
- **Local files:** `Services/RunnerService.cs` (the build script lines around 715).
- **Risk:** none.

### 5. Explain an unwritable settings file (low–medium value, small effort)
- **Status:** we already catch save failures and show the warning bar with the error. AML now also checks for the read-only, hidden or system attribute on the file, explains it and offers to clear it.
- **Source:** AML [68e3f0dae1](https://github.com/isaac-btw/AmericasLauncher/commit/68e3f0dae1).
- **Local files:** `Services/ConfigService.cs` (name the attribute in `LastSaveError`), and optionally an "Allow saving" button on the warning bar.
- **Risk:** low; changing the attribute only on our own `%LOCALAPPDATA%\SimpLoaderVI` files and only after asking.

### 6. Controller navigation (medium value, medium effort, later)
- **What:** AML added gamepad navigation, including inside dialogs, and Start plays Quick Play.
- **Source:** AML [392f13d96c](https://github.com/isaac-btw/AmericasLauncher/commit/392f13d96c), [34cef5dc5b](https://github.com/isaac-btw/AmericasLauncher/commit/34cef5dc5b) (`MainWindow.Gamepad.cs`).
- **Status:** it's on our roadmap already. It would be our own XInput polling (no new dependency), moving keyboard focus.
- **Risk:** low–medium; only while the window is focused, and never while a game is in front.

### 7. Vodka and VIctory-Bogdy as runners with Stable / Experimental channels (medium value, large effort, later)
- **What:** AML installs both from either the latest release (Stable) or the latest commit (Experimental), with a channel-aware update check. VIctory-Bogdy now builds under PowerShell 7 and gets the same HLSL `matrix` rename and HLSL-2021 dxc as Vodka.
- **Source:** AML [3b7039566b](https://github.com/isaac-btw/AmericasLauncher/commit/3b7039566b), [3cb05f1e32](https://github.com/isaac-btw/AmericasLauncher/commit/3cb05f1e32), [d4100241cb](https://github.com/isaac-btw/AmericasLauncher/commit/d4100241cb), [96d3976b9e](https://github.com/isaac-btw/AmericasLauncher/commit/96d3976b9e).
- **Status:** same blocker as last time: they need build recipes (patching sources, SDK and dxc checks, runtime downloads) that our custom runners can't express. Building from a chosen tag (still on our list) would cover the Stable half.
- **Risk:** medium–high (source patching, third-party DLL downloads).

### Already covered here
- **Windows SDK through KitsRoot10** (AML [3c16d0a880](https://github.com/isaac-btw/AmericasLauncher/commit/3c16d0a880)): `DependencyService.WindowsKitsRoots()` already reads the registry.
- **CNF configure with non-ASCII paths** (AML [36f86562ee](https://github.com/isaac-btw/AmericasLauncher/commit/36f86562ee)): we don't wrap configure in a PowerShell script; it runs as the package's own `configure.cmd` in a console.
- **Remove Leila** (AML [ffa6263a4a](https://github.com/isaac-btw/AmericasLauncher/commit/ffa6263a4a)): done in 3.5.0.

### Not brought in
- **Turning off curl's revocation check for Vodka runtime downloads** (AML [29b6a26b48](https://github.com/isaac-btw/AmericasLauncher/commit/29b6a26b48)): it weakens TLS checks; we don't download those runtimes.
- **AML's redesign** (Home game art from `xbs_splash.png`, icon rail sidebar, Port Status leaderboard, Settings jump links, release notes timeline): different identity; our Vice Nights layout stays. Settings jump links are worth a look on their own (S5).
- **Themed message boxes and a Quit confirmation** (AML [ca1ea0d888](https://github.com/isaac-btw/AmericasLauncher/commit/ca1ea0d888)): good idea, but the code is GPL-2.0-only; see S3 for our own version.
- **New languages** (Arabic, Ukrainian, Romanian): tables are GPL-2.0-only. Our README already has Ukrainian; the app would need its own reviewed table.
- **VIL:**
  - Mods tab built around Vice Mods VI presets and its VODKA loader ([af5961e9da](https://github.com/dazacode/vilauncher/commit/af5961e9da), [2fa7944923](https://github.com/dazacode/vilauncher/commit/2fa7944923)): needs Vice Mods VI.
  - Save dialog redesign ([3bd792852b](https://github.com/dazacode/vilauncher/commit/3bd792852b)): ours is a separate page.
  - "Find builds already on this PC" ([5139b317df](https://github.com/dazacode/vilauncher/commit/5139b317df) and follow-ups): not copied, but the idea is S1 below.

## Suggestions (+sug), ranked by value against effort

| # | Idea | Why it helps | Effort | Touches |
|---|---|---|---|---|
| S1 ⚡ | **Find runners already on this PC** in the Add runners wizard: look in the usual places (Downloads, Desktop, the game folder's parent, `%LOCALAPPDATA%\victory` / `revictory`) for known exes such as `victory.exe`, `larp.exe` and LarpCity's `series-*.cmd`, list them, and add the ones you tick as local runners | New users often have a runner unpacked already; today they must browse for it | Small–medium | AddRunnersWizard, LocalLoaderService |
| S2 ⚡ | **Auto Save index** (item 1) | Fixes rate-limit failures | Tiny | AutoSave |
| S3 | **Themed confirmation dialogs**: our own dialog that uses the theme, with a safe default button, replacing the plain Windows boxes | Prompts match the app; dark theme stops flashing white boxes | Medium | Localizer (LocBox), new control |
| S4 | **Help page search**: a box that filters the Help topics and opens the ones that match | 14 topics is a lot to scan | Small | Help view |
| S5 | **Settings jump links**: a row of links at the top of Settings (Game, Appearance, Startup, Updates, Data) | Settings is a long page | Small | MainWindow.xaml |
| S6 | **Mods folder, LarpCity guide, ERRORLEVEL, read-only settings** (items 2–5) | Small fixes | Tiny–small | see items |
| — | Carried over: build from a chosen tag or commit, a key-binding editor, controller navigation (item 6), a save-slot browser | | | |

### Suggested releases
- **3.5.4:** items 1–5 and S4.
- **3.6.0:** S1 (find runners on this PC) and S5.
- **Later:** S3, controller navigation, build recipes for Vodka and VIctory-Bogdy.
