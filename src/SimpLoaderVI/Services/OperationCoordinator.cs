// SPDX-License-Identifier: GPL-3.0-only
using System.Collections.ObjectModel;

namespace SimpLoaderVI.Services;

/// <summary>One writer at a time. Call on the UI context; callbacks retain that context and receive owned cancellation.</summary>
public sealed class OperationCoordinator
{
    public sealed class Job(string key, string name, Func<CancellationToken, Task> run)
    {
        public Guid Id { get; } = Guid.NewGuid();
        public string Key { get; } = key;
        public string Name { get; } = name;
        internal Func<CancellationToken, Task> Run { get; } = run;
        public bool? Succeeded { get; internal set; }
        public string Detail { get; internal set; } = "";
        internal TaskCompletionSource Completion { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
    }
    public ObservableCollection<Job> Pending { get; } = [];
    public Job? Active { get; private set; }
    private CancellationTokenSource? _cancellation;
    private readonly AsyncLocal<Guid?> _lease = new();
    private sealed record AmbientLease(OperationCoordinator Owner, Guid Id, CancellationToken Token);
    private static readonly AsyncLocal<AmbientLease?> Ambient = new();
    public static CancellationToken AmbientToken => Ambient.Value is { } lease && lease.Owner.Active?.Id == lease.Id ? lease.Token : default;
    public bool HasWork => Active != null || Pending.Count > 0;
    public bool OwnsLease => Active != null && _lease.Value == Active.Id;
    public CancellationToken Token => OwnsLease ? _cancellation?.Token ?? default : default;
    public void ReportResult(bool success, string detail = "") { if (OwnsLease && Active is { } job) { job.Succeeded = success; job.Detail = detail; } }
    public event Action? Changed;
    public event Action<string>? Message;
    public Task Enqueue(string key, string name, Func<CancellationToken, Task> run)
    {
        if (Pending.Count >= 32) throw new InvalidOperationException("The queue is full (32 waiting operations).");
        if (Active?.Key == key || Pending.Any(x => x.Key == key)) throw new InvalidOperationException("An operation for this entry is already queued or running.");
        var job = new Job(key, name, run); Pending.Add(job); Changed?.Invoke();
        if (Active == null) _ = PumpAsync();
        return job.Completion.Task;
    }
    private async Task PumpAsync()
    {
        while (Pending.Count > 0)
        {
            Active = Pending[0]; Pending.RemoveAt(0);
            using var cts = new CancellationTokenSource(); _cancellation = cts;
            _lease.Value = Active.Id; Ambient.Value = new(this, Active.Id, cts.Token); Changed?.Invoke();
            var job = Active; Exception? error = null; var cancelled = false;
            try { cts.Token.ThrowIfCancellationRequested(); await job.Run(cts.Token); if (job.Succeeded == false) throw new InvalidOperationException(string.IsNullOrWhiteSpace(job.Detail) ? "The operation did not finish. Check Activity for details." : job.Detail); Message?.Invoke(job.Name + ": finished."); }
            catch (OperationCanceledException) when (cts.IsCancellationRequested) { cancelled = true; Message?.Invoke(job.Name + ": cancelled. Completed file swaps were kept."); }
            catch (Exception ex) { error = ex; Message?.Invoke(job.Name + ": " + ex.Message); }
            finally { _lease.Value = null; Ambient.Value = null; _cancellation = null; Active = null; Changed?.Invoke(); }
            // Completion observers must never see a stale active lease.
            if (cancelled) job.Completion.TrySetCanceled(cts.Token);
            else if (error != null) job.Completion.TrySetException(error);
            else job.Completion.TrySetResult();
        }
    }
    public void CancelActive() { _cancellation?.Cancel(); Changed?.Invoke(); }
    public void Remove(Job job) { if (Pending.Remove(job)) job.Completion.TrySetCanceled(); Changed?.Invoke(); }
    public void Move(Job job, int offset)
    {
        var index = Pending.IndexOf(job); var next = index + offset;
        if (index >= 0 && next >= 0 && next < Pending.Count) Pending.Move(index, next);
        Changed?.Invoke();
    }
}
