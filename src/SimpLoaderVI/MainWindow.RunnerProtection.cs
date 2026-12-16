// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Windows;
using Microsoft.Win32;
using SimpLoaderVI.Controls;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

public partial class MainWindow
{
    private void RefreshProtectedBuild(RunnerPage page)
    {
        if (page.ProtectBuildButton is not { } protect || page.RestoreProtectedButton is not { } restore) return;
        var profile = page.Profile;
        var version = ProtectedRunnerBuild.Version(profile);
        protect.IsEnabled = ProtectedRunnerBuild.Available(profile);
        restore.IsEnabled = protect.IsEnabled && version != null;
        page.ProtectedBuildStatus.Text = version is not null
            ? "Protected build: " + version + " (chosen by you; gameplay not checked)."
            : ProtectedRunnerBuild.HasSlot(profile) ? "Protected build unreadable. Nothing will overwrite it."
            : "No protected build. Only supported app-managed source builds can be protected.";
    }

    private async Task RunnerProtectionActionAsync(RunnerPage page, string action)
    {
        if (_activeRunnerPageKey != page.Key || RefuseWhileStorageWorkActive("Managing runner paths or builds")) return;
        if (action == "relink-local")
        {
            if (!page.IsLocal || page.Profile.LocalLoader is not { } local || page.Dirty)
                throw new InvalidOperationException("Open a saved local runner and save or revert its pending edits before relinking.");
            var expected = page.SavedDefinition;
            EnsureLocalDefinitionCurrent(local.Id, expected);
            var picker = new OpenFolderDialog { Title = "Choose the new working folder for this runner" };
            if (picker.ShowDialog(this) != true) return;
            var review = await Task.Run(() => LocalRunnerRelink.Preview(local, picker.FolderName));
            if (_activeRunnerPageKey != page.Key || page.Dirty || RefuseWhileStorageWorkActive("Relinking runner")) return;
            if (ShowTextPreview("Review runner relink", review.Summary, false, "Save relink", cancelDefault: true, allowCopy: false) == null) return;
            if (_activeRunnerPageKey != page.Key || page.Dirty) return;
            var saved = _config.LocalLoaders.FirstOrDefault(x => x.Id == local.Id) ?? throw new InvalidDataException("The runner was removed.");
            using var prepared = await Task.Run(() => LocalRunnerRelink.Revalidate(saved, review));
            if (_activeRunnerPageKey != page.Key || page.Dirty) return;
            await SaveLocalDefinitionAsync(prepared.Loader, expected);
            if (!page.Dirty) page.LoadLocal(prepared.Loader);
            page.Status.Text = "Runner relinked. No files, saves, mods, or cache locations changed.";
            return;
        }

        var profile = page.Profile;
        if (!ProtectedRunnerBuild.Available(profile)) throw new InvalidOperationException("This runner does not have an app-managed source runtime.");
        var current = RuntimePackages.Read(RuntimePackages.DirectoryFor(profile)) ?? throw new InvalidDataException("The managed runtime is missing.");
        bool restore = action == "restore-protected";
        var previous = ProtectedRunnerBuild.Version(profile);
        if (restore && (previous is null || RefusePinned(profile.Id))) return;
        if (!restore && previous is null && ProtectedRunnerBuild.HasSlot(profile)) throw new InvalidDataException("The protected build is unreadable; it will not be overwritten.");
        var checkpointIdentity = ProtectedRunnerBuild.CheckpointIdentity(profile);
        string title = restore ? "Restore protected build" : "Protect known-good build";
        string detail = restore
            ? $"Restore {previous} in place of {current.Version}? The installed ownership list must match. Current saves are backed up first; configs and mods stay in place."
            : $"Protect {current.Version}? Only supported files in the app-owned runtime are kept; no configs, saves, mods, or caches. " +
              (previous == null ? "Automatic previous-build rotation will not remove this copy." : $"This explicitly replaces protected build {previous}.") +
              " This is your choice, not proof the game runs.";
        if (ShowTextPreview(title, detail, false, title, cancelDefault: true, allowCopy: false) == null) return;
        if (ProtectedRunnerBuild.CheckpointIdentity(profile) != checkpointIdentity) throw new InvalidOperationException("Protected checkpoint changed. Review again.");
        await QueueOperationAsync("runner:" + profile.Id, title + ": " + profile.Name,
            () => RunnerDefinition(profile) + "|" + ProtectedRunnerBuild.CheckpointIdentity(profile), async token =>
        {
            SetBusy(true);
            try
            {
                if (RuntimePackages.Read(RuntimePackages.DirectoryFor(profile))?.Version != current.Version ||
                    ProtectedRunnerBuild.Version(profile) != previous)
                    throw new InvalidOperationException("The installed or protected version changed. Review this operation again.");
                if (restore && (RefusePinned(profile.Id) || !await BackupSavesForProfileAsync(profile, Log, token))) return;
                if (ProtectedRunnerBuild.CheckpointIdentity(profile) != checkpointIdentity)
                    throw new InvalidOperationException("Protected checkpoint changed. Review again.");
                string version = await Task.Run(() => restore ? ProtectedRunnerBuild.Restore(profile, previous!, token) :
                    ProtectedRunnerBuild.Protect(profile, previous, token));
                if (restore)
                {
                    _config.InstalledVersions[profile.Id] = version;
                    _configService.SaveInBackground(_config);
                    _ = RefreshVersionAsync();
                }
                _operations.ReportResult(true);
                Log(title + ": " + version);
            }
            finally { SetBusy(false); RefreshProtectedBuild(page); }
        });
    }
}
