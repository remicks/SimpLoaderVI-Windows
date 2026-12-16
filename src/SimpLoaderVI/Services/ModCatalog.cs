// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Text.Json;

namespace SimpLoaderVI.Services;

/// <summary>Curated project metadata, never executable install instructions from a remote feed.</summary>
public static class ModCatalog
{
    public sealed record Mod(string Id, string Name, string Description, string Compatibility, string Requirements, string Project, string Downloads, string InstallKind = "manual");
    public static IReadOnlyList<Mod> Entries { get; } = [
        new("worldsmith", "World Smith Trainer VI", "In-game trainer and world tools.", "Project documents Darner, VIctory-based runners, ReVIctory and native Larp.", "Managed installation supports the three built-in data locations. CNF needs an additional loader; see the project instructions.", "https://git.gtahub.st/WorldSmith/WorldSmithTrainerVI", "https://git.gtahub.st/WorldSmith/WorldSmithTrainerVI/releases", "worldsmith"),
        new("kerosene", "Kerosene", "Trainer with teleport, vehicle, player and world controls.", "GTA VI Xbox 1.0.2.1; project documents Darner, VIctory and Larp variants.", "Managed install uses the Darner/VIctory mods package. Larp has a different package and installation procedure. Back up first and review the release's requirements.", "https://github.com/ACDevkit/Kerosene", "https://github.com/ACDevkit/Kerosene/releases", "kerosene"),
        new("menyoo", "Menyoo-DX12", "Menyoo-style trainer for DirectX 12 hosts.", "Project describes DX12 hosts; exact runner/build compatibility must be checked in its documentation.", "Trainer, Co-Op and different launchers can use different directories and DLLs. An existing proxy may belong to another mod. Checking the official Trainer release reads metadata only. The folder action opens Explorer without running anything. Verify the updater came from the publisher before running it yourself.", "https://github.com/joeplenty/menyoo-dx12", "https://github.com/joeplenty/menyoo-dx12/releases"),
        new("chiev", "Chiev VI", "Achievement support and tracking.", "Project documents native Larp 1.1.8+ and separate Darner/VIctory requirements.", "Standalone application and runner-specific integration. Download the appropriate build and follow the author's setup instructions.", "https://github.com/Lechefdev/chiev-vi", "https://github.com/Lechefdev/chiev-vi/releases"),
        new("scripthook", "ScriptHook VI", "Scripting SDK and dependency for compatible mods.", "Project targets the Xbox 1.0.2.1 game build on supported VIctory-based hosts.", "Developer dependency, not a universal drop-in trainer. Review the host/build requirements; remote installation scripts are not executed here.", "https://github.com/modpapi/scripthook-vi", "https://github.com/modpapi/scripthook-vi/releases"),
        new("vicex", "ViceX", "Standalone Darner companion tool.", "Darner; choose the build documented by the project.", "Now distributed as an executable. Download and configure it separately.", "https://git.gtahub.st/Draco/ViceX-darner", "https://git.gtahub.st/Draco/ViceX-darner/releases"),
        new("mfg-unlocker", "MFG Unlocker", "Frame-generation controls with mode-specific hardware and runtime requirements.", "DLSS MFG requires a compatible NVIDIA GPU and game integration. The project also documents experimental standalone XeMFG on AMD/Intel/NVIDIA; that is not verified Larp/game compatibility.", "Follow the official game/mode instructions for the actual host executable. Existing winmm.dll/version.dll may belong to another mod. SimpLoader's Darner MFG switch does not install this DLL. No DLLs are replaced or installers run here.", "https://github.com/dashdogy/MFG-Unlocker", "https://github.com/dashdogy/MFG-Unlocker/releases"),
        new("vice-mods", "Vice Mods VI (retired)", "This download listing is retired.", "SimpLoaderVI no longer links to or installs Vice Mods VI.", "Existing files and settings are untouched.", "", "")
    ];

    public enum Route { Managed, Instructions, Retired }

    public static Route RouteFor(Mod mod) => mod.InstallKind is "worldsmith" or "kerosene" ? Route.Managed :
        mod.Project.Length == 0 && mod.Downloads.Length == 0 ? Route.Retired : Route.Instructions;

    public static IReadOnlyList<Mod> Search(string query, Route? route = null)
    {
        var words = query.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return Entries.Where(mod => (route == null || RouteFor(mod) == route) &&
            words.All(word => (mod.Name + " " + mod.Description + " " + mod.Compatibility + " " + mod.Requirements)
                .Contains(word, StringComparison.OrdinalIgnoreCase))).ToArray();
    }

    public sealed record Package(string Tag, string Url, string Sha256);
    public static Package ReadKeroseneRelease(string json)
    {
        using var doc = JsonDocument.Parse(json);
        var release = doc.RootElement;
        var tag = release.GetProperty("tag_name").GetString() ?? "";
        var assets = release.GetProperty("assets").EnumerateArray().Where(a =>
            (a.GetProperty("name").GetString() ?? "").EndsWith("-victory-darner.zip", StringComparison.OrdinalIgnoreCase)).ToArray();
        if (tag.Length == 0 || assets.Length != 1) throw new InvalidDataException("The release has no unique Darner/VIctory package. Use the official download page.");
        var url = assets[0].GetProperty("browser_download_url").GetString() ?? "";
        var digest = assets[0].TryGetProperty("digest", out var value) ? value.GetString() ?? "" : "";
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || uri.Scheme != "https" || !uri.IsDefaultPort || uri.Host != "github.com" ||
            uri.UserInfo.Length != 0 || uri.Query.Length != 0 || uri.Fragment.Length != 0 || !uri.AbsolutePath.StartsWith("/ACDevkit/Kerosene/releases/download/", StringComparison.OrdinalIgnoreCase) ||
            !digest.StartsWith("sha256:", StringComparison.Ordinal) || !DownloadService.IsSha256(digest[7..]))
            throw new InvalidDataException("The release has no verified package URL and SHA-256 digest. Use the official download page.");
        return new(tag, url, digest[7..]);
    }

    public static void ExtractKerosene(string zip, string destination)
    {
        SafeStorage.ExtractZip(zip, destination, 2000, 256L << 20, name => {
            if (!name.StartsWith("mods/", StringComparison.Ordinal)) return null;
            var relative = name[5..];
            if (relative.Length == 0) return null;
            if (relative.Equals("ViceHook.dll", StringComparison.Ordinal) || relative.Equals("Kerosene.asi", StringComparison.Ordinal) || relative.StartsWith("Kerosene/", StringComparison.Ordinal)) return relative;
            throw new InvalidDataException("The package contains an unexpected mod payload. Review its new layout on the project page.");
        });
        if (!File.Exists(Path.Combine(destination, "ViceHook.dll")) || !File.Exists(Path.Combine(destination, "Kerosene.asi")) || !Directory.Exists(Path.Combine(destination, "Kerosene")))
            throw new InvalidDataException("The package is missing required Kerosene files.");
    }
}
