// SPDX-License-Identifier: GPL-3.0-only
namespace SimpLoaderVI.Models;

public sealed class StandaloneSetup
{
    public int Format { get; set; } = 1;
    public string Runner { get; set; } = "";
    // Null restores the runner's missing-key/default behavior; unknown keys are never captured.
    public Dictionary<string, string?> Values { get; set; } = new();
}
