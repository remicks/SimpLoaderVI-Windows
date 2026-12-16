// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

internal static class RunnerProtectionChecks
{
    public static void Run(Action<bool, string> check)
    {
        var root = Path.Combine(Path.GetTempPath(), "SimpLoaderVI-ProtectRelink-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        var prior = RunnerService.CustomRunnersRoot;
        RunnerService.CustomRunnersRoot = Path.Combine(root, "runners");
        try
        {
            void Reject(Action action, string message)
            {
                try { action(); }
                catch (Exception ex) when (ex is IOException or InvalidDataException or InvalidOperationException)
                { check(true, message); return; }
                check(false, message);
            }
            var profile = new RunnerProfile { Id = "custom-protected-fixture", Name = "Fixture", Exe = @"target\release\fixture.exe" };
            var sourcePage = new SimpLoaderVI.Controls.RunnerPage(profile, RunnerIcons.Choices[0].Glyph);
            var requests = new List<string>();
            sourcePage.Requested = requests.Add;
            sourcePage.ProtectBuildButton!.RaiseEvent(new System.Windows.RoutedEventArgs(System.Windows.Controls.Button.ClickEvent));
            sourcePage.RestoreProtectedButton!.RaiseEvent(new System.Windows.RoutedEventArgs(System.Windows.Controls.Button.ClickEvent));
            check(requests.SequenceEqual(new[] { "protect-build", "restore-protected" }), "The offscreen production runner page routes separate protect and restore actions.");
            string built = RunnerService.BuildExePath(profile);
            Directory.CreateDirectory(Path.GetDirectoryName(built)!);
            File.WriteAllText(built, "inert-one");
            var buildDll = Path.Combine(Path.GetDirectoryName(built)!, "render.dll");
            File.WriteAllText(buildDll, "dll-one");
            RuntimePackages.Publish(profile, built, "v1", null);
            string live = RuntimePackages.DirectoryFor(profile);
            string liveExe = RunnerService.ExePath(profile);
            Directory.CreateDirectory(Path.Combine(live, "saves"));
            Directory.CreateDirectory(Path.Combine(live, "mods"));
            File.WriteAllText(Path.Combine(live, "saves", "slot.sav"), "progress");
            File.WriteAllText(Path.Combine(live, "mods", "custom.dll"), "user mod");
            File.WriteAllText(Path.Combine(live, "settings.ini"), "personal config");
            check(ProtectedRunnerBuild.Protect(profile, null) == "v1", "Explicit protection captures managed v1.");
            var slot = Path.Combine(ProtectedRunnerBuild.Root, profile.Id);
            var manifest = FolderSnapshots.Verify(slot);
            check(manifest.Files.Count == 2 && manifest.Files.All(x => x.Path is "fixture.exe" or "render.dll") && manifest.Directories.Count == 0,
                "Protected copy contains only exact immutable owned files.");
            File.WriteAllText(built, "inert-two");
            File.WriteAllText(buildDll, "dll-two");
            var automatic = RuntimePackages.Capture(profile, liveExe, "v1");
            RuntimePackages.SetPrevious(profile, automatic);
            RuntimePackages.Publish(profile, built, "v2", liveExe);
            for (int i = 0; i < 4; ++i) RuntimePackages.SetPrevious(profile, RuntimePackages.Capture(profile, liveExe, "rotating" + i));
            check(ProtectedRunnerBuild.Version(profile) == "v1" && File.ReadAllText(Path.Combine(slot, "payload", "fixture.exe")) == "inert-one",
                "Automatic previous rotation leaves the protected build untouched.");
            Reject(() => ProtectedRunnerBuild.Protect(profile, null), "A protected slot requires explicit replacement.");
            check(ProtectedRunnerBuild.Restore(profile, "v1") == "v1" &&
                File.ReadAllText(liveExe) == "inert-one" &&
                File.ReadAllText(Path.Combine(live, "mods", "custom.dll")) == "user mod" &&
                File.ReadAllText(Path.Combine(live, "saves", "slot.sav")) == "progress" &&
                File.ReadAllText(Path.Combine(live, "settings.ini")) == "personal config" &&
                RuntimePackages.PreviousSnapshot(profile) != null,
                "Restore retains current user data and creates a build-only undo.");
            check(ProtectedRunnerBuild.Protect(profile, "v1") == "v1", "Reviewed replacement is permitted.");
            File.WriteAllText(liveExe, "changed!!");
            Reject(() => ProtectedRunnerBuild.Protect(profile, "v1"), "Local file modification cannot be protected under the old build digest.");
            Reject(() => ProtectedRunnerBuild.Restore(profile, "v1"), "Local file modification prevents overwrite on protected restore.");
            check(File.ReadAllText(liveExe) == "changed!!", "Refused restore preserves local bytes.");
            File.WriteAllText(Path.Combine(slot, "payload", "render.dll"), "tampered");
            Reject(() => ProtectedRunnerBuild.Restore(profile, "v1"), "Modified protected bytes cannot restore.");

            string old = Path.Combine(root, "old"), moved = Path.Combine(root, "moved"), folder = Path.Combine(moved, "bin");
            Directory.CreateDirectory(folder);
            string exe = Path.Combine(folder, "launcher.exe");
            File.WriteAllText(exe, "inert relink");
            var local = new LocalLoader { Name = "Relink fixture", FilePath = Path.Combine(old, "bin", "launcher.exe"), WorkingDirectory = old };
            var localPage = new SimpLoaderVI.Controls.RunnerPage(new RunnerProfile { Id = "local-" + local.Id, Name = local.Name, LocalLoader = local }, RunnerIcons.Choices[0].Glyph);
            localPage.Requested = requests.Add;
            static IEnumerable<object> Children(System.Windows.DependencyObject node)
            {
                foreach (var child in System.Windows.LogicalTreeHelper.GetChildren(node))
                {
                    yield return child;
                    if (child is System.Windows.DependencyObject nested)
                        foreach (var item in Children(nested)) yield return item;
                }
            }
            var relink = Children(localPage).OfType<System.Windows.Controls.Button>().Single(button => (string?)button.Content == "Relink moved runner");
            relink.RaiseEvent(new System.Windows.RoutedEventArgs(System.Windows.Controls.Button.ClickEvent));
            check(requests.Last() == "relink-local" && localPage.ProtectBuildButton == null, "The actual local runner page exposes only relink, not managed protection.");
            var review = LocalRunnerRelink.Preview(local, moved);
            check(review.RelativeExe == Path.Combine("bin", "launcher.exe") && review.Summary.Contains(exe) && !Directory.Exists(old),
                "Relink reviews the exact relative executable without scanning the former location.");
            using (var approved = LocalRunnerRelink.Revalidate(local, review))
                check(approved.Loader.FilePath == exe && approved.Loader.WorkingDirectory == moved && approved.Loader.Id == local.Id &&
                    local.WorkingDirectory == old, "Apply decision creates a changed runner definition only, preserving identity.");
            File.WriteAllText(exe, "changed relink");
            Reject(() => LocalRunnerRelink.Revalidate(local, review).Dispose(), "File changes after review invalidate approval.");
            local.Name = "other";
            Reject(() => LocalRunnerRelink.Revalidate(local, review).Dispose(), "Definition changes after review invalidate approval.");
            local.Arguments = ["--unreviewed"];
            Reject(() => LocalRunnerRelink.Preview(local, moved), "Custom arguments are not relocated implicitly.");
            local.Arguments = [];
            local.FilePath = Path.Combine(root, "outside.exe");
            Reject(() => LocalRunnerRelink.Preview(local, moved), "A saved launcher outside its working root is not guessed.");
        }
        finally
        {
            RunnerService.CustomRunnersRoot = prior;
            SafeStorage.DeleteOwnedDirectory(root, Path.GetTempPath());
        }
    }
}
