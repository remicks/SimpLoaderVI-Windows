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
            Check(!LauncherUpdateService.CanSelfUpdate, "Unconfigured fork must not self-update from upstream.");
            var update = new LauncherUpdateService().CheckForUpdateAsync().GetAwaiter().GetResult();
            Check(!update.HasRelease && update.DownloadUrl == null, "Unconfigured update check must not offer a download.");
            using var iconStream = typeof(ProductInfo).Assembly.GetManifestResourceStream("SimpLoaderVI.Icon")!;
            Check(iconStream != null, "Missing embedded tray icon.");
            using var reader = new BinaryReader(iconStream!);
            Check(reader.ReadUInt16() == 0 && reader.ReadUInt16() == 1, "Invalid Windows icon header.");
            var count = reader.ReadUInt16();
            Check(count == 8, "Expected eight icon resolutions.");
            var sizes = new List<int>();
            for (var i = 0; i < count; i++)
            {
                var size = reader.ReadByte(); sizes.Add(size == 0 ? 256 : size);
                reader.ReadBytes(15);
            }
            Check(sizes.Contains(16) && sizes.Contains(32) && sizes.Contains(256), "Missing taskbar/tray/icon resolution.");
            iconStream!.Position = 0;
            using var icon = new System.Drawing.Icon(iconStream, 32, 32);
            Check(icon.Width == 32 && icon.Height == 32, "Native Windows tray icon cannot load its 32px frame.");
            var preferences = new AppConfig { ThemeMode = "Light", AccentName = "Pink & Blue", SidebarCollapsed = true, CloseToTray = true };
            var restored = JsonSerializer.Deserialize<AppConfig>(JsonSerializer.Serialize(preferences))!;
            Check(restored.SidebarCollapsed && restored.CloseToTray && restored.ThemeMode == "Light", "Appearance/tray preferences did not round trip.");
            Check(!new AppConfig().CloseToTray && !new AppConfig().MinimizeToTray, "Tray-only closing/minimizing must be opt-in.");
            Check(!ThemeCatalog.ValidHex("#123") && ThemeCatalog.ValidHex("#FF88CC"), "Custom accent validation failed.");
            Console.WriteLine($"PASS: {checks} shell checks (theme contrast, isolated app identity, update guard, and native icon loading).");
        }
        finally { ThemeService.Dispose(); app.Shutdown(); }
    }
}
