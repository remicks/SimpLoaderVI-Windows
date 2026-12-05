// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Models;

/// <summary>
/// One setting of ReVIctory's own launcher window. <see cref="File"/> is the file under %LOCALAPPDATA%\revictory that
/// holds it: launcher.txt (the launcher's choices) or overlay.txt (what the launcher and the in-game menu share).
/// </summary>
public sealed record ReVIctorySetting(string File, string Group, string Key, string Label, string Hint, (string Value, string Label)[] Values, bool IsText = false)
{
    /// <summary>The value ReVIctory uses when the file does not hold the key (the first value).</summary>
    public string Default => Values[0].Value;

    /// <summary>An on/off setting, shown as a switch.</summary>
    public bool IsSwitch => !IsText && Values.Length == 2 && Values.Any(v => v.Label == "On") && Values.Any(v => v.Label == "Off");
}

/// <summary>
/// The settings of ReVIctory's launcher window (github.com/ReTerryDavis/ReVIctory, apps/victory/src/launcher/choices.rs),
/// with the defaults it uses for a missing key. exe and save_profile are set elsewhere (Settings and Default save).
/// </summary>
public static class ReVIctorySettings
{
    public const string LauncherFile = "launcher.txt";
    public const string OverlayFile = "overlay.txt";

    private static readonly (string, string)[] OffOn = { ("0", "Off"), ("1", "On") };
    private static readonly (string, string)[] OnOff = { ("1", "On"), ("0", "Off") };

    public static readonly ReVIctorySetting[] All =
    {
        new(LauncherFile, "Picture", "output", "Output resolution", "The size of the picture the game makes. Native uses your main monitor's size.", new[]
        {
            ("", "3840×2160 (4K, default)"), ("native", "Native (monitor)"), ("1280x720", "1280×720 (720p)"), ("1920x1080", "1920×1080 (1080p)"),
            ("2560x1440", "2560×1440 (1440p)"), ("1920x1200", "1920×1200 (16:10)"), ("2560x1600", "2560×1600 (16:10)"),
            ("2560x1080", "2560×1080 (21:9)"), ("3440x1440", "3440×1440 (21:9)"), ("3840x1600", "3840×1600 (21:9)"),
            ("3840x1080", "3840×1080 (32:9)"), ("5120x1440", "5120×1440 (32:9)"), ("5120x2160", "5120×2160 (21:9 5K2K)")
        }),
        new(OverlayFile, "Picture", "frame_interval_ms", "Frame cap", "The highest frame rate the game runs at.", new[] { ("33.333", "30 fps"), ("25.000", "40 fps"), ("16.667", "60 fps"), ("0.000", "Uncapped") }),
        new(LauncherFile, "Picture", "series_s", "Series S mode", "Runs the game as an Xbox Series S: 1920×1080 at most and lighter settings. For cards with 8 GB of memory or less.", OffOn),
        new(LauncherFile, "Picture", "ultrawide", "Ultrawide (Hor+)", "Shows more at the sides on a wide screen instead of stretching the picture.", OffOn),
        new(LauncherFile, "Picture", "borderless", "Borderless window", "Runs the game in a window without borders that fills the screen.", OffOn),
        new(LauncherFile, "Picture", "ray_tracing", "Ray tracing", "Builds the ray tracing the game uses. Slower and needs more card memory.", OffOn),
        new(LauncherFile, "Picture", "pc_quality", "PC quality", "Lighter shadows, fog, water and detail than the console's, for a higher frame rate.", OnOff),

        new(OverlayFile, "Upscaling and frame generation", "fsr_profile", "Upscaler", "AMD FSR upscaling. Off keeps the game's own upscaler.", new[]
        {
            ("off", "Game's own upscaler"), ("quality", "Quality (1440p to 4K)"), ("balanced", "Balanced (1270p to 4K)"),
            ("performance", "Performance (1080p to 4K)"), ("ultra-performance", "Ultra Performance (720p to 4K)"), ("native", "Native (100% native AA)")
        }),
        new(OverlayFile, "Upscaling and frame generation", "fsr_version", "FSR version", "FSR 4 looks better on cards that offer it. FSR 3.1 works on more cards.", new[] { ("4", "FSR 4"), ("3", "FSR 3.1") }),
        new(OverlayFile, "Upscaling and frame generation", "fsr_framegen", "FSR frame generation", "Adds generated frames between the game's own for a smoother picture.", OffOn),
        new(LauncherFile, "Upscaling and frame generation", "framegen_3", "Use FSR 3.1 frame generation", "Frame generation by FSR 3.1 even where FSR 4's is offered.", OffOn),
        new(LauncherFile, "Upscaling and frame generation", "dlss", "NVIDIA DLSS", "NVIDIA DLSS upscaling in place of FSR. NVIDIA cards only.", OffOn),
        new(LauncherFile, "Upscaling and frame generation", "dlss_fg", "DLSS frame generation", "NVIDIA DLSS frame generation. Off uses AMD FSR frame generation. NVIDIA cards only.", new[] { ("0", "Off (FSR)"), ("2", "2x"), ("3", "3x"), ("4", "4x") }),
        new(LauncherFile, "Upscaling and frame generation", "nvidia", "NVIDIA compatibility mode", "Settings that NVIDIA cards need. ReVIctory turns this on by itself when it finds an NVIDIA card.", OffOn),

        new(LauncherFile, "Performance", "threads", "Worker threads", "How many CPU threads the game's work is spread over. Auto fits your CPU.", new[] { ("auto", "Auto"), ("low", "Low"), ("medium", "Medium"), ("high", "High"), ("max", "Max") }),
        new(LauncherFile, "Performance", "inplace", "In-place memory", "Keeps game memory in place instead of copying it. Windows + buffers is faster but can crash on some cards.", new[] { ("1", "Windows"), ("0", "Off"), ("2", "Windows + buffers") }),
        new(LauncherFile, "Performance", "adapter", "GPU (exact name)", "Which graphics card runs the game, on a PC with more than one. Empty lets Windows pick.", new[] { ("", "") }, IsText: true),
        new(LauncherFile, "Performance", "fast", "Fast path", "ReVIctory's faster ways of sending work to the card.", OnOff),
        new(LauncherFile, "Performance", "stream", "Faster streaming", "Loads the world's textures sooner.", OnOff),
        new(LauncherFile, "Performance", "soft", "Soft pages", "Lets the game's memory grow as it needs it.", OnOff),
        new(LauncherFile, "Performance", "gpu_opt", "GPU optimizations", "Faster shaders and fewer waits on the card.", OnOff),

        new(LauncherFile, "Other", "prompts", "Button prompts", "Which buttons the game shows in its hints.", new[] { ("", "Xbox (default)"), ("playstation", "PlayStation"), ("keyboard", "Keyboard") }),
        new(LauncherFile, "Other", "extra", "Extra settings", "NAME=value settings with ; between them. They go over all the others. For testing.", new[] { ("", "") }, IsText: true),
        new(LauncherFile, "Other", "skip_intro", "Skip intro movie", "Skips the game's startup movie. Cutscenes still play.", OffOn),
        new(LauncherFile, "Other", "prepare", "Prepare before each start", "Translates shaders and warms the game's pipelines before every start. Slower to start, fewer stutters.", OffOn),
        new(LauncherFile, "Other", "log", "Write a log", "Writes the play log in the logs folder.", OnOff),
    };
}
