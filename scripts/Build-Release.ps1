param(
    [string]$Version = '2.2.1',
    [string]$IsccPath,
    [string]$OutputDirectory,
    [string]$PackageSource
)
$ErrorActionPreference = 'Stop'
if ($Version -notmatch '^\d+\.\d+\.\d+$') { throw 'Version must be major.minor.patch.' }
$root = Split-Path $PSScriptRoot -Parent
if (!$IsccPath) {
    $IsccPath = @('C:\Program Files\Inno Setup 7\ISCC.exe', 'C:\Program Files (x86)\Inno Setup 6\ISCC.exe', 'C:\Program Files\Inno Setup 6\ISCC.exe') |
        Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
}
if (!$IsccPath) { throw 'Install Inno Setup 6.7 or later, or supply -IsccPath.' }
$release = if ($OutputDirectory) { [IO.Path]::GetFullPath($OutputDirectory) } else { Join-Path $root ('build\release-v' + $Version) }
$payload = Join-Path $release 'portable'
if (Test-Path -LiteralPath $release) { throw "Release output already exists: $release. Choose a fresh version/output before rebuilding." }
New-Item -ItemType Directory -Path $payload -Force | Out-Null
try {
    $restoreOptions = @()
    if ($PackageSource) { $restoreOptions = @('--source', $PackageSource, '-p:NuGetAudit=false') }
    & dotnet publish (Join-Path $root 'src\AmericasLauncher\AmericasLauncher.csproj') -c Release -r win-x64 --self-contained true "-p:Version=$Version" -p:DebugType=none -p:DebugSymbols=false -o $payload @restoreOptions
    if ($LASTEXITCODE -ne 0) { throw 'Self-contained publication failed.' }
    Copy-Item -LiteralPath (Join-Path $root 'LICENSE'),(Join-Path $root 'THIRD-PARTY-NOTICES.md'),(Join-Path $root 'installer\ReleaseInfo.txt') -Destination $payload
    Copy-Item -LiteralPath (Join-Path $root 'review\REVIEW_AND_ROADMAP.md') -Destination (Join-Path $payload 'DEVELOPMENT-NOTES.md')
    $assemblyVersion = [Reflection.AssemblyName]::GetAssemblyName((Join-Path $payload 'SimpLoaderVI.dll')).Version.ToString(3)
    if ($assemblyVersion -ne $Version) { throw 'Published assembly version mismatch.' }
    if (!(Test-Path -LiteralPath (Join-Path $payload 'coreclr.dll')) -or !(Test-Path -LiteralPath (Join-Path $payload 'Data\runners.json'))) { throw 'Incomplete self-contained payload.' }
    $zip = Join-Path $release "SimpLoaderVI-v$Version-Portable-win-x64.zip"
    Compress-Archive -Path (Join-Path $payload '*') -DestinationPath $zip -CompressionLevel Optimal
    & $IsccPath /Qp "/DAppVersion=$Version" "/DPayloadDir=$payload" "/DArtifactDir=$release" (Join-Path $root 'installer\SimpLoaderVI.iss')
    if ($LASTEXITCODE -ne 0) { throw 'Installer compilation failed.' }
    $setup = Join-Path $release "SimpLoaderVI-v$Version-Setup-win-x64.exe"
    if (!(Test-Path -LiteralPath $setup)) { throw 'Installer output missing.' }
    @($setup,$zip) | ForEach-Object { (Get-FileHash -LiteralPath $_ -Algorithm SHA256).Hash.ToLowerInvariant() + '  ' + [IO.Path]::GetFileName($_) } |
        Set-Content -LiteralPath (Join-Path $release 'SHA256SUMS.txt') -Encoding ascii
    Write-Output "Release packages: $release"
} catch {
    Write-Warning "Incomplete build retained for diagnosis: $release"
    throw
}
