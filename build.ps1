[CmdletBinding()]
param(
    [switch] $Test,
    [switch] $Probe,
    [switch] $Render,
    [switch] $Package
)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$fx = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$csc = Join-Path $fx 'csc.exe'
if (!(Test-Path -LiteralPath $csc)) { throw 'Windows x64 and .NET Framework 4.8 are required.' }
$runtime = Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full'
if ($runtime.Release -lt 528040) { throw '.NET Framework 4.8 or later is required.' }
Push-Location $PSScriptRoot
try {
    # Never package a report that a user exported in place of the blank reader.
    $template = [IO.File]::ReadAllText((Join-Path $PSScriptRoot 'web\LastBlip-Replay.html'))
    foreach ($field in @('lastblip-replay','lastblip-language')) {
        $marker = '<meta name="' + $field + '" content="">'
        if (!$template.Contains($marker) -or [regex]::Matches($template, '<meta\s+name="' + $field + '"', 'IgnoreCase').Count -ne 1) {
            throw "A blank offline reader is required. Check $field before building."
        }
    }
    $null = New-Item -Path 'build' -ItemType Directory -Force
    $options = @('/nologo','/warn:4','/warnaserror+','/optimize+','/codepage:65001','/platform:x64',
        '/r:System.dll','/r:System.Core.dll','/r:System.Xml.dll','/r:System.Runtime.Serialization.dll','/r:System.Xaml.dll','/r:System.Drawing.dll',
        '/r:System.Windows.Forms.dll',"/r:$fx\WPF\WindowsBase.dll","/r:$fx\WPF\PresentationCore.dll",
        "/r:$fx\WPF\PresentationFramework.dll")
    & $csc @options /target:exe /out:build\Icon.exe tools\Icon.cs src\UI\Art.cs
    if ($LASTEXITCODE) { throw 'Icon compilation failed.' }
    & .\build\Icon.exe
    if ($LASTEXITCODE) { throw 'Could not render the icon.' }
    $options += @('/resource:src\UI\Shell.xaml,Shell.xaml','/resource:src\UI\Watch.xaml,Watch.xaml',
                  '/resource:build\LastBlip.ico,LastBlip.ico','/resource:docs\guide-data.js,guide-data.js',
                  '/resource:web\LastBlip-Replay.html,Replay.html','/win32icon:build\LastBlip.ico')
    $sources = @(Get-ChildItem -LiteralPath 'src' -Recurse -Filter '*.cs' | Sort-Object FullName | ForEach-Object FullName)
    & $csc @options /target:winexe /main:LastBlip.Program /win32manifest:src\app.manifest /out:build\LastBlip.exe @sources
    if ($LASTEXITCODE) { throw 'Application compilation failed.' }
    if ($Test -or $Probe -or $Render -or $Package) {
        $checks = @(Get-ChildItem -LiteralPath 'tests' -Filter '*.cs' | Sort-Object FullName | ForEach-Object FullName)
        & $csc @options /define:LASTBLIP_TEST /target:exe /main:LastBlip.Checks /out:build\Checks.exe @sources @checks
        if ($LASTEXITCODE) { throw 'Test compilation failed.' }
        if ($Render) { & .\build\Checks.exe --render } else { & .\build\Checks.exe }
        if ($LASTEXITCODE) { throw 'Checks failed.' }
        if ($Probe) {
            & .\build\Checks.exe --probe
            if ($LASTEXITCODE) { throw 'One or more live sensors could not be verified.' }
        }
    }
    if ($Package) {
        # Explicit allowlist. No live state, test executables, screenshots or build logs.
        $dist = Join-Path $PSScriptRoot 'build\dist'
        $null = New-Item -Path $dist -ItemType Directory -Force
        $exe = Join-Path $dist 'LastBlip.exe'
        $reader = Join-Path $dist 'LastBlip-Replay.html'
        $archive = Join-Path $dist 'LastBlip-win-x64.zip'
        Copy-Item -LiteralPath 'build\LastBlip.exe' -Destination $exe -Force
        Copy-Item -LiteralPath 'web\LastBlip-Replay.html' -Destination $reader -Force
        Compress-Archive -LiteralPath @($exe,$reader,'LICENSE','START-HERE.txt') -DestinationPath $archive -Force
        $hashes = foreach ($item in @($exe,$reader,$archive)) {
            $digest = (Get-FileHash -LiteralPath $item -Algorithm SHA256).Hash.ToLowerInvariant()
            "$digest  $([System.IO.Path]::GetFileName($item))"
        }
        [System.IO.File]::WriteAllLines((Join-Path $dist 'SHA256SUMS.txt'), [string[]]$hashes, [System.Text.Encoding]::ASCII)
        $hashes
    }
    Write-Host 'Built build\LastBlip.exe'
}
finally { Pop-Location }
