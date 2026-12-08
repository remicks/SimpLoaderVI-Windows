using System.Diagnostics;
using System.Text.Json;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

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
    if (OperatingSystem.IsWindows())
    {
        var runtimeFolder = Path.Combine(root, "native-runtime"); Directory.CreateDirectory(runtimeFolder);
        var nativeExe = Path.Combine(runtimeFolder, "larp.exe"); File.WriteAllText(nativeExe, "not executable; argument validation only");
        var gameExe = Path.Combine(root, "game.exe"); File.WriteAllText(gameExe, "fixture");
        Directory.CreateDirectory(Path.Combine(runtimeFolder, "shader-replace"));
        File.WriteAllText(Path.Combine(runtimeFolder, "shader-replace", "test.dxil"), "fixture");
        File.WriteAllText(Path.Combine(runtimeFolder, "SDL3.dll"), "fixture");
        Directory.CreateDirectory(Path.Combine(runtimeFolder, "dlss"));
        Directory.CreateDirectory(Path.Combine(runtimeFolder, "fsr"));
        var native = new LocalLoader { Name = "Native Larp", FilePath = nativeExe, LarpRuntime = true, GameExecutable = gameExe, DataDirectory = Path.Combine(root, "larp-data"), CacheDirectory = Path.Combine(root, "larp-cache"), ConsoleModel = "series-x", FrameRate = 60 };
        var old = Environment.GetEnvironmentVariable("LARP_TEST_INHERITED");
        try {
            Environment.SetEnvironmentVariable("LARP_TEST_INHERITED", "must not leak");
            using (var cancelled = new CancellationTokenSource())
            {
                cancelled.Cancel(); var refused = false;
                try { LocalLoaderService.InspectLarpRuntime(nativeExe, cancelled.Token); } catch (OperationCanceledException) { refused = true; }
                Check(refused, "Cancelled runtime inspection must stop before filesystem validation.");
                refused = false;
                try { LocalLoaderService.CreateStartInfo(native, cancelled.Token); } catch (OperationCanceledException) { refused = true; }
                Check(refused, "Cancelled launch validation must not return a start definition.");
            }
            for (var i = 0; i < 1000; i++) File.WriteAllText(Path.Combine(runtimeFolder, "shader-replace", $"fixture-{i}.dxil"), "fixture");
            var timer = Stopwatch.StartNew();
            var inspected = await Task.Run(() => LocalLoaderService.InspectLarpRuntime(nativeExe)); timer.Stop();
            Check(inspected.Shaders == Path.Combine(runtimeFolder, "shader-replace"), "Large runtime inspection must preserve the chosen package identity.");
            Console.WriteLine($"Native runtime fixture: 1,001 shader files inspected in {timer.ElapsedMilliseconds} ms (local filesystem; not a UI/FPS benchmark).");
            for (var i = 0; i < 1000; i++) File.Delete(Path.Combine(runtimeFolder, "shader-replace", $"fixture-{i}.dxil"));
            var start = LocalLoaderService.CreateStartInfo(native);
            Check(start.ArgumentList.SequenceEqual(new[] { "run", gameExe, "--execute", "--console", "series-x" }) && !start.UseShellExecute, "Native Larp uses argument list and explicit console model.");
            Check(!start.Environment.ContainsKey("LARP_TEST_INHERITED") && start.Environment["LARP_DATA_DIR"] == native.DataDirectory && start.Environment["LARP_CACHE_DIR"] == native.CacheDirectory && start.Environment["LARP_FRAME_RATE"] == "60", "Native Larp clears inherited settings and applies only explicit profile values.");
            native.WorkingDirectory = root;
            var outside = LocalLoaderService.CreateStartInfo(native);
            Check(outside.Environment["LARP_SHADER_REPLACE"] == Path.Combine(runtimeFolder, "shader-replace") && outside.Environment["LARP_DLSS_PATH"] == Path.Combine(runtimeFolder, "dlss") && outside.Environment["LARP_FSR_PATH"] == Path.Combine(runtimeFolder, "fsr"), "Runtime companion paths remain absolute when working outside the runtime.");
            File.Delete(Path.Combine(runtimeFolder, "SDL3.dll")); Reject(native, "Incomplete runtime without SDL accepted.");
            File.WriteAllText(Path.Combine(runtimeFolder, "SDL3.dll"), "fixture");
            File.WriteAllText(Path.Combine(runtimeFolder, "shader-replace", "test.dxil"), ""); Reject(native, "Empty replacement shader accepted.");
            File.WriteAllText(Path.Combine(runtimeFolder, "shader-replace", "test.dxil"), "fixture");
            Directory.Move(Path.Combine(runtimeFolder, "shader-replace"), Path.Combine(runtimeFolder, "kept-shaders")); Reject(native, "Missing shader directory accepted.");
            Directory.Move(Path.Combine(runtimeFolder, "kept-shaders"), Path.Combine(runtimeFolder, "shader-replace"));
            Check(!Directory.Exists(native.DataDirectory) && !Directory.Exists(native.CacheDirectory), "Runtime preflight must remain read only.");
            native.CacheDirectory = native.DataDirectory; Reject(native, "Overlapping Larp data/cache accepted.");
            native.CacheDirectory = Path.Combine(root, "larp-cache"); native.DataDirectory = runtimeFolder; Reject(native, "Mutable data inside runtime installation accepted.");
            native.DataDirectory = Path.Combine(root, "larp-data"); native.FrameRate = 0; Reject(native, "Invalid native frame rate accepted.");
            native.FrameRate = 30; native.Arguments = ["--unknown"]; Reject(native, "Unreviewed extra Larp arguments accepted.");
            native.Arguments = []; native.FilePath = self; Reject(native, "Generic executable accepted as native Larp runtime.");
        } finally { Environment.SetEnvironmentVariable("LARP_TEST_INHERITED", old); }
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
