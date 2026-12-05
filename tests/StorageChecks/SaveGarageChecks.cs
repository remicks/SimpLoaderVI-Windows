using System.IO;
using System.IO.Compression;
using AmericasLauncher.Services;

// Save Garage's package unpacking, removal and the saves handed to and taken from it, on disposable fixtures under the
// given root only. Nothing here starts Save Garage or touches real game data.
internal static class SaveGarageChecks
{
    public static void Run(string root, Action<bool, string> check, Action<Action, Type, string> throws)
    {
        Directory.CreateDirectory(root);
        var tools = Path.Combine(root, "tools");
        var folder = Path.Combine(tools, "SaveGarage");

        // ---- The package ----
        var good = Package(root, "good.zip", "1.50.0");
        var staged = SaveGarage.StagePackage(good, folder, "1.50.0");
        check(SaveGarage.InstalledVersion(staged) == "1.50.0" && !Directory.Exists(folder), "A good package must unpack beside the tool folder first.");
        SafeStorage.SwapDirectory(staged, folder);
        check(SaveGarage.InstalledVersion(folder) == "1.50.0" && File.Exists(Path.Combine(folder, "Start Save Garage.bat")), "The swapped-in package must be the installed copy.");

        throws(() => SaveGarage.StagePackage(Package(root, "old.zip", "1.49.0"), folder, "1.50.0"), typeof(InvalidDataException), "A package of another version must be refused.");
        throws(() => SaveGarage.StagePackage(Package(root, "escape.zip", "1.50.0", ("SaveGarage/../evil.txt", "x")), folder, "1.50.0"), typeof(InvalidDataException), "A name leaving the package must be refused.");
        throws(() => SaveGarage.StagePackage(Package(root, "outside.zip", "1.50.0", ("Other/x.txt", "x")), folder, "1.50.0"), typeof(InvalidDataException), "A file outside SaveGarage\\ must be refused.");
        throws(() => SaveGarage.StagePackage(Package(root, "device.zip", "1.50.0", ("SaveGarage/app/con.txt", "x")), folder, "1.50.0"), typeof(InvalidDataException), "A device name must be refused.");
        var link = Package(root, "link.zip", "1.50.0");
        using (var z = ZipFile.Open(link, ZipArchiveMode.Update))
        {
            var e = z.CreateEntry("SaveGarage/app/link");
            e.ExternalAttributes = unchecked((int)(0xA1FFu << 16));
            using var w = new StreamWriter(e.Open());
            w.Write("/etc/passwd");
        }
        throws(() => SaveGarage.StagePackage(link, folder, "1.50.0"), typeof(InvalidDataException), "A link in the package must be refused.");
        var noPython = Path.Combine(root, "nopython.zip");
        using (var z = ZipFile.Open(noPython, ZipArchiveMode.Create))
        {
            Entry(z, "SaveGarage/app/engine/main.py", "#");
            Entry(z, "SaveGarage/app/build.json", "{\"flavour\":\"windows\",\"version\":\"1.50.0\"}");
        }
        throws(() => SaveGarage.StagePackage(noPython, folder, "1.50.0"), typeof(InvalidDataException), "A package without its Python must be refused.");
        check(Directory.EnumerateDirectories(tools).Count() == 1 && !File.Exists(Path.Combine(tools, "evil.txt")) && !File.Exists(Path.Combine(root, "evil.txt")),
            "Refused packages must leave nothing behind.");
        check(SaveGarage.InstalledVersion(Path.Combine(root, "missing")) == null, "A missing copy has no version.");

        // ---- Removing it: only the tool folder, never its container ----
        throws(() => SafeStorage.DeleteOwnedDirectory(tools, tools), typeof(InvalidOperationException), "The tools folder itself must not be removed.");
        SafeStorage.DeleteOwnedDirectory(folder, tools);
        check(!Directory.Exists(folder) && Directory.Exists(tools), "Uninstall must remove only the Save Garage folder.");

        // ---- Saves handed to it ----
        var title = Path.Combine(root, "home", "data", "7952987A");
        var saves = Path.Combine(title, "saves");
        Write(Path.Combine(saves, "player", "SARC0001~ab", "v3", "0"), "slot-1");
        Write(Path.Combine(saves, "player", "profile", "0"), "profile");
        Write(Path.Combine(title, "storage", "s.bin"), "storage");
        Write(Path.Combine(title, "saves.own", "x"), "not sent");
        var upload = Path.Combine(root, "upload.zip");
        SaveGarage.BuildUploadZip("7952987A", saves, Path.Combine(title, "storage"), upload);
        using (var z = ZipFile.OpenRead(upload))
            check(z.Entries.Select(e => e.FullName).Order(StringComparer.Ordinal).SequenceEqual(new[] { "7952987A/saves/player/SARC0001~ab/v3/0", "7952987A/saves/player/profile/0", "7952987A/storage/s.bin" }),
                "Only saves/ and storage/ must be handed over, inside the title folder.");
        throws(() => SaveGarage.BuildUploadZip("7952987A", Path.Combine(root, "empty"), null, Path.Combine(root, "empty.zip")), typeof(InvalidDataException), "No saves: nothing is handed over.");
        throws(() => SaveGarage.BuildUploadZip("7952987A", saves, null, Path.Combine(root, "big.zip"), 10), typeof(InvalidDataException), "Saves over the size limit are refused.");
        check(!File.Exists(Path.Combine(root, "big.zip")) && !File.Exists(Path.Combine(root, "empty.zip")), "A refused hand-over leaves no zip.");
        throws(() => SaveGarage.BuildUploadZip("..\\x", saves, null, Path.Combine(root, "bad.zip")), typeof(InvalidDataException), "A strange title name is refused.");

        // ---- The edited save taken back ----
        var export = Path.Combine(root, "export.zip");
        using (var z = ZipFile.Open(export, ZipArchiveMode.Create))
        {
            Entry(z, "7952987A/saves/player/SARC0001~ab/v4/0", "edited");
            Entry(z, "7952987A/saves/player/profile/0", "profile");
            Entry(z, "7952987A/storage/s.bin", "storage");
            Entry(z, "README - Save Garage.txt", "readme");
        }
        var back = Path.Combine(root, "back.zip");
        SaveGarage.SavesFromExport(export, back);
        using (var z = ZipFile.OpenRead(back))
            check(z.Entries.Select(e => e.FullName).Order(StringComparer.Ordinal).SequenceEqual(new[] { "saves/player/SARC0001~ab/v4/0", "saves/player/profile/0" }),
                "Only the export's saves/ folder must come back, at the root.");
        var before = SaveGarage.Fingerprint(saves);
        var staging = SafeStorage.StageSavesFromZip(back, saves);
        SafeStorage.SwapDirectory(staging, saves);
        check(File.ReadAllText(Path.Combine(saves, "player", "SARC0001~ab", "v4", "0")) == "edited" && File.ReadAllText(Path.Combine(title, "storage", "s.bin")) == "storage"
            && File.ReadAllText(Path.Combine(title, "saves.own", "x")) == "not sent", "The edited saves must replace saves/ only.");
        check(SaveGarage.Fingerprint(saves) != before && SaveGarage.Fingerprint(saves) == SaveGarage.Fingerprint(saves), "A changed saves folder must be noticed.");
        var noSaves = Path.Combine(root, "nosaves.zip");
        using (var z = ZipFile.Open(noSaves, ZipArchiveMode.Create)) Entry(z, "7952987A/storage/s.bin", "x");
        throws(() => SaveGarage.SavesFromExport(noSaves, Path.Combine(root, "nosaves-out.zip")), typeof(InvalidDataException), "An export without saves/ installs nothing.");
        check(!File.Exists(Path.Combine(root, "nosaves-out.zip")), "A refused export leaves no zip.");

        // ---- A one-slot export goes over a copy of the current saves ----
        var slotOnly = Path.Combine(root, "slot-only.zip");
        using (var z = ZipFile.Open(slotOnly, ZipArchiveMode.Create))
        {
            Entry(z, "7952987A/saves/player/SARC0001~ab/v1000/0", "edited again");
            Entry(z, "7952987A/saves/player/profile/0", "profile from export");
        }
        var merged = Path.Combine(root, "merged.zip");
        SaveGarage.SavesFromExport(slotOnly, merged, saves);
        using (var z = ZipFile.OpenRead(merged))
        {
            var names = z.Entries.Select(e => e.FullName).Order(StringComparer.Ordinal).ToList();
            check(names.SequenceEqual(new[] { "saves/player/SARC0001~ab/v1000/0", "saves/player/SARC0001~ab/v4/0", "saves/player/profile/0" })
                && new StreamReader(z.GetEntry("saves/player/profile/0")!.Open()).ReadToEnd() == "profile from export",
                "A one-slot export must keep every other save and win where both have a file.");
        }

        // ---- A Custom Runner that builds Darner: darner.exe is used when victory.exe is missing ----
        var oldRoot = RunnerService.CustomRunnersRoot;
        try
        {
            RunnerService.CustomRunnersRoot = Path.Combine(root, "runners");
            var custom = new AmericasLauncher.Models.RunnerProfile { Id = "custom1", Exe = "target\\release\\victory.exe" };
            var other = new AmericasLauncher.Models.RunnerProfile { Id = "sandbar", Exe = "target\\release\\victory.exe" };
            var release = Path.Combine(RunnerService.SourceDir(custom), "target", "release");
            check(RunnerService.ExePath(custom).EndsWith("victory.exe", StringComparison.Ordinal), "Nothing built: the expected victory.exe is reported.");
            Write(Path.Combine(release, "darner.exe"), "MZ");
            check(RunnerService.ExePath(custom) == Path.Combine(release, "darner.exe"), "A Custom Runner that built darner.exe must use it.");
            Write(Path.Combine(release, "victory.exe"), "MZ");
            check(RunnerService.ExePath(custom) == Path.Combine(release, "victory.exe"), "victory.exe wins when both are there.");
            Write(Path.Combine(RunnerService.SourceDir(other), "target", "release", "darner.exe"), "MZ");
            check(RunnerService.AlternateExePath(other) == null && RunnerService.ExePath(other).EndsWith("victory.exe", StringComparison.Ordinal),
                "Only Custom Runners accept darner.exe.");
        }
        finally { RunnerService.CustomRunnersRoot = oldRoot; }

        // ---- ReVIctory: a new profile each time ----
        var revi = Path.Combine(root, "revi", "data", "7952987A");
        check(SaveGarage.NewProfileName(revi) == "Save Garage", "The first edited save becomes the Save Garage profile.");
        Directory.CreateDirectory(Path.Combine(revi, "save-profiles", "Save Garage"));
        check(SaveGarage.NewProfileName(revi) == "Save Garage 2" && SaveLibrary.IsValidProfileName("Save Garage 2"), "A later one gets a new, valid name.");
    }

    private static string Package(string root, string name, string version, params (string Name, string Text)[] extra)
    {
        var path = Path.Combine(root, name);
        using var z = ZipFile.Open(path, ZipArchiveMode.Create);
        Entry(z, "SaveGarage/Start Save Garage.bat", "@echo off");
        Entry(z, "SaveGarage/app/python/python.exe", "MZ");
        Entry(z, "SaveGarage/app/engine/main.py", "# engine");
        Entry(z, "SaveGarage/app/build.json", "{\"flavour\":\"windows\",\"version\":\"" + version + "\"}");
        foreach (var (n, t) in extra) Entry(z, n, t);
        return path;
    }

    private static void Entry(ZipArchive zip, string name, string text)
    {
        using var w = new StreamWriter(zip.CreateEntry(name).Open());
        w.Write(text);
    }

    private static void Write(string path, string text)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, text);
    }
}
