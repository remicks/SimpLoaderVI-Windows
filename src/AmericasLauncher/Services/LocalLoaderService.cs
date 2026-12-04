using System.Diagnostics;
using System.IO;
using AmericasLauncher.Models;

namespace AmericasLauncher.Services;

public static class LocalLoaderService
{
    public static ProcessStartInfo CreateStartInfo(LocalLoader loader)
    {
        if (string.IsNullOrWhiteSpace(loader.Name))
            throw new ArgumentException("Give the loader a name.");
        var path = LocalPath(loader.FilePath);
        var extension = Path.GetExtension(path);
        var script = extension.Equals(".bat", StringComparison.OrdinalIgnoreCase) ||
                     extension.Equals(".cmd", StringComparison.OrdinalIgnoreCase);
        if (!script && !extension.Equals(".exe", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Choose a .bat, .cmd, or .exe file.");
        if (!File.Exists(path)) throw new FileNotFoundException("Loader file not found. Browse to its new location.", path);
        var directory = string.IsNullOrWhiteSpace(loader.WorkingDirectory)
            ? Path.GetDirectoryName(path)! : LocalPath(loader.WorkingDirectory);
        if (!Directory.Exists(directory)) throw new DirectoryNotFoundException("Working folder not found: " + directory);

        var start = new ProcessStartInfo
        {
            FileName = path,
            WorkingDirectory = directory,
            UseShellExecute = false,
            CreateNoWindow = !loader.ShowConsole
        };
        if (script)
        {
            // Use the system interpreter, with AutoRun and delayed expansion disabled.
            // Values enter the command through environment expansion, not concatenated paths.
            start.FileName = Path.Combine(Environment.SystemDirectory, "cmd.exe");
            start.Environment["AL_LOCAL_LOADER"] = path;
            var references = new List<string>();
            for (var i = 0; i < loader.Arguments.Count; i++)
            {
                var argument = loader.Arguments[i];
                // cmd and the batch file both parse arguments. Reject shell syntax rather than
                // pretend that Windows executable argument escaping also protects batch files.
                if (argument.IndexOfAny(['"', '%', '!', '^', '&', '|', '<', '>', '\r', '\n', '\0']) >= 0)
                    throw new ArgumentException("Batch arguments cannot contain quotes, %, !, ^, &, |, <, or >. Enter plain values, one per line; spaces are supported.");
                var key = "AL_LOCAL_ARG_" + i;
                start.Environment[key] = argument;
                references.Add("\"%" + key + "%\"");
            }
            start.Arguments = "/d /v:off /s /c \"\"%AL_LOCAL_LOADER%\"" +
                              (references.Count == 0 ? "" : " " + string.Join(" ", references)) + "\"";
        }
        else
        {
            foreach (var argument in loader.Arguments)
            {
                if (argument.Contains('\0')) throw new ArgumentException("Arguments cannot contain a null character.");
                start.ArgumentList.Add(argument);
            }
        }
        return start;
    }

    private static string LocalPath(string value)
    {
        // Do not accept network paths, device paths, or drive-relative paths. "//server/share" is a network path
        // too, so the check is made on the expanded path as well as on what was typed.
        if (string.IsNullOrWhiteSpace(value) || IsNetworkOrDevice(value) || !Path.IsPathFullyQualified(value))
            throw new ArgumentException("Choose an absolute local file or folder path.");
        var full = Path.GetFullPath(value);
        if (IsNetworkOrDevice(full) || full.Length < 3 || full[1] != ':' || !char.IsAsciiLetter(full[0]))
            throw new ArgumentException("Choose an absolute local file or folder path.");
        return full;
    }

    private static bool IsNetworkOrDevice(string path)
    {
        var p = path.TrimStart();
        return p.Length >= 2 && (p[0] == '\\' || p[0] == '/') && (p[1] == '\\' || p[1] == '/');
    }
}
