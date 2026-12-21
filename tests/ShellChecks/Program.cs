using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        app.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri("pack://application:,,,/SimpLoaderVI;component/Themes/ThemeStyles.xaml") });
        var checks = 0;
        void Check(bool value, string message) { if (!value) throw new Exception(message); checks++; }
        void Throws<T>(Action action, string message) where T : Exception
        {
            try { action(); }
            catch (T) { checks++; return; }
            catch (Exception ex) { throw new Exception(message + " (threw " + ex.GetType().Name + ")"); }
            throw new Exception(message);
        }
        string ColorOf(string key) => ((SolidColorBrush)ThemeService.Brush(key)).Color.ToString()[3..].Insert(0, "#");
        try
        {
            if (args is ["--runner-protection-only"])
            {
                RunnerProtectionChecks.Run(Check);
                Console.WriteLine($"PASS: {checks} protected-build and relink fixtures.");
                return;
            }
            RunnerProtectionChecks.Run(Check);
            if (args is ["--herbal-backgrounds-only"])
            {
                HerbalBackgroundChecks.Run(Check);
                Console.WriteLine($"PASS: {checks} herbal background checks; no windows constructed.");
                return;
            }
            if (args is ["--herbal-appearance-only"])
            {
                HerbalAppearanceChecks.Run(Check);
                Console.WriteLine($"PASS: {checks} appearance checks; detached rendering only.");
                return;
            }
            if (args is ["--suite-appearance-only"])
            {
                SuiteAppearanceChecks.Run(Check);
                CheckSharedFonts(Check);
                HerbalBackgroundChecks.Run(Check);
                Console.WriteLine($"PASS: {checks} suite appearance checks; no windows constructed.");
                return;
            }
            SuiteAppearanceChecks.Run(Check);
            if (args is ["--shared-fonts-only"])
            {
                CheckSharedFonts(Check);
                Console.WriteLine($"PASS: {checks} shared font checks; no windows constructed.");
                return;
            }
            if (args is ["--opt-only"])
            {
                OptReliabilityChecks.Run(Check);
                FamilyPaletteChecks.Run(Check);
                Console.WriteLine($"PASS: {checks} reliability checks; no windows constructed.");
                return;
            }
            if (args is ["--runner-insights-only"])
            {
                RunnerInsightsChecks.Run(Check);
                TranslationCoverageChecks.Run(Check);
                Console.WriteLine($"PASS: {checks} runner-insights checks; no windows constructed, no network, and no runner launched.");
                return;
            }
            Check(ProductInfo.EditionLabel("4.2.0") == "v4.2.0-THC" && ProductInfo.EditionLabel("4.2.1") == "v4.2.1-THC" && ProductInfo.EditionLabel("4.2.2") == null &&
                  Version.TryParse(LauncherUpdateService.CurrentVersionString, out _),
                "Only About uses the THC display label; the compiled updater version remains numeric.");
            LaunchInstallReviewChecks.Run(Check);
            RunnerInsightsChecks.Run(Check);
            OptReliabilityChecks.Run(Check);
            TranslationScheduleChecks.Run(Check);
            TranslationCoverageChecks.Run(Check);
            TerminalTextChecks.Run(Check);
            foreach (var id in new[] { "mfg-unlocker" })
            {
                var mod = ModCatalog.Entries.Single(x => x.Id == id);
                Check(mod.InstallKind == "manual" && new Uri(mod.Project).Scheme == "https" && new Uri(mod.Downloads).Scheme == "https", "New external mod guidance must expose HTTPS links and no managed installer.");
            }
            Check(ModCatalog.Entries.Single(x => x.Id == "vice-mods") is { Project: "", Downloads: "", InstallKind: "manual" }, "Retired listing cannot navigate or install.");
            Check(ModCatalog.Search("  KEROSENE  darner ", ModCatalog.Route.Managed).Single().Id == "kerosene", "Discover search is case insensitive and combines query terms.");
            Check(ModCatalog.Search("larp", ModCatalog.Route.Instructions).Any(x => x.Id == "chiev"), "Runner names in guidance are searchable without guessing compatibility.");
            Check(ModCatalog.Search("", ModCatalog.Route.Managed).Select(x => x.Id).SequenceEqual(new[] { "worldsmith", "kerosene" }), "Only the two verified in-app routes are managed.");
            Check(ModCatalog.Search("vice mods", ModCatalog.Route.Retired).Single() is { Project: "", Downloads: "" } &&
                ModCatalog.Search("vice mods", ModCatalog.Route.Instructions).Count == 0, "Retired listing is discoverable without active links.");
            Check(ModCatalog.Search("not present anywhere").Count == 0, "Search returns an honest empty list.");
            Check(ModCatalog.Entries.First().Id == "worldsmith", "New guidance must retain the existing catalog's default selection.");
            var menuFixture = Path.Combine(Path.GetTempPath(), "SimpLoaderVI-Menyoo-folder-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(menuFixture);
            var chosenUpdater = Path.Combine(menuFixture, "Update-Menyoo.cmd");
            try
            {
                File.WriteAllText(chosenUpdater, "inert fixture; never run");
                var explorer = MenyooUpdaterFolder.PrepareExplorer(chosenUpdater);
                var alias = Path.Combine(menuFixture, "linked-folder");
                try
                {
                    Directory.CreateSymbolicLink(alias, menuFixture);
                    Throws<System.IO.InvalidDataException>(() => MenyooUpdaterFolder.PrepareExplorer(Path.Combine(alias, "Update-Menyoo.cmd")),
                        "An existing updater reached through a symbolic link must not open Explorer.");
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    Console.WriteLine("SKIP: host could not create an isolated symbolic link fixture.");
                }
                finally { if (Directory.Exists(alias)) Directory.Delete(alias); }
                Check(Path.GetFileName(explorer.FileName).Equals("explorer.exe", StringComparison.OrdinalIgnoreCase) &&
                    Path.IsPathFullyQualified(explorer.FileName) && !explorer.UseShellExecute &&
                    explorer.ArgumentList.SequenceEqual(new[] { menuFixture }) && File.ReadAllText(chosenUpdater) == "inert fixture; never run",
                    "The actual folder entrypoint creates only a Windows Explorer command with the selected directory as its single argument.");
                foreach (var invalidPath in new[] { "Update-Menyoo.cmd", Path.Combine(menuFixture, "Other.cmd"),
                    Path.Combine(menuFixture, "Update-Menyoo.cmd:stream"), @"\\server\share\Update-Menyoo.cmd",
                    @"\\?\C:\Update-Menyoo.cmd", Path.Combine(Path.GetPathRoot(menuFixture)!, "Update-Menyoo.cmd"),
                    @"C:\PROGRA~1\Menyoo\Update-Menyoo.cmd",
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Update-Menyoo.cmd") })
                    Throws<System.IO.InvalidDataException>(() => MenyooUpdaterFolder.PrepareExplorer(invalidPath), "Reject non-updater, network, device or protected paths.");
                Throws<System.IO.DirectoryNotFoundException>(() => MenyooUpdaterFolder.PrepareExplorer(Path.Combine(menuFixture, "missing", "Update-Menyoo.cmd")),
                    "Missing selected directory cannot open Explorer.");
                File.Delete(chosenUpdater);
                Directory.CreateDirectory(chosenUpdater);
                Throws<System.IO.InvalidDataException>(() => MenyooUpdaterFolder.PrepareExplorer(chosenUpdater), "An updater-named directory is not an updater file.");
                Directory.Delete(chosenUpdater);
            }
            finally
            {
                if (File.Exists(chosenUpdater)) File.Delete(chosenUpdater);
                if (Directory.Exists(chosenUpdater)) Directory.Delete(chosenUpdater);
                Directory.Delete(menuFixture);
            }
            var menyoo = ModCatalog.Entries.Single(x => x.Id == "menyoo");
            Check(ModCatalog.RouteFor(menyoo) == ModCatalog.Route.Instructions && menyoo.InstallKind == "manual",
                "Menyoo remains a manual publisher route; the release lookup does not grant ownership.");
            var file = "Menyoo-DX12-v4.3.1-Windows-x64.zip";
            var url = $"https://github.com/joeplenty/menyoo-dx12/releases/download/v4.3.1/{file}";
            var sha = new string('a', 64);
            var official = new { name = file, digest = "sha256:" + sha, browser_download_url = url, state = "uploaded" };
            var coOp = official with { name = "Menyoo-Online-v4.3.1-Windows-x64.zip" };
            string Release(bool draft, bool prerelease, string tag, params object[] assets) =>
                System.Text.Json.JsonSerializer.Serialize(new { tag_name = tag, draft, prerelease, assets });
            Check(MenyooRelease.ReadTrainer(Release(false, false, "v4.3.1", coOp, official)) is { Tag: "v4.3.1" } trainer &&
                trainer.Asset == file && trainer.Sha256 == sha, "Official Trainer metadata is isolated from Co-Op.");
            var reviewedTrainer = new MenyooRelease.Trainer("v4.3.1", file, "b10c54a61245d25622aab6ddca90e62f3e88004e08f414527b92a77dfb0a797e");
            Check(MenyooRelease.RecipeReview(reviewedTrainer).Contains("combined Trainer/Co-Op") &&
                MenyooRelease.RecipeReview(reviewedTrainer with { Sha256 = sha }).Contains("has not been reviewed") &&
                MenyooRelease.RecipeReview(reviewedTrainer with { Tag = "v4.3.2" }).Contains("has not been reviewed"),
                "Recipe findings apply only to the exact audited ZIP; no other payload inherits that conclusion.");
            foreach (var rejected in new[]
            {
                Release(true, false, "v4.3.1", official), Release(false, true, "v4.3.1", official),
                Release(false, false, "v4.3.1-rc1", official), Release(false, false, "v4.3.1", coOp),
                Release(false, false, "v4.3.1", official, official),
                Release(false, false, "v4.3.1", official with { digest = "" }),
                Release(false, false, "v4.3.1", official with { browser_download_url = "https://example.com/" + file }),
                Release(false, false, "v4.3.1", official with { state = "new" })
            })
            {
                bool declined = false;
                try { MenyooRelease.ReadTrainer(rejected); }
                catch (System.IO.InvalidDataException) { declined = true; }
                Check(declined, "Menyoo declines ambiguous or unsupported release data.");
            }
            BrandingChecks.Run(Check);
            InstalledLibraryChecks.Run(Check);
            Version4Checks.Run(Check);
            EditorDraftChecks.Run(Check);
            CheckSharedFonts(Check);
            FamilyPaletteChecks.Run(Check);
            RunnerPageChecks.Run(Check);
            GraphicsReportChecks.Run(Check);
            SaveActionLayoutChecks.Run(Check);
            HerbalAppearanceChecks.Run(Check);
            ThemeService.Apply(new AppConfig());
            foreach (var mode in new[] { "Dark", "Light" })
            foreach (var preset in ThemeCatalog.Presets)
            {
                ThemeService.Apply(new AppConfig { ThemeMode = mode, AccentName = ThemeCatalog.PickerPreset(preset.Name), CustomAccent = "#E883BF" });
                Check(ThemeCatalog.Contrast(ColorOf("TextBrush"), ColorOf("SurfaceBrush")) >= 4.5, "Unreadable body text: " + preset.Name + "/" + mode);
                Check(ThemeCatalog.Contrast(ColorOf("MutedBrush"), ColorOf("SurfaceBrush")) >= 4.5, "Unreadable secondary text: " + preset.Name + "/" + mode);
                Check(ThemeCatalog.Contrast(ColorOf("AccentBrush"), ColorOf("OnAccentBrush")) >= 4.5, "Unreadable primary button: " + preset.Name + "/" + mode);
            }
            IEnumerable<DependencyObject> Descendants(DependencyObject parent)
            {
                for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
                {
                    var child = VisualTreeHelper.GetChild(parent, i);
                    yield return child;
                    foreach (var nested in Descendants(child)) yield return nested;
                }
            }
            foreach (var mode in new[] { "Dark", "Light" })
            {
                ThemeService.Apply(new AppConfig { ThemeMode = mode });
                var button = new Button { Content = "Preview", Style = (Style)app.FindResource("PrimaryButton") };
                var header = new TextBlock { Text = "Release notes" };
                var expander = new Expander { Header = header, Content = "Details", IsExpanded = true };
                var panel = new StackPanel(); panel.Children.Add(button); panel.Children.Add(expander);
                var root = new Border { Child = panel };
                System.Windows.Documents.TextElement.SetForeground(root, ThemeService.Brush("TextBrush"));
                root.Measure(new Size(500, 300)); root.Arrange(new Rect(0, 0, 500, 300)); root.UpdateLayout();
                var text = Descendants(button).OfType<TextBlock>().First();
                string Hex(Color color) => $"#{color.R:X2}{color.G:X2}{color.B:X2}";
                Check(ThemeCatalog.Contrast(Hex(((SolidColorBrush)text.Foreground).Color), Hex(((SolidColorBrush)button.Background).Color)) >= 4.5,
                    "Rendered button text does not inherit readable foreground: " + mode);
                Check(Descendants(expander).Contains(header), "Expander must display the actual header, not its type name.");
            }
            Check(Path.GetFileName(Paths.Root) == ProductInfo.Name, "This app must use its own data directory.");
            Check(ProductInfo.UpdateRepository == "remicks/SimpLoaderVI-Windows", "Updates must come from this app's own release repository, never upstream.");
            Check(!LauncherUpdateService.CanSelfUpdate, "A development build (these checks run from bin\\Release) must not update itself.");
            // Metadata cancellation must interrupt response-body waits as well as open/redirect.
            static async Task<int> StalledMetadata(CancellationToken ct)
            { await Task.Delay(Timeout.InfiniteTimeSpan, ct); return 0; }
            try
            {
                LauncherUpdateService.WithMetadataDeadlineAsync("release signature", TimeSpan.FromMilliseconds(30),
                    StalledMetadata, CancellationToken.None).GetAwaiter().GetResult();
                throw new Exception("Stalled metadata ignored the deadlines.");
            }
            catch (TimeoutException ex)
            {
                Check(ex.Message.Contains("release signature"), "A metadata deadline must name the stalled stage.");
            }
            using (var cancel = new CancellationTokenSource())
            {
                cancel.Cancel();
                try
                {
                    LauncherUpdateService.WithMetadataDeadlineAsync("release checksums", TimeSpan.FromSeconds(10),
                        StalledMetadata, cancel.Token).GetAwaiter().GetResult();
                    throw new Exception("A caller cancellation did not interrupt stalled metadata.");
                }
                catch (OperationCanceledException) { Check(true, "User cancellation must not be mislabeled as a timeout."); }
            }

            foreach (var resource in new[] { "SimpLoaderVI.Icon", "SimpLoaderVI.TrayIcon" })
            {
                using var iconStream = typeof(ProductInfo).Assembly.GetManifestResourceStream(resource);
                Check(iconStream != null, "Missing embedded icon: " + resource);
                if (iconStream == null) continue;
                using var reader = new BinaryReader(iconStream, System.Text.Encoding.UTF8, leaveOpen: true);
                Check(reader.ReadUInt16() == 0 && reader.ReadUInt16() == 1, "Invalid Windows icon header: " + resource);
                var count = reader.ReadUInt16();
                // The tray icon has eight sizes; the app icon adds 40, 72 and 96 px for 125-200 % display scaling.
                Check(count == (resource == "SimpLoaderVI.Icon" ? 11 : 8), "Unexpected number of icon resolutions: " + resource);
                var sizes = new List<int>();
                for (var i = 0; i < count; i++)
                {
                    var size = reader.ReadByte(); sizes.Add(size == 0 ? 256 : size);
                    reader.ReadBytes(15);
                }
                foreach (var wanted in resource == "SimpLoaderVI.Icon" ? new[] { 16, 20, 24, 32, 40, 48, 64, 72, 96, 128, 256 } : new[] { 16, 20, 24, 32, 48, 64, 128, 256 })
                    Check(sizes.Contains(wanted), $"Missing {wanted}px frame: {resource}");
                iconStream.Position = 0;
                using var icon = new System.Drawing.Icon(iconStream, 32, 32);
                Check(icon.Width == 32 && icon.Height == 32, "Native Windows cannot load the 32px frame: " + resource);
            }
            var preferences = new AppConfig { ThemeMode = "Light", AccentName = "Pink & Blue", SidebarCollapsed = true, CloseToTray = true };
            var restored = JsonSerializer.Deserialize<AppConfig>(JsonSerializer.Serialize(preferences))!;
            Check(restored.SidebarCollapsed && restored.CloseToTray && restored.ThemeMode == "Light", "Appearance/tray preferences did not round trip.");
            Check(!new AppConfig().CloseToTray && !new AppConfig().MinimizeToTray, "Tray-only closing/minimizing must be opt-in.");
            // Start with Windows, single instance, remembered window place.
            // ReVIctory's settings: one control per key, only its two files, and the defaults its launcher uses for a missing key.
            var revi = ReVIctorySettings.All;
            Check(revi.Select(d => d.Key).Distinct().Count() == revi.Length, "Each ReVIctory setting must appear once.");
            Check(revi.All(d => d.File is ReVIctorySettings.LauncherFile or ReVIctorySettings.OverlayFile) && revi.All(d => d.Values.Length > 0), "ReVIctory settings must live in launcher.txt or overlay.txt.");
            Check(!revi.Any(d => d.Key is "exe" or "save_profile"), "The game exe and the save profile are set elsewhere, not on the settings card.");
            var reviDefaults = revi.ToDictionary(d => d.Key, d => d.Default);
            Check(reviDefaults["pc_quality"] == "1" && reviDefaults["fast"] == "1" && reviDefaults["log"] == "1" && reviDefaults["inplace"] == "1"
                && reviDefaults["threads"] == "auto" && reviDefaults["fsr_profile"] == "off" && reviDefaults["fsr_version"] == "4"
                && reviDefaults["frame_interval_ms"] == "33.333" && reviDefaults["dlss"] == "0", "ReVIctory setting defaults must match its launcher's.");

            // Series S mode: what each output size really gives, as ReVIctory's window labels it.
            // ---- Extra launch arguments go through cmd: nothing it would run or redirect ----
            Check(SimpLoaderVI.Services.LaunchOptionsService.CheckArgs("--fps 60 --path \"C:\\My Games\\x\" !keep %TEMP%") == null
                && SimpLoaderVI.Services.LaunchOptionsService.CheckArgs("") == null,
                "Ordinary arguments, quoted paths, ! and % must be allowed.");
            foreach (var bad in new[] { "a & calc", "a | b", "--fps>60", "<in", "a^b", "a\r\nb", "\"open", new string('x', 4097) })
                Check(SimpLoaderVI.Services.LaunchOptionsService.CheckArgs(bad) != null, "Arguments cmd would act on must be refused: " + bad[..Math.Min(bad.Length, 12)]);


            // ---- A warning Yes/No question starts on No ----
            Check(SimpLoaderVI.Services.LocBox.SafeDefault(System.Windows.MessageBoxButton.YesNo, System.Windows.MessageBoxImage.Warning) == System.Windows.MessageBoxResult.No
                && SimpLoaderVI.Services.LocBox.SafeDefault(System.Windows.MessageBoxButton.YesNoCancel, System.Windows.MessageBoxImage.Warning) == System.Windows.MessageBoxResult.Cancel
                && SimpLoaderVI.Services.LocBox.SafeDefault(System.Windows.MessageBoxButton.YesNo, System.Windows.MessageBoxImage.Question) == System.Windows.MessageBoxResult.None,
                "Destructive questions must not confirm on Enter; other questions keep their usual default.");

            // ---- Save Garage: Ed25519 (RFC 8032 test vectors 1 and 2) and its signed release list ----
            var rfcKey1 = Convert.FromHexString("d75a980182b10ab7d54bfed3c964073a0ee172f3daa62325af021a68f707511a");
            var rfcSig1 = Convert.FromHexString("e5564300c360ac729086e2cc806e828a84877f1eb8e5d974d873e065224901555fb8821590a33bacc61e39701cf9b46bd25bf5f0595bbe24655141438e7a100b");
            var rfcKey2 = Convert.FromHexString("3d4017c3e843895a92b70aa74d1b7ebc9c982ccf2ec4968cc0cd55f12af4660c");
            var rfcSig2 = Convert.FromHexString("92a009a9f0d4cab8720e820b5f642540a2b27b5416503f8fb3762223ebdb69da085ac1e43e15996e458f3613d0f11d8c387b2eaeb4302aeeb00d291612bb0c00");
            Check(SimpLoaderVI.Services.Ed25519.Verify(rfcKey1, Array.Empty<byte>(), rfcSig1) && SimpLoaderVI.Services.Ed25519.Verify(rfcKey2, new byte[] { 0x72 }, rfcSig2),
                "Ed25519 must accept RFC 8032's test signatures.");
            var badSig = (byte[])rfcSig2.Clone(); badSig[5] ^= 1;
            Check(!SimpLoaderVI.Services.Ed25519.Verify(rfcKey2, new byte[] { 0x73 }, rfcSig2) && !SimpLoaderVI.Services.Ed25519.Verify(rfcKey2, new byte[] { 0x72 }, badSig)
                && !SimpLoaderVI.Services.Ed25519.Verify(rfcKey1, new byte[] { 0x72 }, rfcSig2) && !SimpLoaderVI.Services.Ed25519.Verify(rfcKey2, new byte[] { 0x72 }, rfcSig2[..63]),
                "Ed25519 must refuse another message, a changed signature, another key and a short signature.");
            var sgSums = System.Text.Encoding.ASCII.GetBytes(
                "68ee5d4489a2c93414af8155eac01c11a2181b21c74239da310810c224bce1c0  SaveGarage-1.50.0-linux-x64.tar.gz\n" +
                "30a1a064a2237a4e01059bbd725208d0c785b989cb0f7d62e71544bbf40df2e2  SaveGarage-1.50.0-macos.dmg\n" +
                "9ef09e218693eaf351ec1b33786f5d221414adf55dfe165a25dd95d2f8400ab6  SaveGarage-1.50.0-macos.zip\n" +
                "d69bdd2526346818589e43e582b5daed4e447f8877b795d749fe21a77f62c089  SaveGarage-1.50.0-windows-x64-setup.exe\n" +
                "e9891ae17f8bea7824ffa8c4cda81ddbf10a69650e7f1fab0e325e7f25ccb442  SaveGarage-1.50.0-windows-x64.zip\n");
            var sgSig = Convert.FromBase64String("Y9T4d535Rn/UFfIyVtdpO1zovN35bNyCl6J3gFLi5wbmGUtmRcREzZEvP8mRAmiifv2O80Y5VuOipSCIt2/LCg==");
            var sgList = SimpLoaderVI.Services.SaveGarage.VerifiedSums(sgSums, sgSig, "1.50.0");
            Check(sgList["SaveGarage-1.50.0-windows-x64.zip"] == "e9891ae17f8bea7824ffa8c4cda81ddbf10a69650e7f1fab0e325e7f25ccb442" && sgList.Count == 5,
                "Save Garage 1.50.0's real release list must pass with its pinned key.");
            var sgTampered = (byte[])sgSums.Clone(); sgTampered[0] = (byte)(sgTampered[0] == (byte)'0' ? '1' : '0');
            Throws<InvalidDataException>(() => SimpLoaderVI.Services.SaveGarage.VerifiedSums(sgTampered, sgSig, "1.50.0"), "A changed release list must be refused.");
            Throws<InvalidDataException>(() => SimpLoaderVI.Services.SaveGarage.VerifiedSums(sgSums, sgSig, "1.51.0"), "A signed list of another version must be refused.");
            Throws<InvalidDataException>(() => SimpLoaderVI.Services.SaveGarage.VerifiedSums(sgSums, sgSig, "1.50.0", rfcKey1), "A list signed by another key must be refused.");
            Check(SimpLoaderVI.Services.SaveGarage.VersionFromTag("v1.50.0") == "1.50.0" && SimpLoaderVI.Services.SaveGarage.VersionFromTag("v1.50.0-beta") == null
                && SimpLoaderVI.Services.SaveGarage.VersionFromTag("../1") == null, "Only plain release versions are used.");
            var sgToken = SimpLoaderVI.Services.SaveGarage.NewToken();
            Check(System.Text.RegularExpressions.Regex.IsMatch(sgToken, "^[A-Za-z0-9_-]{32,128}$") && sgToken != SimpLoaderVI.Services.SaveGarage.NewToken(),
                "Save Garage's session token must be what it accepts, and new each time.");
            var sgInfo = SimpLoaderVI.Services.SaveGarage.StartInfo(@"C:\Tools\SaveGarage", 50123, sgToken);
            Check(!sgInfo.UseShellExecute && sgInfo.FileName == @"C:\Tools\SaveGarage\app\python\python.exe"
                && sgInfo.ArgumentList.SequenceEqual(new[] { @"C:\Tools\SaveGarage\app\engine\main.py", "--no-browser" }) && sgInfo.Arguments.Length == 0
                && sgInfo.Environment["SAVEGARAGE_TOKEN"] == sgToken && sgInfo.Environment["SAVEGARAGE_PORT"] == "50123" && sgInfo.Environment["SAVEGARAGE_LIFELINE"] == "stdin"
                && sgInfo.Environment["SAVEGARAGE_DESKTOP"] == "1" && !sgInfo.Environment.ContainsKey("SAVEGARAGE_HOST") && !sgInfo.Environment.ContainsKey("SAVEGARAGE_ALLOW")
                && sgInfo.RedirectStandardInput, "Save Garage must start with arguments as data, on this computer only, with its token and lifeline.");
            var sgFound = SimpLoaderVI.Services.SaveGarage.ParseInspection("{\"id\":\"0123456789abcdef01234567\",\"platform\":\"whiplash\",\"platforms\":[\"victory\",\"whiplash\",\"xbox\"],\"supported\":true,\"saves\":[{\"id\":0,\"slot\":\"SARC0001\",\"title\":\"Hidden Charges\",\"percent\":61.38,\"autosave\":false,\"supported\":true},{\"id\":\"x\"}]}");
            Check(sgFound.Saves.Count == 1 && sgFound.Saves[0].Title == "Hidden Charges" && SimpLoaderVI.Services.SaveGarage.PlatformFor(sgFound) == "victory",
                "Save Garage's list of saves must be read, and a runner's save given as VIctory's.");
            Throws<InvalidDataException>(() => SimpLoaderVI.Services.SaveGarage.ParseInspection("{\"id\":\"../x\"}"), "An upload id that is not Save Garage's must be refused.");
            Check(SimpLoaderVI.Services.SaveGarage.ErrorText("{\"error\":\"busy\",\"detail\":\"A task is running\"}") == "A task is running (busy)", "Save Garage's refusals must be shown with their reason.");
            Check(SimpLoaderVI.MainWindow.AutoSaveDownloadUrl("saves/%20 Story.zip") == "https://raw.githubusercontent.com/isaac-btw/AmericasLauncher/main/saves/%2520%20Story.zip"
                && SimpLoaderVI.MainWindow.AutoSaveDownloadUrl("saves/Maxed!!.zip").EndsWith("saves/Maxed%21%21.zip"),
                "Save download addresses must escape %, spaces and other characters.");
            Check(SimpLoaderVI.MainWindow.AutoSaveDownloadUrl("other/x.zip") == "" && SimpLoaderVI.MainWindow.AutoSaveDownloadUrl("saves/../x.zip") == ""
                && SimpLoaderVI.MainWindow.AutoSaveDownloadUrl("saves/") == "", "Only files of the saves folder may be downloaded.");
            Check(SimpLoaderVI.MainWindow.SeriesSOutputLabel(false, "", "4K", 2560, 1440) == "4K", "Without Series S the labels stay.");
            Check(SimpLoaderVI.MainWindow.SeriesSOutputLabel(true, "", "4K", 2560, 1440).Contains("Series S")
                && SimpLoaderVI.MainWindow.SeriesSOutputLabel(true, "2560x1440", "1440p", 2560, 1440) == "2560×1440 (1920×1080 on Series S)"
                && SimpLoaderVI.MainWindow.SeriesSOutputLabel(true, "native", "Native", 3440, 1440).Contains("on Series S")
                && SimpLoaderVI.MainWindow.SeriesSOutputLabel(true, "native", "Native", 1920, 1080) == "Native"
                && SimpLoaderVI.MainWindow.SeriesSOutputLabel(true, "1280x720", "720p", 2560, 1440) == "720p", "Series S must relabel only sizes above 1920×1080.");

            TrayPolicyChecks.Run(Check);

            // Real WPF fixture windows, without MainWindow/config/registry/game initialization.
            foreach (var (requested, preference) in new[] { (true, false), (false, true), (true, true) })
            {
                var fixture = new Window { Width = 200, Height = 120, Opacity = 0, Left = -10000, Top = -10000, ShowActivated = false, ShowInTaskbar = false };
                var nativeCreated = false; var prepared = false;
                fixture.SourceInitialized += (_, _) => nativeCreated = true;
                var hidden = TrayStartup.Open(fixture, requested, preference, () => true, () => { prepared = true; fixture.WindowState = WindowState.Maximized; });
                Check(hidden && !fixture.IsVisible && !nativeCreated && !prepared && new System.Windows.Interop.WindowInteropHelper(fixture).Handle == IntPtr.Zero,
                    "A tray launch must create no native main-window surface, including with the saved preference alone.");
                // Explicitly opening it later must still create a usable window.
                fixture.Show();
                Check(fixture.IsVisible && nativeCreated, "A hidden startup window must open on explicit request.");
                fixture.Hide(); Check(!fixture.IsVisible, "The restored fixture must hide completely again."); fixture.Close();
            }
            foreach (var trayAvailable in new[] { false, true })
            {
                var fallback = new Window { Width = 200, Height = 120, Opacity = 0, Left = -10000, Top = -10000, ShowActivated = false, ShowInTaskbar = false };
                var prepared = false; var trayAttempted = false;
                var hidden = TrayStartup.Open(fallback, requested: !trayAvailable, preference: false,
                    () => { trayAttempted = true; return trayAvailable; }, () => prepared = true);
                Check(!hidden && fallback.IsVisible && prepared && trayAttempted == !trayAvailable,
                    "Normal launch must show normally; a failed tray start must fall back to a visible window.");
                fallback.Close();
            }

            var startCmd = WindowsStartup.Command(@"C:\Apps\SimpLoaderVI\SimpLoaderVI.exe", inTray: true);
            Check(startCmd == @"""C:\Apps\SimpLoaderVI\SimpLoaderVI.exe"" --startup --tray","The Run command must quote the exe and add --startup --tray.");
            Check(WindowsStartup.Command(@"C:\Apps\SimpLoaderVI\SimpLoaderVI.exe", inTray: false).EndsWith("--startup", StringComparison.Ordinal), "Without the tray option only --startup is added.");
            foreach (var bad in new[] { "SimpLoaderVI.exe", @"\\server\share\SimpLoaderVI.exe", @"C:\Apps\Other.exe", @"C:\Apps\Simp""x\SimpLoaderVI.exe", "" })
            {
                var refused = false;
                try { WindowsStartup.Command(bad, true); } catch (ArgumentException) { refused = true; }
                Check(refused, "Start with Windows must refuse: " + bad);
            }
            Check(WindowsStartup.StartInTray(new[] { "--startup", "--tray" }) && !WindowsStartup.StartInTray(new[] { "--tray" }) && !WindowsStartup.StartInTray(Array.Empty<string>()),
                "Only a Windows start that asked for it may open in the tray.");
            Check(new AppConfig().ShowInTaskbar && new AppConfig().RememberWindow && !new AppConfig().ConfirmExit && new AppConfig().TrayNotifications,
                "Window defaults: taskbar button, remembered place and notifications on; exit confirmation off.");
            var screens = new[] { new System.Windows.Rect(0, 0, 1920, 1040) };
            Check(SimpLoaderVI.MainWindow.IsOnScreen(new System.Windows.Rect(100, 100, 1200, 800), screens), "A window on the screen must be restored there.");
            Check(!SimpLoaderVI.MainWindow.IsOnScreen(new System.Windows.Rect(2500, 100, 1200, 800), screens), "A window on a disconnected monitor must not be restored there.");
            Check(!SimpLoaderVI.MainWindow.IsOnScreen(new System.Windows.Rect(1880, 100, 1200, 800), screens), "A window with only a sliver on screen must not be restored there.");
            var instanceName = "SimpLoaderVI.Checks." + Guid.NewGuid().ToString("N");
            using (var first = new SingleInstance(TimeSpan.Zero, instanceName))
            {
                using var shown = new System.Threading.ManualResetEventSlim();
                first.Listen(shown.Set);
                var secondOwner = true;
                var signalled = false;
                var other = new System.Threading.Thread(() =>
                {
                    using var second = new SingleInstance(TimeSpan.Zero, instanceName);
                    secondOwner = second.IsOwner;
                    signalled = SingleInstance.SignalOwner(instanceName);
                });
                other.Start(); other.Join();
                Check(first.IsOwner && !secondOwner, "Only the first copy may own the instance.");
                Check(signalled && shown.Wait(TimeSpan.FromSeconds(5)), "A second copy must make the first one show its window.");
            }
            using (var again = new SingleInstance(TimeSpan.Zero, instanceName)) Check(again.IsOwner, "After the first copy exits, a new copy must own the instance.");
            Check(new AppConfig().AccentName == ThemeCatalog.DefaultPreset && ThemeCatalog.Presets[0].Name == ThemeCatalog.DefaultPreset, "Kush After Dark must be the default look.");
            foreach (var mode in new[] { "Dark", "Light" })
            {
                ThemeService.Apply(new AppConfig { ThemeMode = mode, AccentName = ThemeCatalog.ViceNightsPreset });
                Check(app.Resources["StripeBrush"] is LinearGradientBrush && app.Resources["BrandBrush"] is LinearGradientBrush, "Vice Nights decor brushes missing: " + mode);
                var brand = (LinearGradientBrush)app.Resources["BrandBrush"];
                string StopHex(int i) { var c = brand.GradientStops[i].Color; return $"#{c.R:X2}{c.G:X2}{c.B:X2}"; }
                Check(ThemeCatalog.Contrast(StopHex(0), ColorOf("SurfaceBrush")) >= 4.5 && ThemeCatalog.Contrast(StopHex(1), ColorOf("SurfaceBrush")) >= 4.5, "Brand lettering unreadable: " + mode);
            }
            Check(new AppConfig().HeadingFont == ThemeCatalog.DefaultHeadingFont && ThemeCatalog.DefaultHeadingFont == "Bowlby One", "Bowlby One headings must be on by default.");
            foreach (var name in ThemeCatalog.HeadingFonts.Where(n => n != ThemeCatalog.SameAsInterfaceFont))
            {
                Check(ThemeService.BundledFontFamilies().Contains(name), "Bundled heading font did not load: " + name);
                ThemeService.Apply(new AppConfig { HeadingFont = name });
                var family = (FontFamily)app.Resources["HeadingFontFamily"];
                Check(family.Source.Contains("#" + name) && family.Source.Contains("Segoe UI"), "Heading font must use the bundled font with a fallback: " + name);
                var face = family.GetTypefaces().FirstOrDefault(t => t.TryGetGlyphTypeface(out var g) && g.FamilyNames.Values.Contains(name));
                Check(face != null, "Bundled heading font has no usable glyphs: " + name);
                Check((FontWeight)app.Resources["HeadingFontWeight"] == FontWeights.Normal && (FontStyle)app.Resources["BrandFontStyle"] == FontStyles.Normal, "Display fonts must not be synthetically bolded or slanted: " + name);
            }
            Check(ThemeCatalog.NormalizeHeadingFont("Pricedown") == ThemeCatalog.DefaultHeadingFont, "An unknown saved heading font must fall back to the default.");
            ThemeService.Apply(new AppConfig { HeadingFont = ThemeCatalog.SameAsInterfaceFont });
            Check(((FontFamily)app.Resources["HeadingFontFamily"]).Source == ((FontFamily)app.Resources["UiFontFamily"]).Source && (FontWeight)app.Resources["HeadingFontWeight"] == FontWeights.Bold, "Interface-font headings must match the interface font.");
            ThemeService.Apply(new AppConfig { AccentName = "Graphite" });
            Check(app.Resources["BackdropBrush"] == Brushes.Transparent && !app.Resources.Contains("PrimaryGlowEffect"), "Other presets must keep the plain look.");
            Check(!ThemeCatalog.ValidHex("#123") && ThemeCatalog.ValidHex("#FF88CC"), "Custom accent validation failed.");
            Check(ThemeCatalog.NormalizePreset("Hot Pink") == "Pink & Blue" && ThemeCatalog.Surfaces("Hot Pink", true) == ThemeCatalog.Surfaces("Pink & Blue", true) && ThemeCatalog.NormalizePreset("Nope") == ThemeCatalog.DefaultPreset, "Retired or unknown presets must map to a current one.");

            // Background pictures: each loads, and page text over the dimmed picture stays readable in every palette and mode.
            Check(ThemeCatalog.Backgrounds.Count == 13 && ThemeCatalog.NormalizeBackground("Nope") == ThemeCatalog.NoBackground, "Background list or fallback is wrong.");
            foreach (var (name, _) in ThemeCatalog.Backgrounds)
            {
                var image = ThemeService.BackgroundImage(name) as System.Windows.Media.Imaging.BitmapSource;
                Check(image is { PixelWidth: 1920, PixelHeight: 1080 }, "Background did not load at 1920x1080: " + name);
                var small = new System.Windows.Media.Imaging.TransformedBitmap(image, new ScaleTransform(0.1, 0.1));
                var pixels = new System.Windows.Media.Imaging.FormatConvertedBitmap(small, PixelFormats.Bgra32, null, 0);
                var data = new byte[pixels.PixelWidth * pixels.PixelHeight * 4];
                pixels.CopyPixels(data, pixels.PixelWidth * 4, 0);
                var worst = double.MaxValue;
                foreach (var mode in new[] { "Dark", "Light" })
                foreach (var preset in ThemeCatalog.Presets)
                {
                    ThemeService.Apply(new AppConfig { ThemeMode = mode, AccentName = ThemeCatalog.PickerPreset(preset.Name), CustomAccent = "#E883BF", Background = name });
                    var scrim = ((SolidColorBrush)app.Resources["BackgroundScrimBrush"]).Color;
                    if (scrim.A == 0) worst = 0;
                    double a = scrim.A / 255.0;
                    foreach (var key in new[] { "TextBrush", "MutedBrush" })
                    {
                        var text = ColorOf(key);
                        for (var i = 0; i < data.Length; i += 4)
                        {
                            string Mix(byte under, byte over) => ((int)Math.Round(over * a + under * (1 - a))).ToString("X2");
                            var shown = "#" + Mix(data[i + 2], scrim.R) + Mix(data[i + 1], scrim.G) + Mix(data[i], scrim.B);
                            worst = Math.Min(worst, ThemeCatalog.Contrast(text, shown));
                        }
                    }
                }
                Check(worst >= 4.5, $"Text over the {name} background drops to {worst:0.00}:1.");
            }
            HerbalBackgroundChecks.Run(Check);
            ThemeService.Apply(new AppConfig { Background = ThemeCatalog.NoBackground });
            Check(app.Resources["BackgroundImageBrush"] == Brushes.Transparent, "Explicit None keeps the background plain.");

            // Custom runner addresses reach git as data: only plain https repository addresses are accepted.
            foreach (var good in new[] { "https://github.com/owner/repo", "https://github.com/owner/repo.git", "https://git.example.org/group/sub/repo/" })
                Check(RunnerService.ProblemWithGitUrl(good) == null, "A plain repository address was refused: " + good);
            foreach (var bad in new[] { "", "-uhttps://github.com/a/b", "http://github.com/a/b", "git@github.com:a/b.git", "ssh://github.com/a/b",
                         "file:///C:/repo/a", "https://user:pw@github.com/a/b", "https://github.com/a/b?x=1", "https://github.com/a/b#x",
                         "https://localhost/a/b", "https://127.0.0.1/a/b", "https://github.com/a", "https://github.com/a/b c",
                         "https://github.com/a/\"b", "https://github.com/a/b%20", "https://github.com/a\\b" })
                Check(RunnerService.ProblemWithGitUrl(bad) != null, "An unsafe or incomplete repository address was accepted: " + bad);
            Check(RunnerService.NormalizeGitUrl("https://GitHub.com/Owner/Repo.git/") == RunnerService.NormalizeGitUrl("https://github.com/owner/repo"),
                "The same repository must compare equal with or without .git, case or a trailing slash.");

            // Downloads: only https, and a refused download leaves nothing behind.
            var downloadDir = Path.Combine(Path.GetTempPath(), "SimpLoaderVI-shellcheck-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(downloadDir);
            try
            {
                var target = Path.Combine(downloadDir, "file.bin");
                var refused = false;
                try { DownloadService.DownloadToFileAsync("http://example.com/file.bin", target, 1024).GetAwaiter().GetResult(); }
                catch (InvalidOperationException) { refused = true; }
                Check(refused && Directory.GetFiles(downloadDir).Length == 0, "A plain http download must be refused without writing a file.");
            }
            finally { Directory.Delete(downloadDir, true); }
            Check(DownloadService.Describe(3 * 1048576, 12 * 1048576) == "3 MB of 12 MB (25%)" && DownloadService.Describe(5 * 1048576, null) == "5 MB",
                "Download progress text is wrong.");

            // Translation tables: every line parses, keeps its placeholders, and no English key appears twice.
            var placeholder = new System.Text.RegularExpressions.Regex(@"\{n?\d\}");
            foreach (var field in typeof(Localizer).GetFields(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)
                         .Where(f => f.IsLiteral && f.Name.EndsWith("Data")))
            {
                var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var problems = new List<string>();
                foreach (var raw in ((string)field.GetRawConstantValue()!).Split('\n'))
                {
                    var line = raw.TrimEnd('\r');
                    if (line.Length == 0 || line[0] == '#') continue;
                    var at = line.IndexOf(" ||| ", StringComparison.Ordinal);
                    if (at <= 0 || line.Length <= at + 5) { problems.Add("unreadable line: " + line); continue; }
                    var english = line[..at];
                    var translated = line[(at + 5)..];
                    if (!seen.Add(english)) problems.Add("duplicate entry: " + english);
                    if (!placeholder.Matches(english).Select(m => m.Value).Order().SequenceEqual(placeholder.Matches(translated).Select(m => m.Value).Order()))
                        problems.Add("placeholders differ: " + english);
                }
                Check(seen.Count > 400 && problems.Count == 0, $"{field.Name}: {seen.Count} entries; " + string.Join("; ", problems));
            }
            Localizer.SetLanguage(Localizer.Spanish);
            Check(Localizer.T("Save and launch") == "Guardar y lanzar", "A new interface label is not translated.");
            Check(Localizer.T("Could not save loader: disk full") == "No se pudo guardar el loader: disk full", "A message with a detail is not translated.");
            Check(Localizer.T("Could not apply setup: No URL is set.") == "No se pudo aplicar la configuración: No hay ninguna URL.", "A nested message is not translated.");
            Localizer.SetLanguage(Localizer.English);
            Check(Localizer.T("Save and launch") == "Save and launch", "English must show the original text.");
            var navLabel = new TextBlock { Text = "Saves" };
            var labelWindow = new Window { Content = navLabel };
            Localizer.Apply(labelWindow);
            Check(navLabel.Text == "Saves", "English text that another language uses as a translation must stay as it is.");

            // Switching back to English restores every control, including ones after a link's text.
            var linkRun = new System.Windows.Documents.Run("Based on Americas Launcher");
            var linkText = new TextBlock();
            linkText.Inlines.Add(new System.Windows.Documents.Hyperlink(linkRun));
            var laterLabel = new TextBlock { Text = "Save and launch" };
            var walkWindow = new Window { Content = new StackPanel { Children = { linkText, laterLabel } } };
            Localizer.SetLanguage(Localizer.Spanish);
            Localizer.Apply(walkWindow);
            var translatedBoth = linkRun.Text != "Based on Americas Launcher" && laterLabel.Text == "Guardar y lanzar";
            Localizer.SetLanguage(Localizer.English);
            Localizer.Apply(walkWindow);
            Check(translatedBoth && linkRun.Text == "Based on Americas Launcher" && laterLabel.Text == "Save and launch",
                "Switching back to English must restore the link and every control after it.");

            // Hidden panels are left for later while translating, and translated once shown.
            var hiddenLabel = new TextBlock { Text = "Save and launch", Visibility = Visibility.Collapsed };
            var hiddenWindow = new Window { Content = new StackPanel { Children = { hiddenLabel } } };
            Localizer.SetLanguage(Localizer.Spanish);
            Localizer.Apply(hiddenWindow);
            var skippedWhileHidden = hiddenLabel.Text == "Save and launch";
            hiddenLabel.Visibility = Visibility.Visible;
            Localizer.Apply(hiddenWindow);
            Check(skippedWhileHidden && hiddenLabel.Text == "Guardar y lanzar", "A hidden panel must be skipped and translated once it is shown.");
            Localizer.SetLanguage(Localizer.English);
            Localizer.Apply(hiddenWindow);
            Check(hiddenLabel.Text == "Save and launch", "Switching back to English must restore a panel translated while shown.");

            // Runners: the removed XCL and CGBJ (their repositories are gone) stay out, Darner is the default and ReVIctory has its own page.
            var runnersFile = Path.Combine(AppContext.BaseDirectory, "Data", "runners.json");
            for (var dir = new DirectoryInfo(AppContext.BaseDirectory); !File.Exists(runnersFile) && dir != null; dir = dir.Parent)
                runnersFile = Path.Combine(dir.FullName, "src", "SimpLoaderVI", "Data", "runners.json");
            var profiles = System.Text.Json.JsonSerializer.Deserialize<List<RunnerProfile>>(File.ReadAllText(runnersFile))!;
            Check(!profiles.Any(p => p.Id is "xcl" or "cgbj"), "XCL and CGBJ must stay removed: their repositories were taken down or deleted.");
            Check(profiles.Where(p => !string.IsNullOrEmpty(p.GitUrl)).All(p => RunnerService.ProblemWithGitUrl(p.GitUrl!) == null), "Every built-in runner address must be a valid repository address.");
            Check(new AppConfig().SelectedRunnerId == "nvidia" && profiles.Any(p => p.Id == "nvidia"), "Darner (nvidia) must be the default runner and stay in the runner list.");
            Check(!profiles.Any(p => p.Id == "revictory"), "ReVIctory has its own page (Launch > ReVIctory), not a runner card.");

            // Darner Upscale box: the sizes Darner draws and shows.
            static bool Sizes((string Input, string Output, string Note) r, string input, string output) => r.Input == input && r.Output == output;
            Check(Sizes(SimpLoaderVI.MainWindow.SeriesXUpscale("quality", "1440"), "1707x960", "2560x1440") && Sizes(SimpLoaderVI.MainWindow.SeriesXUpscale("dlaa", "4k"), "3840x2160", "3840x2160")
                  && Sizes(SimpLoaderVI.MainWindow.SeriesXUpscale("off", "1080to1440"), "1920x1080", "2560x1440"), "Series X upscale sizes are wrong.");
            Check(Sizes(SimpLoaderVI.MainWindow.SeriesSUpscale("performance", "dlss", ""), "960x540", "1920x1080") && Sizes(SimpLoaderVI.MainWindow.SeriesSUpscale("ultraperformance", "dlss", "1440"), "853x480", "2560x1440")
                  && Sizes(SimpLoaderVI.MainWindow.SeriesSUpscale("off", "dlss", "4k"), "1280x720", "1920x1080") && Sizes(SimpLoaderVI.MainWindow.SeriesSUpscale("off", "fsr4", "4k"), "1280x720", "3840x2160"),
                "Series S upscale sizes are wrong.");
            Console.WriteLine($"PASS: {checks} shell checks (theme contrast, isolated app identity, update guard, icon loading, repository addresses, downloads, translation tables, language switching, runner list, upscale sizes).");
        }
        finally { ThemeService.Dispose(); app.Shutdown(); }
    }

    private static void CheckSharedFonts(Action<bool, string> Check)
    {
        var sharedFontNames = new[] { "Barlow", "Rajdhani", "Atkinson Hyperlegible", "Lato", "Poppins", "Hind",
            "PT Sans", "Oxygen", "Outfit", "Sora", "IBM Plex Sans", "Source Sans 3", "Montserrat", "Space Grotesk", "Inter", "Bowlby One", "Rubik Mono One", "Bungee", "Chicle", "Shrikhand" };
        Check(ThemeCatalog.SharedUiFonts.SequenceEqual(sharedFontNames), "The canonical interface font order must match the app family.");
        foreach (var name in sharedFontNames)
        {
            Check(ThemeService.BundledFontFamilies().Contains(name), "Bundled WPF interface resource is missing: " + name);
            Check(ThemeService.InterfaceFont(name).Source.Contains("/#"+name+",", StringComparison.Ordinal), "The interface font must resolve from bundle: " + name);
            var selected = ThemeService.InterfaceFont(name);
            var family = new FontFamily(selected.BaseUri, selected.Source.Split(',')[0]);
            var face = new Typeface(family, FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
            Check(face.TryGetGlyphTypeface(out var glyph) && glyph.FamilyNames.Values.Contains(name, StringComparer.OrdinalIgnoreCase)
                && glyph.FontUri.ToString().Contains("SimpLoaderVI;component/assets/fonts/", StringComparison.OrdinalIgnoreCase),
                "The actual glyph face must be the packaged family, not a platform fallback: " + name);
        }
        Check(ThemeCatalog.WindowsUiFonts.All(name => ThemeCatalog.NormalizeUiFont(name) == name), "Previously saved Windows fonts must remain available.");
        Check(ThemeService.InterfaceFont("unrecognized-path").Source == "Segoe UI", "Unrecognized interface font must use Windows fallback.");
        Check(new AppConfig().UiFont == "Segoe UI" && new AppConfig().HeadingFont == "Bowlby One", "Default typography and branding must not change.");
    }
}
