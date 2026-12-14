// SPDX-License-Identifier: GPL-3.0-only
using System.Diagnostics;
using System.IO;
using System.Text;

namespace SimpLoaderVI.Services;

public static class ProcessRunner
{
    /// <summary>
    /// Git must never ask for a login. GIT_TERMINAL_PROMPT=0 only stops the console prompt: Git Credential Manager
    /// (installed with Git for Windows) still opened a GitHub sign-in window when a repository was not found or
    /// private (for example a deleted runner or a mistyped Custom Runner URL), and signing in did nothing.
    /// Every runner here is a public repository, so no credentials are used at all.
    /// </summary>
    public static void NoGitPrompts(IDictionary<string, string?> env)
    {
        env["GIT_TERMINAL_PROMPT"] = "0";        // no console prompt
        env["GCM_INTERACTIVE"] = "never";        // Git Credential Manager: no sign-in window
        env["GIT_ASKPASS"] = "echo";             // no askpass program either
        env["SSH_ASKPASS"] = "echo";
        env["GIT_CONFIG_COUNT"] = "1";           // credential.helper cleared for these git runs (git 2.31+)
        env["GIT_CONFIG_KEY_0"] = "credential.helper";
        env["GIT_CONFIG_VALUE_0"] = "";
        // Git for Windows sets credential.helper=manager in its system config, and the user's own config can name
        // another helper or an SSH rewrite; either could still show a sign-in or passkey window. Neither is read.
        env["GIT_CONFIG_NOSYSTEM"] = "1";
        env["GIT_CONFIG_GLOBAL"] = EmptyGitConfigFile();   // in place of the user's ~/.gitconfig (git 2.32+)
    }

    /// <summary>
    /// An empty file git reads in place of the user's ~/.gitconfig. The device name NUL did that on most PCs, but on
    /// some every git command stopped with "unable to access 'NUL': Invalid argument", so no source runner could be
    /// cloned or updated. The file is emptied again if anything wrote to it, so no setting carries over; NUL is used
    /// only when the file cannot be made.
    /// </summary>
    public static string EmptyGitConfigFile(string? folder = null)
    {
        folder ??= Path.Combine(Paths.Root, "git");
        var file = Path.Combine(folder, "empty.gitconfig");
        try
        {
            var info = new FileInfo(file);
            if (info.Exists && (info.Attributes & (FileAttributes.ReparsePoint | FileAttributes.Directory)) != 0) return "NUL";
            if (!info.Exists || info.Length != 0)
            {
                Directory.CreateDirectory(folder);
                File.WriteAllBytes(file, []);
            }
            return file;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            return "NUL";
        }
    }

    /// <summary>
    /// Takes quote marks out of PATH for the processes this app starts. Some installers write a PATH entry with a stray
    /// quote, and every batch file that reads PATH then breaks: vcvars64.bat stopped with exit code 255 before printing
    /// anything, so a build failed on its first line with no reason given. A quote is never part of a folder name.
    /// Windows' own PATH is not changed.
    /// </summary>
    public static void CleanPath(IDictionary<string, string?> env)
    {
        var key = env.Keys.FirstOrDefault(k => string.Equals(k, "PATH", StringComparison.OrdinalIgnoreCase));
        if (key == null || env[key] is not { } path || !path.Contains('"')) return;
        env[key] = CleanPathValue(path);
    }

    /// <summary>PATH without quote marks and without the entries left empty.</summary>
    public static string CleanPathValue(string path) =>
        string.Join(';', path.Split(';').Select(entry => entry.Replace("\"", "").Trim()).Where(entry => entry.Length > 0));

    /// <summary>How many entries of this process's PATH have a quote mark (0 when PATH is fine).</summary>
    public static int QuotedPathEntries(string? path = null) =>
        (path ?? Environment.GetEnvironmentVariable("PATH") ?? "").Split(';').Count(entry => entry.Contains('"'));

    /// <summary>
    /// The full path of a tool given by bare name (git, winget, rustc, notepad.exe...). Windows would look in the
    /// app's own folder and the working folder first, so a same-named file there could run instead. Only the system
    /// folders and the absolute folders on PATH are searched here; paths with a folder are returned unchanged.
    /// Null when the tool is not found.
    /// </summary>
    public static string? ResolveTool(string fileName)
    {
        if (Path.IsPathFullyQualified(fileName)) return fileName;
        if (fileName.IndexOfAny([Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar, ':']) >= 0) return fileName;
        var name = Path.HasExtension(fileName) ? fileName : fileName + ".exe";
        var windows = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
        var appFolder = Path.TrimEndingDirectorySeparator(Path.GetFullPath(AppContext.BaseDirectory));
        var folders = new List<string> { Environment.SystemDirectory, windows };
        foreach (var entry in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var folder = Environment.ExpandEnvironmentVariables(entry.Trim('"'));
            if (!Path.IsPathFullyQualified(folder)) continue;   // "." and relative entries mean the working folder
            folder = Path.TrimEndingDirectorySeparator(folder);
            if (string.Equals(folder, appFolder, StringComparison.OrdinalIgnoreCase)) continue;
            folders.Add(folder);
        }
        foreach (var folder in folders)
        {
            try
            {
                var candidate = Path.Combine(folder, name);
                if (File.Exists(candidate)) return candidate;
            }
            catch (ArgumentException) { }
        }
        return null;
    }

