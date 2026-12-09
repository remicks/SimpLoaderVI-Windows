// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Text.Json;
using SimpLoaderVI.Models;
namespace SimpLoaderVI.Services;

/// <summary>Versioned personal game setups, separate from config for older-version compatibility.</summary>
public sealed class GameLibraryStore
{
    public static string FilePath => Path.Combine(Paths.Root, "game-library.json");
    public GameLibrary Data { get; private set; } = new();
    /// <summary>Why the file could not be read; saving is then refused so the original is never overwritten.</summary>
    public string? Problem { get; private set; }
    /// <summary>Why the last save failed. It does not stop the next save, which tries again.</summary>
    public string? LastSaveError { get; private set; }
    private readonly string _path;
    public GameLibraryStore(string? path = null)
    {
        _path = path ?? FilePath;
        try { if (File.Exists(_path)) { if (SafeStorage.HasReparsePoint(_path)) throw new IOException("Linked game library refused."); Data = Parse(ReadBounded(_path)); } }
        catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException or JsonException) { Problem = ex.Message; }
    }
    public static string ReadBounded(string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        if (stream.Length > 4 * 1024 * 1024) throw new InvalidDataException("Game library exceeds 4 MiB.");
        using var reader = new StreamReader(stream);
        var chars = new char[4 * 1024 * 1024 + 1]; var count = reader.ReadBlock(chars, 0, chars.Length);
        if (count == chars.Length) throw new InvalidDataException("Game library exceeds the limit.");
        return new string(chars, 0, count);
    }
    public static GameLibrary Parse(string text)
    {
        if (text.Length > 4 * 1024 * 1024) throw new InvalidDataException("Game library is too large.");
        var data = JsonSerializer.Deserialize<GameLibrary>(text) ?? throw new InvalidDataException("Game library is empty.");
        if (data.Format is not (1 or 2) || data.Profiles == null || data.Favorites == null || data.Profiles.Count > 50 || data.Favorites.Count > 24)
            throw new InvalidDataException("Unsupported game library format or entry count. Original file kept.");
        if (data.Profiles.Any(p => p == null || !Guid.TryParseExact(p.Id, "N", out _) || string.IsNullOrWhiteSpace(p.Name) || p.Name.Length > 80 || p.Name.Any(char.IsControl)
            || string.IsNullOrWhiteSpace(p.RunnerId) || p.RunnerId.Length > 128 || p.GameFolder == null || p.GameExe == null || p.SaveTitles == null || p.Options == null || p.GameFolder.Length > 32767 || p.GameExe.Length > 32767 || p.GameFolder.Contains('\0') || p.GameExe.Contains('\0'))
            || data.Profiles.Select(p => p.Id).Distinct(StringComparer.OrdinalIgnoreCase).Count() != data.Profiles.Count
            || data.Favorites.Any(f => f == null || f.Length > 200 || f.Any(char.IsControl) || !(f.StartsWith("runner:") || f.StartsWith("loader:")))
            || data.Favorites.Distinct(StringComparer.OrdinalIgnoreCase).Count() != data.Favorites.Count)
            throw new InvalidDataException("Invalid game library entries. Original file kept.");
        foreach (var p in data.Profiles)
        {
            if (p.Standalone != null)
            {
                StandaloneSetups.Validate(p.Standalone);
                if (p.RunnerId != "standalone:" + p.Standalone.Runner || p.Options.ExtraArgs.Length != 0 || p.Options.Env.Count != 0 || p.Options.Presets.Count != 0 || p.GameFolder.Length != 0 || p.GameExe.Length != 0 || p.SaveTitles.Count != 0) throw new InvalidDataException("Invalid standalone profile identity or hidden launch options.");
            }
            if (p.SaveTitles.Count > 100 || p.SaveTitles.Any(t => t.Value == null || t.Key.Length > 128 || t.Value.Length > 128 || t.Value is "." or ".." || t.Value.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0))
                throw new InvalidDataException("Invalid saved title choice.");
            if (p.Options.Env.Count > 256 || p.Options.Env.Any(e => e.Value == null || !LaunchOptionsService.IsValidName(e.Key) || LaunchOptionsService.CheckValue(e.Value) != null)
                || LaunchOptionsService.CheckArgs(p.Options.ExtraArgs) != null) throw new InvalidDataException("Invalid profile launch options.");
            // Profiles capture active options; runner preset definitions stay in launch-options.json.
            p.Options.Presets.Clear();
        }
        data.Format = 2;
        return data;
    }
    public static string Serialize(GameLibrary data) { var normalized = Parse(JsonSerializer.Serialize(data)); return JsonSerializer.Serialize(normalized, new JsonSerializerOptions { WriteIndented = true }); }
    public GameLibrary Copy() => Parse(Serialize(Data));
    public bool Save(GameLibrary data)
    {
        if (Problem != null) return false;
        try
        {
            var json = Serialize(data); var root = Path.GetDirectoryName(Path.GetFullPath(_path))!;
            using var lease = SettingsTransaction.TryEnter(root);
            if (lease == null) throw new IOException("Settings are busy.");
            if (SettingsTransaction.Recover(root) is { } problem) throw new IOException(problem);
            Directory.CreateDirectory(root);
            if (SafeStorage.HasReparsePoint(root) || SafeStorage.HasReparsePoint(_path) || SafeStorage.HasReparsePoint(_path + ".previous")) throw new IOException("Linked game library refused.");
            if (File.Exists(_path)) { _ = Parse(ReadBounded(_path)); SettingsTransaction.AtomicWrite(_path + ".previous", File.ReadAllBytes(_path)); }
            SettingsTransaction.AtomicWrite(_path, System.Text.Encoding.UTF8.GetBytes(json)); Data = Parse(json); LastSaveError = null; return true;
        }
        catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException or JsonException) { LastSaveError = ex.Message; return false; }
    }
    public static GameLibrary Merge(GameLibrary current, GameLibrary incoming)
    {
        var copy = Parse(Serialize(current));
        foreach (var p in incoming.Profiles) { var i = copy.Profiles.FindIndex(x => x.Id == p.Id); if (i < 0) copy.Profiles.Add(p); else copy.Profiles[i] = p; }
        foreach (var f in incoming.Favorites) if (!copy.Favorites.Contains(f)) copy.Favorites.Add(f);
        return Parse(Serialize(copy));
    }
    public static string? ApplyProblem(GameSetup p, IEnumerable<string> runnerIds)
    {
        if (p.Standalone != null) return "Standalone setups apply settings only and cannot use the generic launch path.";
        if (!runnerIds.Contains(p.RunnerId)) return "This runner is unavailable. Choose another profile or recreate it.";
        if (!Path.IsPathFullyQualified(p.GameFolder) || !Directory.Exists(p.GameFolder) || !Path.IsPathFullyQualified(p.GameExe) || !File.Exists(p.GameExe))
            return "The saved game folder or executable is missing. Set valid paths and save a new profile.";
        return null;
    }
}
