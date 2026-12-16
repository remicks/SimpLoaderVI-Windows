// SPDX-License-Identifier: GPL-3.0-only
using System.Globalization;
using SimpLoaderVI.Models;
using SuiteAppearance;
namespace SimpLoaderVI.Services;

public sealed record AccentPreset(string Name, string Hex);
public sealed record ThemePalette(string Window, string Surface, string Raised, string Text, string Muted, string Border, string Hover, string Selection, string SubtleBorder, string SwitchOff);
public static class ThemeCatalog
{
    public static readonly string[] Modes = ["System", "Light", "Dark"];
    public static IReadOnlyList<string> SharedUiFonts => SuiteAppearanceCatalog.BundledFonts;
    public static IReadOnlyList<string> WindowsUiFonts => SuiteAppearanceCatalog.WindowsFonts;
    public static IEnumerable<string> UiFonts => SharedUiFonts.Concat(WindowsUiFonts);
    public static string NormalizeUiFont(string? name) => UiFonts.Contains(name) ? name! : "Segoe UI";

    public const string DefaultHeadingFont = "Bowlby One";
    public const string SameAsInterfaceFont = "Interface font";
    /// <summary>
    /// Heading font choices. The display fonts are bundled from Google Fonts (SIL Open Font License 1.1, see
    /// assets/fonts/OFL-*.txt) as WPF resources; "Interface font" uses the chosen interface font.
    /// </summary>
    public static readonly string[] HeadingFonts = [DefaultHeadingFont, "Rubik Mono One", "Bungee", "Chicle", "Shrikhand", SameAsInterfaceFont];
    public static string NormalizeHeadingFont(string? name) => HeadingFonts.Contains(name) ? name! : DefaultHeadingFont;

    public const string NoBackground = "None";
    public const string ThemeDefaultBackground = AppConfig.ThemeDefaultBackground;
    private static readonly Dictionary<string, SuiteTheme> Themes =
        SuiteAppearanceCatalog.Themes.ToDictionary(theme => theme.Name, StringComparer.Ordinal);
    private static string? BuiltInThemeBackground(string? preset) =>
        Themes.GetValueOrDefault(DisplayPreset(preset))?.Background;
    /// <summary>
    /// Window background pictures (assets/backgrounds, 1920x1080 JPEG resources). They sit under a scrim in the window
    /// colour, so the pages stay readable in every palette; see THIRD-PARTY-NOTICES.md for where each one comes from.
    /// </summary>
    public static IReadOnlyList<(string Name, string File)> Backgrounds { get; } = Array.AsReadOnly(new[] {
        ("Sad Puppy", "13-sad-puppy.jpg"), ("Sunset Grid", "09-sunset-grid.jpg"), ("Neon Skyline", "10-neon-skyline.jpg"), ("Palm Coast", "11-palm-coast.jpg"),
        ("Wireframe Mountains", "12-wireframe-mountains.jpg"), ("Neon Highway", "01-neon-grid-sunset.jpg"), ("Pink Clouds", "02-retro-cloudy-sunset.jpg"),
        ("Island Dusk", "03-retro-sunrise-lake.jpg"), ("Low Sun", "04-sunset-3.jpg"), ("Night Drive", "05-retro-car-sunset.jpg"),
        ("Tropical Beach", "06-tropical-beach.jpg"), ("Palm Silhouettes", "07-palms-purple.jpg"), ("Boulevard Palms", "08-evening-palms.jpg") });
    public static IEnumerable<string> BackgroundNames => Backgrounds.Select(b => b.Name).Prepend(NoBackground).Prepend(ThemeDefaultBackground);
    public static string NormalizeBackground(string? name) => name == ThemeDefaultBackground || Backgrounds.Any(b => b.Name == name) ? name! : NoBackground;
    public static string? BackgroundFile(string? name, string? preset = null) => NormalizeBackground(name) switch
    {
        ThemeDefaultBackground => BuiltInThemeBackground(preset),
        NoBackground => null,
        var named => Backgrounds.FirstOrDefault(b => b.Name == named).File
    };
    /// <summary>How much of the window colour covers a background picture: enough that body text keeps 4.5:1 everywhere.</summary>
    public static double BackgroundScrim(bool dark) => dark ? 0.88 : 0.92;
    public const string DefaultPreset = AppConfig.DefaultAccentName;
    public const string ViceNightsPreset = "Vice Nights";
    public static IReadOnlyList<AccentPreset> Presets { get; } = Array.AsReadOnly(SuiteAppearanceCatalog.Themes
        .OrderByDescending(theme => theme.Name == DefaultPreset).Select(theme => new AccentPreset(theme.Name, theme.Accent)).Append(new("Custom", "#F07DBB")).ToArray());

