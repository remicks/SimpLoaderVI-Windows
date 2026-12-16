// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

internal static class EditionThemeChecks
{
    internal static void Run(string scratch, Action<bool, string> check)
    {
        string Fixture(string name)
        {
            var dir = Path.Combine(scratch, "theme-" + name);
            Directory.CreateDirectory(dir);
            return Path.Combine(dir, "config.json");
        }

        var fresh = Fixture("new");
        var service = new ConfigService(fresh);
        var config = service.Load();
        check(config.AccentName == "Kush After Dark" && config.HeadingFont == "Bowlby One" && config.UiFont == "Segoe UI" &&
              service.ApplyKushEditionOnce(config), "Fresh settings choose Kush while retaining the existing default fonts.");
        check(!new ConfigService(fresh).ApplyKushEditionOnce(new ConfigService(fresh).Load()), "Fresh startup is stamped even before other settings are saved.");
        var partial = Fixture("old-no-accent");
        File.WriteAllText(partial, """{"ThemeMode":"Light","HeadingFont":"Bungee","UiFont":"Calibri","Background":"Low Sun"}""");
        service = new ConfigService(partial); config = service.Load();
        check(config.AccentName == "Kush After Dark" && config is { ThemeMode: "Light", HeadingFont: "Bungee", UiFont: "Calibri", Background: "Low Sun" },
            "An older config without an accent uses the new default without changing other appearance values.");

        foreach (var prior in new[] { "Custom", "Vice Nights" })
        {
            var path = Fixture(prior.Replace(' ', '-'));
            File.WriteAllText(path, """{"AccentName":"PRIOR","CustomAccent":"#AABBCC","ThemeMode":"System","HeadingFont":"Bungee","UiFont":"Calibri","Background":"Low Sun","LibrarySearch":"preserve"}""".Replace("PRIOR", prior));
            var oldBytes = File.ReadAllBytes(path);
            service = new ConfigService(path); config = service.Load();
            check(service.ApplyKushEditionOnce(config) && config.AccentName == "Kush After Dark" &&
                  config is { CustomAccent: "#AABBCC", ThemeMode: "System", HeadingFont: "Bungee", UiFont: "Calibri", Background: "Low Sun", LibrarySearch: "preserve" },
                "First 4.2.0 launch changes only the saved theme from " + prior + ".");
            check(File.ReadAllBytes(service.BackupFile).SequenceEqual(oldBytes) && new ConfigService(path).Load().AccentName == "Kush After Dark",
                "First launch saves the new selection atomically while keeping the previous config as a backup.");
            config.AccentName = "Sour Diesel";
            check(service.Save(config), "The user may choose a different theme immediately.");
            service = new ConfigService(path); config = service.Load();
            check(!service.ApplyKushEditionOnce(config) && config.AccentName == "Sour Diesel", "The next explicit choice survives restart.");
            File.WriteAllBytes(path, oldBytes);
            service = new ConfigService(path); config = service.Load();
            check(!service.ApplyKushEditionOnce(config) && config.AccentName == prior, "Restoring a pre-edition settings backup does not repeat the celebration.");
            File.Delete(path);
            File.WriteAllBytes(service.BackupFile, oldBytes);
            service = new ConfigService(path); config = service.Load();
            check(service.LoadProblem != null && !service.ApplyKushEditionOnce(config) && config.AccentName == prior,
                "Automatic backup recovery keeps the recovered theme and does not repeat the celebration.");
        }

        var blocked = Fixture("blocked-write");
        File.WriteAllText(blocked, """{"AccentName":"Vice Nights"}""");
        service = new ConfigService(blocked); config = service.Load();
        using (File.Open(blocked, FileMode.Open, FileAccess.Read, FileShare.Read))
            check(!service.ApplyKushEditionOnce(config) && config.AccentName == "Vice Nights", "A failed first-launch save keeps the previous in-memory selection.");
        service = new ConfigService(blocked); config = service.Load();
        check(!service.ApplyKushEditionOnce(config) && config.AccentName == "Vice Nights", "A previously blocked save does not cause a delayed theme override.");
    }
}
