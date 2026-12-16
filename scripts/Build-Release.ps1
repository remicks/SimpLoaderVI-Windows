param(
    [string]$Version = '4.2.3',
    [string]$OutputDirectory,
    [string]$PackageSource
)
$ErrorActionPreference = 'Stop'
if ($Version -notmatch '^\d+\.\d+\.\d+$') { throw 'Version must be major.minor.patch.' }
$root = Split-Path $PSScriptRoot -Parent
$release = if ($OutputDirectory) { [IO.Path]::GetFullPath($OutputDirectory) } else { Join-Path $root ('build\release-v' + $Version) }
$payload = Join-Path $release 'portable'
$setupOut = Join-Path $release 'setup-publish'
$uiTest = Join-Path $release 'setup-ui-test'
if (Test-Path -LiteralPath $release) { throw "Release output already exists: $release. Choose a fresh version/output before rebuilding." }
New-Item -ItemType Directory -Path $payload -Force | Out-Null
try {
    $restoreOptions = @()
    if ($PackageSource) { $restoreOptions = @('--source', $PackageSource, '-p:NuGetAudit=false') }
    & dotnet publish (Join-Path $root 'src\SimpLoaderVI\SimpLoaderVI.csproj') -c Release -r win-x64 --self-contained true "-p:Version=$Version" -p:DebugType=none -p:DebugSymbols=false -o $payload @restoreOptions
    if ($LASTEXITCODE -ne 0) { throw 'Self-contained publication failed.' }
    Copy-Item -LiteralPath (Join-Path $root 'LICENSE'),(Join-Path $root 'THIRD-PARTY-NOTICES.md'),(Join-Path $root 'installer\ReleaseInfo.txt') -Destination $payload
    $assemblyVersion = [Reflection.AssemblyName]::GetAssemblyName((Join-Path $payload 'SimpLoaderVI.dll')).Version.ToString(3)
    if ($assemblyVersion -ne $Version) { throw 'Published assembly version mismatch.' }
    if (!(Test-Path -LiteralPath (Join-Path $payload 'coreclr.dll')) -or !(Test-Path -LiteralPath (Join-Path $payload 'Data\runners.json'))) { throw 'Incomplete self-contained payload.' }
    $zip = Join-Path $release "SimpLoaderVI-v$Version-Portable-win-x64.zip"
    Compress-Archive -Path (Join-Path $payload '*') -DestinationPath $zip -CompressionLevel Optimal

    # SimpLoaderVI Setup (built like RustyLlama's): one self-contained exe with the portable ZIP inside. No Inno Setup needed.
    & dotnet publish (Join-Path $root 'src\SimpLoaderVI.Setup\SimpLoaderVI.Setup.csproj') -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true "-p:Version=$Version" -p:DebugType=none -p:DebugSymbols=false "-p:AppZip=$zip" -o $setupOut @restoreOptions
    if ($LASTEXITCODE -ne 0) { throw 'Setup publication failed.' }
    $setup = Join-Path $release "SimpLoaderVI-v$Version-Setup-win-x64.exe"
    Copy-Item -LiteralPath (Join-Path $setupOut 'SimpLoaderVI-Setup.exe') -Destination $setup
    $setupVersion = (Get-Item -LiteralPath $setup).VersionInfo.FileVersion
    if (!$setupVersion -or ([Version]$setupVersion).ToString(3) -ne $Version) { throw "Setup version mismatch: $setupVersion" }

    # Walk every setup page and install, update and uninstall the embedded payload with test registry keys and folders.
    $process = Start-Process -FilePath $setup -ArgumentList @('--ui-test', "`"$uiTest`"") -WindowStyle Hidden -PassThru
    if (!$process.WaitForExit(300000)) { $process.Kill(); throw 'The setup UI test did not finish within five minutes.' }
    $resultFile = Join-Path $uiTest 'setup-ui-result.txt'
    if (!(Test-Path -LiteralPath $resultFile)) { throw 'The setup UI test wrote no result.' }
    $result = Get-Content -LiteralPath $resultFile -Raw
    Write-Output $result
    if (!$result.StartsWith('PASS:') -or $process.ExitCode -ne 0) { throw 'The setup UI test failed.' }
    if (@(Get-ChildItem -LiteralPath $uiTest -Filter 'setup-*.png').Count -lt 4) { throw 'The setup UI test saved fewer than four page pictures.' }

    @($setup,$zip) | ForEach-Object { (Get-FileHash -LiteralPath $_ -Algorithm SHA256).Hash.ToLowerInvariant() + '  ' + [IO.Path]::GetFileName($_) } |
        Set-Content -LiteralPath (Join-Path $release 'SHA256SUMS.txt') -Encoding ascii
    Remove-Item -LiteralPath $setupOut -Recurse -Force
    Write-Output "Release packages: $release"
} catch {
    Write-Warning "Incomplete build retained for diagnosis: $release"
    throw
}
