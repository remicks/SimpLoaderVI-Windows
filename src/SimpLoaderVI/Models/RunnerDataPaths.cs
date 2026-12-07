// SPDX-License-Identifier: GPL-3.0-only
namespace SimpLoaderVI.Models;

/// <summary>Explicit user-selected data locations. Empty means unknown, never an inferred writable folder.</summary>
public sealed class RunnerDataPaths
{
    public string Saves { get; set; } = "";
    public string Mods { get; set; } = "";
}
