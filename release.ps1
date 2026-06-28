param(
    [string]$Version = "",
    [string]$ReleaseNotes = "SensorPulse release for Windows.",
    [switch]$SkipGit,
    [switch]$SkipPublish
)

$ErrorActionPreference = "Stop"
$root = $PSScriptRoot
$project = Join-Path $root "SnsorPulse\SnsorPulse.csproj"
$publishDir = Join-Path $root "publish"
$exePath = Join-Path $publishDir "SensorPulse.exe"
$manifestPath = Join-Path $publishDir "update-manifest.json"

function Get-ProjectVersion {
    [xml]$xml = Get-Content $project
    return $xml.Project.PropertyGroup.Version
}

function Set-ProjectVersion([string]$newVersion) {
    $content = Get-Content $project -Raw
    $content = $content -replace '<(Version)>[^<]+(</Version>)', "<Version>$newVersion</Version>"
    Set-Content -Path $project -Value $content -Encoding UTF8
}

if ($Version) {
    Write-Host "Setze Version auf $Version ..." -ForegroundColor Cyan
    Set-ProjectVersion $Version
}

if (-not $SkipPublish) {
    & (Join-Path $root "publish.ps1") -ReleaseNotes $ReleaseNotes
    if (Test-Path (Join-Path $root "build-installer.ps1")) {
        & (Join-Path $root "build-installer.ps1") -SkipPublish
    }
}

$version = Get-ProjectVersion
$tag = "v$version"
$setupPath = Join-Path $publishDir "SensorPulse-Setup.exe"

if ($SkipGit) {
    Write-Host "Release-Artefakte: $publishDir" -ForegroundColor Green
    exit 0
}

Push-Location $root
try {
    if (-not (Test-Path ".git")) {
        Write-Host "Initialisiere Git-Repository ..." -ForegroundColor Cyan
        git init
        git branch -M main
    }

    git add -A
    $status = git status --porcelain
    if ($status) {
        git commit -m "Release $tag"
    }

    $remotes = git remote
    if (-not ($remotes -contains "origin")) {
        Write-Host "Erstelle GitHub-Repository GERMANFOXY/SensorPulse ..." -ForegroundColor Cyan
        gh repo create SensorPulse --public `
            --description "Windows system monitor: CPU, GPU, RAM, FPS overlay, auto-updater" `
            --source . --remote origin --push
    }
    else {
        git push -u origin main
    }

    Write-Host "Erstelle GitHub Release $tag ..." -ForegroundColor Cyan
    $releaseExists = $false
    try {
        gh release view $tag *> $null
        if ($LASTEXITCODE -eq 0) { $releaseExists = $true }
    }
    catch {
        $releaseExists = $false
    }

    if ($releaseExists) {
        $assets = @($exePath, $manifestPath)
        if (Test-Path $setupPath) { $assets += $setupPath }
        gh release upload $tag $assets --clobber
        gh release edit $tag --notes $ReleaseNotes
        Write-Host "Release $tag aktualisiert." -ForegroundColor Green
    }
    else {
        $createArgs = @("release", "create", $tag, "--title", $tag, "--notes", $ReleaseNotes, $exePath, $manifestPath)
        if (Test-Path $setupPath) { $createArgs += $setupPath }
        gh release create @createArgs
        Write-Host "Release $tag erstellt." -ForegroundColor Green
    }

    Write-Host ""
    Write-Host "Download: https://github.com/GERMANFOXY/SensorPulse/releases/latest" -ForegroundColor Green
    Write-Host "Auto-Update: https://github.com/GERMANFOXY/SensorPulse/releases/latest/download/update-manifest.json" -ForegroundColor Green
}
finally {
    Pop-Location
}
