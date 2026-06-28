param(
    [switch]$SkipPublish
)

$ErrorActionPreference = "Stop"
$root = $PSScriptRoot
$project = Join-Path $root "SnsorPulse\SnsorPulse.csproj"
$issFile = Join-Path $root "installer\SensorPulse.iss"
$publishExe = Join-Path $root "publish\SensorPulse.exe"
$setupExe = Join-Path $root "publish\SensorPulse-Setup.exe"

function Find-InnoCompiler {
    $candidates = @(
        "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe",
        "$env:ProgramFiles\Inno Setup 6\ISCC.exe"
    )
    foreach ($path in $candidates) {
        if (Test-Path $path) { return $path }
    }
    $cmd = Get-Command ISCC.exe -ErrorAction SilentlyContinue
    if ($cmd) { return $cmd.Source }
    return $null
}

if (-not $SkipPublish) {
    & (Join-Path $root "publish.ps1")
}

if (-not (Test-Path $publishExe)) {
    throw "Nicht gefunden: $publishExe (publish.ps1 zuerst ausfuehren)"
}

$version = ([xml](Get-Content $project)).Project.PropertyGroup.Version
if (-not $version) { $version = "1.0.0" }

$iscc = Find-InnoCompiler
if (-not $iscc) {
    throw @"
Inno Setup 6 nicht gefunden.
Installieren: winget install JRSoftware.InnoSetup
Oder: https://jrsoftware.org/isdl.php
"@
}

Write-Host "Erstelle Installer (Version $version) ..." -ForegroundColor Cyan
& $iscc "/DAppVersion=$version" $issFile

if (-not (Test-Path $setupExe)) {
    throw "Installer wurde nicht erstellt: $setupExe"
}

Write-Host ""
Write-Host "Installer: $setupExe" -ForegroundColor Green
Write-Host "Groesse: $([math]::Round((Get-Item $setupExe).Length / 1MB, 1)) MB" -ForegroundColor Green
