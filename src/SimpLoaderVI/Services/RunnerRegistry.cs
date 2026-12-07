// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;
using SimpLoaderVI.Models;

namespace SimpLoaderVI.Services;

/// <summary>One runner-library projection over source/prebuilt profiles and local loader registrations.</summary>
public static class RunnerRegistry
{
    public static bool ValidId(string? id) => id != null && Regex.IsMatch(id, @"^[A-Za-z0-9][A-Za-z0-9_-]{0,95}$", RegexOptions.CultureInvariant);
    public static string SourceKey(string id) => "runner:" + id;
    public static string LoaderKey(string id) => "loader:" + id;
    public static string Key(RunnerProfile profile) => profile.LocalLoader is { } loader ? LoaderKey(loader.Id) : SourceKey(profile.Id);

    public static RunnerProfile Clone(RunnerProfile profile) =>
        JsonSerializer.Deserialize<RunnerProfile>(JsonSerializer.Serialize(profile))!;

    public static List<RunnerProfile> ManagedProfiles(AppConfig config, IEnumerable<RunnerProfile> catalog, Action<string>? report = null)
    {
        var baseline = catalog.ToList();
        config.CustomRunnerProfiles ??= [];
        // Migration is idempotent and keeps legacy IDs, so favorites, trust and launch-option keys remain valid.
        foreach (var legacy in baseline.Where(x => x.IsCustom))
        {
            var url = legacy.Id switch { "custom2" => config.CustomRunner2GitUrl, "custom3" => config.CustomRunner3GitUrl, _ => config.CustomRunnerGitUrl };
            var named = config.CustomRunnerNames.TryGetValue(legacy.Id, out var name) && !string.IsNullOrWhiteSpace(name);
            if (config.RemovedRunnerIds.Contains(legacy.Id) || config.CustomRunnerProfiles.Any(x => x?.Id == legacy.Id) || string.IsNullOrWhiteSpace(url) && !named) continue;
            var migrated = Clone(legacy);
            migrated.GitUrl = url ?? "";
            if (named) migrated.Name = name!;
            config.CustomRunnerProfiles.Add(migrated);
        }
        var result = baseline.Where(x => !x.IsCustom).ToList();
        var ids = new HashSet<string>(result.Select(x => x.Id), StringComparer.OrdinalIgnoreCase);
        foreach (var profile in config.CustomRunnerProfiles)
        {
            if (profile == null || !ValidId(profile.Id) || !profile.IsCustom || !ids.Add(profile.Id))
            { report?.Invoke("A custom runner has an invalid or duplicate ID. Its saved record was preserved but is unavailable until corrected."); continue; }
            if (ExecutableProblem(profile.Exe) is { } error)
            { report?.Invoke($"{profile.Name}: {error} Its saved record was preserved."); continue; }
            profile.Name ??= profile.Id;
            profile.GitUrl ??= "";
            profile.Dependencies ??= [];
            profile.BuildCommands ??= [];
            profile.Recommended ??= new();
            result.Add(profile);
        }
        return result;
    }

    public static List<RunnerProfile> LibraryProfiles(IEnumerable<RunnerProfile> managed, IEnumerable<LocalLoader> local) =>
        managed.Where(x => x.Id != "nvidia").Concat(local.Select(loader => new RunnerProfile
        {
            Id = "local-" + loader.Id, Name = loader.Name, Notes = LoaderFileName(loader.FilePath), LocalLoader = loader,
            HealthState = RunnerHealthState.Unknown
        })).ToList();

    private static string LoaderFileName(string path)
    { try { return Path.GetFileName(path); } catch (ArgumentException) { return "Invalid loader path"; } }

    public static RunnerProfile CreateCustom(RunnerProfile template, string name, string url)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new InvalidDataException("Enter a runner name.");
        if (RunnerService.ProblemWithGitUrl(url) is { } problem) throw new InvalidDataException(problem);
        var profile = Clone(template);
        profile.Id = "custom-" + Guid.NewGuid().ToString("N");
        profile.Name = name.Trim(); profile.GitUrl = url.Trim(); profile.Notes = "Custom repository";
        return profile;
    }

    public static string? ExecutableProblem(string? path)
    {
        if (string.IsNullOrWhiteSpace(path) || Path.IsPathRooted(path) || path.Contains(':') || path.Any(char.IsControl) ||
            path.Replace('\\', '/').Split('/').Any(x => x is "." or ".." or "") || !path.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
            return "The built executable must be a relative .exe path inside the source folder.";
        return null;
    }
}
