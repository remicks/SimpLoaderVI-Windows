// SPDX-License-Identifier: GPL-3.0-only
using System.Text;
using System.Diagnostics;
using System.IO;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

internal static class NativeDiagnosticChecks
{
    public static void Run(string root, Action<bool, string> check)
    {
        var home = Path.Combine(root, "native diagnostic fixture"); var data = Path.Combine(home, "data");
        var bin = Path.Combine(home, "bin"); Directory.CreateDirectory(bin);
        var exe = Path.Combine(bin, "larp.exe"); File.WriteAllText(exe, "fixture, not executable");
        var game = Path.Combine(root, "diagnostic game"); Directory.CreateDirectory(game);
        var gameExe = Path.Combine(game, "game_scarlett_master.exe"); File.WriteAllText(gameExe, "fixture");
        var local = new LocalLoader { Name = "Native", FilePath = exe, LarpRuntime = true, GameExecutable = gameExe, DataDirectory = data };
        var target = NativeRunDiagnostics.Resolve(local)!;
        check(target.Home == home && target.Data == data && target.Game == gameExe, "Direct diagnostics retain the selected runtime, game and data identities.");
        check(NativeRunDiagnostics.InspectGame(target).Status == "Missing", "Missing appdata0.rpf is explained before launch.");
        File.WriteAllText(Path.Combine(game, "appdata0.rpf"), "fixture");
        check(NativeRunDiagnostics.InspectGame(target).Status == "Ready", "Presence checks do not invent content verification.");
        Directory.CreateDirectory(Path.Combine(game, "data", "ttdb"));
        check(NativeRunDiagnostics.InspectGame(target).Detail.Contains("ttdb_graphics.ttpf"), "An incomplete known texture folder is explained.");
        Directory.CreateDirectory(Path.Combine(game, "data", "ttdb", "graphics")); File.WriteAllText(Path.Combine(game, "data", "ttdb", "graphics", "ttdb_graphics.ttpf"), "fixture");
        NativeRunDiagnostics.ValidateGame(target);
        check(!Directory.Exists(data), "Readiness never creates the runtime data folder.");
        File.WriteAllText(Path.Combine(home, "series-x.cmd"), "rem fixture only"); File.WriteAllText(Path.Combine(home, "game-dir.txt"), game);
        var script = NativeRunDiagnostics.Resolve(new LocalLoader { FilePath = Path.Combine(home, "series-x.cmd") });
        check(script?.Game == gameExe && script.Home == home, "Configured scripts reuse game-dir.txt without another entered path.");
        File.WriteAllText(Path.Combine(home, "launcher.cmd"), "rem fixture only");
        check(NativeRunDiagnostics.Resolve(new LocalLoader { FilePath = Path.Combine(home, "launcher.cmd") })?.Game == null, "The package GUI must remain openable to configure or repair its game path.");
        File.WriteAllText(Path.Combine(home, "configure.cmd"), "rem fixture only");
        check(NativeRunDiagnostics.Resolve(new LocalLoader { FilePath = Path.Combine(home, "configure.cmd") }) == null, "Configuration is never blocked by game-launch preflight.");
        check(NativeRunDiagnostics.Resolve(new LocalLoader { FilePath = @"\\server\share\larp.exe", LarpRuntime = true }) == null, "Diagnostics do not probe network runtime paths.");
        var empty = NativeRunDiagnostics.Capture(target);
        check(empty.Finish().Contains("No new recognized") && !Directory.Exists(data), "Missing logs neither create data nor claim successful game startup.");
        Directory.CreateDirectory(Path.Combine(data, "7952987A")); Directory.CreateDirectory(Path.Combine(home, "logs"));
        var crash = Path.Combine(data, "7952987A", "crashes.log"); var play = Path.Combine(home, "logs", "play.log");
        const string texture = "larp: unhandled exception 0x80000003 at larp-image-b99f876b74d4a77f.dll+0x3e42541\n";
        File.WriteAllText(crash, texture);
        var old = NativeRunDiagnostics.Capture(target);
        check(!old.Finish().Contains("texture-database"), "Historical crashes are not reused as current-session evidence.");
        File.AppendAllText(crash, "frame amdxc64.dll+0x1234\n");
        var amd = old.Finish();
        check(amd.Contains("sampled") && !amd.Contains("AMD's shader compiler") && !amd.Contains("texture-database"), "A fresh AMD stack frame alone does not identify a faulting module.");
        var wait = NativeRunDiagnostics.Capture(target);
        File.AppendAllText(crash, "thread dump\nframe amdxc64.dll+0x01\nhost GPU failure: card wait for the relay exceeded LARP_CARD_WAIT_BOUND_S after 30 s; no debug layer messages\nexit 0x887A0005\n");
        var timeout = wait.Finish();
        check(timeout.Contains("runner reported a host GPU relay wait timeout") && timeout.Contains("sampled") &&
              !timeout.Contains("reports a DXGI graphics-device reset") && !timeout.Contains("AMD's shader compiler"), "Timeout, exit code and sampled frames are not misreported as a reset or AMD fault.");
        var reset = NativeRunDiagnostics.Capture(target);
        File.AppendAllText(crash, "0x887A0007\n");
        check(reset.Finish().Contains("reports a DXGI graphics-device reset") && !reset.Finish().Contains("relay wait timeout"), "A fresh bare reset code is distinct from prior timeout evidence.");
        var fresh = NativeRunDiagnostics.Capture(target); File.AppendAllText(crash, texture);
        check(fresh.Finish().Contains("texture-database"), "A new crash in the documented title image receives targeted advice.");
        var other = NativeRunDiagnostics.Capture(target); File.AppendAllText(crash, texture.Replace("b99f876b74d4a77f", "0000000000000000"));
        check(!other.Finish().Contains("texture-database"), "Offsets from another title image are not assigned this title's advice.");
        var loaded = NativeRunDiagnostics.Capture(target); File.AppendAllText(crash, "loaded amdxc64.dll successfully\n");
        check(!loaded.Finish().Contains("AMD's shader compiler"), "A normal DLL load is not a crash report.");
        var shortened = NativeRunDiagnostics.Capture(target); File.WriteAllText(crash, texture);
        check(shortened.Finish().Contains("shortened") && !shortened.Finish().Contains("texture-database"), "A shortened log cannot establish session-only evidence.");
        var replaced = NativeRunDiagnostics.Capture(target); File.WriteAllText(crash, new string('x', 500) + "\n" + texture);
        check(replaced.Finish().Contains("replaced") && !replaced.Finish().Contains("texture-database"), "A rewritten prefix is treated as an incomplete session, even if the file grows.");
        File.WriteAllText(play, "first\n", Encoding.Unicode);
        var unicode = NativeRunDiagnostics.Capture(target); File.AppendAllText(play, "WaterTarget: no host copy\n", Encoding.Unicode);
        check(unicode.Finish().Contains("water render target"), "PowerShell-style UTF-16 logs retain complete appended lines.");
        var odd = Path.Combine(root, "partial unicode"); Directory.CreateDirectory(Path.Combine(odd, "logs"));
        File.WriteAllBytes(Path.Combine(odd, "logs", "play.log"), [255, 254, 65]);
        var oddSession = NativeRunDiagnostics.Capture(new(odd, Path.Combine(odd, "data"), null));
        check(oddSession.Finish().Contains("No new recognized"), "An unchanged incomplete UTF-16 file is not read beyond its end.");
        var huge = NativeRunDiagnostics.Capture(target);
        File.AppendAllText(crash, new string('x', 140000) + "\nE_OUTOFMEMORY\n");
        var bounded = huge.Finish();
        check(bounded.Contains("memory pressure") && bounded.Contains("inspection limit") && bounded.Length < 1800, "Log inspection is bounded and reports truncated evidence without losing tail failures.");
        using var cancelled = new CancellationTokenSource(); cancelled.Cancel();
        var didCancel = false; try { huge.Finish(cancelled.Token); } catch (OperationCanceledException) { didCancel = true; }
        check(didCancel, "Native session inspection honors cancellation.");
        var partialPath = Path.Combine(root, "partial native"); Directory.CreateDirectory(Path.Combine(partialPath, "logs"));
        var partial = Path.Combine(partialPath, "logs", "play.log"); File.WriteAllText(partial, "old incomplete ");
        var partialSession = NativeRunDiagnostics.Capture(new(partialPath, Path.Combine(partialPath, "data"), null));
        File.AppendAllText(partial, "amdxc64.dll+0x123\n");
        check(!partialSession.Finish().Contains("AMD's shader compiler"), "An old incomplete log line is not made current by a new suffix.");
        var runHome = Path.Combine(root, "native executed cmd"); Directory.CreateDirectory(Path.Combine(runHome, "bin")); Directory.CreateDirectory(Path.Combine(runHome, "logs"));
        File.WriteAllText(Path.Combine(runHome, "bin", "larp.exe"), "never executed");
        var cmd = Path.Combine(runHome, "series-s.cmd"); File.WriteAllText(cmd, "@echo off\r\n>>\"%~dp0logs\\play.log\" echo WaterTarget: no host copy\r\nexit /b 7\r\n");
        File.WriteAllText(Path.Combine(runHome, "game-dir.txt"), game);
        var runLoader = new LocalLoader { Name = "Native log fixture", FilePath = cmd, ShowConsole = false };
        var runTarget = NativeRunDiagnostics.Resolve(runLoader)!; NativeRunDiagnostics.ValidateGame(runTarget);
        var runSession = NativeRunDiagnostics.Capture(runTarget);
        using (var process = Process.Start(LocalLoaderService.CreateStartInfo(runLoader))!)
        {
            if (!process.WaitForExit(15000)) { process.Kill(true); throw new Exception("Native log fixture timed out."); }
            check(process.ExitCode == 7 && runSession.Finish().Contains("water render target"), "An actual owned fixture CMD produces new-session evidence through the production launch/diagnostic services.");
        }
        check(!File.Exists(Path.Combine(home, "diagnostic-output.json")), "Diagnostics write no output files into the runtime.");
    }
}
