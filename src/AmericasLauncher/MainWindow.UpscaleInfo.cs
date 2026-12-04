// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher;

/// <summary>
/// The Upscale box on the Darner page: the input (drawn) and output sizes of the picture chosen, following the rules of
/// Darner's own play code (the DLSS mode sets the drawn size; the output is the chosen picture size).
/// Adapted from isaac-btw/AmericasLauncher (MainWindow.UpscaleInfo.cs).
/// </summary>
public partial class MainWindow
{
    /// <summary>Recomputes the Upscale box from the picture, DLSS mode, frame generation type and console chosen.</summary>
    private void UpdateUpscaleInfo()
    {
        if (UpscaleInputText == null || NvConsoleBox == null || NvDlssBox == null || NvFgTypeBox == null || NvSOutBox == null || NvXResBox == null) return;
        var (input, output, note) = NvSelectedTag(NvConsoleBox) == "series-s"
            ? SeriesSUpscale(NvSelectedTag(NvDlssBox), NvSelectedTag(NvFgTypeBox), NvSelectedTag(NvSOutBox))
            : SeriesXUpscale(NvSelectedTag(NvDlssBox), NvSelectedTag(NvXResBox));
        UpscaleInputText.Text = Services.Localizer.T("Input:") + " " + input;
        UpscaleOutputText.Text = Services.Localizer.T("Output:") + " " + output;
        UpscaleNoteText.Text = Services.Localizer.T(note);
    }

    private static string UpscaleSize(int w, int h) => $"{w}x{h}";

    /// <summary>The DLSS scale factor of a mode (input = output / factor). DLAA draws at the output size.</summary>
    public static double DlssFactor(string mode) => mode switch
    {
        "dlaa" => 1.0,
        "quality" => 1.5,
        "balanced" => 1.724,
        "performance" => 2.0,
        "ultraperformance" => 3.0,
        _ => 1.5
    };

    public static (string Input, string Output, string Note) SeriesXUpscale(string dlss, string picture)
    {
        var (ow, oh) = picture == "4k" ? (3840, 2160) : (2560, 1440);
        if (dlss == "off")
        {
            if (picture == "1080to1440")
                return (UpscaleSize(1920, 1080), UpscaleSize(ow, oh), "Without DLSS the game draws at 1080p and shows 1440p.");
            return (UpscaleSize(ow, oh), UpscaleSize(ow, oh), "Without DLSS the game draws at the output size.");
        }
        var factor = DlssFactor(dlss);
        var input = UpscaleSize((int)Math.Round(ow / factor), (int)Math.Round(oh / factor));
        var note = dlss == "dlaa" ? "DLAA draws at the output size." : "DLSS draws the input size and upscales it to the output.";
        if (picture == "1080to1440") note = "With DLSS on, the 1080p option gives the same sizes as 1440p.";
        return (input, UpscaleSize(ow, oh), note);
    }

    public static (string Input, string Output, string Note) SeriesSUpscale(string dlss, string fgType, string outputTag)
    {
        var upscaling = dlss != "off" || fgType == "fsr4";
        // The mode: the DLSS one, or without DLSS the Quality size the game draws.
        var mode = dlss != "off" ? dlss : "quality";
        if (!upscaling)
            return ("1280x720", "1920x1080",
                "Without DLSS or FSR 4 the Series S draws at 720p (the game's own upscaler) and shows 1080p. The 1440p and 4K outputs need DLSS on.");
        if (outputTag == "")
        {
            var (iw0, ih0) = mode switch
            {
                "balanced" => (1113, 626),
                "performance" => (960, 540),
                "ultraperformance" => (640, 360),
                _ => (1280, 720)
            };
            return (UpscaleSize(iw0, ih0), "1920x1080", "DLSS draws this size and upscales it to 1080p.");
        }
        // Larger outputs: the scene is 1280x720 (853x480 at 1440p with Ultra Performance).
        var (ow, oh) = outputTag == "4k" ? (3840, 2160) : (2560, 1440);
        var (iw, ih) = outputTag == "1440" && mode == "ultraperformance" ? (853, 480) : (1280, 720);
        var note = outputTag == "4k"
            ? "At 4K the Series S draws at 720p and shows 4K."
            : "At 1440p the Series S draws at 720p (Ultra Performance: 480p) and shows 1440p.";
        return (UpscaleSize(iw, ih), UpscaleSize(ow, oh), note);
    }
}
