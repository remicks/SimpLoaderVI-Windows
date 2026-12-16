// SPDX-License-Identifier: GPL-3.0-only
using System.Globalization;
using SimpLoaderVI.Models;
namespace SimpLoaderVI.Services;

public sealed record AccentPreset(string Name, string Hex);
public sealed record ThemePalette(string Window, string Surface, string Raised, string Text, string Muted, string Border, string Hover, string Selection, string SubtleBorder, string SwitchOff);
public static class ThemeCatalog
{
    public static readonly string[] Modes = ["System", "Light", "Dark"];
    public static IReadOnlyList<string> SharedUiFonts { get; } = Array.AsReadOnly(new[]
    {
        "Barlow", "Rajdhani", "Atkinson Hyperlegible", "Lato", "Poppins", "Hind", "PT Sans", "Oxygen",
        "Outfit", "Sora", "IBM Plex Sans", "Source Sans 3", "Montserrat", "Space Grotesk"
    });
    public static IReadOnlyList<string> WindowsUiFonts { get; } = Array.AsReadOnly(new[]
    { "Segoe UI", "Segoe UI Variable Text", "Aptos", "Calibri", "Tahoma" });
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
    private static string? BuiltInThemeBackground(string? preset) => preset switch
    {
        "Grandaddy Purple" => "theme-grandaddy-purple.jpg",
        "Kush After Dark" => "theme-kush-after-dark.jpg",
        "Sour Diesel" => "theme-sour-diesel.jpg",
        "Northern Lights Out" => "theme-northern-lights-out.jpg",
        _ => null
    };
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
    public static IReadOnlyList<AccentPreset> Presets { get; } = Array.AsReadOnly(new[] {
        new AccentPreset(DefaultPreset, "#B3E369"), new(ViceNightsPreset, "#D6127A"), new("Pink & Blue", "#F07DBB"), new("Midnight Purple", "#D58AFF"), new("Electric Blue", "#629BFF"), new("Neon Cyan", "#45DDEB"), new("Emerald Green", "#64E6BA"),
        new("Crimson Red", "#BE2B4E"), new("Sunset Orange", "#FFB66B"), new("Gold", "#EAC75F"),
        new("Ocean Slate", "#4EA5C7"), new("Nordic Frost", "#88A9D8"), new("Forest Mist", "#57A68A"),
        new("Warm Sand", "#B58B50"), new("Rose Quartz", "#C982A2"), new("Graphite", "#8E99A8"),
        // v0.13.13 minimal palettes: low-saturation neutrals with one restrained accent.
        new("Mono", "#71717A"), new("Ink & Paper", "#3F6FA8"), new("Sage", "#6E9179"), new("Clay", "#B07560"), new("Lilac Haze", "#8A80C0"),
        new("Grandaddy Purple", "#C185F5"), new("Sour Diesel", "#C8D65D"), new("Northern Lights Out", "#58D6B4"),
        // Last, so the list reads as presets first; it uses the colour typed below the list.
        new("Custom", "#F07DBB") });

