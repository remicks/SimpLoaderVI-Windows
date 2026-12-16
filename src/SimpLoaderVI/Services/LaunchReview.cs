// SPDX-License-Identifier: GPL-3.0-only
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
using SimpLoaderVI.Models;

namespace SimpLoaderVI.Services;

internal sealed record LaunchReview(string Text, string Revision)
{
    internal static bool Accept(IDictionary<string, string> reviews, string key, LaunchReview actual)
    {
        if (!reviews.TryGetValue(key, out var reviewed)) return true;
        reviews.Remove(key);
        return reviewed == actual.Revision;
    }

    internal static LaunchReview Create(string name, string exe, string work, string description, object revision, string? script = null)
    {
        // Only allow-listed fields are ever displayed. Arguments, environment values and raw commands stay private.
        var report = Localizer.T("Runner:") + " " + name + "\n" + Localizer.T("Program:") + " " + exe + "\n" +
            Localizer.T("Working folder:") + " " + work + "\n" + description;
        if (script != null) report += "\n" + Localizer.T("Script:") + " " + script;
        var inputs = JsonSerializer.SerializeToUtf8Bytes(new { exe, work, script, revision, Program = FileStamp(exe), Script = FileStamp(script) });
        return new(report, Convert.ToHexString(SHA256.HashData(inputs)));
    }

    internal static object? FileStamp(string? file)
    {
        if (string.IsNullOrWhiteSpace(file)) return null;
        try { var info = new FileInfo(file); return info.Exists ? new { info.Length, info.LastWriteTimeUtc } : null; }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException) { return null; }
    }

    internal static LaunchReview Local(LocalLoader loader, ProcessStartInfo start, string? profile = null)
    {
        var script = start.Environment.TryGetValue("AL_LOCAL_LOADER", out var value) &&
            Path.GetExtension(loader.FilePath).ToLowerInvariant() is ".cmd" or ".bat" ? value : null;
        var details = Localizer.T(loader.ShowConsole ? "Console window: shown." : "Console window: hidden.");
        if (script != null) details += "\n" + Localizer.T("Script contents and any programs it starts are not predicted.");
        else if (loader.LarpRuntime)
            details += "\n" + Localizer.T("Console mode:") + " " + loader.ConsoleModel +
                "\n" + Localizer.T("Frame rate:") + " " + loader.FrameRate +
                "\n" + Localizer.T("Game executable:") + " " + loader.GameExecutable +
                "\n" + Localizer.T("Persistent data folder:") + " " + loader.DataDirectory +
                "\n" + Localizer.T("Cache folder:") + " " + loader.CacheDirectory;
        if (!loader.LarpRuntime && loader.Arguments.Count > 0)
            details += "\n" + string.Format(Localizer.T("Extra arguments: {0} (values hidden)."), loader.Arguments.Count);
        if (!string.IsNullOrWhiteSpace(profile)) details += "\n" + Localizer.T("Profile:") + " " + profile;
        return Create(loader.Name, start.FileName, start.WorkingDirectory, details, loader, script);
    }
}
