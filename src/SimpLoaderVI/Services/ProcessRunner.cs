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
    }

    /// <summary>A hidden console process with redirected output. Either a ready argument string or an argument list
    /// (each item passed as one argument, never parsed by a shell) is used.</summary>
    private static ProcessStartInfo Hidden(string fileName, string? arguments, IEnumerable<string>? argumentList,
        string? workingDirectory, IReadOnlyDictionary<string, string?>? environment)
    {
        var psi = new ProcessStartInfo
        {
            FileName = fileName,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };
        if (argumentList != null) foreach (var a in argumentList) psi.ArgumentList.Add(a);
        else psi.Arguments = arguments ?? "";
        if (!string.IsNullOrEmpty(workingDirectory)) psi.WorkingDirectory = workingDirectory;
        NoGitPrompts(psi.Environment);
        if (environment != null) LaunchOptionsService.Apply(psi.Environment, environment);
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
        process.OutputDataReceived += (_, e) => { if (e.Data != null) log(e.Data); };
        process.ErrorDataReceived += (_, e) => { if (e.Data != null) log(e.Data); };

        process.Start();
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();
        try
        {
            await process.WaitForExitAsync(ct);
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
            FileName = fileName,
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
