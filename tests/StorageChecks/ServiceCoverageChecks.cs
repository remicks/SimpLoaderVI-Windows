// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using SimpLoaderVI.Services;

// Agility SDK export reading, PortWatch parsing, tool lookup and leftover cleanup. Fixtures under the given root only;
// the PE checks read the system's kernel32.dll and change nothing.
internal static class ServiceCoverageChecks
{
    public static void Run(string root, Action<bool, string> check)
    {
        Directory.CreateDirectory(root);
        Agility(root, check);
        PortStatus(check);
        PortRouteChecks.Run(check);
        Tools(root, check);
        LeftoverCleanup(root, check);
    }

    private static void Agility(string root, Action<bool, string> check)
    {
        var kernel = File.ReadAllBytes(Path.Combine(Environment.SystemDirectory, "kernel32.dll"));
        var names = AgilityService.ExportNames(kernel);
        check(names.Contains("CreateFileW") && names.Count > 500, "A real PE32+ image's exports must be read.");
        check(AgilityService.ReadExportedUInt32(kernel, "D3D12SDKVersion") == null, "A symbol the image does not export has no value.");
        check(AgilityService.ExportNames(new byte[16]).Count == 0, "A too-short image has no exports and does not throw.");
        var notPe = new byte[4096]; notPe[0] = (byte)'M'; notPe[1] = (byte)'Z'; BitConverter.GetBytes(0x7FFF_FFF0).CopyTo(notPe, 0x3C);
        check(AgilityService.ReadExportedUInt32(notPe, "D3D12SDKVersion") == null && AgilityService.ExportNames(notPe).Count == 0,
            "A header pointing outside the file is refused without throwing.");
        var truncated = kernel[..1024];
        check(AgilityService.ReadExportedUInt32(truncated, "CreateFileW") == null, "A cut-off image gives no value instead of throwing.");
        var missing = Path.Combine(root, "no-such.exe");
        check(AgilityService.ExportedSdkVersion(missing) == null && !AgilityService.HasExports(missing), "A missing exe has no exports.");

        var source = Path.Combine(root, "runner-source");
        Directory.CreateDirectory(Path.Combine(source, "src"));
        Directory.CreateDirectory(Path.Combine(source, "target", "release"));
        File.WriteAllText(Path.Combine(source, "src", "main.rs"), "fn main() {}");
        File.WriteAllText(Path.Combine(source, "target", "release", "exports.rs"), "pub static D3D12SDKVersion: u32 = 620;");
        check(!AgilityService.SourceDefinesExports(source), "Build output under target/ is not the runner's own source.");
        File.WriteAllText(Path.Combine(source, "src", "agility.rs"), "#[no_mangle] pub static D3D12SDKVersion: u32 = 620;");
        check(AgilityService.SourceDefinesExports(source), "Exports defined in the source must be found.");
        check(!AgilityService.SourceDefinesExports(Path.Combine(root, "missing-source")), "A missing source folder defines nothing.");
    }

    private static void PortStatus(Action<bool, string> check)
    {
        static string Build(string status, double score, int testers, int evidence, string repo = "") =>
            $$$"""{"status":"{{{status}}}","repo":"{{{repo}}}","testers":{{{testers}}},"withEvidence":{{{evidence}}},"lab":{"score":{{{score}}},"reached":"boots"},"gta":{"fps":42.5,"vramGb":8,"ramGb":16}}""";
        var json = "{\"updated\":\"2026-12-09\",\"builds\":{"
            + "\"a\":" + Build("testing", 61, 30, 20) + ","
            + "\"b\":" + Build("testing", 80, 12, 15) + ","
            + "\"c\":" + Build("testing", 80, 50, 15) + ","
            + "\"few\":" + Build("testing", 99, 99, 9) + ","
            + "\"done\":" + Build("released", 95, 99, 99) + ","
            + "\"retired\":" + Build("testing", 97, 99, 99, "DexNom/VIctory") + ","
            + "\"noscore\":{\"status\":\"testing\",\"withEvidence\":50,\"lab\":{}}}}";
        var report = PortStatusService.Parse(json);
        check(report.UpdatedAt == "2026-12-09", "The data date must be read.");
        check(report.Race.Select(r => r.Name).SequenceEqual(["c", "b", "a"]),
            "Only tested builds with a score and enough evidence count, retired repositories are left out, and ties go to more testers.");
        check(report.Leader?.Name == "c" && report.Race[0].Rank == 1 && report.Race[2].Rank == 3, "Ranks follow the order.");
        check(Math.Abs(report.Top3Average - 73.7) < 0.01, "The top-three average is rounded to one decimal.");
        check(report.Race[0].FpsText.StartsWith("42.5 FPS", StringComparison.Ordinal), "Frame rates are shown from the game numbers.");
        var empty = PortStatusService.Parse("{\"updated\":\"x\"}");
        check(empty.Leader == null && empty.Race.Count == 0 && empty.Top3Average == 0, "Data without builds gives an empty race.");
    }

