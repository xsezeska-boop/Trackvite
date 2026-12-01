param([Parameter(Mandatory)][string]$Executable, [Parameter(Mandatory)][string]$OutputDirectory)
$ErrorActionPreference = 'Stop'
$exe = (Resolve-Path $Executable).Path
$out = [IO.Path]::GetFullPath($OutputDirectory)
if (Test-Path $out) { throw 'Smoke test output must be a new directory.' }
New-Item -ItemType Directory -Path $out -Force | Out-Null
$p = Start-Process -FilePath $exe -ArgumentList @('--smoke-test', "`"$out`"") -PassThru
if (-not $p.WaitForExit(90000)) { $p.Kill(); throw 'WPF smoke test timed out.' }
if ($p.ExitCode -ne 0) {
    Get-ChildItem $out -Filter '*.txt' | ForEach-Object { Get-Content $_.FullName }
    throw "WPF smoke test failed with exit code $($p.ExitCode)."
}
$result = Join-Path $out 'smoke-result.txt'
if (-not (Test-Path $result) -or -not ((Get-Content $result -Raw).StartsWith('PASS:'))) { throw 'Smoke test did not report success.' }
Get-Content $result
foreach ($page in @('tasks', 'usage', 'limits', 'settings', 'new-task', 'focus-reminder')) {
    $screenshot = Join-Path $out "$page.png"
    if (-not (Test-Path $screenshot) -or (Get-Item $screenshot).Length -lt 5000) { throw "Missing or empty screenshot: $page" }
}