    /// <summary>A saved preset name as it is today: "Hot Pink" was the same colour as "Pink & Blue" and was merged into it.</summary>
    public static string NormalizePreset(string? name) =>
        name == "Hot Pink" ? "Pink & Blue" : Presets.Any(p => p.Name == name) ? name! : DefaultPreset;
    public static ThemePalette Surfaces(string name, bool dark) => (name, dark) switch
    {
        (ViceNightsPreset, true) => new("#120822", "#1B0F2E", "#261643", "#FFF1FA", "#C9A7DC", "#7B4C99", "#321C55", "#3D1F5E", "#33204D", "#5C4478"),
        (ViceNightsPreset, false) => new("#FFF1E8", "#FFFAF6", "#FCE4EE", "#2A1035", "#6B3F7A", "#B07FA6", "#FBE0EC", "#F7CFE3", "#F0D3E1", "#7A5583"),
        ("Ocean Slate", true) => new("#101B24", "#15232C", "#20323F", "#F2F9FC", "#A9BBC5", "#647986", "#2C4655", "#294556", "#2D4654", "#405766"),
        ("Ocean Slate", false) => new("#F1F6F8", "#F9FCFD", "#E8F0F4", "#1C2F3B", "#526174", "#718395", "#E1EBF0", "#DFEAF4", "#D3E0E8", "#536B7C"),
        ("Nordic Frost", true) => new("#141B28", "#1B2535", "#263346", "#EFF5FC", "#B7C8DF", "#71839C", "#34475D", "#324963", "#35465E", "#4F627C"),
        ("Nordic Frost", false) => new("#F2F5FA", "#FBFCFF", "#E9EEF6", "#25354C", "#53657E", "#7A899E", "#E2E9F4", "#DCE5F2", "#D6DFEC", "#5A6C86"),
        ("Forest Mist", true) => new("#111E1A", "#192A24", "#233A31", "#F0F8F2", "#B2C9BC", "#718E7D", "#304C40", "#2C4A3C", "#355246", "#446853"),
        ("Forest Mist", false) => new("#F3F7F3", "#FCFEFB", "#EAF2E9", "#273D2C", "#536B59", "#7D927F", "#E0ECDF", "#DCEADC", "#D7E4D5", "#58755D"),
        ("Warm Sand", true) => new("#221C17", "#2E251E", "#3C3026", "#FCF5E9", "#D1BDA3", "#9B856C", "#4B3C2D", "#503E29", "#574736", "#796047"),
        ("Warm Sand", false) => new("#FAF6EE", "#FFFDF8", "#F4EDDF", "#433526", "#6E593F", "#99866C", "#EEE3D0", "#EBDFC7", "#E6D9C2", "#7A6548"),
        ("Rose Quartz", true) => new("#21171F", "#2D202A", "#3C2B37", "#FDF2FA", "#D4B5C9", "#9E7A92", "#4C3544", "#50364A", "#594052", "#79596F"),
        ("Rose Quartz", false) => new("#FBF4F8", "#FFFBFE", "#F6EAF1", "#4A3041", "#705368", "#9C8193", "#EFDFE9", "#EEDCE7", "#E8D4E1", "#7D5E74"),
        ("Graphite", true) => new("#171A1E", "#22262C", "#2E343C", "#F4F6F9", "#BEC7D2", "#818E9E", "#3A424D", "#3C4755", "#414A56", "#596575"),
        ("Graphite", false) => new("#F3F5F7", "#FDFEFE", "#EBEFF3", "#2D3641", "#546172", "#84909E", "#E0E6ED", "#DDE4EC", "#D8DFE7", "#627184"),
        ("Mono", true) => new("#111113", "#18181B", "#222226", "#F4F4F5", "#A8A8B0", "#6B6B74", "#2C2C31", "#303036", "#2E2E33", "#5E5E66"),
        ("Mono", false) => new("#F6F6F7", "#FFFFFF", "#EFEFF1", "#18181B", "#52525B", "#8A8A93", "#EAEAEC", "#E4E4E7", "#E1E1E4", "#6B6B74"),
        ("Ink & Paper", true) => new("#10141A", "#161B22", "#1F2630", "#EEF2F7", "#A9B4C2", "#687586", "#28313D", "#2A3442", "#2A323D", "#556273"),
        ("Ink & Paper", false) => new("#F7F6F2", "#FFFEFB", "#F0EEE8", "#1E2A38", "#4F5B69", "#8B8F94", "#EAE8E1", "#E5E3DC", "#E2DFD7", "#67707B"),
        ("Sage", true) => new("#121614", "#181E1B", "#212A25", "#EEF3EF", "#A9B7AE", "#6A7B70", "#2A352F", "#2C3931", "#2C362F", "#55645A"),
        ("Sage", false) => new("#F5F7F4", "#FFFFFF", "#EEF2EE", "#1F2B23", "#4F5E54", "#87958B", "#E7ECE7", "#E2E9E3", "#DEE5DF", "#627266"),
        ("Clay", true) => new("#171312", "#1F1917", "#2A2220", "#F6EFEC", "#BDACA6", "#7F6D67", "#352B28", "#3A2E2A", "#362C29", "#6A5852"),
        ("Clay", false) => new("#F8F5F3", "#FFFFFF", "#F1ECE9", "#2E2421", "#5F504B", "#95867F", "#EBE4E0", "#E7DED9", "#E3DAD5", "#76655F"),
        ("Lilac Haze", true) => new("#141319", "#1B1A22", "#25232E", "#F2F0F8", "#B2ADC4", "#716C85", "#2E2B39", "#322E40", "#2F2C39", "#5C5770"),
        ("Lilac Haze", false) => new("#F7F6FA", "#FFFFFF", "#F0EEF6", "#26233A", "#575270", "#8F8AA5", "#E9E6F2", "#E4E0F0", "#E1DEEB", "#6C6785"),
        ("Grandaddy Purple", true) => new("#190F26", "#231435", "#301B48", "#FAF1FF", "#D2B8EA", "#8766AC", "#3F2659", "#482669", "#3B2A51", "#695080"),
        ("Grandaddy Purple", false) => new("#F6EFFC", "#FFFCFF", "#EEE2F9", "#311742", "#654574", "#9374A8", "#EBDCF8", "#E7D1F7", "#E2D0EC", "#79548D"),
        ("Kush After Dark", true) => new("#101A10", "#172518", "#203322", "#F2F9DE", "#BCD295", "#769358", "#2C4327", "#354F29", "#31442A", "#5D763D"),
        ("Kush After Dark", false) => new("#F2F6E7", "#FCFFF6", "#E9F0DB", "#263320", "#546941", "#81976A", "#E3ECD3", "#DBE8C6", "#D6E1C8", "#607449"),
        ("Sour Diesel", true) => new("#171917", "#202320", "#2B302B", "#F7F8DF", "#CAD0A1", "#7F8A54", "#353D2E", "#443C26", "#3C432F", "#6D7144"),
        ("Sour Diesel", false) => new("#F7F6EB", "#FFFDF6", "#F1ECD9", "#353522", "#605C40", "#908761", "#F0E9D3", "#EAE2C0", "#E4DDC7", "#746D4D"),
        ("Northern Lights Out", true) => new("#091B20", "#0E2529", "#173338", "#E9FBF6", "#A4CEC6", "#578C85", "#21474A", "#245052", "#2B4849", "#497470"),
        ("Northern Lights Out", false) => new("#EEF8F5", "#F8FFFC", "#E2F2ED", "#173C3B", "#486864", "#719390", "#DAEFE9", "#D0EAE3", "#D2E6E1", "#547873"),
        (_, true) => new("#111019", "#171522", "#211E2D", "#F4F0FF", "#AEA6BD", "#655871", "#393047", "#352844", "#393141", "#51495F"),
        _ => new("#F5F7FA", "#FFFFFF", "#EDF1F6", "#202938", "#526174", "#8492A6", "#E7ECF3", "#E5EAF3", "#DCE2EB", "#637083")
    };
    public static string NormalizeHex(string? value)
    {
        string hex = (value ?? "").Trim(); if (!hex.StartsWith('#')) hex = "#" + hex;
        return hex.Length == 7 && hex[1..].All(char.IsAsciiHexDigit) ? hex.ToUpperInvariant() : "#D58AFF";
    }
    public static bool ValidHex(string? value) => value is not null && value.Trim().TrimStart('#') is var digits && digits.Length == 6 && digits.All(char.IsAsciiHexDigit) && value.Trim().Count(c=>c=='#') <= 1 && (!value.Contains('#') || value.Trim().StartsWith('#'));
    internal static string EffectiveAccent(string name, string? custom) =>
        name == "Custom" ? NormalizeHex(custom) : Accent(name, NormalizeHex(custom));
    public static string Accent(string name, string custom) => Presets.FirstOrDefault(x=>x.Name==name)?.Hex ?? NormalizeHex(custom);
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

