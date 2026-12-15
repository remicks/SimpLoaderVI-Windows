// SPDX-License-Identifier: GPL-3.0-only
using System.Text.Json;
using SimpLoaderVI.Models;

namespace SimpLoaderVI.Services;

public static class ReviewedLaunchPreset
{
    public static (RunnerLaunchOptions Next, List<string> Changes, List<string> Unsupported) Plan(RunnerLaunchOptions current, LaunchPreset preset)
    {
        var settings = new RunnerLaunchOptions { Presets = current.Presets.ToList(), ExtraArgs = current.ExtraArgs };
        var changes = new List<string>();
        var unsupported = new List<string>();
        foreach (var key in current.Env.Keys.Union(preset.Env.Keys, StringComparer.OrdinalIgnoreCase).Order(StringComparer.OrdinalIgnoreCase))
        {
            var before = current.Env.GetValueOrDefault(key);
            var after = preset.Env.GetValueOrDefault(key);
            if (!LaunchOptionsService.IsValidName(key) || LaunchOptionsService.BlockedName(key) != null || LaunchOptionsService.CheckValue(after) != null)
            {
                unsupported.Add(JsonSerializer.Serialize(key) + ": unsupported; left unchanged.");
                if (before != null) settings.Env.Add(key, before);
                continue;
            }
            if (after != null) settings.Env.Add(key, after);
            if (before != after) changes.Add(JsonSerializer.Serialize(key) + ": " + Format(before) + " → " + Format(after));
        }
        if (LaunchOptionsService.CheckArgs(preset.ExtraArgs) is { } problem)
            unsupported.Add("Arguments: unsupported; left unchanged. " + problem);
        else
        {
            settings.ExtraArgs = preset.ExtraArgs.Trim();
            if (settings.ExtraArgs != current.ExtraArgs)
                changes.Add("Arguments: " + Format(current.ExtraArgs) + " → " + Format(settings.ExtraArgs));
        }
        return (settings, changes, unsupported);
    }

    private static string Format(string? text) => text == null ? "(not set)" : JsonSerializer.Serialize(text);
}
