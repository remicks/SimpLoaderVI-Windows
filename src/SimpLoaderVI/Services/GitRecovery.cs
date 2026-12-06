// SPDX-License-Identifier: GPL-3.0-only
using System.IO;

namespace SimpLoaderVI.Services;

/// <summary>Read-only lock diagnostics and one command-scoped Windows certificate retry.</summary>
public static class GitRecovery
{
    public static bool IsCertificateChainFailure(string text) =>
        text.Contains("SSL certificate problem: unable to get local issuer certificate", StringComparison.OrdinalIgnoreCase) ||
        text.Contains("SSL certificate problem: self-signed certificate in certificate chain", StringComparison.OrdinalIgnoreCase);

    public static string? LockProblem(string directory)
    {
        // Do not follow a linked checkout, .git directory or any parent of the checkout.
        for (var parent = new DirectoryInfo(Path.GetFullPath(directory)); parent != null; parent = parent.Parent)
            if (parent.Exists && parent.Attributes.HasFlag(FileAttributes.ReparsePoint)) return "Git lock inspection skipped: the source path contains a link.";
        var git = Path.Combine(directory, ".git");
        if (!Directory.Exists(git)) return null;
        if (File.GetAttributes(git).HasFlag(FileAttributes.ReparsePoint)) return "Git operation stopped: the .git directory is a link. Inspect the checkout location before retrying.";
        foreach (var name in new[] { "index.lock", "shallow.lock", "HEAD.lock", "config.lock", "packed-refs.lock" })
            if (File.Exists(Path.Combine(git, name)))
                return $"Git lock detected: {name}. Another Git operation may still be running. Let it finish, close other Git tools, then retry. If the lock persists, verify no Git operation is active before removing it manually. No lock was deleted.";
        return null;
    }

    public static Task<int> RunAsync(IEnumerable<string> arguments, string? directory, Action<string> log, CancellationToken ct = default) =>
        RunWithRecoveryAsync(arguments.ToArray(), directory, log,
            (args, observe, token) => ProcessRunner.RunAsync("git", args, directory, observe, token), ct);

    public static async Task<int> RunWithRecoveryAsync(IReadOnlyList<string> arguments, string? directory, Action<string> log,
        Func<IReadOnlyList<string>, Action<string>, CancellationToken, Task<int>> run, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        var args = arguments.ToArray();
        if (directory != null && LockProblem(directory) is { } problem) { log("[!!] " + problem); return 1; }
        var chainFailure = 0;
        void Observe(string line) { if (IsCertificateChainFailure(line)) Interlocked.Exchange(ref chainFailure, 1); log(line); }
        var code = await run(args, Observe, ct);
        // A failed clone may have left files behind. Never delete/reuse that destination automatically for a retry.
        if (code != 0 && chainFailure != 0 && OperatingSystem.IsWindows() && (args.FirstOrDefault() is "fetch" or "ls-remote" || args.FirstOrDefault() == "clone" && !Directory.Exists(args.Last())))
        {
            ct.ThrowIfCancellationRequested();
            log("Retrying this Git request once with the Windows certificate store. TLS verification remains enabled.");
            return await run(new[] { "-c", "http.sslBackend=schannel" }.Concat(args).ToArray(), log, ct);
        }
        if (code != 0 && chainFailure != 0)
            log("Git could not verify the certificate chain. Check the Windows trust store and network certificate configuration. Certificate verification was kept enabled; clone files were left intact.");
        return code;
    }
}
