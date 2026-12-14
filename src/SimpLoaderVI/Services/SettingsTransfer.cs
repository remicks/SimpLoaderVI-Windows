// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using SimpLoaderVI.Models;

namespace SimpLoaderVI.Services;

/// <summary>
/// Settings > Export settings / Import settings: one zip with the app's settings, the per-runner launch options and the
/// local loaders, for a new PC or to share a setup. No saves, mods, logs, downloads or install state are in it. Folders
/// that do not exist on the importing PC are not taken over, so the ones set there stay.
/// </summary>
public static class SettingsTransfer
{
    public const string ManifestName = "simploadervi-settings.json";
    public const string ConfigName = "config.json";
    public const string LaunchOptionsName = "launch-options.json";
    public const int Format = 2;
    public sealed record ExportOptions(bool IncludePaths = false, bool IncludeLoaders = false, bool IncludeLaunchOptions = false, bool IncludeGameLibrary = false);
    private const long MaxEntryBytes = 4L << 20;
    private const int MaxEntries = 16;

    /// <summary>
    /// What belongs to this PC or to what is installed on it, so it is neither exported nor imported: window placement,
    /// installed versions and tags, remembered downloads, save titles (they differ per PC) and the update check time.
    /// </summary>
    public static readonly IReadOnlySet<string> MachineOnly = new HashSet<string>(StringComparer.Ordinal)
    {
        nameof(AppConfig.RecordRunnerSessions), nameof(AppConfig.RunnerDisplayPreferences),
        nameof(AppConfig.NamedModSets), nameof(AppConfig.LibrarySearch), nameof(AppConfig.LibrarySelectedKey),
        nameof(AppConfig.WindowLeft), nameof(AppConfig.WindowTop), nameof(AppConfig.WindowWidth), nameof(AppConfig.WindowHeight),
        nameof(AppConfig.WindowMaximized), nameof(AppConfig.LastLauncherUpdateCheck),
        nameof(AppConfig.ActivityWindowLeft), nameof(AppConfig.ActivityWindowTop), nameof(AppConfig.ActivityWindowWidth), nameof(AppConfig.ActivityWindowHeight),
        nameof(AppConfig.NvidiaTag), nameof(AppConfig.ReVIctoryTag),
        nameof(AppConfig.InstalledVersions), nameof(AppConfig.WorldSmithInstalled),
        nameof(AppConfig.PinnedRunnerVersions), nameof(AppConfig.RemovedRunnerIds), nameof(AppConfig.AutoSaveInstalled), nameof(AppConfig.KnownDownloads), nameof(AppConfig.ConfirmedDownloads), nameof(AppConfig.SaveTitle), nameof(AppConfig.TrustedSources)
    };

    /// <summary>Settings that are a folder or file on disk: imported only when that folder or file exists on this PC.</summary>
    public static readonly IReadOnlySet<string> PathSettings = new HashSet<string>(StringComparer.Ordinal)
    {
        nameof(AppConfig.NvidiaFolder), nameof(AppConfig.ReVIctoryFolder), nameof(AppConfig.ReVIctoryGameExe),
        nameof(AppConfig.GameFolder), nameof(AppConfig.GameExe), nameof(AppConfig.CustomRunnersDir), nameof(AppConfig.CustomCacheDir)
    };

    private static IEnumerable<System.Reflection.PropertyInfo> Settings =>
        typeof(AppConfig).GetProperties().Where(p => p.CanRead && p.CanWrite && !MachineOnly.Contains(p.Name));

    private static AppConfig Clone(AppConfig config) =>
        ConfigService.Normalize(JsonSerializer.Deserialize<AppConfig>(JsonSerializer.Serialize(config)) ?? new AppConfig());

