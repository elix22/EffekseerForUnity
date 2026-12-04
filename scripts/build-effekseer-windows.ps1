# Effekseer for Windows: .\build-effekseer-windows.ps1 [-Architecture x64] [-BuildType Release]  ->  libs\windows\<arch>\<release|debug>\effekseer.dll
param([string]$Architecture = "x64", [string]$BuildType = "Release")
$ErrorActionPreference = "Stop"
$EfkDir = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
if (-not (Test-Path (Join-Path $EfkDir "Dev\Effekseer\Dev\Cpp\Effekseer\Effekseer.h"))) { Write-Host "Dev/Effekseer is empty: git submodule update --init Dev/Effekseer"; exit 1 }
$BuildDir = Join-Path $EfkDir "build-windows-$Architecture"
cmake -S (Join-Path $EfkDir "sokol") -B $BuildDir -A $Architecture
if ($LASTEXITCODE -ne 0) { exit 1 }
cmake --build $BuildDir --config $BuildType --target effekseer
if ($LASTEXITCODE -ne 0) { exit 1 }
$Dll = Get-ChildItem -Path $BuildDir -Recurse -Filter "effekseer.dll" | Select-Object -First 1
if (-not $Dll) { Write-Host "effekseer.dll not found"; exit 1 }
$Out = Join-Path $EfkDir "libs\windows\$Architecture\$($BuildType.ToLower())"
New-Item -ItemType Directory -Force -Path $Out | Out-Null
Copy-Item $Dll.FullName $Out -Force
Write-Host "Copied $($Dll.FullName) to $Out"
