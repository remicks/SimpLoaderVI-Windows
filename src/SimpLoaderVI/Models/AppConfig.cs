// SPDX-License-Identifier: GPL-3.0-only
namespace SimpLoaderVI.Models;

public sealed class AppConfig
{
    public bool RecordRunnerSessions { get; set; }
    public Dictionary<string, RunnerDisplayPreference> RunnerDisplayPreferences { get; set; } = new();
    public Dictionary<string, string> RunnerIcons { get; set; } = new();
    public List<NamedModSet> NamedModSets { get; set; } = new();
    public List<LocalLoader> LocalLoaders { get; set; } = new();
    public List<RunnerProfile> CustomRunnerProfiles { get; set; } = new();
    public List<string> RemovedRunnerIds { get; set; } = new();
    public Dictionary<string, RunnerDataPaths> RunnerDataLocations { get; set; } = new();
    public Dictionary<string, string> PinnedRunnerVersions { get; set; } = new();
    public string ThemeMode { get; set; } = "Dark";
    public const string DefaultAccentName = "Kush After Dark";
    public string AccentName { get; set; } = DefaultAccentName;
    public string CustomAccent { get; set; } = "#F07DBB";
    public string UiFont { get; set; } = "Segoe UI";
    /// <summary>Font for page titles and the brand lettering: a bundled display font or "Interface font".</summary>
    public string HeadingFont { get; set; } = "Bowlby One";   // ThemeCatalog.DefaultHeadingFont
    public const string ThemeDefaultBackground = "Theme default";
    /// <summary>Theme artwork, a named picture, or explicit "None". Existing saved names are preserved.</summary>
    public string Background { get; set; } = ThemeDefaultBackground;
    public bool SidebarCollapsed { get; set; }
    public bool ActivityVisible { get; set; }
    /// <summary>The Activity panel's width (dragged at its left edge), and whether it is in a window of its own.</summary>
    public double ActivityWidth { get; set; } = 380;
    public bool ActivityDetached { get; set; }
    public double? ActivityWindowLeft { get; set; }
    public double? ActivityWindowTop { get; set; }
    public double ActivityWindowWidth { get; set; } = 560;
    public double ActivityWindowHeight { get; set; } = 640;
    /// <summary>Home > Release notes: false shows the newest version only, true the last five.</summary>
    public bool ReleaseNotesExpanded { get; set; }
    public Dictionary<string, bool> ExpandedSections { get; set; } = new();
    public Dictionary<string, double> PageScrollOffsets { get; set; } = new();
    public string LibrarySearch { get; set; } = "";
    public int LibraryKind { get; set; }
    public string LibrarySelectedKey { get; set; } = "";
    /// <summary>Runners and programs whose source the user agreed to trust before their first install (runner ids, "darner", ...).</summary>
    public List<string> TrustedSources { get; set; } = new();
    /// <summary>Back up a runner's saves (and check the copy) before it is updated or rolled back; the update stops if that fails.</summary>
    public bool BackupSavesBeforeUpdate { get; set; }
    public int BackupKeepCount { get; set; } = 5;
    public int BackupBudgetMiB { get; set; }
    public bool MinimizeToTray { get; set; }
    /// <summary>Move around the app with an Xbox-compatible controller while its window is in front.</summary>
    public bool ControllerNavigation { get; set; } = true;
    public bool CloseToTray { get; set; }

    /// <summary>Settings > Startup, window and tray (starting with Windows itself is the HKCU Run value, not stored here).</summary>
    public bool StartInTray { get; set; } = true;
    public bool ShowInTaskbar { get; set; } = true;
    public bool ConfirmExit { get; set; }
    public bool RememberWindow { get; set; } = true;
    public bool TrayNotifications { get; set; } = true;
    public double WindowLeft { get; set; }
    public double WindowTop { get; set; }
    public double WindowWidth { get; set; }
    public double WindowHeight { get; set; }
    public bool WindowMaximized { get; set; }

    /// <summary>Darner page: the folder darner.exe was downloaded to (next to the game files and exe).</summary>
    public string NvidiaFolder { get; set; } = "";

    /// <summary>ReVIctory page: the folder victory.exe was downloaded to (the game exe's folder), the game exe and the release tag.</summary>
    public string ReVIctoryFolder { get; set; } = "";
    public string ReVIctoryGameExe { get; set; } = "";
    public string ReVIctoryTag { get; set; } = "";

