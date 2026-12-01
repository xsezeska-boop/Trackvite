param(
    [ValidateSet('win-x64', 'win-arm64')][string]$Runtime = 'win-x64',
    [string]$OutputDirectory = 'artifacts',
    [switch]$SkipChecks
)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
Push-Location $root
try {
    if (-not $SkipChecks) {
        dotnet run --project windows/Trackvite.Checks -c Release
        if ($LASTEXITCODE -ne 0) { throw 'Core checks failed.' }
    }
    $out = [IO.Path]::GetFullPath((Join-Path $OutputDirectory "Trackvite-Alpha-0.1-Windows-$Runtime"))
    if (Test-Path $out) { Remove-Item $out -Recurse -Force }
    dotnet publish windows/Trackvite.Windows -c Release -r $Runtime --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=None -p:DebugSymbols=false -o $out
    if ($LASTEXITCODE -ne 0) { throw 'Windows publish failed.' }
    Copy-Item LICENSE, NOTICE, windows/INSTALL.txt $out
    Copy-Item windows/RELEASE_NOTES.md (Join-Path $out 'RELEASE_NOTES.md')
    Write-Host "Published $out"
} finally { Pop-Location }