    // Older VI files used Hot Pink for Pink & Blue. The shared same-name option needs its own stored key.
    private const string SuiteHotPink = "Suite Hot Pink";
    public static string DisplayPreset(string? saved) => NormalizePreset(saved) is SuiteHotPink ? "Hot Pink" : NormalizePreset(saved);
    public static string PickerPreset(string? displayed) => displayed == "Hot Pink" ? SuiteHotPink : NormalizePreset(displayed);

    public static string NormalizePreset(string? name) => name switch
    {
        "Degenerates Gold" => "Studio Gold",
        "Hot Pink" => "Pink & Blue",
        SuiteHotPink => SuiteHotPink,
        "Custom" => name,
        not null when Themes.ContainsKey(name) => name,
        _ => DefaultPreset
    };

    public static ThemePalette Surfaces(string name, bool dark)
    {
        var theme = Themes[name == "Custom" ? "Graphite" : DisplayPreset(name)];
        var palette = dark ? theme.Dark : theme.Light;
        var surface = dark ? palette.Rail : palette.Panel;
        var raised = dark ? palette.Panel : palette.Rail;
        return new(palette.Canvas, surface, raised, palette.Ink, palette.Muted, palette.Edge, palette.Hover,
            palette.Selection, palette.SubtleEdge, palette.SwitchOff);
    }
    public static string NormalizeHex(string? value)
    {
        string hex = (value ?? "").Trim(); if (!hex.StartsWith('#')) hex = "#" + hex;
        return hex.Length == 7 && hex[1..].All(char.IsAsciiHexDigit) ? hex.ToUpperInvariant() : "#D58AFF";
    }
    public static bool ValidHex(string? value) => value is not null && value.Trim().TrimStart('#') is var digits && digits.Length == 6 && digits.All(char.IsAsciiHexDigit) && value.Trim().Count(c=>c=='#') <= 1 && (!value.Contains('#') || value.Trim().StartsWith('#'));
    internal static string EffectiveAccent(string name, string? custom) =>
        name == "Custom" ? NormalizeHex(custom) : Accent(name, NormalizeHex(custom));
    public static string Accent(string name, string custom) => Presets.FirstOrDefault(x=>x.Name==DisplayPreset(name))?.Hex ?? NormalizeHex(custom);
    public static string Rgb(int red,int green,int blue)
    { if (red is < 0 or > 255 || green is < 0 or > 255 || blue is < 0 or > 255) throw new ArgumentOutOfRangeException(); return $"#{red:X2}{green:X2}{blue:X2}"; }
    public static (int Red,int Green,int Blue) Components(string hex)
    { hex=NormalizeHex(hex); return (int.Parse(hex[1..3],NumberStyles.HexNumber),int.Parse(hex[3..5],NumberStyles.HexNumber),int.Parse(hex[5..7],NumberStyles.HexNumber)); }
    public static double Contrast(string first,string second)
    {
        double L(string value) { var (r,g,b)=Components(value); double Linear(int n) { double x=n/255d;return x<=0.04045?x/12.92:Math.Pow((x+0.055)/1.055,2.4); } return 0.2126*Linear(r)+0.7152*Linear(g)+0.0722*Linear(b); }
        double a=L(first),b=L(second); return (Math.Max(a,b)+0.05)/(Math.Min(a,b)+0.05);
    }
    public static string OnAccent(string accent) => Contrast(accent,"#000000")>=Contrast(accent,"#FFFFFF")?"#000000":"#FFFFFF";
    public static string ReadableAccent(string accent,string surface)
    {
        if(Contrast(accent,surface)>=4.5)return accent;
        var (r,g,b)=Components(accent); int end=OnAccent(surface)=="#000000"?0:255;
        for(int i=1;i<=100;i++) { double amount=i/100d; string candidate=Rgb((int)Math.Round(r+(end-r)*amount),(int)Math.Round(g+(end-g)*amount),(int)Math.Round(b+(end-b)*amount)); if(Contrast(candidate,surface)>=4.5)return candidate; }
        return end==0?"#000000":"#FFFFFF";
    }
}