    /// <summary>Writes the export zip (to a temporary name first). <paramref name="launchOptionsFile"/> may be missing.</summary>
    public static void Export(AppConfig config, string launchOptionsFile, string zipPath, ExportOptions? selection = null, string? libraryFile = null)
    {
        selection ??= new ExportOptions(true, true, true); // compatibility for existing service callers
        var copy = Clone(config);
        copy.CustomRunnerProfiles = copy.CustomRunnerProfiles.Where(p => p != null).ToList();   // an empty entry is skipped, not a crash
        copy.LocalLoaders = copy.LocalLoaders.Where(l => l != null).ToList();
        foreach (var profile in copy.CustomRunnerProfiles) profile.NativeLaunch = null; // Machine-local runtime paths/configuration never transfer.
        var defaults = new AppConfig();
        foreach (var p in typeof(AppConfig).GetProperties().Where(p => p.CanRead && p.CanWrite && MachineOnly.Contains(p.Name)))
            p.SetValue(copy, p.GetValue(defaults));
        var privateSetup = new HashSet<string> { nameof(AppConfig.CustomRunnerGitUrl), nameof(AppConfig.CustomRunner2GitUrl), nameof(AppConfig.CustomRunner3GitUrl), nameof(AppConfig.CustomRunnerNames), nameof(AppConfig.CustomRunnerProfiles), nameof(AppConfig.RunnerDataLocations) };
        var included = Settings.Where(p => selection.IncludePaths || !PathSettings.Contains(p.Name) && !privateSetup.Contains(p.Name))
            .Where(p => selection.IncludeLoaders || p.Name != nameof(AppConfig.LocalLoaders)).Select(p => p.Name).ToList();
        if (!selection.IncludeLoaders) copy.RunnerDataLocations = copy.RunnerDataLocations.Where(x => !x.Key.StartsWith("loader:", StringComparison.Ordinal)).ToDictionary(x => x.Key, x => x.Value);
        foreach (var p in Settings.Where(p => !included.Contains(p.Name))) p.SetValue(copy, p.GetValue(defaults));

        var temp = zipPath + "." + Guid.NewGuid().ToString("N")[..8] + ".tmp";
        try
        {
            using (var zip = ZipFile.Open(temp, ZipArchiveMode.Create))
            {
                Write(zip, ManifestName, JsonSerializer.Serialize(new Manifest
                {
                    Product = ProductInfo.Name, Format = Format, Version = LauncherUpdateService.CurrentVersionString, Created = DateTimeOffset.Now, IncludedProperties = included
                }, new JsonSerializerOptions { WriteIndented = true }));
                if (selection.IncludeGameLibrary && File.Exists(libraryFile ?? GameLibraryStore.FilePath))
                    Write(zip, "game-library.json", GameLibraryStore.Serialize(GameLibraryStore.Parse(GameLibraryStore.ReadBounded(libraryFile ?? GameLibraryStore.FilePath))));
                Write(zip, ConfigName, JsonSerializer.Serialize(copy, new JsonSerializerOptions { WriteIndented = true }));
                if (selection.IncludeLaunchOptions && File.Exists(launchOptionsFile))
                {
                    var text = File.ReadAllText(launchOptionsFile);
                    using (JsonDocument.Parse(text)) { }   // a damaged file is not exported
                    Write(zip, LaunchOptionsName, text);
                }
            }
            File.Move(temp, zipPath, overwrite: true);
        }
        finally
        {
            try { if (File.Exists(temp)) File.Delete(temp); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }
    }

    private static void Write(ZipArchive zip, string name, string text)
    {
        using var stream = zip.CreateEntry(name, CompressionLevel.Optimal).Open();
        stream.Write(Encoding.UTF8.GetBytes(text));
    }

    /// <summary>What an import would change: the merged settings, the launch options file's text, and what was left out.</summary>
    public sealed record ImportResult(AppConfig Config, string? LaunchOptionsJson, int Loaders, List<string> SkippedPaths, int LoadersWithMissingFiles, string Version, string? GameLibraryJson = null, List<string>? LoaderChanges = null);

    // Programs that run whatever their arguments say: an imported local loader never points at one of them.
    private static readonly HashSet<string> Interpreters = new(StringComparer.OrdinalIgnoreCase)
        { "cmd.exe", "powershell.exe", "pwsh.exe", "wscript.exe", "cscript.exe", "mshta.exe", "rundll32.exe", "regsvr32.exe", "msiexec.exe", "conhost.exe", "bash.exe", "wsl.exe", "python.exe", "pythonw.exe", "node.exe" };

    /// <summary>
    /// Reads an export and merges it into a copy of <paramref name="current"/> (which is not changed): every exported
    /// setting is taken, except folders that do not exist here; local loaders with the same id are replaced and new ones
    /// added. Throws <see cref="InvalidDataException"/> for a file that is not a SimpLoaderVI settings export.
    /// </summary>
    public static ImportResult Import(string zipPath, AppConfig current)
    {
        string manifestText, configText;
        string? launchText = null;
        string? libraryText = null;
        try
        {
            using var zip = ZipFile.OpenRead(zipPath);
            if (zip.Entries.Count > MaxEntries) throw new InvalidDataException("This is not a SimpLoaderVI settings file.");
            manifestText = ReadEntry(zip, ManifestName) ?? throw new InvalidDataException("This is not a SimpLoaderVI settings file.");
            configText = ReadEntry(zip, ConfigName) ?? throw new InvalidDataException("The settings file has no settings in it.");
            launchText = ReadEntry(zip, LaunchOptionsName);
            libraryText = ReadEntry(zip, "game-library.json");
            if (libraryText != null) libraryText = GameLibraryStore.Serialize(GameLibraryStore.Parse(libraryText));
        }
        catch (InvalidDataException) { throw; }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            throw new InvalidDataException("This is not a SimpLoaderVI settings file: " + ex.Message);
        }

        Manifest manifest;
        AppConfig imported;
        try
        {
            manifest = JsonSerializer.Deserialize<Manifest>(manifestText) ?? throw new InvalidDataException("This is not a SimpLoaderVI settings file.");
            if (manifest.Product != ProductInfo.Name) throw new InvalidDataException("This is not a SimpLoaderVI settings file.");
            if (manifest.Format > Format) throw new InvalidDataException("This settings file was made by a newer SimpLoaderVI (" + manifest.Version + "). Update first.");
            if (manifest.Format < 1 || manifest.Format >= 2 && (manifest.IncludedProperties == null || manifest.IncludedProperties.Count > 256))
                throw new InvalidDataException("The settings export description is invalid.");
            imported = ConfigService.Normalize(JsonSerializer.Deserialize<AppConfig>(configText) ?? throw new InvalidDataException("The settings in the file are empty."));
            if (launchText != null) using (JsonDocument.Parse(launchText)) { }
        }
        catch (JsonException ex) { throw new InvalidDataException("The settings file is damaged: " + ex.Message); }

        var merged = Clone(current);
        var skipped = new List<string>();
        foreach (var p in Settings)
        {
            if (p.Name is nameof(AppConfig.LocalLoaders) or nameof(AppConfig.CustomRunnerProfiles) or nameof(AppConfig.RunnerDataLocations)) continue;
            if (manifest.IncludedProperties != null && !manifest.IncludedProperties.Contains(p.Name)) continue;
            var value = p.GetValue(imported);
            if (PathSettings.Contains(p.Name))
            {
                var path = value as string ?? "";
                if (path.Length == 0) continue;   // not set there: what is set here stays
                if (!File.Exists(path) && !Directory.Exists(path)) { skipped.Add(path); continue; }
            }
            if (p.Name == nameof(AppConfig.RunnerIcons))
            {
                foreach (var icon in imported.RunnerIcons) merged.RunnerIcons[icon.Key] = icon.Value;
                continue;
            }
            p.SetValue(merged, value);
        }
        var loaders = manifest.IncludedProperties == null || manifest.IncludedProperties.Contains(nameof(AppConfig.LocalLoaders)) ? imported.LocalLoaders : [];
        var loaderChanges = new List<string>();
        foreach (var loader in loaders)
        {
            if (loader == null) continue;
            if (loader.LarpRuntime && new[] { loader.DataDirectory, loader.CacheDirectory }.Any(x => SafeStorage.ProblemWithRegisteredDataFolder(x) != null))
            { skipped.Add("Invalid native runtime data folders: " + loader.Name); continue; }
            if (Interpreters.Contains(Path.GetFileName(loader.FilePath ?? "")))
            { skipped.Add("Not imported: local loader " + loader.Name + " starts " + Path.GetFileName(loader.FilePath) + ", which runs whatever it is given."); continue; }
            var at = merged.LocalLoaders.FindIndex(l => string.Equals(l.Id, loader.Id, StringComparison.OrdinalIgnoreCase));
            var described = loader.Name + ": " + loader.FilePath + (loader.Arguments is { Count: > 0 } ? " " + string.Join(" ", loader.Arguments) : "");
            if (at >= 0)
            {
                var mine = merged.LocalLoaders[at];
                // A working loader keeps running what it runs now: an import may rename or restyle it, not point it
                // elsewhere. One whose program is missing here may be repaired by the import.
                var works = !string.IsNullOrWhiteSpace(mine.FilePath) && File.Exists(mine.FilePath);
                if (works && !string.Equals(mine.FilePath, loader.FilePath, StringComparison.OrdinalIgnoreCase) || !string.Equals(mine.WorkingDirectory, loader.WorkingDirectory, StringComparison.OrdinalIgnoreCase)
                    || !(mine.Arguments ?? []).SequenceEqual(loader.Arguments ?? []))
                { skipped.Add("Kept your local loader " + mine.Name + ": the file would run " + described); continue; }
                merged.LocalLoaders[at] = loader;
                loaderChanges.Add("Updated " + described);
            }
            else { merged.LocalLoaders.Add(loader); loaderChanges.Add("Added " + described); }
        }
        if (manifest.IncludedProperties?.Contains(nameof(AppConfig.CustomRunnerProfiles)) == true)
        {
            foreach (var profile in imported.CustomRunnerProfiles.Where(x => x != null))
            {
                if (!RunnerRegistry.ValidId(profile.Id) || !profile.IsCustom || RunnerRegistry.ExecutableProblem(profile.Exe) != null || RunnerService.ProblemWithGitUrl(profile.GitUrl) != null || RunnerService.ProblemWithBranch(profile.Branch) != null)
                { skipped.Add("Invalid custom repository: " + profile.Id); continue; }
                var at = merged.CustomRunnerProfiles.FindIndex(x => x?.Id == profile.Id);
                var old = at >= 0 ? merged.CustomRunnerProfiles[at] : null;
                foreach (var replaced in RunnerRegistry.SanitizeImported(profile, old))
                    skipped.Add("Not taken for " + profile.Id + " (not a known safe form): " + replaced);
                profile.NativeLaunch = old != null && old.IsNativeRepository && profile.IsNativeRepository && RunnerService.NormalizeGitUrl(old.GitUrl) == RunnerService.NormalizeGitUrl(profile.GitUrl) ? old.NativeLaunch : null;
                if (old == null || RunnerService.NormalizeGitUrl(old.GitUrl) != RunnerService.NormalizeGitUrl(profile.GitUrl) || old.Exe != profile.Exe || old.RepositoryKind != profile.RepositoryKind || old.LaunchArgs != profile.LaunchArgs
                    || !(old.BuildCommands ?? []).SequenceEqual(profile.BuildCommands ?? []))
                    merged.TrustedSources.RemoveAll(t => t.StartsWith(profile.Id + "|", StringComparison.OrdinalIgnoreCase));
                if (at < 0) merged.CustomRunnerProfiles.Add(profile); else merged.CustomRunnerProfiles[at] = profile;
                merged.RemovedRunnerIds.Remove(profile.Id);
            }
        }
        if (manifest.IncludedProperties?.Contains(nameof(AppConfig.RunnerDataLocations)) == true)
        {
            foreach (var (key, data) in imported.RunnerDataLocations.Where(x => x.Value != null))
            {
                var copy = new RunnerDataPaths { Saves = data.Saves ?? "", Mods = data.Mods ?? "" };
                if (new[] { copy.Saves, copy.Mods }.Where(x => x.Length > 0).Any(x => !Directory.Exists(x) || SafeStorage.ProblemWithRegisteredDataFolder(x) != null))
                { skipped.Add("Unavailable runner data folders: " + key); continue; }
                var proposed = merged.RunnerDataLocations.Where(x => x.Key != key).Select(x => x.Value).Append(copy);
                if (SafeStorage.ProblemWithRunnerDataLocations(proposed) != null)
                { skipped.Add("Overlapping saves/mods/disabled-mod folders: " + key); continue; }
                merged.RunnerDataLocations[key] = copy;
            }
        }
        var missing = loaders.Count(l => !File.Exists(l.FilePath));
        return new ImportResult(merged, launchText, loaderChanges.Count, skipped, missing, manifest.Version ?? "", libraryText, loaderChanges);
    }

    private static string? ReadEntry(ZipArchive zip, string name)
    {
        var entry = zip.GetEntry(name);
        if (entry == null) return null;
        if (entry.Length > MaxEntryBytes) throw new InvalidDataException("The settings file is too large.");
        using var stream = entry.Open();
        using var reader = new StreamReader(stream, Encoding.UTF8);
        var text = reader.ReadToEnd();
        if (text.Length > MaxEntryBytes) throw new InvalidDataException("The settings file is too large.");
        return text;
    }

    /// <summary>Copies every setting (not the machine-only ones) from <paramref name="from"/> into the live <paramref name="to"/>.</summary>
    public static void CopyInto(AppConfig from, AppConfig to)
    {
        foreach (var p in Settings) p.SetValue(to, p.GetValue(from));
    }

    private sealed class Manifest
    {
        public string? Product { get; set; }
        public int Format { get; set; }
        public string? Version { get; set; }
        public DateTimeOffset Created { get; set; }
        public List<string>? IncludedProperties { get; set; }
    }
}
