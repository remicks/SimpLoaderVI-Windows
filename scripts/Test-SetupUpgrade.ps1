# SPDX-License-Identifier: GPL-3.0-only
param(
    [Parameter(Mandatory)][string]$CandidateSetup,
    [Parameter(Mandatory)][string]$CandidateSums,
    [Parameter(Mandatory)][ValidatePattern('^(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)$')]
    [string]$CandidateVersion,
    [ValidatePattern('^v(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)$')]
    [string]$PreviousTag,
    [ValidatePattern('^[a-fA-F0-9]{64}$')][string]$PreviousDigest
)
$ErrorActionPreference = 'Stop'
if ($env:GITHUB_ACTIONS -ne 'true' -or $env:RUNNER_ENVIRONMENT -ne 'github-hosted' -or -not $env:RUNNER_TEMP) {
    throw 'This real installer fixture is restricted to a disposable GitHub-hosted Windows runner.'
}
$repo = 'remicks/SimpLoaderVI-Windows'
# The gate targets today's published stable, not a hard-coded historical upgrade. Fail closed
# when a rerun or out-of-order tag cannot be tested as a forward upgrade.
$oldEndpoint = if ($PreviousTag) { "tags/$PreviousTag" } else { 'latest' }
$previous = Invoke-RestMethod -Uri "https://api.github.com/repos/$repo/releases/$oldEndpoint" -MaximumRedirection 0 -TimeoutSec 30
$tag = [string]$previous.tag_name
if (($PreviousTag -and $tag -cne $PreviousTag) -or $previous.draft -or $previous.prerelease -or $tag -cnotmatch '^v(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)$' -or
    $previous.html_url -cne "https://github.com/$repo/releases/tag/$tag" -or
    ([Version]$tag.Substring(1)) -ge ([Version]$CandidateVersion)) {
    throw 'Could not identify an official published stable release older than the candidate.'
}
$oldVersion = $tag.Substring(1)
$oldName = "SimpLoaderVI-$tag-Setup-win-x64.exe"
$publicKey = 'MFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAEF3SNJotmdEhYzfYCpCxuphySBrGPbLuL+ORP3DPI43ntsNd5NBpn9WyaYnYxxODhpJU6EQhZHUf9c5xPsviPzA=='
$fixture = Join-Path $env:RUNNER_TEMP ('SimpLoaderVI-upgrade-' + [Guid]::NewGuid().ToString('N'))
$target = Join-Path $fixture 'installed'
$registry = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\SimpLoaderVI'
function StartupValue {
    $key = [Microsoft.Win32.Registry]::CurrentUser.OpenSubKey('Software\Microsoft\Windows\CurrentVersion\Run')
    if ($null -eq $key) { return $null }
    try { return $key.GetValue('SimpLoaderVI', $null) } finally { $key.Dispose() }
}
$data = Join-Path ([Environment]::GetFolderPath('LocalApplicationData')) 'SimpLoaderVI'
$links = @(([Environment]::GetFolderPath('Programs')), ([Environment]::GetFolderPath('DesktopDirectory'))) |
    ForEach-Object { Join-Path $_ 'SimpLoaderVI.lnk' }
