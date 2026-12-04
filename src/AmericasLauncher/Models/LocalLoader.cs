namespace AmericasLauncher.Models;

/// <summary>A user-selected local program. Arguments are individual values, never shell commands.</summary>
public sealed class LocalLoader
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = "";
    public string FilePath { get; set; } = "";
    public string WorkingDirectory { get; set; } = "";
    public List<string> Arguments { get; set; } = new();
    public bool ShowConsole { get; set; } = true;
}
