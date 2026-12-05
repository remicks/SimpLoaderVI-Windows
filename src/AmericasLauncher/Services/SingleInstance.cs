// SPDX-License-Identifier: GPL-3.0-only
using System.Security.Principal;
using System.Threading;

namespace AmericasLauncher.Services;

/// <summary>
/// One SimpLoaderVI per Windows sign-in. The first copy owns a mutex and listens on an event; a second copy sets the
/// event (so the first one shows its window) and exits. Names are per user and per elevation, so another account or an
/// administrator copy is not affected. Adapted from the user's RMPCS DesktopSession.
/// </summary>
public sealed class SingleInstance : IDisposable
{
    private readonly Mutex _mutex;
    private readonly EventWaitHandle? _signal;
    private RegisteredWaitHandle? _wait;

    public bool IsOwner { get; }

    /// <param name="waitForOwner">How long to wait for a running copy to exit first (after a self-update it is still closing).</param>
    public SingleInstance(TimeSpan waitForOwner, string? nameOverride = null)
    {
        var name = nameOverride ?? DefaultName();
        _mutex = new Mutex(false, @"Local\" + name + ".Instance");
        bool owned;
        try { owned = _mutex.WaitOne(waitForOwner); }
        catch (AbandonedMutexException) { owned = true; }   // the last owner crashed: the mutex is ours now
        IsOwner = owned;
        if (owned) _signal = new EventWaitHandle(false, EventResetMode.AutoReset, @"Local\" + name + ".Show");
    }

    public static string DefaultName()
    {
        using var id = WindowsIdentity.GetCurrent();
        var admin = new WindowsPrincipal(id).IsInRole(WindowsBuiltInRole.Administrator);
        return ProductInfo.Name + "." + id.User!.Value + (admin ? ".Admin" : ".Standard");
    }

    /// <summary>Second copy: asks the running one to show its window. False when it could not be reached.</summary>
    public static bool SignalOwner(string? nameOverride = null)
    {
        var name = nameOverride ?? DefaultName();
        // The owner may still be creating its event: retry briefly.
        for (var i = 0; i < 20; i++)
        {
            try
            {
                using var existing = EventWaitHandle.OpenExisting(@"Local\" + name + ".Show");
                return existing.Set();
            }
            catch (WaitHandleCannotBeOpenedException) { Thread.Sleep(50); }
            catch (UnauthorizedAccessException) { return false; }
        }
        return false;
    }

    /// <summary>Owner: <paramref name="show"/> runs on a pool thread each time another copy starts.</summary>
    public void Listen(Action show)
    {
        if (_signal != null && _wait == null)
            _wait = ThreadPool.RegisterWaitForSingleObject(_signal, (_, _) => show(), null, Timeout.Infinite, false);
    }

    public void Dispose()
    {
        _wait?.Unregister(null);
        _signal?.Dispose();
        if (IsOwner) try { _mutex.ReleaseMutex(); } catch (ApplicationException) { /* released on another thread */ }
        _mutex.Dispose();
    }
}
