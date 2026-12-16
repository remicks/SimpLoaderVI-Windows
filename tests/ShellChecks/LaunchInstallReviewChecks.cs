// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Text.Json;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

internal static class LaunchInstallReviewChecks
{
    internal static void Run(Action<bool, string> check)
    {
        var root = Path.Combine(Path.GetTempPath(), "SimpLoaderVI-review-check-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            var exe = Path.Combine(root, "runner.exe");
            var script = Path.Combine(root, "runner.cmd");
            File.WriteAllText(exe, "fixture executable only");
            File.WriteAllText(script, "fixture script only");
            var loader = new LocalLoader { Id = "fixture", Name = "Fixture", FilePath = exe, Arguments = ["private-value"] };
            var plan = LocalLoaderService.CreateStartInfo(loader);
            var shown = LaunchReview.Local(loader, plan);
            check(shown.Text.Contains(plan.FileName) && shown.Text.Contains(plan.WorkingDirectory) && !shown.Text.Contains("private-value"),
                "The local summary matches the actual process target while hiding raw arguments.");
            loader.Arguments[0] = "second-private-value";
            var changed = LaunchReview.Local(loader, LocalLoaderService.CreateStartInfo(loader));
            check(shown.Text == changed.Text && shown.Revision != changed.Revision, "Hidden values can invalidate a review without entering its display text.");
            var reviews = new Dictionary<string, string> { ["fixture"] = shown.Revision };
            check(!LaunchReview.Accept(reviews, "fixture", changed) && LaunchReview.Accept(reviews, "fixture", changed),
                "Drift blocks the first attempted start of a reviewed launch, not every later Play.");
            loader.FilePath = script;
            var wrapped = LocalLoaderService.CreateStartInfo(loader);
            shown = LaunchReview.Local(loader, wrapped);
            check(shown.Text.Contains(wrapped.FileName) && shown.Text.Contains(script) && shown.Text.Contains("not predicted") &&
                  !shown.Text.Contains("second-private-value"), "CMD preview identifies both interpreter and script without claiming child execution.");
            File.AppendAllText(script, " changed");
            check(shown.Revision != LaunchReview.Local(loader, wrapped).Revision, "Changing the reviewed script invalidates its snapshot.");
        }
        finally { SafeStorage.DeleteOwnedDirectory(root, Path.GetTempPath()); }

        RunnerBinaryOffer? Read(string json, bool alternate = false)
        {
            using var doc = JsonDocument.Parse(json);
            return RunnerBinaryOffer.Read(doc.RootElement, "darner.exe", alternate);
        }
        var preview = Read("""
            {"tag_name":"v2","prerelease":true,"assets":[{"name":"darner.exe","browser_download_url":"https://example.invalid/payload","size":1024,"digest":"sha256:aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa"}]}
            """);
        check(preview is { Tag: "v2", Name: "darner.exe", Bytes: 1024, Preview: true, Sha256.Length: 64 },
            "Review obtains exact build, preview channel, byte size and publisher digest from the selected asset.");
        check(Read("""
            {"tag_name":"v1","prerelease":false,"assets":[{"name":"darner-amd.exe","browser_download_url":"https://example.invalid/a"},{"name":"darner-nvidia.exe","browser_download_url":"https://example.invalid/b"}]}
            """, alternate: true) == null, "An ambiguous executable list must not pick a GPU variant by order.");
        check(Read("""
            {"tag_name":"v1","assets":[{"name":"darner.exe","browser_download_url":"https://example.invalid/a","digest":"sha256:bad"}]}
            """) is { Preview: null, Bytes: null, Sha256: null }, "Unknown channel, size and invalid digest are not reported as verified.");
        var profile = new RunnerProfile { Id = "fixture", Name = "Fixture", GitUrl = "https://github.com/test/fixture" };
        var asset = new NativePackages.Asset("v3", true, "runtime-amd-FULL.zip", "https://example.invalid/payload.zip", 2048, new string('a', 64));
        var review = SimpLoaderVI.MainWindow.NativeInstallReview(profile, asset);
        check(review.Contains("AMD") && review.Contains("Preview") && review.Contains("v3") && review.Contains("checked after download") &&
              review.Contains(NativePackages.DirectoryFor(profile)), "Native review shows exact preview artifact, GPU, checksum status and installation destination together.");
        check(NativePackages.GpuLabel("windows-FULL.zip").Contains("Not specified") && NativePackages.GpuLabel("windows-nvidia-FULL.zip") == "NVIDIA",
            "An unlabeled asset is not silently assumed to be an NVIDIA variant.");
    }
}
