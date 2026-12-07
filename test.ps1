# Builds each test in tests\ against build\KuroCatPanel.cs and runs it.
# Tests run from this folder because the panel finds KuroCat.exe next to its own exe.
#   .\test.ps1         quick tests (queue logic, game-mode detection)
#   .\test.ps1 -Live   also the live round trip: stops and restarts the real cat,
#                      changes size/volume/eye color, then puts your values back
param([switch]$Live)
$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$source = Join-Path $root 'build\KuroCatPanel.cs'
if (-not (Test-Path $source)) { & (Join-Path $root 'build.ps1') }

$names = @('PendingTest', 'ElevationTest')
if ($Live) { $names += 'LiveRoundTripTest' }

$failed = 0
foreach ($n in $names) {
    Write-Host "== $n"
    $exe = Join-Path $root "_$n.exe"
    & $csc -nologo -codepage:65001 -main:T "-out:$exe" $source (Join-Path $root "tests\$n.cs")
    if ($LASTEXITCODE -ne 0) { $failed++; continue }
    try { & $exe; if ($LASTEXITCODE -ne 0) { $failed++ } }
    finally { Remove-Item $exe -ErrorAction SilentlyContinue }
}
if ($failed) { throw "$failed test file(s) failed" }
Write-Host 'All tests passed.'
