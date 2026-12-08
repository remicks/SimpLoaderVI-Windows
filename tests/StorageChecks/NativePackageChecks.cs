// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.IO.Compression;
using System.Text.Json;
using System.Security.Cryptography;
using System.Diagnostics;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

internal static class NativePackageChecks
{
    public static void Run(string root, Action<bool, string> check)
    {
        var previous = RunnerService.CustomRunnersRoot;
        RunnerService.CustomRunnersRoot = Path.Combine(root, "native package storage");
        try
        {
            var profile = new RunnerProfile { Id = "custom-native-fixture", Name = "Native fixture", GitUrl = "https://github.com/example/larp", RepositoryKind = "larp", Exe = @"target\release\larp.exe" };
            var bytes = File.ReadAllBytes(Environment.ProcessPath!); // Windows x64 apphost; never executed as the fake runtime.
            string Zip(string name, bool valid = true, bool helper = true, bool wrapped = true)
            {
                var archive = Path.Combine(root, name + ".zip");
                using var zip = ZipFile.Open(archive, ZipArchiveMode.Create);
                var prefix = wrapped ? "Larp/" : "";
                void Text(string file, string text) { using var writer = new StreamWriter(zip.CreateEntry(prefix + file).Open()); writer.Write(text); }
                using (var stream = zip.CreateEntry(prefix + "bin/larp.exe").Open()) stream.Write(valid ? bytes : new byte[] { 1, 2, 3 });
                Text("bin/shader-replace/test.dxil", "shader fixture");
                Text("series-s.cmd", "@echo off\r\npowershell -NoProfile -File \"%~dp0bin\\launch.ps1\"\r\n");
                Text("series-x.cmd", "@echo off\r\n>\"%~dp0reached.txt\" echo reached\r\n>\"%~dp0working.txt\" cd\r\nexit /b 7\r\n");
                Text("configure.cmd", "@echo off\r\nexit /b 0\r\n");
                Text("2b-Optional-Defender-Exclusion-RunAsAdmin.bat", "@echo off\r\nexit /b 99");
                Text("update-from-old-folder.cmd", "@echo off\r\nexit /b 99");
                if (helper) Text("bin/launch.ps1", "# fixture only; never execute");
                Text("options.ini", "user=default\n"); return archive;
            }
            NativePackages.Asset Asset(string file, string version = "fixture-v1") => new(version, false, Path.GetFileName(file), "https://github.com/example/larp/releases/download/" + version + "/" + Path.GetFileName(file), new FileInfo(file).Length, Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(file))));
            bool Refused(Action action) { try { action(); return false; } catch (Exception ex) when (ex is IOException or InvalidDataException or InvalidOperationException or BadImageFormatException) { return true; } }
            var package = Zip("native-full"); NativePackages.InstallArchive(profile, package, Asset(package));
            var manifest = NativePackages.Read(profile)!; var home = NativePackages.DirectoryFor(profile);
            check(NativePackages.ActiveExe(profile) == Path.Combine(home, "Larp", "bin", "larp.exe"), "A wrapped ZIP must retain its runtime path rather than looking in target/release.");
            check(manifest.Layout.Launchers.Count == 3 && manifest.Layout.ConfigureScripts.Single() == @"Larp\configure.cmd", "Native discovery must expose Series S/X and exe, with configuration kept separate.");
            check(!manifest.Layout.Launchers.Any(x => x.Contains("Defender") || x.Contains("update")), "Maintenance/security-changing scripts must not become launch choices.");
            check(NativePackages.DefaultLoader(profile).FilePath.Length == 0, "Ambiguous Series S/X launchers must require an explicit choice.");
            var s = NativePackages.EntryPath(profile, @"Larp\series-s.cmd");
            var loader = new LocalLoader { Id = NativePackages.LoaderId(profile), Name = profile.Name, FilePath = s };
            NativePackages.ValidateLaunch(profile, loader);
            var start = LocalLoaderService.CreateStartInfo(loader);
            check(start.WorkingDirectory == Path.GetDirectoryName(s) && start.FileName.EndsWith("cmd.exe", StringComparison.OrdinalIgnoreCase), "Packaged CMD launch must use its own folder and the guarded system interpreter.");
            var x = NativePackages.EntryPath(profile, @"Larp\series-x.cmd");
            using (var process = Process.Start(LocalLoaderService.CreateStartInfo(new LocalLoader { Name = "Installed CMD fixture", FilePath = x, ShowConsole = false }))!)
            {
                if (!process.WaitForExit(10000)) { process.Kill(true); throw new Exception("Installed CMD fixture timed out."); }
                check(process.ExitCode == 7 && File.ReadAllText(Path.Combine(Path.GetDirectoryName(x)!, "reached.txt")).Trim() == "reached", "An installed packaged CMD must actually be reachable and execute from the resolved path.");
                check(File.ReadAllText(Path.Combine(Path.GetDirectoryName(x)!, "working.txt")).Trim().Equals(Path.GetDirectoryName(x), StringComparison.OrdinalIgnoreCase), "Actual packaged CMD execution must preserve its working directory, including spaces.");
            }
            check(Refused(() => NativePackages.EntryPath(profile, "../escape.cmd")), "An unregistered/escaping launcher must be refused.");
            var protectedFolders = NativePackages.Protection(); SafeStorage.ProtectManagedRuntimeFolders(protectedFolders.Roots, protectedFolders.Data);
            check(SafeStorage.ProblemWithOwnedDelete(home, NativePackages.Root) != null, "Broad cleanup must preserve installed native runtimes and their data.");
            check(SafeStorage.ProblemWithCustomFolder(RunnerService.CustomRunnersRoot) == null, "An existing dedicated source root must remain usable after native installation.");
            check(SafeStorage.ProblemWithRegisteredDataFolder(Path.Combine(home, "Larp", "data")) == null && SafeStorage.ProblemWithRegisteredDataFolder(home) != null, "Only native data subfolders, never the whole runtime, may be registered as saves/mods.");
            File.WriteAllText(Path.Combine(home, "Larp", "options.ini"), "user=keep\n");
            File.WriteAllText(Path.Combine(home, "Larp", "game-dir.txt"), "user game path");
            Directory.CreateDirectory(Path.Combine(home, "Larp", "data")); File.WriteAllText(Path.Combine(home, "Larp", "data", "save.bin"), "preserve");
            NativePackages.InstallArchive(profile, package, Asset(package, "fixture-v2"));
            check(File.ReadAllText(Path.Combine(home, "Larp", "options.ini")) == "user=keep\n" && File.ReadAllText(Path.Combine(home, "Larp", "game-dir.txt")) == "user game path" && File.ReadAllText(Path.Combine(home, "Larp", "data", "save.bin")) == "preserve", "A full-package update must preserve options, configured game path and saves.");
            var invalid = Zip("invalid-runtime", valid: false);
            check(Refused(() => NativePackages.InstallArchive(profile, invalid, Asset(invalid))) && NativePackages.Read(profile)!.Version == "fixture-v2", "Invalid PE/source payloads must not replace a working runtime.");
            var incomplete = Zip("missing-helper", helper: false);
            check(Refused(() => NativePackages.InstallArchive(profile, incomplete, Asset(incomplete))) && File.Exists(s), "A missing PowerShell launcher helper must fail before publishing.");
            check(Refused(() => NativePackages.InstallArchive(profile, package, Asset(package) with { Sha256 = new string('0', 64) })), "Checksum mismatch must keep the old installation.");
            var changedLayout = Zip("different-root", wrapped: false);
            check(Refused(() => NativePackages.InstallArchive(profile, changedLayout, Asset(changedLayout))), "A layout-changing update must not strand existing data-folder registrations.");
            var collision = Path.Combine(home, "Larp", "user-file.txt"); File.WriteAllText(collision, "private user file");
            var collidingPackage = Zip("colliding-package");
            using (var zip = ZipFile.Open(collidingPackage, ZipArchiveMode.Update))
            using (var writer = new StreamWriter(zip.CreateEntry("Larp/user-file.txt").Open())) writer.Write("new package file");
            check(Refused(() => NativePackages.InstallArchive(profile, collidingPackage, Asset(collidingPackage))) && File.ReadAllText(collision) == "private user file", "An update must not overwrite an untracked user file with new package content.");
            var shader = Path.Combine(home, "Larp", "bin", "shader-replace", "test.dxil"); File.Move(shader, shader + ".kept");
            try { check(NativePackages.ActiveExe(profile) == null, "An empty shader directory must not be reported installed."); }
            finally { File.Move(shader + ".kept", shader); }
            File.AppendAllText(s, "rem user edit\n");
            check(Refused(() => NativePackages.InstallArchive(profile, package, Asset(package))) && File.ReadAllText(s).Contains("user edit"), "An edited packaged script must not be silently overwritten.");
            var build = Path.Combine(root, "bare-native-build"); Directory.CreateDirectory(build); File.WriteAllBytes(Path.Combine(build, "larp.exe"), bytes);
            check(Refused(() => NativePackages.PublishBuild(profile, Path.Combine(build, "larp.exe"), "source", default)), "A source-built exe without shaders must never be advertised as a complete installation.");
            var json = JsonSerializer.Serialize(new[] { new { draft = false, tag_name = "v1", prerelease = false, assets = new[] { new { name = "larp-windows-FULL.zip", size = 100L, digest = "sha256:" + new string('a', 64), browser_download_url = "https://github.com/example/larp/releases/download/v1/full.zip" }, new { name = "larp-windows-UPDATE.zip", size = 50L, digest = "sha256:" + new string('b', 64), browser_download_url = "https://github.com/example/larp/releases/download/v1/update.zip" }, new { name = "larp-linux-FULL.zip", size = 100L, digest = "sha256:" + new string('c', 64), browser_download_url = "https://github.com/example/larp/releases/download/v1/linux.zip" } } } });
            check(NativePackages.ParseAssets(json, "example/larp").Count == 1, "Release selection must exclude UPDATE and Linux archives.");
            check(NativePackages.ParseAssets(json.Replace("github.com/example/larp/releases/download", "github.com/other/repo/releases/download"), "example/larp").Count == 0, "Release assets must belong to the selected repository.");
            check(NativePackages.ParseAssets(json.Replace("sha256:", "missing:"), "example/larp").Count == 0, "Unverifiable release assets must not be installed silently.");
            profile.NativeLaunch = loader;
            loader.GameExecutable = "private-native-game-path-marker";
            var export = Path.Combine(root, "native-preferences.zip");
            var config = new AppConfig { CustomRunnerProfiles = [profile] };
            SettingsTransfer.Export(config, Path.Combine(root, "no-launch-options.json"), export);
            using (var zip = ZipFile.OpenRead(export))
            using (var reader = new StreamReader(zip.GetEntry("config.json")!.Open()))
                check(!reader.ReadToEnd().Contains("private-native-game-path-marker"), "Preferences transfers must not disclose nested native game paths.");
            var imported = SettingsTransfer.Import(export, config);
            check(imported.Config.CustomRunnerProfiles.Single().NativeLaunch?.GameExecutable == loader.GameExecutable, "Importing repository preferences must preserve this machine's native launch settings.");
            RunLive(root, check);
        }
        finally { SafeStorage.ProtectManagedRuntimeFolders([], []); RunnerService.CustomRunnersRoot = previous; }
    }
    private static void RunLive(string root, Action<bool, string> check)
    {
        var fixture = Environment.GetEnvironmentVariable("SIMPLOADER_NATIVE_TEST_ARCHIVES");
        if (string.IsNullOrEmpty(fixture)) return;
        using var document = JsonDocument.Parse(File.ReadAllText(fixture));
        var index = 0;
        foreach (var file in document.RootElement.EnumerateArray())
        {
            var profile = new RunnerProfile { Id = "custom-live-" + index++, Name = "Live package fixture", RepositoryKind = "larp", GitUrl = "https://github.com/" + file.GetProperty("repository").GetString() };
            var asset = new NativePackages.Asset(file.GetProperty("tag").GetString()!, false, file.GetProperty("name").GetString()!, file.GetProperty("url").GetString()!, file.GetProperty("bytes").GetInt64(), file.GetProperty("sha256").GetString()!);
            NativePackages.InstallArchive(profile, file.GetProperty("archive").GetString()!, asset);
            var runtime = NativePackages.Read(profile)!;
            check(NativePackages.ActiveExe(profile) != null && runtime.Layout.ConfigureScripts.Count == 1, "A real official complete package must extract into a reachable runtime layout.");
            check(runtime.Layout.Launchers.Any(x => Path.GetFileName(x).Equals("series-s.cmd", StringComparison.OrdinalIgnoreCase)) && runtime.Layout.Launchers.Any(x => Path.GetFileName(x).Equals("series-x.cmd", StringComparison.OrdinalIgnoreCase)), "Real release packages must retain their Series S/X CMD launchers.");
            var companion = runtime.Files.First(x => Path.GetExtension(x.Path).Equals(".dll", StringComparison.OrdinalIgnoreCase));
            var companionPath = Path.Combine(NativePackages.DirectoryFor(profile), companion.Path); File.Move(companionPath, companionPath + ".kept");
            var companionMissing = false;
            try
            {
                var configured = new LocalLoader { Id = NativePackages.LoaderId(profile), Name = profile.Name, FilePath = NativePackages.EntryPath(profile, runtime.Layout.RuntimeExe), LarpRuntime = true };
                try { NativePackages.ValidateLaunch(profile, configured); } catch (Exception ex) when (ex is InvalidDataException or IOException) { companionMissing = true; }
                check(companionMissing, "Launch validation must catch a missing packaged DLL before starting any program.");
            }
            finally { File.Move(companionPath + ".kept", companionPath); }
            var executable = NativePackages.EntryPath(profile, runtime.Layout.RuntimeExe);
            var sdl = Path.Combine(Path.GetDirectoryName(executable)!, "SDL3.dll");
            if (!File.Exists(sdl)) check(!LocalLoaderService.RequiresSdl3(executable), "A real statically linked LarpCity runtime must not falsely require SDL3.dll.");
            if (LocalLoaderService.RequiresSdl3(executable))
            {
                File.Move(sdl, sdl + ".kept");
                try { check(NativePackages.ActiveExe(profile) == null, "A real dynamically linked runtime with missing SDL must not be reported installed/ready."); }
                finally { File.Move(sdl + ".kept", sdl); }
            }
            // Patch only this disposable PE fixture's import name; never execute it.
            var original = File.ReadAllBytes(executable); var patched = original.ToArray();
            int importOffset;
            using (var pe = new System.Reflection.PortableExecutable.PEReader(new MemoryStream(original)))
            {
                var table = pe.PEHeaders.PEHeader!.ImportTableDirectory;
                var descriptor = pe.GetSectionData(table.RelativeVirtualAddress).GetReader(); descriptor.Offset = 12;
                var nameRva = descriptor.ReadInt32();
                var section = pe.PEHeaders.SectionHeaders.Single(x => nameRva >= x.VirtualAddress && nameRva < x.VirtualAddress + Math.Max(x.VirtualSize, x.SizeOfRawData));
                importOffset = section.PointerToRawData + nameRva - section.VirtualAddress;
            }
            System.Text.Encoding.ASCII.GetBytes("SDL3.dll\0").CopyTo(patched, importOffset);
            File.WriteAllBytes(executable, patched);
            var heldSdl = File.Exists(sdl); if (heldSdl) File.Move(sdl, sdl + ".kept");
            try { check(LocalLoaderService.RequiresSdl3(executable) && NativePackages.ActiveExe(profile) == null, "A PE fixture importing SDL3 must be rejected when that dependency is absent."); }
            finally { File.WriteAllBytes(executable, original); if (heldSdl) File.Move(sdl + ".kept", sdl); }
            var series = NativePackages.EntryPath(profile, runtime.Layout.Launchers.First(x => Path.GetFileName(x).Equals("series-x.cmd", StringComparison.OrdinalIgnoreCase)));
            var loader = new LocalLoader { Id = NativePackages.LoaderId(profile), Name = "Native fixture", FilePath = series };
            var setupRequired = false;
            try { NativePackages.ValidateLaunch(profile, loader); } catch (InvalidDataException ex) { setupRequired = ex.Message.Contains("configure.cmd"); }
            check(setupRequired, "A real unconfigured Series X launcher must explain the missing setup before it is started.");
            var game = Path.Combine(root, "live-fixture-game"); Directory.CreateDirectory(game); File.WriteAllText(Path.Combine(game, "game_scarlett_master.exe"), "fixture, never executed");
            File.WriteAllText(Path.Combine(Path.GetDirectoryName(series)!, "game-dir.txt"), game);
            NativePackages.ValidateLaunch(profile, loader);
            check(LocalLoaderService.CreateStartInfo(loader).WorkingDirectory == Path.GetDirectoryName(series), "The real configured CMD must retain its own working folder without a second game-path argument.");
            Console.WriteLine("LIVE ARCHIVE PASS (scripts not executed): " + asset.Name + "; runtime=" + runtime.Layout.RuntimeExe + "; launchers=" + string.Join(", ", runtime.Layout.Launchers));
        }
    }
}
