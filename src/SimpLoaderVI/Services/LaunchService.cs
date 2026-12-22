// SPDX-License-Identifier: GPL-3.0-only
using System.Diagnostics;
using System.IO;
using SimpLoaderVI.Models;

namespace SimpLoaderVI.Services;

public sealed class LaunchService
{
    /// <summary>
    /// Starts the game with the runner's recommended settings for <paramref name="gpu"/> ("amd" or "nvidia"), under the
    /// user's own launch options (which win over the recommended ones).
    /// <paramref name="onExited"/> is called (possibly from a background thread) when the game process exits.
    /// </summary>
    internal static (string Exe, string WorkFolder) SourceTarget(RunnerProfile profile)
    {
        var exe = RunnerService.ExePath(profile);
        return (exe, Path.GetDirectoryName(exe)!);
    }

    public async Task<Process> Launch(
        RunnerProfile p, string gameFolder, string gameExe, Action<string> log,
        Action<int>? onExited = null, CancellationToken ct = default,
        RunnerLaunchOptions? options = null, string consoleMode = "x", string gpu = "amd", bool useRecommended = true)
    {
        if (p.IsNativeRepository) throw new InvalidOperationException("This CNF / Larp repository needs a complete native runtime. Select Set up native runtime in Add runners, then launch its saved local runner.");
        var (exe, workDir) = SourceTarget(p);
        if (!File.Exists(exe)) throw new FileNotFoundException($"{p.Name} is not installed yet.", exe);
        if (!Directory.Exists(gameFolder)) throw new DirectoryNotFoundException("Game folder not found: " + gameFolder);
        if (!File.Exists(gameExe)) throw new FileNotFoundException("Game exe not found.", gameExe);


        // Windows 10: the runner needs the D3D12 Agility SDK (AgilityService).
        if (AgilityService.Needed)
        {
            if (AgilityService.HasExports(exe))
                { if (!await AgilityService.EnsureRuntimeAsync(exe, log, ct)) throw new InvalidOperationException("Required local runtime files are missing. Import a complete local runner."); }
            else
                log("WARNING: Windows 10 and this runner was built without the D3D12 Agility SDK: it will likely fail " +
                    "with \"the device supports SM 0x65 only\". Import a complete compatible local runner.");
        }

        // The runner's recommended settings for the chosen graphics card, with the user's own launch options on top.
        // Disabled when GPU is "off" or for Darner (manages its own settings).
        var applyRecommended = useRecommended && gpu != "off" && !string.Equals(p.Id, "nvidia", StringComparison.OrdinalIgnoreCase);
        var preset = applyRecommended ? p.PresetFor(gpu) : null;
        var userOptions = options;
        var merged = new RunnerLaunchOptions();
        if (preset != null)
        {
            foreach (var e in preset.Env)
            {
                if (LaunchOptionsService.BlockedName(e.Name) is { } blocked) { log("Not used: " + blocked); continue; }
                merged.Env[e.Name] = e.Value;
            }
            merged.ExtraArgs = preset.Args ?? "";
        }
        if (options != null)
        {
            foreach (var (name, value) in options.Env)
            {
                if (LaunchOptionsService.BlockedName(name) is { } blocked) { log("Not used: " + blocked); continue; }
                merged.Env[name] = value;
            }
            if (LaunchOptionsService.CheckArgs(options.ExtraArgs) is { } argsProblem)
                log($"Your extra arguments were not used: {argsProblem}");
            else if (!string.IsNullOrWhiteSpace(options.ExtraArgs))
                merged.ExtraArgs = (merged.ExtraArgs + " " + options.ExtraArgs).Trim();
        }
        options = merged;

        var env = LaunchOptionsService.ResolveEnv(options, RunnerService.SourceDir(p), gameFolder, gameExe, log);
        if (!env.ContainsKey("VICTORY_NO_WATCHDOG"))
            env["VICTORY_NO_WATCHDOG"] = "1";
        if (!string.IsNullOrWhiteSpace(RunnerService.CustomCacheRoot) && !env.ContainsKey("VICTORY_CACHE_DIR"))
            env["VICTORY_CACHE_DIR"] = RunnerService.PipelineCacheDir;   // the app-owned child of the chosen folder
        if (preset != null)
            log($"Recommended settings: {p.Name} / {(gpu == "nvidia" ? "Nvidia" : "AMD")} ({preset.Env.Count} variable(s)" +
                (string.IsNullOrWhiteSpace(preset.Args) ? "" : $", arguments: {preset.Args}") + ")");
        else if (!useRecommended)
            log("Recommended settings are turned off (Settings).");
        if (userOptions is { HasNoActiveOptions: false })
            log($"Your launch options for {p.Name}: {userOptions.Env.Count} environment variable(s)" +
                (string.IsNullOrWhiteSpace(userOptions.ExtraArgs) ? "" : $", extra arguments: {userOptions.ExtraArgs.Trim()}"));

        // An independent owned relay drains native output into bounded rotating logs. WPF only tails the file,
        // so closing or slowing the window cannot block the game output readers.
        ct.ThrowIfCancellationRequested();
        var args = FormatArgs(LaunchOptionsService.ComposeArgs(p.LaunchArgs, options), gameFolder, gameExe);
        if (p.SupportsConsole && consoleMode != "off")
            args += consoleMode == "s" ? " --console series-s" : " --console series-x";
        if (p.SupportsConsole)
            log($"Console: {(consoleMode == "off" ? "OFF" : consoleMode == "s" ? "Xbox Series S" : "Xbox Series X")}");
        log($"> {args}");

        Directory.CreateDirectory(Path.GetDirectoryName(GameLogPath)!);
        // The last runs' logs are kept as game.1.log and game.2.log, so a crash log survives the next start.
        if (!RotateLogs(GameLogPath, OlderGameLogs))
            log("The previous game log is still in use, so this run is added to it.");

        var psi = new ProcessStartInfo
        {
            FileName = Environment.ProcessPath ?? throw new InvalidOperationException("Launcher executable unavailable."),
            WorkingDirectory = workDir,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardInput = true   // the Launch log's input box writes to the game
        };
        foreach (var arg in new[] { LogRelay.Switch, exe, args, GameLogPath, workDir }) psi.ArgumentList.Add(arg);
        LaunchOptionsService.Apply(psi.Environment, env);

        var process = new Process { StartInfo = psi, EnableRaisingEvents = true };
        var diagnosis = new LaunchDiagnosis("victory");
        var tailDone = new CancellationTokenSource();
        Task? tail = null;
        process.Exited += (_, _) =>
        {
            try
            {
                tailDone.Cancel();
                tail?.Wait(2000);
                log(diagnosis.Explain(process.ExitCode));
            }
            catch { /* ignore if window already closed */ }

            try { onExited?.Invoke(process.ExitCode); }
            catch { /* ignore if window already closed */ }
        };

        if (!process.Start())
        {
            process.Dispose();
            throw new InvalidOperationException("Failed to start the process.");
        }

        tail = Task.Run(() => TailAsync(GameLogPath, line => { diagnosis.Observe(line); log(line); }, tailDone.Token));
        return process;
    }