    /// <summary><see cref="ResolveTool"/>, or the error Windows gives for a missing program.</summary>
    public static string RequireTool(string fileName) =>
        ResolveTool(fileName) ?? throw new System.ComponentModel.Win32Exception(2, fileName + " was not found in the system folders or on PATH.");

    // For a process start: a missing tool becomes a path that does not exist, so starting it fails with the usual
    // "file not found" error where it always did, and Windows never searches the app or working folder for it.
    private static string StartPath(string fileName) =>
        ResolveTool(fileName) ?? Path.Combine(Environment.SystemDirectory, Path.GetFileName(fileName));

    /// <summary>A hidden console process with redirected output. Either a ready argument string or an argument list
    /// (each item passed as one argument, never parsed by a shell) is used.</summary>
    private static ProcessStartInfo Hidden(string fileName, string? arguments, IEnumerable<string>? argumentList,
        string? workingDirectory, IReadOnlyDictionary<string, string?>? environment)
    {
        var psi = new ProcessStartInfo
        {
            FileName = StartPath(fileName),
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };
        if (argumentList != null) foreach (var a in argumentList) psi.ArgumentList.Add(a);
        else psi.Arguments = arguments ?? "";
        if (!string.IsNullOrEmpty(workingDirectory)) psi.WorkingDirectory = workingDirectory;
        NoGitPrompts(psi.Environment);
        // Programs this one starts by bare name (git's helpers, cmd scripts) skip the working folder too.
        psi.Environment["NoDefaultCurrentDirectoryInExePath"] = "1";
        if (environment != null) LaunchOptionsService.Apply(psi.Environment, environment);
        CleanPath(psi.Environment);   // after the passed environment, so a PATH set there is cleaned too
        return psi;
    }

    /// <summary>
    /// Runs a console process hidden and forwards every output line to <paramref name="log"/>.
    /// <paramref name="log"/> may be called from background threads.
    /// </summary>
    public static Task<int> RunAsync(
        string fileName, string arguments, string? workingDirectory,
        Action<string> log, CancellationToken ct = default,
        IReadOnlyDictionary<string, string?>? environment = null) =>
        RunCoreAsync(Hidden(fileName, arguments, null, workingDirectory, environment), log, ct);

    /// <summary>Like <see cref="RunAsync(string, string, string?, Action{string}, CancellationToken, IReadOnlyDictionary{string, string?}?)"/>,
    /// with each argument passed as data (no quoting or parsing).</summary>
    public static Task<int> RunAsync(
        string fileName, IEnumerable<string> arguments, string? workingDirectory,
        Action<string> log, CancellationToken ct = default,
        IReadOnlyDictionary<string, string?>? environment = null) =>
        RunCoreAsync(Hidden(fileName, null, arguments, workingDirectory, environment), log, ct);

    private static async Task<int> RunCoreAsync(ProcessStartInfo psi, Action<string> log, CancellationToken ct)
    {
        using var process = new Process { StartInfo = psi };
        process.Start();
        var pumps = new[] { Task.Run(() => PumpAsync(process.StandardOutput, log)), Task.Run(() => PumpAsync(process.StandardError, log)) };
        try
        {
            await process.WaitForExitAsync(ct);
            await Task.WhenAny(Task.WhenAll(pumps), Task.Delay(2000, CancellationToken.None));
        }
        catch (OperationCanceledException)
        {
            try { process.Kill(entireProcessTree: true); } catch { /* already exited */ }
            throw;
        }
        return process.ExitCode;
    }

    /// <summary>
    /// Runs a console process hidden and returns its stdout as a string (stderr is discarded).
    /// Returns an empty string on non-zero exit, error or cancellation (the process is stopped on cancellation).
    /// </summary>
    public static Task<string> RunAndCaptureAsync(
        string fileName, string arguments, string? workingDirectory,
        CancellationToken ct = default) =>
        CaptureCoreAsync(Hidden(fileName, arguments, null, workingDirectory, null), ct);

    /// <summary>Like <see cref="RunAndCaptureAsync(string, string, string?, CancellationToken)"/>, with each argument passed as data.</summary>
    public static Task<string> RunAndCaptureAsync(
        string fileName, IEnumerable<string> arguments, string? workingDirectory,
        CancellationToken ct = default) =>
        CaptureCoreAsync(Hidden(fileName, null, arguments, workingDirectory, null), ct);

    private static async Task<string> CaptureCoreAsync(ProcessStartInfo psi, CancellationToken ct)
    {
        Process? process = null;
        try
        {
            process = new Process { StartInfo = psi };
            var sb = new StringBuilder();
            process.OutputDataReceived += (_, e) => { if (e.Data != null) lock (sb) sb.AppendLine(e.Data); };
            process.Start();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();
            await process.WaitForExitAsync(ct);
            lock (sb) return process.ExitCode == 0 ? sb.ToString() : string.Empty;
        }
        catch
        {
            // Cancelled or timed out: do not leave the child running.
            try { if (process is { HasExited: false }) process.Kill(entireProcessTree: true); } catch { /* exited or never started */ }
            return string.Empty;
        }
        finally
        {
            process?.Dispose();
        }
    }