    /// <summary>Mods > World Smith Trainer VI: runner key ("Darner", "VIctory") -> installed release tag.</summary>
    public Dictionary<string, string> WorldSmithInstalled { get; set; } = new();

    /// <summary>Darner page: the release tag of the darner.exe that was downloaded.</summary>
    public string NvidiaTag { get; set; } = "";

    /// <summary>
    /// The built-in runners the user added to the Library with Add runners or Quick Play: "runner:nvidia" (Darner),
    /// "tool:revictory" and "runner:&lt;id&gt;". Custom repositories and local runners are always in the Library. Null
    /// until the first start of a version that has this list, which keeps the runners that were already installed.
    /// </summary>
    public List<string>? LibraryRunners { get; set; }

    /// <summary>Custom Runner id -> the name the user gave it (Launch page, pencil on the card).</summary>
    public Dictionary<string, string> CustomRunnerNames { get; set; } = new();

    /// <summary>Home > Quick Play: the runner of the finished setup ("" = no setup).</summary>
    public string OneClickRunnerId { get; set; } = "";

    /// <summary>The runner the tray icon's right-click menu can launch ("" = none): a runner id, or tool:revictory.</summary>
    public string TrayRunnerId { get; set; } = "";

    public string GameFolder { get; set; } = "";
    public string GameExe { get; set; } = "";
    public string SelectedRunnerId { get; set; } = "nvidia";   // Darner, the default runner (it has its own page)
    /// <summary>Apply each runner's recommended settings when it starts (your own Launch Options win over them).</summary>
    public bool UseRecommended { get; set; } = true;
    public bool AutoUpdate { get; set; } = false;

    /// <summary>When the launcher last asked GitHub for a new version (UTC); the quiet start-up check runs at most every 20 hours.</summary>
    public DateTime LastLauncherUpdateCheck { get; set; } = DateTime.MinValue;

    /// <summary>Launcher language: "en", "ru", "es", "fr", "tr", "pl" or "pt".</summary>
    public string Language { get; set; } = "en";

    /// <summary>
    /// On (default): "Update Source" only downloads and "Build" only builds, so new runner code can be checked in between.
    /// Off: one "Install / Update" button downloads and builds a runner.
    /// </summary>
    public bool ReviewBeforeBuild { get; set; } = true;
    public string CustomRunnersDir { get; set; } = "";
    public string CustomCacheDir { get; set; } = "";
    public string CustomRunnerGitUrl { get; set; } = "";
    public string CustomRunner2GitUrl { get; set; } = "";
    public string CustomRunner3GitUrl { get; set; } = "";

    /// <summary>Runner id -> true when Xbox Series S is chosen (legacy, migrated to ConsoleMode).</summary>
    public Dictionary<string, bool> SeriesS { get; set; } = new();

    /// <summary>Runner id -> "x", "s", or "off" (default "x").</summary>
    public Dictionary<string, string> ConsoleMode { get; set; } = new();

    /// <summary>Runner id -> "amd", "nvidia", or "off": the graphics card whose recommended settings are used.</summary>
    public Dictionary<string, string> RunnerGpu { get; set; } = new();

    /// <summary>Runner id -> installed source revision (short git hash).</summary>
    public Dictionary<string, string> InstalledVersions { get; set; } = new();


    /// <summary>Auto Save: runner label ("Darner" or "VIctory") -> the name of the save installed there.</summary>
    public Dictionary<string, string> AutoSaveInstalled { get; set; } = new();

    /// <summary>
    /// SHA-256 of the first download of each Darner release ("darner|v1.2" -> hash). Those release hosts publish
    /// no checksums, so a later download of the same release must match this one.
    /// </summary>
    public Dictionary<string, string> KnownDownloads { get; set; } = new();

    /// <summary>
    /// Downloads without published checksums (darner.exe, worldsmith.dll) that the user saw and agreed to install, as
    /// "kind|sha256". A file with another SHA-256 is asked about again before it is installed.
    /// </summary>
    public List<string> ConfirmedDownloads { get; set; } = new();

    /// <summary>Saves: runner label ("Darner" or "VIctory") -> the TITLE_ID folder the user chose, when there is more than one.</summary>
    public Dictionary<string, string> SaveTitle { get; set; } = new();
}
