# Upstream comparison and suggestions after SimpLoaderVI v3.3.3 — December 10, 2026

## Scope

| Project | Compared from → to | Releases since last review |
|---|---|---|
| SimpLoaderVI | main after v3.3.3 (merge `aa72019`) | 3.2.2, 3.3.3 |
| AmericasLauncher (AML) | `94ee84ab7b02` → [`2a91a6240cdf`](https://github.com/isaac-btw/AmericasLauncher/commit/2a91a6240cdf80e280267a6c388ea2dd7add44d5), 59 commits | v2.6.5 – v2.6.12 |
| VILauncher (VIL) | `ab333308ce8d` → [`a299d240dbbf`](https://github.com/dazacode/vilauncher/commit/a299d240dbbf929e761ecc462f872432b44024ff), 23 commits | none (2.4.0 is still untagged) |

How this was checked:
- I read the commit list, the changed files of the relevant commits, and the live release feeds.
- I didn't run any upstream code, change any app code, or download any packages.
- Licences:
  - AML's new German table (`Localizer.De.cs`) declares GPL-2.0-only, like its older files, so its translations can't be copied; their behaviour must be written independently.
  - Vodka (skuza-oss/vodka) and VIL are GPL-3.0, which is compatible with ours.

## Comparison: what can be brought in (most valuable and least risky first)

### 1. LarpCity releases moved to git.larpcity.xyz (high value, medium effort)
- **Status:** `larpcity/larp` on GitHub has no releases any more. LarpCity now publishes on its own Gitea site, `git.larpcity.xyz/larpcity/larp`.
  - After a short stop on git.gtahub.st, every release there carries a `SHA256SUMS.txt`.
  - Releases come in separate channels: `-windows-FULL`, `-windows-amd-FULL`, and the new `-windows-arc-FULL` for Intel Arc. Each has an `-UPDATE` zip, and right now they are marked as release candidates.
- **What's broken for us:** our CNF / Larp runtime installer (`NativePackages`) reads GitHub only and needs GitHub's per-file digests, so it can't install LarpCity any more.
- **Source:** AML [73ac4a0a78](https://github.com/isaac-btw/AmericasLauncher/commit/73ac4a0a78) and [ee51ca537d](https://github.com/isaac-btw/AmericasLauncher/commit/ee51ca537d) (URL swaps only).
- **Local files:**
  - `Services/NativePackages.cs`: a Gitea release reader for an allow-listed host, with each package's digest taken from that release's `SHA256SUMS.txt` (size-limited and parsed strictly).
  - `Services/RepositoryDetection.cs` and `RunnerService.ProblemWithGitUrl`: accept the git.larpcity.xyz repository address.
  - `MainWindow.NativeRepositories.cs`: wording.
- **Risk:** medium. The checksum file comes from the same release as the files it checks, which is the same trust level as GitHub's digests. It still protects against damaged or swapped downloads, but not against the publisher. Keep the full-package-first rule; UPDATE zips stay excluded.

### 2. Intel Arc is treated as the NVIDIA channel in update badges (high value, tiny effort)
- **Status:** a real bug in v3.3.3. `NativePackages.Channel` looks for "intel" in the file name, but the new packages say "arc". An Arc package would be counted in the default (NVIDIA) channel, and the reverse.
- **Local files:** `Services/NativePackages.cs` `Channel` (match `arc` as its own token), plus one check.
- **Risk:** none.

### 3. Darner "Load mods" switch (high value, small effort)
- **Status:** current Darner only loads DLLs from its mods folder when `DARNER_MODS=1`. Our Darner settings list doesn't offer that switch, so World Smith and other DLL mods installed for Darner can look as if they silently don't work.
- **Source:** AML [a3b2481205](https://github.com/isaac-btw/AmericasLauncher/commit/a3b2481205) (`Models/NvOtherSettings.cs`, one entry) and [6f511a168e](https://github.com/isaac-btw/AmericasLauncher/commit/6f511a168e) (offers to turn it on when World Smith is installed for Darner).
- **Local files:**
  - `Models/NvOtherSettings.cs`: a new Tools entry "Load mods".
  - `MainWindow.WorldSmith.cs`: after installing for Darner, offer to turn it on (asked, never automatic).
  - `MainWindow.SaveMods.cs` / `ModCatalog`: a hint.
  - Translations.
- **Risk:** low. The help text should say it loads every DLL in that folder.

### 4. Find the exe a build actually produced (medium value, small effort)
- **Status:** a source runner whose build writes a different file name (for example `vodka.exe`, or a renamed `larp.exe`) shows "Runner executable – Missing" until the user edits the path.
- **Source:** AML [2c7a1cac60](https://github.com/isaac-btw/AmericasLauncher/commit/2c7a1cac60) (`RunnerService`: after a build, the newest exe in the profile exe's folder is remembered).
- **Local files:**
  - `Services/RunnerService.cs` (after a successful build)
  - `Services/RuntimePackages.cs` (publish uses that file).
- **Rules:** suggest the found exe and ask before saving it in the profile, rather than using AML's hidden marker file. Only `.exe` files written during this build, in the profile's own output folder, with no links.

### 5. Start safely when Data\runners.json is missing (medium value, small effort)
- **Status:** `ConfigService.LoadProfiles` throws if the file is gone, for example removed by antivirus or a broken unzip, and the app doesn't start.
- **Source:** AML [51b5de426f](https://github.com/isaac-btw/AmericasLauncher/commit/51b5de426f), which embeds the file as a resource and falls back to it.
- **Local files:** `SimpLoaderVI.csproj` (EmbeddedResource) and `Services/ConfigService.cs`.
- **Note:** the same commit changes AML's self-update to stage files before swapping them in. Our updater already stages and verifies, so that part adds nothing.

### 6. Log box follows new lines only when you're at the bottom (medium value, tiny effort)
- **Status:** `Controls/AnsiLogBox.cs` scrolls to the end on every write unless text is selected. Scrolling up to read an error gets yanked back while the game logs.
- **Source:** AML [50eee83330](https://github.com/isaac-btw/AmericasLauncher/commit/50eee83330).
- **Local files:** `Controls/AnsiLogBox.cs`; remember whether the view was at the bottom before appending.

### 7. Tooltips wrap instead of being cut off (low value, tiny effort)
- **Source:** AML [2c9cf45ac8](https://github.com/isaac-btw/AmericasLauncher/commit/2c9cf45ac8).
- **Local files:** the ToolTip style in `Themes/ThemeStyles.xaml` (a max width and a wrapping text template).

### 8. Vodka runner (medium value, medium–large effort, later)
- **Status:** a new GPL-3.0 VIctory/larp-based runner (`skuza-oss/vodka`, NVIDIA RTX only). It needs:
  - a `RUSTFLAGS` build,
  - a `dxc.exe` that accepts `-HV 2021` (AML probes and can install the Windows SDK),
  - a shader-replace copy,
  - a separate "Runtime" download of DLSS, Streamline, FSR and XeSS files,
  - LARP_* environment settings.
- **What it needs from us:** our custom runners use fixed build commands, so Vodka can't simply be registered. It would need a build-recipe system or a dedicated adapter.
- **Source:** AML [7667997e0a](https://github.com/isaac-btw/AmericasLauncher/commit/7667997e0a) plus about 10 follow-ups (DxcService, runtime downloads, resolution choice).
- **Risk:** medium–high. The SDK install, third-party runtime DLL downloads and source patching (AML renames an HLSL variable) all need provenance and checksum design first.

### 9. rustup fallback when winget says it's installed but `rustup` is missing (low–medium value, small effort)
- **Source:** AML [7420e7cdbc](https://github.com/isaac-btw/AmericasLauncher/commit/7420e7cdbc). It downloads `rustup-init.exe` directly.
- **Local files:** `Services/DependencyService.cs`.
- **Risk:** this downloads and runs an installer. Only from `static.rust-lang.org` over https, checked against its published `.sha256`, and only after asking.

### Not brought in
- **German, Dutch and Arabic languages:** the AML tables are GPL-2.0-only and would need independent, reviewed translations. Arabic would also need right-to-left layout work; AML had to add LTR marks for paths. Worth doing as our own translations if users ask.
- **MFG Unlocker file name change** ([e2f1add084](https://github.com/isaac-btw/AmericasLauncher/commit/e2f1add084)): we don't install MFG Unlocker (catalog link only).
- **"Open folder re-checks the folder"** (AML 2a91a6240c, ace31f632b): our Folders overview already checks at click time. Save pages call Explorer on a missing folder, which opens the default location rather than crashing. A small "folder is gone" message could be added with item 6.
- **Refresh health after saving a runner URL** (AML 076d5879d7): our Edit repository already refreshes the library and clears remote caches.
- **20 s release-check timeout** (AML b1501d8a5b): ours is already 30 s for metadata, with clear errors since 3.3.3.
- **AML UI and branding changes:** sidebar, busy bar, Recommended Runners lists, donation links.
- **VIL:**
  - The library is now read from "actiVIty" with VIPortLive takedowns layered on top ([c44e67e503](https://github.com/dazacode/vilauncher/commit/c44e67e503)). That's another site's data, and our Port Status uses PortWatch.
  - Hardware fit and FPS evidence on build cards ([8cd843761c](https://github.com/dazacode/vilauncher/commit/8cd843761c)). That's similar to our Port Status cards; see S4.
  - Package-manager installs (Scoop and winget manifests) aren't app changes.
  - "Read a build that runs on its own for known problems when it stops" (#449) is close to our 3.1.4 native diagnosis.

## Suggestions (+sug), ranked by value against effort

Recently shipped and excluded: branches, network errors, update badges, the install gate, the Folders overview, crash advice and graceful stop (3.3.3).

| # | Idea | Why it helps | Effort | Touches |
|---|---|---|---|---|
| S1 ⚡ | **Fix Arc channel** (item 2) | v3.3.3 badges could mix Arc and NVIDIA packages | Tiny | NativePackages |
| S2 ⚡ | **Darner Load mods** (item 3) | DLL mods for Darner do nothing without it | Small | NvOtherSettings, WorldSmith |
| S3 ⚡ | **Log follows only at the bottom, wrapping tooltips** (items 6–7) | Lets you read errors while the game runs | Tiny | AnsiLogBox, ThemeStyles |
| S4 | **Port Status shows "Installed"/"Update available"** on cards whose repository is already in the library, next to Add runner | Connects Port Status with your own runners | Small | PortStatusService, RunnerLibrary |
| S5 | **Gitea native packages** (item 1) | Larp packages are installable again, and other projects that leave GitHub keep working | Medium | NativePackages, RepositoryDetection |
| S6 | **Embedded runners.json fallback** (item 5) | The app always starts | Small | ConfigService, csproj |
| S7 | **Use the exe the build produced** (item 4) | Fewer "Missing exe" dead ends after builds | Small | RunnerService |
| S8 | **Build recipes for custom runners**: per-repository build steps chosen from a safe list (cargo package, RUSTFLAGS preset, copy folder), enough for Vodka-style forks | Unlocks forks without a dedicated adapter each | Medium–large | RunnerRegistry, RunnerService, Add repository |
| S9 | **Build a chosen tag or commit** (carried over) | Reproducible builds and rollback | Medium–large | RunnerService |
| S10 | **More languages (German first)**, translated independently and reviewed | AML users are asking for them | Medium | Localizer |
| S11 | **Signed SHA256SUMS** (on hold) | Closes the last review item | Small | release.yml, updater |

### Suggested next releases
1. **3.3.4, quick fixes:** S1, S2, S3 and S6.
2. **3.4.0:** S5 Gitea packages for LarpCity, S4 Port Status install state, and S7.
3. **Later:** S8 build recipes (then Vodka), S9, S10 and S11.

These are proposals only; nothing here is implemented or scheduled.