    private static void Tools(string root, Action<bool, string> check)
    {
        check(string.Equals(ProcessRunner.ResolveTool("cmd"), Path.Combine(Environment.SystemDirectory, "cmd.exe"), StringComparison.OrdinalIgnoreCase),
            "System tools resolve to the system folder.");
        var explicitPath = Path.Combine("tools", "thing.exe");
        check(ProcessRunner.ResolveTool(explicitPath) == explicitPath, "A path with a folder is used as given.");

        var onPath = Path.Combine(root, "on-path");
        var working = Path.Combine(root, "working");
        Directory.CreateDirectory(onPath); Directory.CreateDirectory(working);
        const string tool = "simploadervi-check-tool";
        File.WriteAllText(Path.Combine(working, tool + ".exe"), "");
        var path = Environment.GetEnvironmentVariable("PATH");
        var cwd = Environment.CurrentDirectory;
        try
        {
            Environment.CurrentDirectory = working;
            Environment.SetEnvironmentVariable("PATH", ".;" + onPath + ";" + path);
            check(ProcessRunner.ResolveTool(tool) == null, "A tool in the working folder (or a relative PATH entry) must never be used.");
            check(!DependencyService.IsCommandAvailableAsync(tool).GetAwaiter().GetResult(), "Readiness must not count a tool only the working folder has.");
            File.WriteAllText(Path.Combine(onPath, tool + ".exe"), "");
            check(string.Equals(ProcessRunner.ResolveTool(tool), Path.Combine(onPath, tool + ".exe"), StringComparison.OrdinalIgnoreCase),
                "A tool in an absolute PATH folder is found.");
            check(DependencyService.IsCommandAvailableAsync(tool).GetAwaiter().GetResult(), "Readiness counts a tool on PATH.");
            Environment.SetEnvironmentVariable("PATH", AppContext.BaseDirectory + ";" + path);
            File.Copy(Path.Combine(onPath, tool + ".exe"), Path.Combine(AppContext.BaseDirectory, tool + ".exe"), true);
            try { check(ProcessRunner.ResolveTool(tool) == null, "A same-named file in the app's own folder must never be used."); }
            finally { File.Delete(Path.Combine(AppContext.BaseDirectory, tool + ".exe")); }
        }
        finally
        {
            Environment.CurrentDirectory = cwd;
            Environment.SetEnvironmentVariable("PATH", path);
        }
    }

    private static void LeftoverCleanup(string root, Action<bool, string> check)
    {
        var temp = Path.Combine(root, "temp");
        var app = Path.Combine(root, "app");
        var downloads = Path.Combine(app, "mod-downloads");
        Directory.CreateDirectory(temp); Directory.CreateDirectory(downloads);
        var now = DateTime.UtcNow;
        var old = now - TimeSpan.FromDays(2);
        var hex = new string('a', 32);

        string File_(string folder, string name, DateTime written)
        {
            var p = Path.Combine(folder, name); File.WriteAllText(p, "x"); File.SetLastWriteTimeUtc(p, written); return p;
        }
        string Dir(string folder, string name, DateTime written)
        {
            var p = Path.Combine(folder, name); Directory.CreateDirectory(p); File.WriteAllText(Path.Combine(p, "f"), "x");
            Directory.SetLastWriteTimeUtc(p, written); return p;
        }
        var oldZip = File_(temp, ProductInfo.Name + "-save-" + hex + ".zip", old);
        var oldScript = File_(temp, ProductInfo.Name + "-build-" + hex + ".cmd", old);
        var oldGarage = Dir(temp, ProductInfo.Name + "-savegarage-" + hex, old);
        var fresh = File_(temp, ProductInfo.Name + "-native-" + new string('b', 32) + ".zip", now);
        var update = Dir(temp, ProductInfo.Name + "-update-" + hex, old);
        var foreign = File_(temp, ProductInfo.Name + "-notes.txt", old);
        var oldPreview = Dir(app, "settings-preview-" + hex, old);
        var oldDownload = Dir(downloads, hex, old);
        var other = Dir(app, "saves", old);

        var removed = Leftovers.Clean(temp, app, now);
        check(removed == 5, "Five old leftovers must be removed, not " + removed + ".");
        check(!File.Exists(oldZip) && !File.Exists(oldScript) && !Directory.Exists(oldGarage) && !Directory.Exists(oldPreview) && !Directory.Exists(oldDownload),
            "Old downloads, build scripts and work folders are removed.");
        check(File.Exists(fresh), "Work from the last hours may still be in use and must be kept.");
        check(Directory.Exists(update) && File.Exists(foreign) && Directory.Exists(other),
            "Update folders (cleaned by the updater), other names and the app's own data are never touched.");
        check(Leftovers.Clean(temp, Path.Combine(root, "no-app"), now) == 0, "A second run finds nothing more.");
    }
}
