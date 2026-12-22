# Local Loaders

Open **Add runners** beneath Home. Choose **Add local runner** to register an existing `.bat`, `.cmd`, or `.exe` file. Registered files appear under **Library** while present on disk. Legacy registered runner entries are retained. New imports use local files only.

1. Browse to the script or program you normally start and give it a name.
2. Optionally set a working folder. Blank uses that script/program's folder.
3. Add arguments only if your launcher needs them, one per line.
4. Choose **Save Loader**, or **Save and launch** to save and start it immediately.

For a Larp `.cmd` or `.bat` launcher already set up with `configure.cmd`, choose that launch script. It uses its existing game location and setup. Leave **Advanced: direct Larp launch** off; SimpLoader does not need another game, data or cache path. Direct mode is unavailable while a script is selected.

`larp.exe` means the actual Larp program file inside an existing local runtime package, often in its `bin` folder. The optional advanced mode starts this program **instead of** your launch script, so its game/data/cache fields apply only to this direct mode. Complete the package's setup yourself first. SimpLoader never runs `configure.cmd` automatically. A compiled `larp.exe` on its own lacks the full package's DLLs and shader files.

Settings persist in the existing launcher configuration. No loader is launched on startup. Removing an entry does not delete its files. The file and working folder are checked when saving and again before launching. Move a file using Explorer, then browse to its new location in the editor.

Executables start directly with individual arguments, bypassing shell command parsing. Batch scripts use `%SystemRoot%\System32\cmd.exe` with AutoRun and delayed expansion disabled. Their arguments reject `"`, `%`, `!`, `^`, `&`, `|`, `<`, `>`, line breaks, and null characters because batch files parse arguments again. Use plain values; scripts needing complex shell expressions should keep those expressions inside the trusted script itself. Absolute local paths are required; UNC and device paths are rejected.

The console option affects console programs and scripts. GUI executables control their own windows. Console output appears in the loader's own window, not the launcher's runner log. No elevation is requested. Loader code still has the permissions of the launcher, so only add trusted files.

Only one local loader can be tracked at a time. **Stop Loader** kills that process and its attached children. A script that uses `start` or otherwise detaches another program can exit while that program keeps running; the launcher reports this limitation and does not search for or kill unrelated processes. Closing the launcher also leaves the loader running.

The editor warns before discarding edits when selecting another entry, starting a new entry, or closing the launcher. Navigating to another launcher page preserves the current draft. New interface strings currently use English fallback in other launcher languages.

## Other improvements

Native Larp profiles require the full runtime: compiled .dxil files and a nonempty SDL3.dll when the executable imports it in shader-replace beside larp.exe. The launcher checks known package locations without executing setup scripts or changing caches. Shader, DLSS and FSR folders use explicit absolute paths when present, so a different working folder does not redirect their lookup. These checks detect missing files; they do not certify package authenticity or game compatibility. First launch can compile pipelines for several minutes before accepting input.

After registering a runner's actual saves folder in Add runners, Saves offers that entry as an explicit destination and also offers Load kept save for offline loading of an already-kept archive. Each replacement first makes a verified snapshot available through Restore backup. Choose only compatible save formats: only the selected saves folder is replaced, with no conversion or transfer of a separate storage folder. Missing or overlapping selected destinations are refused.

- Configuration saves now write a temporary file in the same directory and replace the destination after serialization succeeds, reducing partial-write corruption.
- Sidebar navigation scrolls when space is limited. The local loader editor scrolls independently, and action buttons remain outside the editor's scroll area.

## Validation

Run on Windows with the .NET 10 SDK:

```powershell
dotnet build src/SimpLoaderVI/SimpLoaderVI.csproj -c Release
dotnet run --project tests/LocalLoaderChecks/LocalLoaderChecks.csproj -c Release
dotnet run --project tests/ShellChecks/ShellChecks.csproj -c Release
```

The dependency-free checks execute only their own executable and temporary batch fixtures. They cover actual executable argument round trips, working folders, `.bat`/`.cmd` execution and exit codes, special characters in script paths, rejection of unsafe batch arguments and invalid paths, and configuration compatibility. Both build and release workflows run them before packaging.

The application and checks target .NET 10. See `review/STATUS.md` for current build/check results and the distinction between fixture, isolated-render and live application coverage.

## Import an existing native package

Choose a local executable or launch script from an already-unpacked complete package. The app never obtains a package, builds source, or downloads missing components. Keep companion DLLs and shader files in their original layout. Existing registrations remain usable when their local files are present, and existing saves, settings and backups are retained.

## Native launch diagnostics

Native direct launches and documented package launchers check the selected game's known package/texture paths before starting. Script launchers reuse game-dir.txt; the package GUI and configure.cmd remain openable to fix configuration. Checks report file presence, not game-file contents or compatibility, and never download game data.

The app records the lengths and continuity samples of logs/play.log and data/7952987A/crashes.log before starting. At the owned launcher's exit, it reads at most 128 KiB per log and reports recognized new evidence, including documented title crashes, AMD shader-compiler failures, memory pressure and graphics-device failures. Existing crashes are ignored; replaced, shortened, unreadable or oversized logs are marked incomplete. UTF-8 and BOM-marked UTF-16 are supported. No driver, game data, settings or cache changes are made. A script may detach its game and exit first; its exit and partial logs do not prove the game's success or failure. Use **Inspect native logs** on its Library page to read later evidence since the same launch baseline, even after its wrapper exits. Up to 64 matching launch baselines stay in memory for this app session; settings changes or restarting SimpLoader require a new launch. This is passive log inspection, not monitoring or ownership of a detached process.
