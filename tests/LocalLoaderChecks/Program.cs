using System.Diagnostics;
using System.Text.Json;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

if (args.FirstOrDefault() == "--echo")
{
    File.WriteAllText(args[1], JsonSerializer.Serialize(new { Arguments = args.Skip(2).ToArray(), Directory = Environment.CurrentDirectory }));
    return;
}

if (!OperatingSystem.IsWindows()) throw new PlatformNotSupportedException("These checks exercise Windows process launching.");
var root = Path.Combine(Path.GetTempPath(), "AmericasLoaderChecks-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(root);
var checks = 0;
void Check(bool condition, string message)
{
    if (!condition) throw new Exception(message);
    checks++;
}
void Reject(LocalLoader loader, string message)
{
    try { LocalLoaderService.CreateStartInfo(loader); }
    catch (ArgumentException) { checks++; return; }
    catch (IOException) { checks++; return; }
    throw new Exception(message);
}
async Task<int> Run(LocalLoader loader)
{
    using var process = Process.Start(LocalLoaderService.CreateStartInfo(loader))!;
    using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
    try { await process.WaitForExitAsync(timeout.Token); }
    catch { if (!process.HasExited) process.Kill(true); throw; }
    return process.ExitCode;
}

try
{
    var legacy = JsonSerializer.Deserialize<AppConfig>("{\"GameFolder\":\"existing\"}")!;
    Check(legacy.LocalLoaders.Count == 0 && legacy.GameFolder == "existing", "Old settings must remain compatible.");
    var self = Environment.ProcessPath!;
    var report = Path.Combine(root, "exe-result.json");
    var values = new[] { "with spaces", "embedded\"quote", "& echo should-not-run", "%PATH%", "!bang!", "trailing slash\\", "", "日本語" };
    var exe = new LocalLoader { Name = "Executable", FilePath = self, WorkingDirectory = root, ShowConsole = false,
        Arguments = new[] { "--echo", report }.Concat(values).ToList() };
    Check(!LocalLoaderService.CreateStartInfo(exe).UseShellExecute, "Executables must bypass the shell.");
    Check(await Run(exe) == 0, "Executable should finish successfully.");
    using (var data = JsonDocument.Parse(File.ReadAllText(report)))
    {
        Check(data.RootElement.GetProperty("Arguments").EnumerateArray().Select(v => v.GetString()).SequenceEqual(values), "Executable arguments changed or were interpreted by a shell.");
        Check(data.RootElement.GetProperty("Directory").GetString() == root, "Working directory was not applied.");
    }
    Check(LocalLoaderService.CreateStartInfo(new LocalLoader { Name = "Default directory", FilePath = self }).WorkingDirectory == Path.GetDirectoryName(self), "Default working directory must be the loader's directory.");
    foreach (var extension in new[] { ".bat", ".cmd", ".CMD" })
    {
        // Exercise spaces, shell metacharacters, percent expansion, and delayed expansion in the file path.
        var directory = Path.Combine(root, "loader & %PATH% ! spaced");
        Directory.CreateDirectory(directory);
        var scriptPath = Path.Combine(directory, "loader" + extension);
        File.WriteAllText(scriptPath, "@echo off\r\n> \"%~1\" echo(%~2\r\n>> \"%~1\" cd\r\nexit /b 7\r\n");
        var output = Path.Combine(root, "batch-result.txt");
        var loader = new LocalLoader { Name = "Batch", FilePath = scriptPath, WorkingDirectory = root, ShowConsole = false,
            Arguments = new() { "batch-result.txt", "hello with spaces" } };
        Check(await Run(loader) == 7, "Batch exit code must propagate.");
        var lines = File.ReadAllLines(output);
        Check(lines[0] == "hello with spaces" && string.Equals(lines[1], root, StringComparison.OrdinalIgnoreCase), "Batch arguments or working directory were changed: " + JsonSerializer.Serialize(lines));
        foreach (var bad in new[] { "\"", "%PATH%", "!bad!", "^", "&", "|", "<", ">", "\r", "\n", "\0" })
        {
            loader.Arguments = new() { bad };
            Reject(loader, "Unsafe batch syntax accepted: " + bad);
        }
        loader.Arguments = new() { "plain" };
        var restored = JsonSerializer.Deserialize<AppConfig>(JsonSerializer.Serialize(new AppConfig { LocalLoaders = new() { loader } }))!;
        Check(restored.LocalLoaders.Single().FilePath == scriptPath && restored.LocalLoaders.Single().Arguments.Single() == "plain", "Saved loader did not round trip.");
    }
    foreach (var path in new[] { "relative.exe", @"C:relative.exe", @"\\server\share\loader.exe", @"\\?\C:\loader.exe", "//server/share/loader.exe", @"/\server\share\loader.exe", @"\\.\C:\loader.exe", @"\\?\UNC\server\share\loader.exe", Path.Combine(root, "missing.exe") })
        Reject(new LocalLoader { Name = "Invalid path", FilePath = path }, "Invalid path accepted: " + path);
    var unsupported = Path.Combine(root, "loader.ps1");
    File.WriteAllText(unsupported, "# not executable");
    Reject(new LocalLoader { Name = "Wrong type", FilePath = unsupported }, "Unsupported file type accepted.");
    Reject(new LocalLoader { Name = "", FilePath = self }, "Empty name accepted.");
    Reject(new LocalLoader { Name = "Missing folder", FilePath = self, WorkingDirectory = Path.Combine(root, "missing") }, "Missing working folder accepted.");
    Console.WriteLine($"PASS: {checks} local loader checks (actual .exe, .bat, and .cmd execution).");
}
finally
{
    // Only remove this harness's uniquely named temporary directory.
    if (Path.GetDirectoryName(root) == Path.GetTempPath().TrimEnd(Path.DirectorySeparatorChar))
        Directory.Delete(root, recursive: true);
}
