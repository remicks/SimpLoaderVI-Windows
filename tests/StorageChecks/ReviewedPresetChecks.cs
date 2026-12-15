// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

internal static class ReviewedPresetChecks
{
    public static void Run(string root, Action<bool, string> check)
    {
        var path = Path.Combine(root, "reviewed-presets.json");
        var preset = new LaunchPreset { Name = "Fast", ExtraArgs = "--new", Env = new(StringComparer.OrdinalIgnoreCase) { ["KEEP"] = "new", ["PATH"] = "blocked" } };
        var current = new RunnerLaunchOptions { ExtraArgs = "--old", Env = new(StringComparer.OrdinalIgnoreCase) { ["KEEP"] = "old", ["REMOVE"] = "yes" } };
        var seed = new LaunchOptionsStore();
        seed.Set("selected", current); seed.Set("peer", new() { ExtraArgs = "--peer" });
        check(seed.Save(path) == null, "Fixture options saved.");
        var bytes = File.ReadAllBytes(path);
        var (next, changes, unsupported) = ReviewedLaunchPreset.Plan(current, preset);
        check(changes.Count == 3 && changes.Any(x => x.Contains("REMOVE") && x.Contains("(not set)") ) &&
              unsupported.Count == 1 && !next.Env.ContainsKey("PATH") && bytes.SequenceEqual(File.ReadAllBytes(path)), "Preview describes changed/removed options and does not write unsupported or any files.");
        string? Write(RunnerLaunchOptions options, RunnerLaunchOptions expected)
        {
            var store = new LaunchOptionsStore();
            store.Set("selected", options);
            return store.Save(path, "selected", LaunchOptionsStore.Fingerprint(expected));
        }
        check(Write(next, new() { ExtraArgs = "--stale" }) != null && bytes.SequenceEqual(File.ReadAllBytes(path)), "Stale preview cannot modify settings.");
        check(Write(next, current) == null && LaunchOptionsStore.Load(path).Get("selected")?.ExtraArgs == "--new", "Explicit apply commits reviewed values.");
        check(Write(current, next) == null && LaunchOptionsStore.Load(path).Get("selected")?.Env["REMOVE"] == "yes" &&
              LaunchOptionsStore.Load(path).Get("peer")?.ExtraArgs == "--peer", "Undo restores previous settings without affecting other runners.");
        check(Write(next, next) != null && LaunchOptionsStore.Load(path).Get("selected")?.ExtraArgs == "--old", "Stale undo cannot overwrite newer settings.");
    }
}
