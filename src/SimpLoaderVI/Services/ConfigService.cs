// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Text.Json;
using SimpLoaderVI.Models;

namespace SimpLoaderVI.Services;

public static class Paths
{
    // Release builds have no review-root override. Debug UI review uses only a validated disposable temp tree.
#if DEBUG
    private static readonly string? ReviewRoot = ReadReviewRoot();
    private static string? ReadReviewRoot()
    {
        var marker = Path.Combine(AppContext.BaseDirectory, ".simploader-review");
        if (!File.Exists(marker)) return null;
        var root = Path.GetFullPath(File.ReadAllText(marker).Trim());
        if (!(string.Equals(Path.GetDirectoryName(root), Path.TrimEndingDirectorySeparator(Path.GetTempPath()), StringComparison.OrdinalIgnoreCase) || string.Equals(Path.GetDirectoryName(root), @"C:\workspace", StringComparison.OrdinalIgnoreCase)) ||
            !System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileName(root), @"^SimpLoaderVI-review-[a-f0-9]{32}$") || SafeStorage.HasReparsePoint(root)) throw new InvalidDataException("Invalid isolated review root.");
        return root;
    }
#else
    private const string? ReviewRoot = null;
#endif
    public static bool IsReview => ReviewRoot != null;
    public static string LocalData => ReviewRoot == null ? Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) : Path.Combine(ReviewRoot, "local-data");
    public static string Root => ReviewRoot == null ? Path.Combine(LocalData, ProductInfo.Name) : Path.Combine(ReviewRoot, "launcher");

    public static string ConfigFile => Path.Combine(Root, "config.json");
}

