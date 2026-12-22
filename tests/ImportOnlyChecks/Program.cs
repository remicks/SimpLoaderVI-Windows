// SPDX-License-Identifier: GPL-3.0-only
using SimpLoaderVI.Services;
using System.Xml.Linq;
using System.Text.Json;

var checks = 0;
void Check(bool condition, string name)
{
    if (!condition) throw new Exception(name);
    checks++;
}
async Task Denied(Func<Task> action)
{
    try { await action(); throw new Exception("Unexpected acquisition success"); }
    catch (InvalidOperationException e) { Check(e.Message == DownloadService.ImportOnlyMessage, "Denied before network"); }
}
var temp = Path.Combine(Path.GetTempPath(), "simp-import-only-" + Guid.NewGuid());
Directory.CreateDirectory(temp);
try
{
    var file = Path.Combine(temp, "existing.zip");
    var missing = Path.Combine(temp, "missing.zip");
    File.WriteAllText(file, "abc");
    foreach (var address in new[] { "https://example.invalid/mod.zip", "http://127.0.0.1:1/runner.zip", "file:///tmp/runner.zip", "invalid", "" })
    {
        foreach (var target in new[] { file, missing })
            await Denied(() => DownloadService.DownloadToFileAsync(address, target, 100, sha256: new string('a',64)));
        await Denied(() => DownloadService.GetApiTextAsync(address, refresh: true));
        Check(File.ReadAllText(file) == "abc" && !File.Exists(missing) && Directory.GetFiles(temp).Length == 1, "Existing and absent targets remain untouched");
    }
    Check(await DownloadService.Sha256FileAsync(file) == "BA7816BF8F01CFEA414140DE5DAE2223B00361A396177A9CB410FF61F20015AD", "App hash helper remains functional");
    Check((await DownloadService.ReadBoundedAsync(new StringContent("abc"), 3)).Length == 3, "Bounded response remains functional");
    try { await DownloadService.ReadBoundedAsync(new StringContent("abcd"), 3); throw new Exception("Oversize accepted"); } catch(IOException) { checks++; }
}
finally { Directory.Delete(temp, true); }
var root = new DirectoryInfo(AppContext.BaseDirectory);
while (root != null && !File.Exists(Path.Combine(root.FullName, "src/SimpLoaderVI/MainWindow.xaml"))) root = root.Parent;
if (root == null) throw new Exception("Source missing");
var app = Path.Combine(root.FullName, "src/SimpLoaderVI");
var xaml = XDocument.Load(Path.Combine(app, "MainWindow.xaml"));
XNamespace x = "http://schemas.microsoft.com/winfx/2006/xaml";
XElement? Named(string name) => xaml.Descendants().FirstOrDefault(e => (string?)e.Attribute(x + "Name") == name);
foreach (var absent in new[] { "ModCatalogBox","CatalogDownloadsButton","CatalogProjectButton","NvidiaInstallMenu","ReVIctoryInstallMenu","WorldSmithCheckButton" })
    Check(Named(absent) == null, absent + " removed");
foreach (var hidden in new[] { "UpdateSourceButton","InstallButton","NvidiaCheckButton","ReVIctoryCheckButton","PortStatusNavButton","SettingsBuildsCard" })
    Check((string?)Named(hidden)?.Attribute("Visibility") == "Collapsed", hidden + " hidden");
foreach (var local in new[] { "ModsAddZipButton","CatalogRestoreButton","HomeAddRunnersButton","CheckLauncherUpdateButton","NvidiaInstallButton","ReVIctoryInstallButton" })
    Check(Named(local) != null && (string?)Named(local)?.Attribute("Visibility") != "Collapsed", local + " retained");
using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(app, "Data/runners.json")));
foreach (var profile in json.RootElement.EnumerateArray())
    Check(profile.GetProperty("gitUrl").GetString() == "" && profile.GetProperty("dependencies").GetArrayLength() == 0 && profile.GetProperty("buildCommands").GetArrayLength() == 0, "No bundled acquisition recipes");
Console.WriteLine($"PASS: {checks} import-only checks.");
