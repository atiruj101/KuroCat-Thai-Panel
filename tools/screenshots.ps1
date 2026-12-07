# Renders the panel to PNGs in docs\images (no real cat needed).
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$source = Join-Path $root 'build\KuroCatPanel.cs'
if (-not (Test-Path $source)) { & (Join-Path $root 'build.ps1') }
$exe = Join-Path $root 'build\snap.exe'
& $csc -nologo -codepage:65001 -target:winexe -main:Snap "-out:$exe" $source (Join-Path $PSScriptRoot 'Snap.cs')
if ($LASTEXITCODE -ne 0) { throw 'Snap build failed' }

$img = Join-Path $root 'docs\images'
New-Item -ItemType Directory -Force $img | Out-Null
# name, awake, game mode, tab (0 look, 1 sound, 2 settings, 3 tips)
$shots = @(
    @('look', 1, 0, 0), @('sound', 1, 0, 1), @('settings', 1, 0, 2),
    @('tips', 1, 0, 3), @('game-mode', 1, 1, 0), @('asleep', 0, 0, 0)
)
foreach ($s in $shots) {
    $png = Join-Path $img "$($s[0]).png"
    $p = Start-Process $exe -ArgumentList "`"$png`"", '1', $s[1], $s[2], $s[3] -PassThru
    $p.WaitForExit(15000) | Out-Null
    Write-Host "Saved $png"
}
