// SPDX-License-Identifier: GPL-3.0-only
namespace SimpLoaderVI.Services;

/// <summary>
/// SimpLoaderVI Setup's command line. Shared with SimpLoaderVI, whose in-app updater starts setup with <see cref="UpdateArguments"/>
/// and --log &lt;file&gt;.
/// The Inno Setup switches SimpLoaderVI 4.0.1 and earlier pass to a downloaded setup (/VERYSILENT ... /AUTOUPDATE /LOG=...) still
/// work, so older installs update to this setup in one step.
/// </summary>
public sealed record SetupOptions(bool Silent, bool Relaunch, string? Folder, string? UiTestFolder, string? Payload, string? LogFile)
{
    /// <summary>What the in-app updater passes: install over this copy without questions, then reopen SimpLoaderVI with --after-update.</summary>
    public static IReadOnlyList<string> UpdateArguments { get; } = Array.AsReadOnly(new[] { "--silent", "--relaunch" });

    public static SetupOptions Parse(IReadOnlyList<string> args)
    {
        bool silent = false, relaunch = false; string? folder = null, uiTest = null, payload = null, log = null;
        for (var i = 0; i < args.Count; i++)
        {
            var arg = args[i];
            string? Next() => i + 1 < args.Count ? args[++i] : null;
            if (Is(arg, "--silent") || Is(arg, "/SILENT") || Is(arg, "/VERYSILENT")) silent = true;
            // /AUTOUPDATE is what SimpLoaderVI 4.0.1's updater passes; the old installer then reopened it with --after-update.
            else if (Is(arg, "--relaunch") || Is(arg, "/AUTOUPDATE")) relaunch = true;
            else if (Is(arg, "--dir")) folder = Next();
            else if (arg.StartsWith("/DIR=", StringComparison.OrdinalIgnoreCase)) folder = arg[5..].Trim('"');
            else if (Is(arg, "--log")) log = Next();
            else if (arg.StartsWith("/LOG=", StringComparison.OrdinalIgnoreCase)) log = arg[5..].Trim('"');
            else if (Is(arg, "--ui-test")) uiTest = Next();
            else if (Is(arg, "--payload")) payload = Next();
            // Other Inno switches (/SUPPRESSMSGBOXES, /NORESTART, /CLOSEAPPLICATIONS, /NOCANCEL, /SP-) need nothing here:
            // setup never restarts Windows, never shows prompts when silent, and waits for SimpLoaderVI to close by itself.
        }
        return new(silent, relaunch, Blank(folder), Blank(uiTest), Blank(payload), Blank(log));
    }

    private static bool Is(string arg, string name) => arg.Equals(name, StringComparison.OrdinalIgnoreCase);
    private static string? Blank(string? value) => string.IsNullOrWhiteSpace(value) ? null : value;
}
