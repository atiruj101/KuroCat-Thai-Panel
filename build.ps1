# Builds KuroCatPanel.exe from src\*.part with the C# compiler that ships with Windows (.NET Framework 4.x).
#   .\build.ps1            build KuroCatPanel.exe next to KuroCat.exe
#   .\build.ps1 -Tests     also build and run the tests (see test.ps1)
param([switch]$Tests)
$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path $csc)) { throw "C# compiler not found: $csc" }

# The parts are one C# file split for easier editing; the order matters.
$parts = 'CatCore', 'Base', 'Art', 'Controls2', 'Form', 'Program'
$out = Join-Path $root 'build'
New-Item -ItemType Directory -Force $out | Out-Null
$source = Join-Path $out 'KuroCatPanel.cs'
$stream = [IO.File]::Create($source)
try {
    foreach ($p in $parts) {
        $bytes = [IO.File]::ReadAllBytes((Join-Path $root "src\$p.part"))
        $stream.Write($bytes, 0, $bytes.Length)
    }
} finally { $stream.Close() }

$exe = Join-Path $root 'KuroCatPanel.exe'
& $csc -nologo -codepage:65001 -target:winexe "-win32icon:$(Join-Path $root 'kurocat.ico')" "-out:$exe" $source
if ($LASTEXITCODE -ne 0) { throw 'Build failed (if the panel is open, close it first).' }
Write-Host "Built $exe"

if ($Tests) { & (Join-Path $root 'test.ps1') }