    public static string GameLogPath => Path.Combine(Paths.Root, "logs", "game.log");
    public static string DarnerLogPath => Path.Combine(Paths.Root, "logs", "darner.log");
    public static string ReVIctoryLogPath => Path.Combine(Paths.Root, "logs", "revictory.log");

    /// <summary>The only files the log relay may write: this product's own run logs.</summary>
    public static bool IsRelayLog(string fullPath) =>
        new[] { GameLogPath, DarnerLogPath, ReVIctoryLogPath }.Any(p => string.Equals(Path.GetFullPath(p), fullPath, StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// Runs <paramref name="exe"/> through the independent log relay (like a runner launch): its output goes to
    /// <paramref name="logPath"/> and is followed from there, and <paramref name="send"/> receives a way to type into it.
    /// Closing the launcher then never breaks the program's output pipe. Cancelling stops the relay and the program it
    /// started (only that process tree). Returns the program's exit code.
    /// </summary>
    public static async Task<int> RunRelayedAsync(string exe, string arguments, string workDir, string logPath, Action<string> log,
        Action<Action<string>> send, CancellationToken ct, IReadOnlyDictionary<string, string?>? environment = null)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(logPath)!);
        if (!RotateLogs(logPath, OlderGameLogs))
            log("The previous log is still in use, so this run is added to it.");
        var psi = new ProcessStartInfo
        {
            FileName = Environment.ProcessPath ?? throw new InvalidOperationException("Launcher executable unavailable."),
            WorkingDirectory = workDir,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardInput = true
        };
        foreach (var arg in new[] { LogRelay.Switch, exe, arguments, logPath, workDir }) psi.ArgumentList.Add(arg);
        if (environment != null) LaunchOptionsService.Apply(psi.Environment, environment);
        using var process = new Process { StartInfo = psi };
        if (!process.Start()) throw new InvalidOperationException("Failed to start the process.");
        var input = process.StandardInput;
        input.AutoFlush = true;
        send(text =>
        {
            try { input.WriteLine(text); }
            catch (Exception ex) when (ex is IOException or ObjectDisposedException or InvalidOperationException) { }
        });
        using var tailDone = new CancellationTokenSource();
        var tail = Task.Run(() => TailAsync(logPath, log, tailDone.Token));
        try { await process.WaitForExitAsync(ct); }
        catch (OperationCanceledException)
        {
            // Stop: the game is asked to close first, then force-stopped after a bounded wait.
            try { await OwnedProcessStop.StopAsync(process, OwnedProcessStop.DefaultGrace, log); }
            catch (Exception ex) when (ex is InvalidOperationException or ObjectDisposedException or System.ComponentModel.Win32Exception or NotSupportedException) { }
            throw;
        }
        finally
        {
            tailDone.Cancel();
            await Task.WhenAny(tail, Task.Delay(2000));
        }
        return process.ExitCode;
    }

