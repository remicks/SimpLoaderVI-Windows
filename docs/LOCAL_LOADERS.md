# Local Loaders

The Local Loaders sidebar page accepts existing `.bat`, `.cmd`, and `.exe` files. These entries are independent of the three Git-based Custom Runner slots, which retain their existing behavior.

1. Choose **Add Loader**, browse to a file, and give it a name.
2. Optionally set a working folder. Blank uses the loader's folder.
3. Enter one argument per line. Spaces within a line are preserved; surrounding quotes are unnecessary. Blank lines are ignored.
4. Choose **Save Loader**, then **Launch Saved Loader**. Save subsequent edits before launching.

Settings persist in the existing launcher configuration. No loader is launched on startup. Removing an entry does not delete its files. The file and working folder are checked when saving and again before launching. Move a file using Explorer, then browse to its new location in the editor.

Executables start directly with individual arguments, bypassing shell command parsing. Batch scripts use `%SystemRoot%\System32\cmd.exe` with AutoRun and delayed expansion disabled. Their arguments reject `"`, `%`, `!`, `^`, `&`, `|`, `<`, `>`, line breaks, and null characters because batch files parse arguments again. Use plain values; scripts needing complex shell expressions should keep those expressions inside the trusted script itself. Absolute local paths are required; UNC and device paths are rejected.

The console option affects console programs and scripts. GUI executables control their own windows. Console output appears in the loader's own window, not the launcher's runner log. No elevation is requested. Loader code still has the permissions of the launcher, so only add trusted files.

Only one local loader can be tracked at a time. **Stop Loader** kills that process and its attached children. A script that uses `start` or otherwise detaches another program can exit while that program keeps running; the launcher reports this limitation and does not search for or kill unrelated processes. Closing the launcher also leaves the loader running.

The editor warns before discarding edits when selecting another entry, starting a new entry, or closing the launcher. Navigating to another launcher page preserves the current draft. New interface strings currently use English fallback in other launcher languages.

## Other improvements

Native Larp profiles require the full runtime: a nonempty SDL3.dll and compiled .dxil files in shader-replace beside larp.exe. The launcher checks known package locations without executing setup scripts or changing caches. Shader, DLSS and FSR folders use explicit absolute paths when present, so a different working folder does not redirect their lookup. These checks detect missing files; they do not certify package authenticity or game compatibility. First launch can compile pipelines for several minutes before accepting input.

After registering a runner's actual saves folder in Runner library, Auto Save offers that entry as an explicit destination. Saves also offers Load kept save for offline loading of an already-kept archive. Each replacement first makes a verified snapshot available through Restore backup. Choose only compatible save formats: only the selected saves folder is replaced, with no conversion or transfer of a separate storage folder. Missing or overlapping selected destinations are refused.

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
