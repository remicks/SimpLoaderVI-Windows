// SPDX-License-Identifier: GPL-3.0-only
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Channels;

namespace SimpLoaderVI.Services;

/// <summary>A separate owned helper keeps game output independent of WPF, with bounded memory and rotating files.</summary>
public static class LogRelay
{
    public const string Switch = "--log-relay";
    public const long MaxLogBytes = 16L << 20;
    public const int MaxChunkChars = 8192;

    public static async Task PumpAsync(TextReader input, Action<string> receive, CancellationToken ct = default)
    {
        var buffer = new char[2048];
        var line = new StringBuilder();
        int count;
        while ((count = await input.ReadAsync(buffer.AsMemory(), ct)) > 0)
            for (var i = 0; i < count; i++)
            {
                var c = buffer[i];
                if (c is '\n' or '\r') { if (line.Length > 0) receive(line.ToString()); line.Clear(); }
                else
                {
                    line.Append(c);
                    if (line.Length >= MaxChunkChars) { receive(line.ToString()); line.Clear(); }
                }
            }
        if (line.Length > 0) receive(line.ToString());
    }

    /// <summary>
    /// One command line from separate arguments, quoted the way Windows programs split it again (CommandLineToArgvW
    /// rules), so an argument with spaces or quotes arrives as the same single argument.
    /// </summary>
    public static string JoinArguments(IEnumerable<string> arguments) => string.Join(" ", arguments.Select(Quote));

    private static string Quote(string arg)
    {
        if (arg.Length > 0 && arg.IndexOfAny([' ', '\t', '\n', '\v', '"']) < 0) return arg;
        var sb = new StringBuilder("\"");
        var slashes = 0;
        foreach (var c in arg)
        {
            if (c == '\\') { slashes++; continue; }
            if (c == '"') { sb.Append('\\', slashes * 2 + 1); sb.Append('"'); }
            else { sb.Append('\\', slashes); sb.Append(c); }
            slashes = 0;
        }
        sb.Append('\\', slashes * 2);
        return sb.Append('"').ToString();
    }

    public static async Task<int> RunAsync(string[] args, string? fixtureLog = null)
    {
        if (args.Length != 5 || args[0] != Switch) return 2;
        var exe = Path.GetFullPath(args[1]);
        var log = Path.GetFullPath(args[3]);
        // Internal helper mode is restricted to this product's log, not arbitrary output files.
        if (!(fixtureLog != null ? string.Equals(log, Path.GetFullPath(fixtureLog), StringComparison.OrdinalIgnoreCase) : LaunchService.IsRelayLog(log))
            || SafeStorage.HasReparsePoint(log)) return 2;
        Directory.CreateDirectory(Path.GetDirectoryName(log)!);
        var queue = Channel.CreateBounded<string>(new BoundedChannelOptions(512)
        { FullMode = BoundedChannelFullMode.DropOldest, SingleReader = true });
        using var stop = new CancellationTokenSource();
        var writer = WriteLogAsync(queue.Reader, log);
        using var game = new Process { StartInfo = new ProcessStartInfo(exe)
        {
            Arguments = args[2], WorkingDirectory = args[4], UseShellExecute = false,
            CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true, RedirectStandardInput = true
        }};
        try
        {
            if (!game.Start()) return 1;
            var pumps = new[] { PumpAsync(game.StandardOutput, s => queue.Writer.TryWrite(s), stop.Token),
                PumpAsync(game.StandardError, s => queue.Writer.TryWrite(s), stop.Token) };
            _ = Task.Run(async () =>
            {
                try
                {
                    while (await Console.In.ReadLineAsync() is { } line)
                        await game.StandardInput.WriteLineAsync(line);
                }
                catch (Exception ex) when (ex is IOException or InvalidOperationException or ObjectDisposedException) { }
                // Launcher exit closes our input; the game and independent log relay continue running.
            });
            await game.WaitForExitAsync();
            await Task.WhenAny(Task.WhenAll(pumps), Task.Delay(2000));
            stop.Cancel();
            return game.ExitCode;
        }
        finally { queue.Writer.TryComplete(); await writer; }
    }

    /// <summary>Drain independently of process readers; logs rotate before the byte ceiling is exceeded.</summary>
    public static async Task WriteLogAsync(ChannelReader<string> queue, string log, long maxBytes = MaxLogBytes)
    {
        StreamWriter? file = null;
        try
        {
            await foreach (var raw in queue.ReadAllAsync())
            {
                var text = raw.Length > MaxChunkChars ? raw[..MaxChunkChars] : raw;
                var bytes = Encoding.UTF8.GetByteCount(text) + 2;
                if (bytes > maxBytes) continue;
                if (SafeStorage.HasReparsePoint(log)) throw new IOException("Linked log path refused.");
                var length = file?.BaseStream.Length ?? (File.Exists(log) ? new FileInfo(log).Length : 0);
                if (length + bytes > maxBytes)
                {
                    if (file != null) { await file.DisposeAsync(); file = null; }
                    if (!LaunchService.RotateLogs(log, LaunchService.OlderGameLogs, allowReaders: true))
                        throw new IOException("Log rotation failed; logging stopped at the size limit.");
                }
                file ??= new StreamWriter(new FileStream(log, FileMode.Append, FileAccess.Write, FileShare.ReadWrite | FileShare.Delete), new UTF8Encoding(false)) { AutoFlush = true };
                await file.WriteLineAsync(text);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* never stop the game over logging */ }
        finally { if (file != null) await file.DisposeAsync(); }
    }
}
