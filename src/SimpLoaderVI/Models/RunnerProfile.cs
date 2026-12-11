// SPDX-License-Identifier: GPL-3.0-only
using System.ComponentModel;
using System.Text.Json.Serialization;

namespace SimpLoaderVI.Models;

public enum RunnerHealthState
{
    NotInstalled,
    UpToDate,
    UpdateAvailable,
    Broken,
    Unknown
}

public sealed class Dependency
{
    [JsonPropertyName("name")] public string Name { get; set; } = "";

    /// <summary>winget package id, e.g. "Git.Git".</summary>
    [JsonPropertyName("wingetId")] public string WingetId { get; set; } = "";

    /// <summary>"command:&lt;exe&gt;" (found via PATH) or "vsbuildtools".</summary>
    [JsonPropertyName("check")] public string Check { get; set; } = "";

    /// <summary>Optional installer arguments passed through winget's --override.</summary>
    [JsonPropertyName("wingetOverride")] public string? WingetOverride { get; set; }
}

/// <summary>One recommended environment variable of a runner, with what it does.</summary>
public sealed class RecommendedSetting
{
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("value")] public string Value { get; set; } = "";
    [JsonPropertyName("desc")] public string Description { get; set; } = "";
}

/// <summary>The settings a runner's own project recommends for one kind of graphics card.</summary>
public sealed class RecommendedPreset
{
    [JsonPropertyName("summary")] public string Summary { get; set; } = "";

    /// <summary>Arguments added after the runner's own launch arguments.</summary>
    [JsonPropertyName("args")] public string Args { get; set; } = "";

    [JsonPropertyName("env")] public List<RecommendedSetting> Env { get; set; } = new();
}

public sealed class RunnerProfile : INotifyPropertyChanged
{
    [JsonIgnore] public string IconGlyph { get; set; } = "\uE7FC";
    [JsonIgnore] public LocalLoader? LocalLoader { get; set; }
    [JsonPropertyName("repositoryKind")] public string RepositoryKind { get; set; } = "manual";
    [JsonPropertyName("nativeLaunch")] public LocalLoader? NativeLaunch { get; set; }
    [JsonIgnore] public bool IsNativeRepository => IsCustom && RepositoryKind == "larp";
    [JsonIgnore] public bool IsLocalLoader => LocalLoader != null;
    [JsonIgnore] public string KindLabel => IsLocalLoader ? LocalLoader!.LarpRuntime ? "CNF / Larp" : "Local runner" : IsNativeRepository ? "CNF / Larp runtime" : IsCustom ? "Custom source" : "Source runner";
    public event PropertyChangedEventHandler? PropertyChanged;

    private RunnerHealthState _healthState = RunnerHealthState.NotInstalled;

    [JsonIgnore]
    public RunnerHealthState HealthState
    {
        get => _healthState;
        set
        {
            if (_healthState == value) return;
            _healthState = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HealthState)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(StatusText)));
        }
    }

    /// <summary>What the card's status bar means, for its tooltip and screen readers (the colour alone is not enough).</summary>
    [JsonIgnore]
    public string StatusText => HealthState switch
    {
        RunnerHealthState.UpToDate => "Installed and up to date",
        RunnerHealthState.Broken => "Repository unavailable",
        RunnerHealthState.Unknown => "Update status unknown; local files can still be used",
        RunnerHealthState.UpdateAvailable => "Update available",
        _ => "Not installed"
    };

    [JsonPropertyName("id")] public string Id { get; set; } = "";

    private string _name = "";

    [JsonPropertyName("name")]
    public string Name
    {
        get => _name;
        set
        {
            if (_name == value) return;
            _name = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Name)));
        }
    }

    /// <summary>The three Custom Runner slots: their names can be changed on the Launch page.</summary>
    [JsonIgnore]
    public bool IsCustom => Id.StartsWith("custom", StringComparison.OrdinalIgnoreCase);
    [JsonPropertyName("gitUrl")] public string GitUrl { get; set; } = "";
    /// <summary>The branch to download; null or empty means the repository's default branch.</summary>
    [JsonPropertyName("branch")] public string? Branch { get; set; }
    /// <summary>What to download: null for the latest commit, or <see cref="TagsChannel"/> for the newest tagged version.</summary>
    [JsonPropertyName("channel")] public string? Channel { get; set; }
    public const string TagsChannel = "tags";
    [JsonPropertyName("dependencies")] public List<Dependency> Dependencies { get; set; } = new();

    /// <summary>Commands run (via cmd.exe) inside the cloned source folder.</summary>
    [JsonPropertyName("buildCommands")] public List<string> BuildCommands { get; set; } = new();

    /// <summary>Path of the built executable, relative to the source folder.</summary>
    [JsonPropertyName("exe")] public string Exe { get; set; } = "";

    /// <summary>Recommended settings by graphics card: "amd", "nvidia", or "both" when the project names no difference.</summary>
    [JsonPropertyName("recommended")] public Dictionary<string, RecommendedPreset> Recommended { get; set; } = new();

    /// <summary>The preset for the chosen graphics card ("amd" or "nvidia"); the "both" preset when there is no card-specific one.</summary>
    public RecommendedPreset? PresetFor(string gpu) =>
        Recommended.TryGetValue(gpu, out var p) ? p : Recommended.TryGetValue("both", out var b) ? b : null;

    /// <summary>Arguments for the built executable. Supports {gameFolder} and {gameExe}.</summary>
    [JsonPropertyName("launchArgs")] public string LaunchArgs { get; set; } = "";

    /// <summary>True when the runner can choose between Xbox Series S and Series X (all VIctory forks, via --console).</summary>
    [JsonIgnore] public bool SupportsConsole => LaunchArgs.Contains("--execute");

    [JsonPropertyName("notes")] public string? Notes { get; set; }

    public override string ToString() => Name;
}
