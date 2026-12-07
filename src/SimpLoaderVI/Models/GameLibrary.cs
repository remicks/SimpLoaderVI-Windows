// SPDX-License-Identifier: GPL-3.0-only
namespace SimpLoaderVI.Models;
public sealed class GameLibrary
{
    public int Format { get; set; } = 2;
    public List<GameSetup> Profiles { get; set; } = [];
    public List<string> Favorites { get; set; } = [];
}
public sealed class GameSetup
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = "";
    public string RunnerId { get; set; } = "";
    public StandaloneSetup? Standalone { get; set; }
    public string GameFolder { get; set; } = "";
    public string GameExe { get; set; } = "";
    public Dictionary<string, string> SaveTitles { get; set; } = [];
    public RunnerLaunchOptions Options { get; set; } = new();
    public override string ToString() => Standalone == null ? Name : Name + " (" + Standalone.Runner + ")";
}