    /// <summary>
    /// Runs a console process hidden with redirected stdin, stdout, and stderr.
    /// Calls <paramref name="setInputSender"/> with a line-sending delegate while running, and null when done.
    /// Output is read as characters, not lines: a progress bar that only redraws one line with carriage
    /// returns (curl's <c>--progress-bar</c>) shows up in the log as it moves (at most about once a second).
    /// With <paramref name="closeInput"/> the process's input is closed right away: a <c>pause</c> or a prompt
    /// then returns at once instead of waiting for a key nobody can press.
    /// </summary>
    public static async Task<int> RunInteractiveAsync(
        string fileName, string arguments, string? workingDirectory,
        Action<string> log, Action<Action<string>?> setInputSender,
        CancellationToken ct = default,
        IReadOnlyDictionary<string, string?>? environment = null,
        bool closeInput = false,
        IReadOnlyList<string>? argumentList = null)
    {
        var psi = new ProcessStartInfo
        {
            FileName = StartPath(fileName),
            Arguments = argumentList == null ? arguments : "",
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };
        if (!string.IsNullOrEmpty(workingDirectory)) psi.WorkingDirectory = workingDirectory;
        // Arguments as data: each item is passed as one argument, quoted by .NET, never parsed from a joined string.
        if (argumentList != null) foreach (var argument in argumentList) psi.ArgumentList.Add(argument);
        NoGitPrompts(psi.Environment);
        if (environment != null) LaunchOptionsService.Apply(psi.Environment, environment);
        CleanPath(psi.Environment);

        using var process = new Process { StartInfo = psi };
        process.Start();

        var pumps = new[]
        {
            Task.Run(() => PumpAsync(process.StandardOutput, log)),
            Task.Run(() => PumpAsync(process.StandardError, log))
        };

        if (closeInput)
        {
            try { process.StandardInput.Close(); } catch { /* process may have exited */ }
        }
        else
        {
            setInputSender(text =>
            {
                try
                {
                    if (!process.HasExited)
                    {
                        process.StandardInput.WriteLine(text);
                        process.StandardInput.Flush();
                    }
                }
                catch { /* process may have exited */ }
            });
        }

        try
        {
            await process.WaitForExitAsync(ct);
            await Task.WhenAny(Task.WhenAll(pumps), Task.Delay(2000, CancellationToken.None));   // drain what is left
        }
        catch (OperationCanceledException)
        {
            try { process.Kill(entireProcessTree: true); } catch { /* already exited */ }
            throw;
        }
        finally
        {
            if (!closeInput) setInputSender(null);
        }
        return process.ExitCode;
    }

    /// <summary>
    /// Reads a process's output and passes it to <paramref name="log"/>: a line break ends a line;
    /// a lone carriage return (a progress bar redrawing itself) is shown at most about once a second.
    /// </summary>
    private static async Task PumpAsync(StreamReader reader, Action<string> log)
    {
        var line = new StringBuilder();
        var buffer = new char[1024];
        var lastProgress = DateTime.MinValue;
        var lastShown = "";
        var pendingCr = false;

        // curl's bar looks like "######      45.3%": shown as "download: 45.3%".
        static string Tidy(string text, out string plain)
        {
            text = text.Trim();
            plain = TerminalText.StripControlSequences(text).Trim();
            var m = System.Text.RegularExpressions.Regex.Match(plain, @"^#+\s*([0-9.]+)%$");
            return m.Success ? $"download: {m.Groups[1].Value}%" : text;
        }

        void Progress()
        {
            var text = Tidy(line.ToString(), out var plain);
            line.Clear();
            if (plain.Length == 0 || plain == lastShown) return;
            if (DateTime.UtcNow - lastProgress < TimeSpan.FromSeconds(1)) return;
            lastProgress = DateTime.UtcNow;
            lastShown = plain;
            log("    " + text);
        }

        void EndLine()
        {
            log(Tidy(line.ToString(), out _));
            line.Clear();
            lastShown = "";
        }

        try
        {
            int read;
            while ((read = await reader.ReadAsync(buffer, 0, buffer.Length)) > 0)
            {
                for (var i = 0; i < read; i++)
                {
                    var c = buffer[i];
                    if (pendingCr)
                    {
                        pendingCr = false;
                        if (c == '\n') { EndLine(); continue; }   // "\r\n" is one ordinary line break
                        Progress();                               // a lone "\r": the line is being redrawn
                    }
                    if (c == '\r') pendingCr = true;
                    else if (c == '\n') EndLine();
                    else
                    {
                        line.Append(c);
                        if (line.Length >= LogRelay.MaxChunkChars) EndLine();
                    }
                }
            }
            if (line.Length > 0) log(Tidy(line.ToString(), out _));
        }
        catch { /* the process ended */ }
    }
}