    /// <summary>How many earlier game logs are kept beside game.log.</summary>
    public const int OlderGameLogs = 2;

    /// <summary>
    /// Moves name.log to name.1.log, name.1.log to name.2.log and so on, dropping the oldest, so <paramref name="path"/> is
    /// free for a new run. False when the current log is still held open (the game from the last run is still writing):
    /// then nothing is moved and the new run appends to it. Links are never followed or moved.
    /// </summary>
    public static bool RotateLogs(string path, int keep, bool allowReaders = false)
    {
        string Older(int n) => Path.Combine(Path.GetDirectoryName(path)!, Path.GetFileNameWithoutExtension(path) + "." + n + Path.GetExtension(path));
        try
        {
            if (!File.Exists(path)) return true;
            if (File.GetAttributes(path).HasFlag(FileAttributes.ReparsePoint)) return false;
            // A log still being written is left alone.
            using (new FileStream(path, FileMode.Open, FileAccess.ReadWrite,
                       allowReaders ? FileShare.ReadWrite | FileShare.Delete : FileShare.None)) { }
            for (var n = keep; n >= 1; n--)
            {
                var from = n == 1 ? path : Older(n - 1);
                var to = Older(n);
                if (!File.Exists(from)) continue;
                if (File.Exists(to))
                {
                    if (File.GetAttributes(to).HasFlag(FileAttributes.ReparsePoint)) return false;
                    File.Delete(to);
                }
                File.Move(from, to);
            }
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return false; }
    }

    /// <summary>Follows the game's log file and passes new lines to <paramref name="log"/>. Drains what is left when cancelled.</summary>
    private static async Task TailAsync(string path, Action<string> log, CancellationToken stop)
    {
        try
        {
            while (true)
            {
                if (!File.Exists(path))
                {
                    if (stop.IsCancellationRequested) break;
                    await Task.Delay(100);
                    continue;
                }
                using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                using var reader = new StreamReader(fs);
                while (true)
                {
                    await LogRelay.PumpAsync(reader, log);
                    if (stop.IsCancellationRequested) return;
                    await Task.Delay(250);
                    if (new FileInfo(path).Length < fs.Position) break; // relay rotated: reopen the current file
                }
            }
        }
        catch { /* the log is only a convenience; never affect the game */ }
    }

    private static string FormatArgs(string template, string gameFolder, string gameExe) =>
        template
            .Replace("{gameFolder}", gameFolder.TrimEnd('\\', '/'))
            .Replace("{gameExe}", gameExe);
}
