using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

internal static class Program
{
    [STAThread]
    public static void Main()
    {
        var app = new Application();
        app.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri("pack://application:,,,/SimpLoaderVI;component/Themes/ThemeStyles.xaml") });
        var checks = 0;
        void Check(bool value, string message) { if (!value) throw new Exception(message); checks++; }
        string ColorOf(string key) => ((SolidColorBrush)ThemeService.Brush(key)).Color.ToString()[3..].Insert(0, "#");
        try
        {
            foreach (var mode in new[] { "Dark", "Light" })
            foreach (var preset in ThemeCatalog.Presets)
            {
                ThemeService.Apply(new AppConfig { ThemeMode = mode, AccentName = preset.Name, CustomAccent = "#E883BF" });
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
            Check(AmericasLauncher.MainWindow.AutoSaveDownloadUrl("saves/%20 Story.zip") == "https://raw.githubusercontent.com/isaac-btw/AmericasLauncher/main/saves/%2520%20Story.zip"
                && AmericasLauncher.MainWindow.AutoSaveDownloadUrl("saves/Maxed!!.zip").EndsWith("saves/Maxed%21%21.zip"),
                "Save download addresses must escape %, spaces and other characters.");
            Check(AmericasLauncher.MainWindow.AutoSaveDownloadUrl("other/x.zip") == "" && AmericasLauncher.MainWindow.AutoSaveDownloadUrl("saves/../x.zip") == ""
                && AmericasLauncher.MainWindow.AutoSaveDownloadUrl("saves/") == "", "Only files of the saves folder may be downloaded.");
            Check(AmericasLauncher.MainWindow.SeriesSOutputLabel(false, "", "4K", 2560, 1440) == "4K", "Without Series S the labels stay.");
            Check(AmericasLauncher.MainWindow.SeriesSOutputLabel(true, "", "4K", 2560, 1440).Contains("Series S")
                && AmericasLauncher.MainWindow.SeriesSOutputLabel(true, "2560x1440", "1440p", 2560, 1440) == "2560×1440 (1920×1080 on Series S)"
                && AmericasLauncher.MainWindow.SeriesSOutputLabel(true, "native", "Native", 3440, 1440).Contains("on Series S")
                && AmericasLauncher.MainWindow.SeriesSOutputLabel(true, "native", "Native", 1920, 1080) == "Native"
                && AmericasLauncher.MainWindow.SeriesSOutputLabel(true, "1280x720", "720p", 2560, 1440) == "720p", "Series S must relabel only sizes above 1920×1080.");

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
            Check(AmericasLauncher.MainWindow.IsOnScreen(new System.Windows.Rect(100, 100, 1200, 800), screens), "A window on the screen must be restored there.");
            Check(!AmericasLauncher.MainWindow.IsOnScreen(new System.Windows.Rect(2500, 100, 1200, 800), screens), "A window on a disconnected monitor must not be restored there.");
            Check(!AmericasLauncher.MainWindow.IsOnScreen(new System.Windows.Rect(1880, 100, 1200, 800), screens), "A window with only a sliver on screen must not be restored there.");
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
            Check(new AppConfig().AccentName == ThemeCatalog.DefaultPreset && ThemeCatalog.Presets[0].Name == ThemeCatalog.DefaultPreset, "Vice Nights must be the default look.");
            foreach (var mode in new[] { "Dark", "Light" })
            {
                ThemeService.Apply(new AppConfig { ThemeMode = mode });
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
            Check(ThemeCatalog.NormalizePreset("Hot Pink") == "Pink & Blue" && ThemeCatalog.NormalizePreset("Nope") == ThemeCatalog.DefaultPreset, "Retired or unknown presets must map to a current one.");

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
                    ThemeService.Apply(new AppConfig { ThemeMode = mode, AccentName = preset.Name, CustomAccent = "#E883BF", Background = name });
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
            ThemeService.Apply(new AppConfig());
            Check(app.Resources["BackgroundImageBrush"] == Brushes.Transparent, "No background must be the default.");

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
            Check(Localizer.T("Not saved. No URL is set.") == "No guardado. No hay ninguna URL.", "A nested message is not translated.");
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

            // Runners: the removed XCL and CGBJ (their repositories are gone) stay out, Darner is the default and ReVIctory has its own page.
            var runnersFile = Path.Combine(AppContext.BaseDirectory, "Data", "runners.json");
            for (var dir = new DirectoryInfo(AppContext.BaseDirectory); !File.Exists(runnersFile) && dir != null; dir = dir.Parent)
                runnersFile = Path.Combine(dir.FullName, "src", "AmericasLauncher", "Data", "runners.json");
            var profiles = System.Text.Json.JsonSerializer.Deserialize<List<RunnerProfile>>(File.ReadAllText(runnersFile))!;
            Check(!profiles.Any(p => p.Id is "xcl" or "cgbj"), "XCL and CGBJ must stay removed: their repositories were taken down or deleted.");
            Check(profiles.Where(p => !string.IsNullOrEmpty(p.GitUrl)).All(p => RunnerService.ProblemWithGitUrl(p.GitUrl!) == null), "Every built-in runner address must be a valid repository address.");
            Check(new AppConfig().SelectedRunnerId == "nvidia" && profiles.Any(p => p.Id == "nvidia"), "Darner (nvidia) must be the default runner and stay in the runner list.");
            Check(!profiles.Any(p => p.Id == "revictory"), "ReVIctory has its own page (Launch > ReVIctory), not a runner card.");

            // Darner Upscale box: the sizes Darner draws and shows.
            static bool Sizes((string Input, string Output, string Note) r, string input, string output) => r.Input == input && r.Output == output;
            Check(Sizes(AmericasLauncher.MainWindow.SeriesXUpscale("quality", "1440"), "1707x960", "2560x1440") && Sizes(AmericasLauncher.MainWindow.SeriesXUpscale("dlaa", "4k"), "3840x2160", "3840x2160")
                  && Sizes(AmericasLauncher.MainWindow.SeriesXUpscale("off", "1080to1440"), "1920x1080", "2560x1440"), "Series X upscale sizes are wrong.");
            Check(Sizes(AmericasLauncher.MainWindow.SeriesSUpscale("performance", "dlss", ""), "960x540", "1920x1080") && Sizes(AmericasLauncher.MainWindow.SeriesSUpscale("ultraperformance", "dlss", "1440"), "853x480", "2560x1440")
                  && Sizes(AmericasLauncher.MainWindow.SeriesSUpscale("off", "dlss", "4k"), "1280x720", "1920x1080") && Sizes(AmericasLauncher.MainWindow.SeriesSUpscale("off", "fsr4", "4k"), "1280x720", "3840x2160"),
                "Series S upscale sizes are wrong.");
            Console.WriteLine($"PASS: {checks} shell checks (theme contrast, isolated app identity, update guard, icon loading, repository addresses, downloads, translation tables, language switching, runner list, upscale sizes).");
        }
        finally { ThemeService.Dispose(); app.Shutdown(); }
    }
}
