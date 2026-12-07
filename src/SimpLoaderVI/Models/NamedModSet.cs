// SPDX-License-Identifier: GPL-3.0-only
namespace SimpLoaderVI.Models;

public sealed class NamedModSet
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = "";
    public string RunnerKey { get; set; } = "";
    public Dictionary<string, bool> States { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public override string ToString() => Name;
}
