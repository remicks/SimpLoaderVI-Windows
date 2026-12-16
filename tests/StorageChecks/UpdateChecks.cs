using System.IO;
using System.IO.Compression;
using SimpLoaderVI.Services;

// The launcher updater's offline parts: release parsing, trusted addresses, checksums, package inspection and the
// portable in-place swap with rollback. Disposable fixtures under the given root only; no network.
internal static class UpdateChecks
{
    private const string Repo = "remicks/SimpLoaderVI-Windows";
    private const string Sha = "0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef";

    public static void Run(string root, Action<bool, string> check, Action<Action, Type, string> throws)
    {
        Directory.CreateDirectory(root);
        var current = new Version(2, 2, 5);

        // ---- Release parsing ----
        string Release(string tag, params string[] assets) =>
            "{\"tag_name\":\"" + tag + "\",\"html_url\":\"https://github.com/" + Repo + "/releases/tag/" + tag + "\",\"body\":\"notes\",\"assets\":[" +
            string.Join(",", assets.Select(a => "{\"name\":\"" + a + "\",\"size\":10,\"digest\":\"sha256:" + Sha.ToUpperInvariant() +
                "\",\"browser_download_url\":\"https://github.com/" + Repo + "/releases/download/" + tag + "/" + a + "\"}")) + "]}";
        var all = new[] { "SimpLoaderVI-v2.3.0-Setup-win-x64.exe", "SimpLoaderVI-v2.3.0-Portable-win-x64.zip", "SHA256SUMS.txt", "SHA256SUMS.txt.sig" };

        var installer = LauncherUpdateService.ParseRelease(Release("v2.3.0", all), current, UpdateInstallKind.Installer, Repo);
        check(installer.IsUpdateAvailable && installer.AssetName == "SimpLoaderVI-v2.3.0-Setup-win-x64.exe" && installer.DownloadUrl!.EndsWith("Setup-win-x64.exe") &&
              installer.ChecksumsUrl!.EndsWith("/SHA256SUMS.txt") && installer.Sha256 == Sha && installer.AssetSize == 10,
            "An installed copy must be offered the Setup exe with its checksums and digest.");
        var portable = LauncherUpdateService.ParseRelease(Release("v2.3.0", all), current, UpdateInstallKind.Portable, Repo);
        check(portable.AssetName == "SimpLoaderVI-v2.3.0-Portable-win-x64.zip" && portable.DownloadUrl!.EndsWith("Portable-win-x64.zip"),
            "A portable copy must be offered the portable zip.");
        check(!LauncherUpdateService.ParseRelease(Release("v2.2.5", all), current, UpdateInstallKind.Portable, Repo).IsUpdateAvailable &&
              !LauncherUpdateService.ParseRelease(Release("v2.2.4", all), current, UpdateInstallKind.Portable, Repo).IsUpdateAvailable,
            "The same or an older release must not be offered.");
        var odd = LauncherUpdateService.ParseRelease(Release("nightly-7", all), current, UpdateInstallKind.Portable, Repo);
        check(!odd.IsUpdateAvailable && odd.DownloadUrl == null, "A tag that is not vX.Y.Z must not be offered.");
        var noSums = LauncherUpdateService.ParseRelease(Release("v2.3.0", all[0], all[1]), current, UpdateInstallKind.Portable, Repo);
        check(noSums.IsUpdateAvailable && noSums.DownloadUrl == null, "A release without SHA256SUMS.txt must not be installable.");
        var otherRepo = LauncherUpdateService.ParseRelease(Release("v2.3.0", all).Replace(Repo, "isaac-btw/AmericasLauncher"), current, UpdateInstallKind.Portable, Repo);
        check(otherRepo.DownloadUrl == null && otherRepo.ReleaseUrl != null, "Downloads from another repository (upstream) must never be offered.");
        check(installer.SignatureUrl!.EndsWith("/SHA256SUMS.txt.sig"), "A signed release must offer its signature for checking.");
        var unsigned = LauncherUpdateService.ParseRelease(Release("v2.3.0", all[0], all[1], all[2]), current, UpdateInstallKind.Portable, Repo);
        check(unsigned.IsUpdateAvailable && unsigned.DownloadUrl == null && unsigned.Message.Contains("isn't signed"), "A release without SHA256SUMS.txt.sig must not be installable in-app.");

        var priorStable = new Version(4, 1, 7);
        var editionAssets = new[] { "SimpLoaderVI-v4.2.0-Setup-win-x64.exe", "SimpLoaderVI-v4.2.0-Portable-win-x64.zip", "SHA256SUMS.txt", "SHA256SUMS.txt.sig" };
        var brandedStable = Release("v4.2.0", editionAssets).Replace("\"body\":\"notes\"", "\"name\":\"SimpLoaderVI v4.2.0-THC\",\"body\":\"notes\"");
        foreach (var kind in Enum.GetValues<UpdateInstallKind>())
        {
            var edition = LauncherUpdateService.ParseRelease(brandedStable, priorStable, kind, Repo);
            check(edition.IsUpdateAvailable && edition.DownloadUrl != null && edition.SignatureUrl != null &&
                  edition.AssetName == LauncherUpdateService.PackageName(new Version(4, 2, 0), kind),
                "A 4.1.7 client can select the signed numeric 4.2.0 offer whether installed or portable; the title is not a version.");
            var suffixed = LauncherUpdateService.ParseRelease(Release("v4.2.0-THC", editionAssets), priorStable, kind, Repo);
            check(!suffixed.IsUpdateAvailable && suffixed.DownloadUrl == null, "A literal display suffix is not installable through the stable updater.");
        }

        // ---- Signed checksums (throwaway keys; the real private key never appears in tests) ----
        using (var key = System.Security.Cryptography.ECDsa.Create(System.Security.Cryptography.ECCurve.NamedCurves.nistP256))
        {
            string pub = Convert.ToBase64String(key.ExportSubjectPublicKeyInfo());
            var list = System.Text.Encoding.ASCII.GetBytes(Sha + "  SimpLoaderVI-v2.3.0-Setup-win-x64.exe\n");
            string Sign(string repo, string tag, byte[] data) => Convert.ToBase64String(key.SignData(UpdateSignature.Payload(repo, tag, data),
                System.Security.Cryptography.HashAlgorithmName.SHA256, System.Security.Cryptography.DSASignatureFormat.IeeeP1363FixedFieldConcatenation));
            var stableEditionSig = Sign(Repo, "v4.2.0", list);
            check(UpdateSignature.Verify(Repo, "v4.2.0", list, stableEditionSig, pub) && !UpdateSignature.Verify(Repo, "v4.2.0-THC", list, stableEditionSig, pub),
                "Release verification binds the real stable tag, not a cosmetic label.");
            var signedList = Sign(Repo, "v2.3.0", list);
            check(UpdateSignature.Verify(Repo, "v2.3.0", list, signedList, pub), "A checksum list signed with the release key must verify.");
            var changed = (byte[])list.Clone(); changed[0] = (byte)'f';
            check(!UpdateSignature.Verify(Repo, "v2.3.0", changed, signedList, pub), "A changed checksum list must fail the signature.");
            check(!UpdateSignature.Verify(Repo, "v2.3.1", list, signedList, pub), "A signature must not be reusable for another release tag.");
            check(!UpdateSignature.Verify("isaac-btw/AmericasLauncher", "v2.3.0", list, signedList, pub), "A signature must not be reusable for another repository.");
            check(!UpdateSignature.Verify(Repo, "v2.3.0", list, signedList), "Throwaway test signatures must not verify against the real release key.");
            foreach (var bad in new[] { "", "not base64!", Convert.ToBase64String(new byte[64]), new string('A', 2000) })
                check(!UpdateSignature.Verify(Repo, "v2.3.0", list, bad, pub), "Empty, malformed, wrong or oversized signatures must be refused without errors.");
        }
        using (var real = System.Security.Cryptography.ECDsa.Create())
        { real.ImportSubjectPublicKeyInfo(Convert.FromBase64String(UpdateSignature.PublicKey), out _); check(real.KeySize == 256, "The built-in release key must be a P-256 public key."); }
        string? script = null;
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null && script == null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "Sign-Release.ps1"))) script = File.ReadAllText(Path.Combine(dir.FullName, "Sign-Release.ps1"));
        check(script != null && script.Contains("$Repo = '" + Repo + "'") && script.Contains("\"$Repo update signature v1`n$Tag`n\"") && !script.Contains("BEGIN " + "PRIVATE KEY"),
            "The signing script must sign the same text the updater checks and hold no key material.");

        // ---- Trusted addresses ----
        check(LauncherUpdateService.TrustedAsset(new Uri("https://github.com/" + Repo + "/releases/download/v2.3.0/x.zip"), Repo) &&
              LauncherUpdateService.TrustedAsset(new Uri("https://release-assets.githubusercontent.com/github-production-release-asset/1/2"), Repo) &&
              LauncherUpdateService.TrustedAsset(new Uri("https://objects.githubusercontent.com/x"), Repo),
            "This repository's release downloads and GitHub's asset hosts must be trusted.");
        check(!LauncherUpdateService.TrustedAsset(new Uri("http://github.com/" + Repo + "/releases/download/v2.3.0/x.zip"), Repo) &&
              !LauncherUpdateService.TrustedAsset(new Uri("https://github.com:8443/" + Repo + "/releases/download/v2.3.0/x.zip"), Repo) &&
              !LauncherUpdateService.TrustedAsset(new Uri("https://user@github.com/" + Repo + "/releases/download/v2.3.0/x.zip"), Repo) &&
              !LauncherUpdateService.TrustedAsset(new Uri("https://github.com/isaac-btw/AmericasLauncher/releases/download/v2.3.0/x.zip"), Repo) &&
              !LauncherUpdateService.TrustedAsset(new Uri("https://github.com/" + Repo + "/archive/main.zip"), Repo) &&
              !LauncherUpdateService.TrustedAsset(new Uri("https://evil.example/" + Repo + "/releases/download/v2.3.0/x.zip"), Repo) &&
              !LauncherUpdateService.TrustedAsset(new Uri("https://githubusercontent.com.evil.example/x"), Repo),
            "Plain http, other ports, user info, other repositories, other paths and other hosts must be refused.");

        // ---- Checksums ----
        var sums = Sha + "  SimpLoaderVI-v2.3.0-Setup-win-x64.exe\r\n" + Sha.Replace('0', 'f') + " *SimpLoaderVI-v2.3.0-Portable-win-x64.zip\n";
        check(LauncherUpdateService.ExpectedHash(sums, "SimpLoaderVI-v2.3.0-Setup-win-x64.exe") == Sha &&
              LauncherUpdateService.ExpectedHash(sums, "SimpLoaderVI-v2.3.0-Portable-win-x64.zip") == Sha.Replace('0', 'f'),
            "Both sha256sum layouts (two spaces, or ' *') must be read.");
        check(LauncherUpdateService.ExpectedHash(sums, "SimpLoaderVI-v2.3.0-Setup-win-x64") == null &&
              LauncherUpdateService.ExpectedHash(sums, "Setup-win-x64.exe") == null &&
              LauncherUpdateService.ExpectedHash("abc  SimpLoaderVI-v2.3.0-Setup-win-x64.exe", "SimpLoaderVI-v2.3.0-Setup-win-x64.exe") == null,
            "A partial name or a malformed hash must not match.");

        // ---- Install kind and development folders ----
        var kindDir = Path.Combine(root, "kind");
        Directory.CreateDirectory(kindDir);
        check(LauncherUpdateService.KindOf(kindDir) == UpdateInstallKind.Portable, "A folder without the uninstaller is a portable copy.");
        File.WriteAllText(Path.Combine(kindDir, LauncherUpdateService.UninstallerName), "");
        check(LauncherUpdateService.KindOf(kindDir) == UpdateInstallKind.Installer, "A folder with unins000.exe was installed by the old Inno Setup installer.");
        var setupDir = Path.Combine(root, "kind-setup");
        Directory.CreateDirectory(setupDir);
        File.WriteAllText(Path.Combine(setupDir, Installation.ManifestName), "[\"SimpLoaderVI.exe\"]");
        check(LauncherUpdateService.KindOf(setupDir) == UpdateInstallKind.Installer, "A folder with SimpLoaderVI Setup's program-file list was installed by Setup.");
        check(LauncherUpdateService.IsDevelopmentFolder(Path.Combine(root, "src", "bin", "Release", "net10.0-windows")) &&
              !LauncherUpdateService.IsDevelopmentFolder(kindDir), "Build output must count as a development folder; a release folder must not.");

        // ---- Package inspection ----
        var good = Zip(Path.Combine(root, "good.zip"), ("SimpLoaderVI.exe", "new-exe"), ("SimpLoaderVI.dll", "new-dll"), ("Data/runners.json", "new-data"), ("new-file.txt", "added"));
        check(PortableUpdate.InspectPackage(good) == "", "A package with the exe at its root must be accepted.");
        var wrapped = Zip(Path.Combine(root, "wrapped.zip"), ("SimpLoaderVI/SimpLoaderVI.exe", "x"), ("SimpLoaderVI/Data/runners.json", "y"));
        check(PortableUpdate.InspectPackage(wrapped) == "SimpLoaderVI/", "A package with one wrapping folder must be accepted.");
        var backslashes = Zip(Path.Combine(root, "backslashes.zip"), ("SimpLoaderVI.exe", "x"), ("Data\\runners.json", "y"));
        check(PortableUpdate.InspectPackage(backslashes) == "", "Windows PowerShell's backslash entry names must be accepted.");
        foreach (var (name, entries) in new (string, (string, string)[])[]
        {
            ("no-exe", new[] { ("readme.txt", "x") }),
            ("escape", new[] { ("SimpLoaderVI.exe", "x"), ("../evil.dll", "x") }),
            ("absolute", new[] { ("SimpLoaderVI.exe", "x"), ("/evil.dll", "x") }),
            ("drive", new[] { ("SimpLoaderVI.exe", "x"), ("C:/evil.dll", "x") }),
            ("reserved", new[] { ("SimpLoaderVI.exe", "x"), (PortableUpdate.BackupFolderName + "/x.dll", "x") }),
            ("duplicate", new[] { ("SimpLoaderVI.exe", "x"), ("a.dll", "x"), ("A.dll", "y") }),
            ("two-roots", new[] { ("one/SimpLoaderVI.exe", "x"), ("two/SimpLoaderVI.exe", "x") }),
            ("outside-wrapper", new[] { ("SimpLoaderVI/SimpLoaderVI.exe", "x"), ("stray.dll", "x") }),
        })
        {
            var zip = Zip(Path.Combine(root, name + ".zip"), entries);
            throws(() => PortableUpdate.InspectPackage(zip), typeof(InvalidDataException), "An unsafe update package must be refused: " + name);
        }

        // ---- Portable swap, rollback and restore ----
        var app = Path.Combine(root, "app");
        Write(Path.Combine(app, "SimpLoaderVI.exe"), "old-exe");
        Write(Path.Combine(app, "SimpLoaderVI.dll"), "old-dll");
        Write(Path.Combine(app, "Data", "runners.json"), "old-data");
        Write(Path.Combine(app, "my-loader.bat"), "user file");
        PortableUpdate.EnsureInstallable(app);

        var extracted = PortableUpdate.Extract(good, Path.Combine(root, "extracted"));
        PortableUpdate.Apply(extracted, app, "2.2.5", "2.3.0");
        check(Read(app, "SimpLoaderVI.exe") == "new-exe" && Read(app, "Data", "runners.json") == "new-data" && Read(app, "new-file.txt") == "added",
            "Apply must put every package file in place.");
        check(Read(app, "my-loader.bat") == "user file", "Apply must leave files that are not in the package alone.");
        var journal = PortableUpdate.ReadJournal(app);
        check(journal != null && journal.FromVersion == "2.2.5" && journal.ToVersion == "2.3.0" && journal.Replaced.Count == 3 && journal.Added.SequenceEqual(new[] { "new-file.txt" }),
            "Apply must record what it replaced and added.");
        check(journal!.Completed == true && !PortableUpdate.IsInterrupted(journal), "A finished update must be recorded as complete.");
        check(PortableUpdate.IsInterrupted(new PortableUpdate.Journal { FromVersion = "2.2.5", ToVersion = "2.3.0", Completed = false })
              && !PortableUpdate.IsInterrupted(new PortableUpdate.Journal { FromVersion = "2.2.5", ToVersion = "2.3.0" }),
            "Only an update recorded as running is interrupted; journals from before 2.2.13 are not.");
        var journalFile = Path.Combine(app, PortableUpdate.BackupFolderName, "update-journal.json");
        var finishedJournal = File.ReadAllText(journalFile);
        check(finishedJournal.Contains("\"Completed\":true"), "The journal must store that the update finished.");
        File.WriteAllText(journalFile, finishedJournal.Replace("\"Completed\":true", "\"Completed\":false"));
        throws(() => PortableUpdate.Apply(extracted, app, "2.3.0", "2.3.1"), typeof(InvalidOperationException),
            "A new update must be refused while an interrupted one's backup is the only copy of the old files.");
        check(Read(app, "SimpLoaderVI.exe") == "new-exe" && PortableUpdate.IsInterrupted(PortableUpdate.ReadJournal(app)), "A refused update must change nothing.");
        File.WriteAllText(journalFile, finishedJournal);

        check(PortableUpdate.RestorePrevious(app) == "2.2.5", "Restore must report the version it brought back.");
        check(Read(app, "SimpLoaderVI.exe") == "old-exe" && Read(app, "SimpLoaderVI.dll") == "old-dll" && Read(app, "Data", "runners.json") == "old-data" &&
              !File.Exists(Path.Combine(app, "new-file.txt")) && Read(app, "my-loader.bat") == "user file",
            "Restore must bring every replaced file back and remove the added ones.");
        check(PortableUpdate.ReadJournal(app) == null, "A used backup must not be offered again.");
        throws(() => PortableUpdate.RestorePrevious(app), typeof(InvalidOperationException), "Restore without a backup must be refused.");

        PortableUpdate.Apply(extracted, app, "4.1.7", "4.2.0");
        check(PortableUpdate.ReadJournal(app) is { FromVersion: "4.1.7", ToVersion: "4.2.0", Completed: true } &&
              Read(app, "SimpLoaderVI.exe") == "new-exe" && Read(app, "my-loader.bat") == "user file",
            "The edition update uses the numeric portable journal and preserves user files.");
        check(PortableUpdate.RestorePrevious(app) == "4.1.7" && Read(app, "SimpLoaderVI.exe") == "old-exe",
            "The edition update rollback restores the previous stable install.");

        // A copy that fails half way (a target path is a folder) puts everything back.
        Directory.CreateDirectory(Path.Combine(app, "new-file.txt"));
        var failed = false;
        try { PortableUpdate.Apply(extracted, app, "2.2.5", "2.3.0"); }
        catch (IOException) { failed = true; }
        catch (UnauthorizedAccessException) { failed = true; }
        check(failed, "Apply must fail when a file cannot be written.");
        check(Read(app, "SimpLoaderVI.exe") == "old-exe" && Read(app, "SimpLoaderVI.dll") == "old-dll" && Read(app, "Data", "runners.json") == "old-data",
            "A failed update must roll every file back.");

        PortableUpdate.CleanTrash(app);
        check(!Directory.Exists(Path.Combine(app, PortableUpdate.TrashFolderName)), "Old update leftovers must be cleaned.");
        throws(() => PortableUpdate.EnsureInstallable(Path.Combine(root, "missing-app")), typeof(InvalidOperationException), "A folder without the exe must not be updated.");
    }

    private static string Zip(string path, params (string Name, string Text)[] entries)
    {
        using var zip = ZipFile.Open(path, ZipArchiveMode.Create);
        foreach (var (name, text) in entries)
        {
            using var writer = new StreamWriter(zip.CreateEntry(name).Open());
            writer.Write(text);
        }
        return path;
    }

    private static void Write(string path, string text)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, text);
    }

    private static string Read(params string[] parts) => File.ReadAllText(Path.Combine(parts));
}
