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
        "runner:nvidia" => "gamepad", "tool:foxhound" => "desktop", "tool:revictory" => "bolt",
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
    public static List<InstalledRunnerEntry> Build(AppConfig config, IEnumerable<RunnerProfile> profiles,
        Func<RunnerProfile, bool> installed, bool darner, bool foxhound, bool revictory,
        Func<string, bool> fileExists)
    {
        var result = new List<InstalledRunnerEntry>();
        var keys = new HashSet<string>(StringComparer.Ordinal);
        void Add(string key, string name, RunnerProfile? profile = null)
        {
            if (!keys.Add(key)) return;
            var icon = RunnerIcons.Resolve(config, key);
            result.Add(new(key, name, icon.Id, icon.Glyph, profile));
        }
        if (darner) Add("runner:nvidia", "Darner");
        if (foxhound) Add("tool:foxhound", "FoxHound");
        if (revictory) Add("tool:revictory", "ReVIctory");
        foreach (var profile in profiles.Where(x => x.Id != "nvidia"))
            if (Available(() => installed(profile))) Add(RunnerRegistry.Key(profile), profile.Name, profile);
        foreach (var loader in config.LocalLoaders)
            if (fileExists(loader.FilePath)) Add(RunnerRegistry.LoaderKey(loader.Id), loader.Name,
                new RunnerProfile { Id = "local-" + loader.Id, Name = loader.Name, LocalLoader = loader });
        return result;
    }
}
