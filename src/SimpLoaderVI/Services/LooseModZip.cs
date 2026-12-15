// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Text.RegularExpressions;

namespace SimpLoaderVI.Services;

public static class LooseModZip
{
    private const int MaxEntries = 25;
    private const long MaxBytes = 64L * 1024 * 1024;
    private static readonly HashSet<string> ProxyNames = new(StringComparer.OrdinalIgnoreCase)
        { "dxgi", "d3d9", "d3d11", "d3d12", "dinput8", "winmm", "version", "xinput1_3", "xinput1_4", "dsound", "opengl32" };
    private static readonly Regex FileName = new(@"\A[A-Za-z0-9][A-Za-z0-9_.-]{0,95}\.(?:dll|asi)\z",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.NonBacktracking);
    private static readonly Regex DeviceName = new(@"\A(?:CON|PRN|AUX|NUL|COM[0-9]|LPT[0-9])(?:\.|\z)",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.NonBacktracking);

    public static string[] Extract(string zip, string ownedStage)
    {
        if (!Path.IsPathFullyQualified(zip) || zip.Length < 3 || !char.IsAsciiLetter(zip[0]) || zip[1] != ':' ||
            !Path.GetExtension(zip).Equals(".zip", StringComparison.OrdinalIgnoreCase) ||
            SafeStorage.HasReparsePoint(zip) || new FileInfo(zip).Length > MaxBytes)
            throw new InvalidDataException("Select an unlinked local ZIP no larger than 64 MiB.");
        if (Directory.Exists(ownedStage) || File.Exists(ownedStage) || SafeStorage.HasReparsePoint(ownedStage))
            throw new IOException("The temporary mod folder cannot be used.");
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        bool? wrapped = null;
        var wrapperDirectory = false;
        SafeStorage.ExtractZip(zip, ownedStage, MaxEntries, MaxBytes, entry =>
        {
            if (entry.Equals("mods/", StringComparison.OrdinalIgnoreCase))
            {
                if (wrapperDirectory || wrapped == false) throw new InvalidDataException("The ZIP mixes unsupported layouts.");
                wrapperDirectory = true;
                return "mods/"; // let SafeStorage validate link metadata even for the directory entry
            }
            var inWrapper = entry.StartsWith("mods/", StringComparison.OrdinalIgnoreCase);
            var leaf = inWrapper ? entry[5..] : entry;
            if (wrapped != null && wrapped.Value != inWrapper || wrapperDirectory && !inWrapper ||
                !FileName.IsMatch(leaf) || DeviceName.IsMatch(leaf) ||
                ProxyNames.Contains(Path.GetFileNameWithoutExtension(leaf)) || !names.Add(leaf))
                throw new InvalidDataException("Unsupported ZIP layout. Select loose .dll or .asi files instead, or use the publisher's instructions.");
            wrapped = inWrapper;
            return inWrapper ? "mods/" + leaf : leaf;
        });
        if (names.Count == 0) throw new InvalidDataException("The ZIP contains no supported loose mod files.");
        var root = wrapped == true ? Path.Combine(ownedStage, "mods") : ownedStage;
        return names.Order(StringComparer.OrdinalIgnoreCase).Select(name => Path.Combine(root, name)).ToArray();
    }
}
