# SimpLoaderVI-Windows working copy

This directory contains the Americas Launcher source plus the local-loader changes and the .NET 10 migration. The existing Americas Launcher executable name, branding, settings directory, and upstream update source remain in the source. This is a separate filesystem working copy; the upstream `.git` directory was not copied. No remote repository was created or modified.

## Build

On Windows with the .NET 10 SDK:

```powershell
dotnet build src/AmericasLauncher/AmericasLauncher.csproj -c Release
dotnet run --project tests/LocalLoaderChecks/LocalLoaderChecks.csproj -c Release
dotnet publish src/AmericasLauncher/AmericasLauncher.csproj -c Release -r win-x64 --self-contained false -o build/win-x64
```

The current framework-dependent output is `build/win-x64/AmericasLauncher.exe`. Keep it with the other files in that directory, including `Data/runners.json`. It requires the .NET 10 Desktop Runtime. The publish operation creates local files; it does not publish a GitHub release or install the application.

The build succeeded, all 56 loader checks passed, and one existing unawaited-task issue is reported twice by WPF compilation. The broader review found unresolved data-loss risks in inherited save/cache/reset operations. Read `review/REVIEW_AND_ROADMAP.md` before exercising those functions on real data. No real installation or game data was touched during validation.
