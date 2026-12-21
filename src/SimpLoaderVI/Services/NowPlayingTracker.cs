// SPDX-License-Identifier: GPL-3.0-only
namespace SimpLoaderVI.Services;

/// <summary>UI-thread state for a launcher-owned invocation. Never searches for processes.</summary>
internal sealed class NowPlayingTracker
{
    internal sealed record Session(object Owner, string Name, string Key, string Folder, Func<bool>? StillRunning);
    private Session? _session;

    internal void Start(object owner, string name, string key, string folder, Func<bool>? stillRunning = null) =>
        _session = new(owner, name, key, folder, stillRunning);

    internal void Finish(object owner)
    {
        if (ReferenceEquals(_session?.Owner, owner)) _session = null;
    }

    internal Session? Current => _session is { } session && (session.StillRunning?.Invoke() ?? true) ? session : null;
}
