# Effekseer for Windows: .\build-effekseer-windows.ps1 [-Architecture x64] [-BuildType Release] [-Variant game|editor]
#   ->  libs\windows\<arch>\<release|debug>\effekseer.dll (game: no network code), libs\windows\<arch>\editor\effekseer.dll (editor: live link)
param([string]$Architecture = "x64", [string]$BuildType = "Release", [string]$Variant = "game")
$ErrorActionPreference = "Stop"
$EfkDir = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
if (-not (Test-Path (Join-Path $EfkDir "Dev\Effekseer\Dev\Cpp\Effekseer\Effekseer.h"))) { Write-Host "Dev/Effekseer is empty: git submodule update --init Dev/Effekseer"; exit 1 }
$BuildDir = Join-Path $EfkDir "build-windows-$Architecture-$Variant"
$LiveLink = if ($Variant -eq "editor") { "ON" } else { "OFF" }
cmake -S (Join-Path $EfkDir "sokol") -B $BuildDir -A $Architecture "-DEFFEKSEER_SOKOL_LIVE_LINK=$LiveLink"   # quoted: PowerShell splits -Dx=$var
if ($LASTEXITCODE -ne 0) { exit 1 }
cmake --build $BuildDir --config $BuildType --target effekseer
if ($LASTEXITCODE -ne 0) { exit 1 }
$Dll = Get-ChildItem -Path $BuildDir -Recurse -Filter "effekseer.dll" | Select-Object -First 1
if (-not $Dll) { Write-Host "effekseer.dll not found"; exit 1 }
$Out = Join-Path $EfkDir "libs\windows\$Architecture\$($BuildType.ToLower())"
if ($Variant -eq "editor") { $Out = Join-Path $EfkDir "libs\windows\$Architecture\editor" }
New-Item -ItemType Directory -Force -Path $Out | Out-Null
Copy-Item $Dll.FullName $Out -Force
Write-Host "Copied $($Dll.FullName) to $Out"
