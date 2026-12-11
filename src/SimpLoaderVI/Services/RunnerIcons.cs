// SPDX-License-Identifier: GPL-3.0-only
using SimpLoaderVI.Models;
using System.IO;
using System.Text.Json;

namespace SimpLoaderVI.Services;

/// <summary>Only built-in Windows font glyphs are accepted; no image paths or remote resources.</summary>
public static class RunnerIcons
{
    public sealed record Choice(string Id, string Name, string Glyph);
    public static IReadOnlyList<Choice> Choices { get; } = Array.AsReadOnly(new[]
    {
        new Choice("gamepad", "Gamepad", "\uE7FC"), new Choice("desktop", "Desktop", "\uE7F4"),
        new Choice("bolt", "Lightning", "\uE945"), new Choice("list", "List", "\uE71D"),
        new Choice("folder", "Folder", "\uE8B7"), new Choice("star", "Star", "\uE734"),
        new Choice("code", "Code", "\uE943"),
        new Choice("settings", "Settings", "\uE713"), new Choice("play", "Play", "\uE768"),
        new Choice("tools", "Tools", "\uE90F")
    });
    public static string DefaultId(string key) => key switch
    {
        "runner:nvidia" => "gamepad", "tool:revictory" => "bolt",
        _ => key.StartsWith("loader:", StringComparison.Ordinal) ? "desktop" : "gamepad"
    };
    public static Choice Resolve(AppConfig config, string key) =>
        Choices.FirstOrDefault(x => x.Id == config.RunnerIcons.GetValueOrDefault(key)) ?? Choices.First(x => x.Id == DefaultId(key));
}

public sealed record InstalledRunnerEntry(string Key, string Name, string IconId, string Glyph, RunnerProfile? Profile = null);

/// <summary>Projects local installation evidence only; never downloads, starts a process or scans recursively.</summary>
public static class InstalledRunnerLibrary
{
    public static bool Available(Func<bool> inspect)
    {
        try { return inspect(); }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or InvalidOperationException or ArgumentException or JsonException or System.Security.SecurityException) { return false; }
    }
    public const string DarnerKey = "runner:nvidia";
    public const string ReVIctoryKey = "tool:revictory";

    /// <summary>The Library key of a runner profile; Darner's catalog entry ("nvidia") shares Darner's key.</summary>
    public static string KeyOf(RunnerProfile profile) => profile.Id == "nvidia" ? DarnerKey : RunnerRegistry.Key(profile);

    /// <summary>
    /// The first start with an explicit Library keeps what was installed before, so an update never empties it. A new
    /// installation starts with an empty Library.
    /// </summary>
    public static List<string> Migrate(IEnumerable<RunnerProfile> profiles, Func<RunnerProfile, bool> installed, bool darner, bool revictory)
    {
        var result = new List<string>();
        if (darner) result.Add(DarnerKey);
        if (revictory) result.Add(ReVIctoryKey);
        foreach (var profile in profiles.Where(x => x.Id != "nvidia" && !x.IsCustom && !x.IsLocalLoader))
            if (Available(() => installed(profile))) result.Add(RunnerRegistry.Key(profile));
        return result;
    }

    /// <summary>
    /// The Library: the built-in runners the user added, then every Custom Runner and local runner (each exists only
    /// because it was added). Whether a runner is installed does not matter: its page offers Install.
    /// </summary>
    public static List<InstalledRunnerEntry> Build(AppConfig config, IEnumerable<RunnerProfile> profiles)
    {
        var library = new HashSet<string>(config.LibraryRunners ?? [], StringComparer.Ordinal);
        var result = new List<InstalledRunnerEntry>();
        var keys = new HashSet<string>(StringComparer.Ordinal);
        void Add(string key, string name, RunnerProfile? profile = null)
        {
            if (!keys.Add(key)) return;
            var icon = RunnerIcons.Resolve(config, key);
            result.Add(new(key, name, icon.Id, icon.Glyph, profile));
        }
        if (library.Contains(DarnerKey)) Add(DarnerKey, "Darner");
        if (library.Contains(ReVIctoryKey)) Add(ReVIctoryKey, "ReVIctory");
        foreach (var profile in profiles.Where(x => x.Id != "nvidia" && !x.IsLocalLoader))
            if (profile.IsCustom || library.Contains(RunnerRegistry.Key(profile))) Add(RunnerRegistry.Key(profile), profile.Name, profile);
        foreach (var loader in config.LocalLoaders)
            Add(RunnerRegistry.LoaderKey(loader.Id), loader.Name, new RunnerProfile { Id = "local-" + loader.Id, Name = loader.Name, LocalLoader = loader });
        return result;
    }
}