public sealed class ConfigService
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };
    private readonly string _file;
    private volatile bool _saveBlocked;
    // True when the settings file on disk was read or written by this app without error, so it may become the backup.
    private volatile bool _diskIsGood;

    /// <summary>The settings as they were before the last save; read when the settings file itself can't be.</summary>
    public string BackupFile => _file + ".bak";

    // Writes are numbered when the settings are serialized. Only a newer number may reach the disk, so a queued
    // background write never puts back settings older than a save that already finished.
    private readonly object _writeLock = new();
    private readonly object _queueLock = new();
    private long _sequence;
    private long _written;
    private (long Sequence, byte[] Json)? _pending;
    private bool _workerActive;
    private long _lastQueuedSequence;
    private long _finishedQueuedSequence;
    private readonly Action? _afterWriterIdle;

    public ConfigService() : this(Paths.ConfigFile) { }

    /// <summary>For checks: a settings file somewhere other than the real one.</summary>
    public ConfigService(string file) : this(file, null) { }

    internal ConfigService(string file, Action? afterWriterIdle)
    {
        _file = Path.GetFullPath(file);
        _afterWriterIdle = afterWriterIdle;
    }

    /// <summary>What went wrong reading the settings, or null. Shown once at startup.</summary>
    public string? LoadProblem { get; private set; }
    public bool CanSave => !_saveBlocked;

    /// <summary>
    /// Reads the settings, falling back to a valid backup before using defaults. A damaged file is copied aside;
    /// an unreadable file, or a damaged file that cannot be preserved, is not overwritten during this session.
    /// Missing (null) properties from a hand-edited settings object get their defaults.
    /// </summary>
    public AppConfig Load()
    {
        LoadProblem = null;
        _saveBlocked = false;
        _diskIsGood = false;
        if (SettingsTransaction.Recover(Path.GetDirectoryName(_file)!) is { } recoveryProblem)
        {
            _saveBlocked = true;
            LoadProblem = recoveryProblem;
        }
        string text;
        try { text = File.ReadAllText(_file); }
        catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException)
        {
            if (ReadBackup() is not { } previous) return new AppConfig();
            LoadProblem ??= "The settings file is missing; the settings from before the last save were restored.";
            return previous;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _saveBlocked = true;
            if (ReadBackup() is { } previous)
            {
                LoadProblem = $"The settings file {_file} could not be read ({ex.Message}). The settings from before the last save are used, and nothing is saved over it this session.";
                return previous;
            }
            LoadProblem = $"The settings file {_file} could not be read ({ex.Message}). Default settings are used and will not be saved over it this session.";
            return new AppConfig();
        }
        try
        {
            var config = Normalize(ParseSettings(text));
            _diskIsGood = true;
            return config;
        }
        catch (JsonException ex)
        {
            var previous = ReadBackup();
            var aside = _file + ".damaged-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
            try
            {
                File.Copy(_file, aside, overwrite: false);
                var fallback = previous == null ? "the defaults are used." : "the settings from before the last save were restored.";
                LoadProblem = $"The settings file was damaged ({ex.Message}); it was kept as {aside} and {fallback}";
            }
            catch (Exception copyError) when (copyError is IOException or UnauthorizedAccessException)
            {
                _saveBlocked = true;
                var fallback = previous == null ? "Default settings are used" : "The settings from before the last save are used";
                LoadProblem = $"The settings file is damaged and could not be copied aside ({copyError.Message}). {fallback}, and nothing is saved over it this session.";
            }
            return previous ?? new AppConfig();
        }
    }

    private static AppConfig ParseSettings(string text) =>
        JsonSerializer.Deserialize<AppConfig>(text) ?? throw new JsonException("Expected a settings object, not null.");

    /// <summary>The backup's settings, or null when there is none or it can't be read either.</summary>
    private AppConfig? ReadBackup()
    {
        try
        {
            return Normalize(ParseSettings(File.ReadAllText(BackupFile)));
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException or NotSupportedException)
        {
            return null;
        }
    }

    /// <summary>
    /// Keeps the settings file a save is about to replace as the backup. Only a file this app read or wrote without
    /// error is kept, so a damaged file never replaces a good backup. A failure here never stops the save.
    /// </summary>
    private void KeepBackup()
    {
        if (!_diskIsGood || !File.Exists(_file)) return;
        var temporary = BackupFile + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.Copy(_file, temporary);
            // Validate the actual copy in case the settings file changed since the last successful read or save.
            ParseSettings(File.ReadAllText(temporary));
            File.Move(temporary, BackupFile, overwrite: true);
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException or NotSupportedException) { }
        finally
        {
            try { if (File.Exists(temporary)) File.Delete(temporary); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }
    }

    /// <summary>Gives every null value from the file its default, and drops null entries, so no page has to expect them.</summary>
    public static AppConfig Normalize(AppConfig config)
    {
        config.RunnerDisplayPreferences ??= new();
        var defaults = new AppConfig();
        foreach (var property in typeof(AppConfig).GetProperties().Where(p => p.CanRead && p.CanWrite))
        {
            var value = property.GetValue(config);
            if (value == null) { property.SetValue(config, property.GetValue(defaults)); continue; }
            if (value is System.Collections.IDictionary map)
                foreach (var key in map.Keys.Cast<object>().Where(k => map[k] == null).ToList()) map.Remove(key);
        }
        config.RunnerIcons = config.RunnerIcons.Where(x => x.Key.Length <= 120 && RunnerIcons.Choices.Any(c => c.Id == x.Value)).Take(1000).ToDictionary();
        config.LibrarySearch = config.LibrarySearch[..Math.Min(200, config.LibrarySearch.Length)];
        config.LibraryKind = Math.Clamp(config.LibraryKind, 0, 3);
        config.ExpandedSections = config.ExpandedSections.Where(x => x.Key.Length <= 100).Take(100).ToDictionary();
        config.PageScrollOffsets = config.PageScrollOffsets.Where(x => x.Key.Length <= 100 && double.IsFinite(x.Value) && x.Value >= 0).Take(50).ToDictionary(x => x.Key, x => Math.Min(x.Value, 10000000));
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

    /// <summary>One celebration in 4.2.0, not a migration that rewrites a user's theme on every start.</summary>
    internal bool ApplyKushEditionOnce(AppConfig config)
    {
        lock (_writeLock)
        {
            if (!CanSave || LoadProblem != null) return false; // Do not write over recovery state.
            var root = Path.GetDirectoryName(_file)!;
            var marker = Path.Combine(root, "kush-edition-4.2.0.seen");
            try
            {
                using var lease = SettingsTransaction.TryEnter(root);
                if (lease == null || SettingsTransaction.HasPending(root) || SafeStorage.HasReparsePoint(root) ||
                    SafeStorage.HasReparsePoint(_file) || File.Exists(marker) || Directory.Exists(marker) ||
                    SafeStorage.HasReparsePoint(marker)) return false;
                Directory.CreateDirectory(root);
                // The durable stamp is outside config/import/backup. If the theme save is blocked, keeping the
                // stamp prevents a delayed surprise override on a later restart while leaving the old theme intact.
                SettingsTransaction.AtomicWrite(marker, "SimpLoaderVI v4.2.0 edition seen\n"u8.ToArray(), overwrite: false);
                if (config.AccentName == AppConfig.DefaultAccentName) return true;
                var previous = config.AccentName;
                config.AccentName = AppConfig.DefaultAccentName;
                var saved = false;
                try { return saved = Save(config); }
                finally { if (!saved) config.AccentName = previous; }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException or System.Security.SecurityException)
            { return false; }
        }
    }

    /// <summary>Why the last save failed, or null when it worked.</summary>
    public string? LastSaveError { get => _lastSaveError; private set => _lastSaveError = value; }
    private volatile string? _lastSaveError;
    public event Action<string?>? SaveCompleted;

    /// <summary>
    /// Writes settings atomically and waits for the disk, for saves whose result the caller needs (an editor's Save,
    /// a change it must undo on failure). If a file is held open, the previous file stays and LastSaveError explains why.
    /// IO/access failures return false, so a settings change can not close the app.
    /// </summary>
    public bool Save(AppConfig config) => Write(Interlocked.Increment(ref _sequence), Serialize(config));

    /// <summary>
    /// Saves without making the caller wait for the disk: the settings are copied now, and the file is written on a
    /// background thread. Changes made quickly one after another are written once, newest last. Failures are reported
    /// through <see cref="SaveCompleted"/> like any other save.
    /// </summary>
    public void SaveInBackground(AppConfig config)
    {
        var json = Serialize(config);
        lock (_queueLock)
        {
            _lastQueuedSequence = Interlocked.Increment(ref _sequence);
            _pending = (_lastQueuedSequence, json);
            if (!_workerActive)
            {
                _workerActive = true;
                _ = Task.Run(DrainQueue);
            }
        }
    }

    /// <summary>Waits for the background save generation queued on entry to be saved or superseded durably.</summary>
    public bool Flush(TimeSpan timeout)
    {
        var elapsed = System.Diagnostics.Stopwatch.StartNew();
        lock (_queueLock)
        {
            var requested = _lastQueuedSequence;
            while (_finishedQueuedSequence < requested && Interlocked.Read(ref _written) < requested)
            {
                if (timeout == Timeout.InfiniteTimeSpan)
                {
                    Monitor.Wait(_queueLock);
                    continue;
                }
                var remaining = timeout - elapsed.Elapsed;
                if (remaining <= TimeSpan.Zero) return false;
                Monitor.Wait(_queueLock, remaining);
            }
            return Interlocked.Read(ref _written) >= requested;
        }
    }

    private void DrainQueue()
    {
        while (true)
        {
            (long Sequence, byte[] Json) next;
            lock (_queueLock)
            {
                if (_pending is not { } item)
                {
                    // Publish idle while holding the same lock used to enqueue, not when this
                    // Task happens to complete. A concurrent enqueue must start a new worker.
                    _workerActive = false;
                    break;
                }
                next = item;
                _pending = null;
            }
            try { Write(next.Sequence, next.Json); }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            {
                LastSaveError = "Could not finish saving settings: " + ex.Message;
                // A fault in an observer or an unexpected path error must not strand a newer save.
            }
            finally
            {
                lock (_queueLock)
                {
                    _finishedQueuedSequence = next.Sequence;
                    Monitor.PulseAll(_queueLock);
                }
            }
        }
        _afterWriterIdle?.Invoke();
    }

    private static byte[] Serialize(AppConfig config) => JsonSerializer.SerializeToUtf8Bytes(config, Options);

    private bool Write(long sequence, byte[] json)
    {
        lock (_writeLock)
        {
            if (sequence <= _written) return true;   // a newer save already reached the disk
            var ok = WriteFile(json);
            if (ok) Interlocked.Exchange(ref _written, sequence);
            return ok;
        }
    }

    private bool WriteFile(byte[] json)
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
                stream.Write(json);
                stream.Flush(flushToDisk: true);   // a power cut must not leave an empty settings file
            }
            KeepBackup();
            File.Move(temporary, _file, overwrite: true);
            _diskIsGood = true;
            LastSaveError = null;
            SaveCompleted?.Invoke(null);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Do not sleep on the WPF dispatcher. The editor keeps its changes and can retry.
            LastSaveError = BlockingAttributes() != 0
                ? "The settings file is marked read-only, hidden or system, so Windows won't let it be replaced: " + _file
                : ex.Message;
            SaveCompleted?.Invoke(LastSaveError);
            return false;
        }
        finally
        {
            try { if (File.Exists(temporary)) File.Delete(temporary); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }
    }

    private const FileAttributes Blocking = FileAttributes.ReadOnly | FileAttributes.Hidden | FileAttributes.System;

    /// <summary>The read-only, hidden or system attributes set on the settings file (none when it's missing).</summary>
    public FileAttributes BlockingAttributes()
    {
        try { return File.Exists(_file) ? File.GetAttributes(_file) & Blocking : 0; }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return 0; }
    }

    /// <summary>Clears read-only, hidden and system on this app's own settings file only. Returns the error, or null.</summary>
    public string? ClearBlockingAttributes()
    {
        try
        {
            if (File.Exists(_file)) File.SetAttributes(_file, File.GetAttributes(_file) & ~Blocking);
            return null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return ex.Message; }
    }

    public string? PreservePreV3Config()
    {
        if (!CanSave || !File.Exists(_file)) return null;
        var backup = _file + ".before-v3";
        try
        {
            if (!File.Exists(backup)) File.Copy(_file, backup, overwrite: false);
            return null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _saveBlocked = true;
            return LoadProblem = "The original settings could not be backed up before migration. Settings remain read-only: " + ex.Message;
        }
    }

    /// <summary>
    /// The built-in runner list: Data\runners.json beside the app, or the copy built into the app when that file is
    /// missing or damaged (removed by antivirus, an incomplete unzip), so the launcher always starts.
    /// </summary>
    public static List<RunnerProfile> LoadProfiles()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Data", "runners.json");
        try
        {
            if (File.Exists(path) && JsonSerializer.Deserialize<List<RunnerProfile>>(File.ReadAllText(path)) is { Count: > 0 } fromFile) return fromFile;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException) { }
        return BuiltInProfiles();
    }

    public static List<RunnerProfile> BuiltInProfiles()
    {
        using var stream = typeof(ConfigService).Assembly.GetManifestResourceStream("SimpLoaderVI.Data.runners.json")
            ?? throw new InvalidOperationException("The built-in runner list is missing from this build.");
        return JsonSerializer.Deserialize<List<RunnerProfile>>(stream) ?? new();
    }
}
