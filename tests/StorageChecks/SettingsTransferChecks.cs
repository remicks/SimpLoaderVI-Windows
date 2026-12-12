using System.IO;
using System.IO.Compression;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

// Settings > Export / Import settings (SettingsTransfer), on disposable fixtures under the given root only.
internal static class SettingsTransferChecks
{
    public static void Run(string root, Action<bool, string> check, Action<Action, Type, string> throws)
    {
        Directory.CreateDirectory(root);
        var gameHere = Path.Combine(root, "game-here");
        Directory.CreateDirectory(gameHere);
        var loaderExe = Path.Combine(root, "loader.bat");
        File.WriteAllText(loaderExe, "@echo off");
        var launchFile = Path.Combine(root, "launch-options.json");
        File.WriteAllText(launchFile, "{ \"runners\": { \"nvidia\": { \"env\": { \"DXVK_HUD\": \"1\" }, \"extraArgs\": \"--fast\" } } }");

        // ---- Export: settings and loaders in, what belongs to this PC out ----
        var source = new AppConfig
        {
            ThemeMode = "Light", Language = "fr", TrayRunnerId = "tool:revictory", AccentName = "Custom", CustomAccent = "#123456", MinimizeToTray = true,
            GameFolder = gameHere, NvidiaFolder = Path.Combine(root, "not-on-the-other-pc"),
            WindowLeft = 4321, NvidiaTag = "v9", KnownDownloads = { ["darner|v9"] = new string('A', 64) }, ConfirmedDownloads = { "darner|" + new string('C', 64) }, SaveTitle = { ["Darner"] = "TITLE" },
            LocalLoaders =
            {
                new LocalLoader { Id = "same", Name = "Exported", FilePath = loaderExe },
                new LocalLoader { Id = "new", Name = "Missing program", FilePath = Path.Combine(root, "gone.exe") }
            }
        };
        var zip = Path.Combine(root, "settings.zip");
        SettingsTransfer.Export(source, launchFile, zip);
        using (var archive = ZipFile.OpenRead(zip))
        {
            var names = archive.Entries.Select(e => e.FullName).OrderBy(n => n).ToList();
            check(names.SequenceEqual(new[] { SettingsTransfer.ConfigName, SettingsTransfer.LaunchOptionsName, SettingsTransfer.ManifestName }),
                "An export must hold the settings, the launch options and its description, nothing else.");
            using var reader = new StreamReader(archive.GetEntry(SettingsTransfer.ConfigName)!.Open());
            var text = reader.ReadToEnd();
            check(text.Contains("\"Light\"") && text.Contains("Exported") && !text.Contains("\"v9\"") && !text.Contains("darner|v9") && !text.Contains("darner|CCCC") && !text.Contains("TITLE")
                  && !text.Contains("4321"), "An export must leave out window placement, install state, remembered and confirmed downloads and save titles.");
        }
        check(!Directory.EnumerateFiles(root, "*.tmp").Any(), "An export must not leave a temporary file.");

        // ---- Import: merged into a copy, folders missing here are kept as they were, loaders merged by id ----
        var keptFolder = Path.Combine(root, "darner-here");
        Directory.CreateDirectory(keptFolder);
        var current = new AppConfig
        {
            ThemeMode = "Dark", NvidiaFolder = keptFolder, WindowLeft = 77, NvidiaTag = "v1", SaveTitle = { ["Darner"] = "MINE" },
            LocalLoaders = { new LocalLoader { Id = "same", Name = "Old name" }, new LocalLoader { Id = "mine", Name = "Only here" } }
        };
        var result = SettingsTransfer.Import(zip, current);
        var merged = result.Config;
        check(merged.ThemeMode == "Light" && merged.Language == "fr" && merged.CustomAccent == "#123456" && merged.MinimizeToTray
              && merged.TrayRunnerId == "tool:revictory",
            "An import must take over the exported settings, the tray launch choice too.");
        check(merged.GameFolder == gameHere && merged.NvidiaFolder == keptFolder && result.SkippedPaths.SequenceEqual(new[] { source.NvidiaFolder }),
            "A folder that exists here must be taken over; one that does not must leave this PC's folder alone and be reported.");
        check(merged.WindowLeft == 77 && merged.NvidiaTag == "v1" && merged.SaveTitle["Darner"] == "MINE",
            "An import must not change what belongs to this PC.");
        check(merged.LocalLoaders.Count == 3 && merged.LocalLoaders.Single(l => l.Id == "same").Name == "Exported"
              && merged.LocalLoaders.Any(l => l.Id == "mine") && merged.LocalLoaders.Any(l => l.Id == "new"),
            "Loaders must be merged by id: the same id replaced, new ones added, the others kept.");
        check(result.Loaders == 2 && result.LoadersWithMissingFiles == 1, "Loaders whose program is missing here must be counted.");
        check(current.ThemeMode == "Dark" && current.LocalLoaders.Count == 2, "Reading an import must not change the live settings.");
        check(result.LaunchOptionsJson != null && result.LaunchOptionsJson.Contains("--fast"), "Launch options must come with the import.");

        var live = new AppConfig { WindowLeft = 5 };
        SettingsTransfer.CopyInto(merged, live);
        check(live.ThemeMode == "Light" && live.LocalLoaders.Count == 3 && live.WindowLeft == 5, "Applying an import must copy the settings and keep the window placement.");

        // ---- Refused files ----
        var notOurs = Path.Combine(root, "other.zip");
        using (var z = ZipFile.Open(notOurs, ZipArchiveMode.Create)) Entry(z, "readme.txt", "hello");
        throws(() => SettingsTransfer.Import(notOurs, current), typeof(InvalidDataException), "A zip that is not a settings export must be refused.");
        var notZip = Path.Combine(root, "not-a-zip.zip");
        File.WriteAllText(notZip, "plain text");
        throws(() => SettingsTransfer.Import(notZip, current), typeof(InvalidDataException), "A file that is not a zip must be refused.");
        var newer = Path.Combine(root, "newer.zip");
        using (var z = ZipFile.Open(newer, ZipArchiveMode.Create))
        {
            Entry(z, SettingsTransfer.ManifestName, "{\"Product\":\"" + ProductInfo.Name + "\",\"Format\":99,\"Version\":\"9.0.0\"}");
            Entry(z, SettingsTransfer.ConfigName, "{}");
        }
        throws(() => SettingsTransfer.Import(newer, current), typeof(InvalidDataException), "An export from a newer format must be refused.");
        var damaged = Path.Combine(root, "damaged.zip");
        using (var z = ZipFile.Open(damaged, ZipArchiveMode.Create))
        {
            Entry(z, SettingsTransfer.ManifestName, "{\"Product\":\"" + ProductInfo.Name + "\",\"Format\":1}");
            Entry(z, SettingsTransfer.ConfigName, "{ not json");
        }
        throws(() => SettingsTransfer.Import(damaged, current), typeof(InvalidDataException), "Damaged settings must be refused.");

        SafeStorage.DeleteTreeNoFollow(root);
        check(!Directory.Exists(root), "The settings fixture must be cleaned up.");
    }

    private static void Entry(ZipArchive zip, string name, string text)
    {
        using var writer = new StreamWriter(zip.CreateEntry(name).Open());
        writer.Write(text);
    }
}
