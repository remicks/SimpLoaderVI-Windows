// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Text.Json;
using SimpLoaderVI.Models;

namespace SimpLoaderVI.Services;

public static class Paths
{
    public static readonly string Root = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), ProductInfo.Name);

    public static string ConfigFile => Path.Combine(Root, "config.json");
}

public sealed class ConfigService
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };
    private readonly string _file;
    private bool _saveBlocked;

    public ConfigService() : this(Paths.ConfigFile) { }

    /// <summary>For checks: a settings file somewhere other than the real one.</summary>
    public ConfigService(string file) => _file = Path.GetFullPath(file);

    /// <summary>What went wrong reading the settings, or null. Shown once at startup.</summary>
    public string? LoadProblem { get; private set; }
    public bool CanSave => !_saveBlocked;

    /// <summary>
    /// Reads the settings. Nothing here throws: a damaged file is copied aside (config.json.damaged-...) and the defaults
    /// are used; a file that cannot be read at all is left alone and is not overwritten during this session.
    /// Missing (null) values from a hand-edited file get their defaults.
    /// </summary>
    public AppConfig Load()
    {
        LoadProblem = null;
        _saveBlocked = false;
        if (SettingsTransaction.Recover(Path.GetDirectoryName(_file)!) is { } recoveryProblem)
        {
            _saveBlocked = true;
            LoadProblem = recoveryProblem;
        }
        if (!File.Exists(_file)) return new AppConfig();
        string text;
        try { text = File.ReadAllText(_file); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _saveBlocked = true;
            LoadProblem = $"The settings file {_file} could not be read ({ex.Message}). Default settings are used and will not be saved over it this session.";
            return new AppConfig();
        }
        try
        {
            return Normalize(JsonSerializer.Deserialize<AppConfig>(text) ?? new AppConfig());
        }
        catch (JsonException ex)
        {
            var aside = _file + ".damaged-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
            try
            {
                File.Copy(_file, aside, overwrite: false);
                LoadProblem = $"The settings file was damaged ({ex.Message}); it was kept as {aside} and the defaults are used.";
            }
            catch (Exception copyError) when (copyError is IOException or UnauthorizedAccessException)
            {
                _saveBlocked = true;
                LoadProblem = $"The settings file is damaged and could not be copied aside ({copyError.Message}). Default settings are used and will not be saved over it this session.";
            }
            return new AppConfig();
        }
    }

    /// <summary>Gives every null value from the file its default, and drops null entries, so no page has to expect them.</summary>
    public static AppConfig Normalize(AppConfig config)
    {
        var defaults = new AppConfig();
        foreach (var property in typeof(AppConfig).GetProperties().Where(p => p.CanRead && p.CanWrite))
        {
            var value = property.GetValue(config);
            if (value == null) { property.SetValue(config, property.GetValue(defaults)); continue; }
            if (value is System.Collections.IDictionary map)
                foreach (var key in map.Keys.Cast<object>().Where(k => map[k] == null).ToList()) map.Remove(key);
        }
        config.LocalLoaders.RemoveAll(l => l == null);
        config.BackupKeepCount = Math.Clamp(config.BackupKeepCount, 1, 100);
        config.BackupBudgetMiB = Math.Clamp(config.BackupBudgetMiB, 0, 1048576);
        foreach (var loader in config.LocalLoaders)
        {
            if (string.IsNullOrWhiteSpace(loader.Id)) loader.Id = Guid.NewGuid().ToString("N");
            loader.Name ??= "";
            loader.FilePath ??= "";
            loader.WorkingDirectory ??= "";
            loader.Arguments ??= new();
            loader.Arguments.RemoveAll(a => a == null);
        }
        return config;
    }

    /// <summary>Why the last save failed, or null when it worked.</summary>
    public string? LastSaveError { get; private set; }
    public event Action<string?>? SaveCompleted;

    /// <summary>
    /// Writes settings atomically. If a file is held open, the previous file stays and LastSaveError explains why.
    /// The caller can retry without blocking the dispatcher with sleeps. IO/access failures return false,
    /// so a settings change can not close the app.
    /// </summary>
    public bool Save(AppConfig config)
    {
        using var lease = SettingsTransaction.TryEnter(Path.GetDirectoryName(_file)!);
        if (lease == null)
        {
            LastSaveError = "Settings are being changed by another window. Try saving again.";
            SaveCompleted?.Invoke(LastSaveError);
            return false;
        }
        var root = Path.GetDirectoryName(_file)!;
        if (SettingsTransaction.HasPending(root) && SettingsTransaction.Recover(root) is { } recoveryError)
        {
            LastSaveError = recoveryError; _saveBlocked = true;
            SaveCompleted?.Invoke(LastSaveError); return false;
        }
        if (_saveBlocked)
        {
            LastSaveError = LoadProblem ?? "Settings are read-only until the app restarts.";
            SaveCompleted?.Invoke(LastSaveError);
            return false;
        }
        var temporary = _file + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_file)!);
            using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                JsonSerializer.Serialize(stream, config, Options);
                stream.Flush(flushToDisk: true);   // a power cut must not leave an empty settings file
            }
            File.Move(temporary, _file, overwrite: true);
            LastSaveError = null;
            SaveCompleted?.Invoke(null);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Do not sleep on the WPF dispatcher. The editor keeps its changes and can retry.
            LastSaveError = ex.Message;
            SaveCompleted?.Invoke(LastSaveError);
            return false;
        }
        finally
        {
            try { if (File.Exists(temporary)) File.Delete(temporary); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }
    }

    public static List<RunnerProfile> LoadProfiles()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Data", "runners.json");
        return JsonSerializer.Deserialize<List<RunnerProfile>>(File.ReadAllText(path)) ?? new();
    }
}
