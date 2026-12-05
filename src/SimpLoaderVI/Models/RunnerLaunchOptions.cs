// SPDX-License-Identifier: GPL-3.0-only
namespace SimpLoaderVI.Models;

/// <summary>
/// The user's own launch settings for one runner (saved in launch-options.json, see LaunchOptionsStore).
/// Applied only when that runner starts. <see cref="Presets"/> are named copies of arguments and variables that can be
/// put back into the editor; only <see cref="Env"/> and <see cref="ExtraArgs"/> are used at launch.
/// </summary>
public sealed class RunnerLaunchOptions
{
    private Dictionary<string, string> _env = new(StringComparer.OrdinalIgnoreCase);
    private string _extraArgs = "";
    private List<LaunchPreset> _presets = new();

    /// <summary>Environment variables for the runner's processes. An empty value removes an inherited one.</summary>
    public Dictionary<string, string> Env { get => _env; set => _env = value ?? new(StringComparer.OrdinalIgnoreCase); }

    /// <summary>Arguments added after the runner's own launch arguments.</summary>
    public string ExtraArgs { get => _extraArgs; set => _extraArgs = value ?? ""; }

    /// <summary>Saved presets, in the order they were made.</summary>
    public List<LaunchPreset> Presets { get => _presets; set => _presets = value ?? new(); }

    /// <summary>No arguments or variables are used at launch (presets may still be saved).</summary>
    public bool HasNoActiveOptions => Env.Count == 0 && string.IsNullOrWhiteSpace(ExtraArgs);

    /// <summary>Nothing worth keeping: no options and no presets.</summary>
    public bool IsEmpty => HasNoActiveOptions && Presets.Count == 0;
}

/// <summary>A named set of launch arguments and environment variables (Settings > Launch options > Presets).</summary>
public sealed class LaunchPreset
{
    public const int MaxNameLength = 40;
    public const int MaxPerRunner = 20;

    private string _name = "";
    private Dictionary<string, string> _env = new(StringComparer.OrdinalIgnoreCase);
    private string _extraArgs = "";

    public string Name { get => _name; set => _name = (value ?? "").Trim(); }
    public Dictionary<string, string> Env { get => _env; set => _env = value ?? new(StringComparer.OrdinalIgnoreCase); }
    public string ExtraArgs { get => _extraArgs; set => _extraArgs = value ?? ""; }

    public override string ToString() => Name;
}