if ((Test-Path -LiteralPath $registry) -or (Test-Path -LiteralPath $data) -or
    ($links | Where-Object { Test-Path -LiteralPath $_ }) -or
    (StartupValue)) {
    throw 'The hosted Windows user is not fresh; refusing to touch an existing installation or settings.'
}
function AssertSetupChecksum([string]$SetUp, [string]$ExpectedName, [byte[]]$ChecksumBytes) {
    # Parse exactly one digest for the expected filename. Reject conflicting or duplicate entries.
    $entries = @([Text.Encoding]::ASCII.GetString($ChecksumBytes).Split([char]10) |
        Where-Object { $_.TrimEnd() -cmatch ('^[a-fA-F0-9]{64}  ' + [regex]::Escape($ExpectedName) + '$') })
    if ($entries.Count -ne 1 -or [IO.Path]::GetFileName($SetUp) -cne $ExpectedName -or
        (Get-FileHash -LiteralPath $SetUp -Algorithm SHA256).Hash -ine $entries[0].Substring(0, 64)) {
        throw "Installer did not match its exact checksum entry: $ExpectedName"
    }
}
$candidate = (Resolve-Path -LiteralPath $CandidateSetup).Path
$candidateManifest = (Resolve-Path -LiteralPath $CandidateSums).Path
if ([IO.Path]::GetDirectoryName($candidate) -ne [IO.Path]::GetDirectoryName($candidateManifest) -or
    [IO.Path]::GetFileName($candidateManifest) -cne 'SHA256SUMS.txt' -or
    ([Version](Get-Item -LiteralPath $candidate).VersionInfo.FileVersion).ToString(4) -ne "$CandidateVersion.0") {
    throw 'Expected the exact newly built candidate Setup and checksum artifact.'
}
# CI never has the offline signing key. The candidate must match the same build artifact the
# draft publication consumes; only the public predecessor has an offline release signature.
AssertSetupChecksum $candidate "SimpLoaderVI-v$CandidateVersion-Setup-win-x64.exe" ([IO.File]::ReadAllBytes($candidateManifest))
New-Item -ItemType Directory -Path $fixture | Out-Null
$base = "https://github.com/$repo/releases/download/$tag"
foreach ($name in 'SHA256SUMS.txt','SHA256SUMS.txt.sig',$oldName) {
    Invoke-WebRequest -Uri "$base/$name" -MaximumRedirection 5 -TimeoutSec 120 -OutFile (Join-Path $fixture $name)
}
$sums = [IO.File]::ReadAllBytes((Join-Path $fixture 'SHA256SUMS.txt'))
$signature = [Convert]::FromBase64String([IO.File]::ReadAllText((Join-Path $fixture 'SHA256SUMS.txt.sig')).Trim())
$key = [Security.Cryptography.ECDsa]::Create()
try {
    $read = 0
    $key.ImportSubjectPublicKeyInfo([Convert]::FromBase64String($publicKey), [ref]$read)
    $payload = [byte[]]([Text.Encoding]::UTF8.GetBytes("$repo update signature v1" + [char]10 + $tag + [char]10) + $sums)
    if ($key.KeySize -ne 256 -or !$key.VerifyData($payload, $signature, 'SHA256', 'IeeeP1363FixedFieldConcatenation')) {
        throw "Official $tag release signature failed."
    }
} finally { $key.Dispose() }
$old = Join-Path $fixture $oldName
AssertSetupChecksum $old $oldName $sums
if ($PreviousDigest -and (Get-FileHash -LiteralPath $old -Algorithm SHA256).Hash -ine $PreviousDigest) {
    throw 'The historical fixture did not match its pinned predecessor digest.'
}
if (([Version](Get-Item -LiteralPath $old).VersionInfo.FileVersion).ToString(4) -ne "$oldVersion.0") {
    throw "The signed predecessor installer version did not match $tag."
}

