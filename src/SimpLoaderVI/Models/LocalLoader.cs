// SPDX-License-Identifier: GPL-3.0-only
namespace SimpLoaderVI.Models;

/// <summary>A user-selected local program. Arguments are individual values, never shell commands.</summary>
public sealed class LocalLoader
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = "";
    public string FilePath { get; set; } = "";
    public string WorkingDirectory { get; set; } = "";
    public List<string> Arguments { get; set; } = new();
    public bool LarpRuntime { get; set; }
    public string GameExecutable { get; set; } = "";
    public string DataDirectory { get; set; } = "";
    public string CacheDirectory { get; set; } = "";
    public string ConsoleModel { get; set; } = "series-s";
    public int FrameRate { get; set; } = 30;
    public bool ShowConsole { get; set; } = true;
}
