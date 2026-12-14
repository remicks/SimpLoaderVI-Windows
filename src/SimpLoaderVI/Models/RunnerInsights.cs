// SPDX-License-Identifier: GPL-3.0-only
namespace SimpLoaderVI.Models;

public enum RunnerSessionOutcome { Exited, NonZeroExit, Stopped, StartFailed, TrackingEnded }
public sealed record RunnerSession(string Runner, string Version, DateTimeOffset StartedUtc, int Seconds, RunnerSessionOutcome Outcome);
public sealed record RunnerDisplayPreference(string? Display, bool CheckHdr);
