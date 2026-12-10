// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Net;
using System.Text.RegularExpressions;
using SimpLoaderVI.Services;

// Every visible label in MainWindow.xaml has a translation in every language. Names of products, runners and
// languages, web addresses and fixed values are exempt; anything else new fails here until it is translated.
internal static class TranslationCoverageChecks
{
    private static readonly HashSet<string> Exempt = new(StringComparer.Ordinal)
    {
        "%LocalAppData%\\darner\\cache", "DLSS", "Darner", "FoxHound", "ReVIctory", "ReVIctory Launcher", "SimpLoaderVI",
        "World Smith Trainer VI", "INFO", "series-s", "series-x", "portwatch-vi.xyz", "github.com/NotHGM/save-garage",
        "https://git.gtahub.st/WorldSmith/WorldSmithTrainerVI", "by ReTerryDavis", "by readmet3xt-lab",
        "GPU: AMD", "GPU: Nvidia", "GitHub ↗", "NVIDIA REFLEX", "Series X", "Series S", "by TrustNo1-Coder",
        "English", "Español", "Français", "Italiano", "Polski", "Português (BR)", "Türkçe",
    };

    public static void Run(Action<bool, string> check)
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "src/SimpLoaderVI/MainWindow.xaml"))) dir = dir.Parent;
        if (dir == null) throw new IOException("Production XAML not found.");
        var xaml = File.ReadAllText(Path.Combine(dir.FullName, "src/SimpLoaderVI/MainWindow.xaml"));
        var labels = new HashSet<string>(StringComparer.Ordinal);
        foreach (var attribute in new[] { "Content", "Text", "Header", "ToolTip", "AutomationProperties.Name", "Title" })
            foreach (Match m in Regex.Matches(xaml, @"\s" + Regex.Escape(attribute) + "=\"([^\"{][^\"]*)\""))
            {
                var label = WebUtility.HtmlDecode(m.Groups[1].Value).Trim();
                if (Regex.IsMatch(label, "[A-Za-z]{2}") && !Exempt.Contains(label)) labels.Add(label);
            }

        var missing = new List<string>();
        var before = Localizer.Language;
        try
        {
            foreach (var language in new[] { Localizer.Russian, Localizer.Spanish, Localizer.French, Localizer.Turkish, Localizer.Polish, Localizer.Portuguese, Localizer.SimplifiedChinese, Localizer.Italian })
            {
                Localizer.SetLanguage(language);
                foreach (var label in labels.Where(l => !Localizer.Has(l))) missing.Add(language + ": " + label);
            }
        }
        finally { Localizer.SetLanguage(before); }
        check(missing.Count == 0, "Untranslated labels: " + string.Join(Environment.NewLine, missing.Order(StringComparer.Ordinal)));
        check(labels.Count > 300, "The label scan must find the window's labels.");
    }
}