function Install([string]$Package, [string]$Version, [switch]$First) {
    $log = Join-Path $fixture "$Version.log"
    $arguments = @('--silent','--log',('"' + $log + '"'))
    # The updater's --relaunch is intentionally omitted; it would start the real application.
    # For the upgrade, omit --dir too, so Setup must find the existing HKCU registration.
    if ($First) { $arguments += @('--dir',('"' + $target + '"')) }
    $process = Start-Process -FilePath $Package -ArgumentList $arguments -WindowStyle Hidden -PassThru
    if (!$process.WaitForExit(180000)) { $process.Kill(); throw "$Version Setup timed out." }
    if ($process.ExitCode -ne 0 -or !(Test-Path -LiteralPath $log)) { throw "$Version Setup failed ($($process.ExitCode))." }
    $logText = Get-Content -LiteralPath $log -Raw
    if ($logText -match '(?im)Warning:|Setup failed:' -or $logText -notmatch [regex]::Escape("SimpLoaderVI $Version is installed.")) { throw "$Version Setup produced warnings or did not complete: $logText" }
    if (!$First -and $logText -notmatch [regex]::Escape(("Updating the program files in $target" + [char]0x2026))) { throw "Setup did not detect the existing registered install: $logText" }
    $exe = Join-Path $target 'SimpLoaderVI.exe'
    $dll = Join-Path $target 'SimpLoaderVI.dll'
    if (([Version](Get-Item -LiteralPath $exe).VersionInfo.FileVersion).ToString(4) -ne "$Version.0" -or
        [Reflection.AssemblyName]::GetAssemblyName($dll).Version.ToString(4) -ne "$Version.0") { throw "Incorrect $Version installed binary version." }
    $key = Get-ItemProperty -LiteralPath $registry
    if ($key.DisplayVersion -ne $Version -or [IO.Path]::TrimEndingDirectorySeparator($key.InstallLocation) -ne $target -or
        $key.UninstallString -ne ('"' + $exe + '" --uninstall')) { throw "Incorrect $Version Installed Apps entry." }
    return [pscustomobject]@{ Path = $key.InstallLocation; Uninstall = $key.UninstallString }
}
function ShortcutState {
    return (($links | ForEach-Object {
        if (Test-Path -LiteralPath $_) { (Get-FileHash -LiteralPath $_ -Algorithm SHA256).Hash } else { 'absent' }
    }) -join ';')
}

$earlier = Install $old $oldVersion -First
New-Item -ItemType Directory -Path $data -Force | Out-Null
$config = Join-Path $data 'config.json'
$stamp = Join-Path $data 'kush-edition-4.2.0.seen'
$options = Join-Path $data 'launch-options.json'
$userFile = Join-Path $target 'user-owned-fixture.txt'
'{"AccentName":"Custom","CustomAccent":"#18A6BC","ThemeMode":"Light","HeadingFont":"Shrikhand","RunnerDataLocations":{"loader:fixture":{"Saves":"disposable-saves","Mods":"disposable-mods"}},"LocalLoaders":[{"Id":"fixture","Name":"Fixture only"}]}' | Set-Content -LiteralPath $config -Encoding utf8NoBOM
[IO.File]::WriteAllText($stamp, "SimpLoaderVI v4.2.0 edition seen" + [char]10)
'{"runners":{"local:fixture":{"env":{"SIMPLDR_TEST":"disposable"},"extraArgs":""}}}' | Set-Content -LiteralPath $options -Encoding utf8NoBOM
'User file must survive' | Set-Content -LiteralPath $userFile -Encoding utf8NoBOM
$paths = @($config,$stamp,$options,$userFile)
$before = (Get-FileHash -LiteralPath $paths -Algorithm SHA256).Hash -join ';'
$oldLinks = ShortcutState
$oldRun = StartupValue
if ($oldRun) { throw 'Fresh silent setup unexpectedly enabled Windows startup.' }
$later = Install $candidate $CandidateVersion
if ($earlier.Path -ne $later.Path -or $earlier.Uninstall -ne $later.Uninstall -or
    ((Get-FileHash -LiteralPath $paths -Algorithm SHA256).Hash -join ';') -ne $before -or
    (ShortcutState) -ne $oldLinks -or (StartupValue)) {
    throw 'In-place upgrade changed the target, uninstall command, settings, marker, shortcuts, autostart, or a user-owned file.'
}
if (Get-Process -Name SimpLoaderVI -ErrorAction SilentlyContinue) { throw 'The real application was unexpectedly started.' }
Write-Output "PASS: signed public $tag Setup to exact built v$CandidateVersion Setup; registered-location upgrade, both binary versions, same HKCU entry, and byte-identical preferences, runner settings, edition marker and shortcuts. No app relaunch."
