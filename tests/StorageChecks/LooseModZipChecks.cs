// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.IO.Compression;
using SimpLoaderVI.Services;

internal static class LooseModZipChecks
{
    public static void Run(string root, Action<bool, string> check)
    {
        var scratch = Path.Combine(root, "loose-zip");
        Directory.CreateDirectory(scratch);
        string Create(string label, params string[] files)
        {
            var zip = Path.Combine(scratch, label + ".zip");
            using var archive = ZipFile.Open(zip, ZipArchiveMode.Create);
            foreach (var file in files)
            {
                var entry = archive.CreateEntry(file);
                if (file.EndsWith('/')) continue;
                using var writer = new StreamWriter(entry.Open());
                writer.Write("inert fixture bytes");
            }
            return zip;
        }
        var home = Path.Combine(scratch, "runner");
        var mods = Path.Combine(home, "mods");
        Directory.CreateDirectory(mods);
        Directory.CreateDirectory(mods + ".disabled");
        File.WriteAllText(Path.Combine(mods, "existing.dll"), "keep active");
        File.WriteAllText(Path.Combine(mods + ".disabled", "turned-off.asi"), "keep disabled");
        var stage = Path.Combine(scratch, "wrapped-stage");
        var staged = LooseModZip.Extract(Create("valid", "mods/", "mods/new-mod.dll", "mods/existing.dll", "mods/turned-off.asi"), stage);
        check(staged.Length == 3 && staged.All(File.Exists) && !File.Exists(Path.Combine(mods, "new-mod.dll")),
            "ZIP staging does not modify the runner and returns exact files for preview.");
        var result = SimpLoaderVI.MainWindow.ImportMods(mods, staged, false, [home], keepDisabled: true);
        check(result.Added.SequenceEqual(new[] { "new-mod.dll" }) && result.Skipped.Count == 2 && result.Errors.Count == 0 &&
              File.ReadAllText(Path.Combine(mods, "existing.dll")) == "keep active" && !File.Exists(Path.Combine(mods, "turned-off.asi")) &&
              File.ReadAllText(Path.Combine(mods + ".disabled", "turned-off.asi")) == "keep disabled",
            "Import uses the ordinary guarded copy path and preserves both active and disabled conflicts.");
        SafeStorage.DeleteOwnedDirectory(stage, scratch);
        check(!Directory.Exists(stage), "Owned temporary staging can be removed without touching imported files.");
        stage = Path.Combine(scratch, "flat-stage");
        check(LooseModZip.Extract(Create("flat", "plain.asi"), stage).Length == 1, "Flat loose ZIPs are also supported.");
        SafeStorage.DeleteOwnedDirectory(stage, scratch);
        var index = 0;
        foreach (var files in new[] { new[] { "../evil.dll" }, new[] { "mods/config.cfg", "mods/plain.dll" },
            new[] { "game.exe" }, new[] { "install.cmd" }, new[] { "mods/dxgi.dll" }, new[] { "CON.dll" },
            new[] { "outside.dll", "mods/inside.dll" }, new[] { "one.dll", "ONE.DLL" },
            new[] { "mods/bundle/sub.dll" }, new[] { "mods/" }, Enumerable.Range(0, 26).Select(i => $"mod{i}.dll").ToArray() })
        {
            var name = "refused-" + index++;
            stage = Path.Combine(scratch, name + "-stage");
            var refused = false;
            try { LooseModZip.Extract(Create(name, files), stage); }
            catch (InvalidDataException) { refused = true; }
            finally { if (Directory.Exists(stage)) SafeStorage.DeleteOwnedDirectory(stage, scratch); }
            check(refused && !Directory.Exists(stage), "Unsupported archive layout refused, staging cleaned: " + name);
        }
    }
}
