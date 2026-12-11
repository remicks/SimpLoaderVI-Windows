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

    // ---- What a custom repository may run ----
    // Build commands run through cmd and dependencies through winget, so only these known sets are ever taken from a
    // settings file. The repository editor itself only writes these.
    private static readonly string[] VictoryBuild = ["cargo build --release --locked -p victory"];
    private static readonly string[] LarpBuild = ["cargo build --release --locked -p larp"];
    private static readonly string[] CustomBuild = ["rustup toolchain install stable-x86_64-pc-windows-msvc --profile minimal", "cargo +stable-x86_64-pc-windows-msvc build --release --workspace"];
    private static readonly Dependency[] KnownDependencies =
    [
        new() { Name = "Git", WingetId = "Git.Git", Check = "command:git" },
        new() { Name = "Visual Studio Build Tools (C++)", WingetId = "Microsoft.VisualStudio.2022.BuildTools", Check = "vsbuildtools",
                WingetOverride = "--wait --passive --norestart --add Microsoft.VisualStudio.Workload.VCTools --includeRecommended" },
        new() { Name = "Rust (rustup)", WingetId = "Rustlang.Rustup", Check = "command:rustup" },
    ];

    /// <summary>The build commands the repository editor writes for a repository type.</summary>
    public static List<string> BuildCommandsFor(string? kind) => kind switch { "larp" => [.. LarpBuild], "victory" => [.. VictoryBuild], _ => [.. CustomBuild] };

    public static bool IsKnownBuild(IEnumerable<string>? commands) =>
        commands != null && new[] { VictoryBuild, LarpBuild, CustomBuild }.Any(known => known.SequenceEqual(commands));

    /// <summary>Only the known dependencies, exactly as shipped (a changed winget id, check or override is dropped).</summary>
    public static List<Dependency> KnownOnly(IEnumerable<Dependency?>? dependencies) =>
        (dependencies ?? []).Where(d => d != null && KnownDependencies.Any(k => k.WingetId == d.WingetId && k.Check == d.Check && k.WingetOverride == d.WingetOverride))
            .Select(d => KnownDependencies.First(k => k.WingetId == d!.WingetId))
            .Select(k => new Dependency { Name = k.Name, WingetId = k.WingetId, Check = k.Check, WingetOverride = k.WingetOverride })
            .DistinctBy(d => d.WingetId).ToList();

    /// <summary>
    /// A custom repository from a settings file: what runs on this PC (build commands, dependencies, launch arguments,
    /// recommended presets) is taken only when it is one of the known safe forms; otherwise the existing entry's own
    /// (<paramref name="existing"/>) or the editor's defaults are used. Returns what was replaced, for the import summary.
    /// </summary>
    public static List<string> SanitizeImported(RunnerProfile profile, RunnerProfile? existing)
    {
        var changed = new List<string>();
        if (!IsKnownBuild(profile.BuildCommands))
        {
            profile.BuildCommands = existing != null && IsKnownBuild(existing.BuildCommands) ? [.. existing.BuildCommands] : BuildCommandsFor(profile.RepositoryKind);
            changed.Add("build commands");
        }
        var dependencies = KnownOnly(profile.Dependencies);
        if (dependencies.Count != (profile.Dependencies?.Count ?? 0)) changed.Add("dependencies");
        profile.Dependencies = dependencies.Count > 0 ? dependencies : KnownOnly(existing?.Dependencies);
        if (LaunchOptionsService.CheckArgs(profile.LaunchArgs) != null)
        {
            profile.LaunchArgs = existing != null && LaunchOptionsService.CheckArgs(existing.LaunchArgs) == null ? existing.LaunchArgs : "";
            changed.Add("launch arguments");
        }
        foreach (var (key, preset) in (profile.Recommended ?? []).ToList())
        {
            if (preset == null || LaunchOptionsService.CheckArgs(preset.Args) != null || (preset.Env ?? []).Any(e => e == null || LaunchOptionsService.BlockedName(e.Name) != null))
            { profile.Recommended!.Remove(key); changed.Add("recommended preset " + key); }
        }
        return changed;
    }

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
            if (RunnerService.ProblemWithBranch(profile.Branch) is { } branchError)
            { report?.Invoke($"{profile.Name}: {branchError} Its saved record was preserved."); continue; }
            if (profile.Channel != null && profile.Channel != RunnerProfile.TagsChannel) profile.Channel = null;   // unknown: the latest commit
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
