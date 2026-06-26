param(
    [string]$Configuration = "Release",
    [string]$Runtime = "win-x64",
    [string]$ReleaseNotes = "Bugfixes und Verbesserungen."
)

$ErrorActionPreference = "Stop"
$project = Join-Path $PSScriptRoot "SnsorPulse\SnsorPulse.csproj"
$output = Join-Path $PSScriptRoot "publish"
$exePath = Join-Path $output "SensorPulse.exe"

Write-Host "Building SensorPulse ($Configuration, $Runtime)..." -ForegroundColor Cyan
dotnet publish $project -c $Configuration -r $Runtime --self-contained true `
    -p:PublishSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=true `
    -o $output

$version = ([xml](Get-Content $project)).Project.PropertyGroup.Version
if (-not $version) { $version = "1.0.0" }
$hash = (Get-FileHash -Path $exePath -Algorithm SHA256).Hash

$manifest = [ordered]@{
    version      = $version
    downloadUrl  = "SensorPulse.exe"
    sha256       = $hash
    releaseNotes = $ReleaseNotes
}

$manifestPath = Join-Path $output "update-manifest.json"
$manifest | ConvertTo-Json | Set-Content -Path $manifestPath -Encoding UTF8

Write-Host ""
Write-Host "Fertig: $exePath" -ForegroundColor Green
Write-Host "Version: $version" -ForegroundColor Green
Write-Host "Manifest: $manifestPath" -ForegroundColor Green
Write-Host ""
Write-Host "Fuer Auto-Updates beide Dateien auf deinen Server hochladen:" -ForegroundColor Yellow
Write-Host "  - SensorPulse.exe"
Write-Host "  - update-manifest.json"
Write-Host "URL in UpdateConfig.cs oder Einstellungen eintragen." -ForegroundColor Yellow
