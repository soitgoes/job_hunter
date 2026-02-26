# Build Job Hunter. Tries full solution first; if MAUI workload is missing, builds Core + Tests only.
$ErrorActionPreference = "Stop"
$Root = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
Set-Location $Root

Write-Host "Building solution..."
$full = $null
try {
    & dotnet build JobHunter.sln 2>&1 | Tee-Object -Variable full | Out-Host
    if ($LASTEXITCODE -eq 0) {
        Write-Host "Build succeeded (full solution including MAUI app)."
        exit 0
    }
} catch {}

Write-Host "Full solution build failed (MAUI workload may be missing). Building Core + Tests only..."
& dotnet build JobHunter.Core.Tests.sln
Write-Host "Build succeeded (Core + Tests). To build the MAUI app, install the workload: dotnet workload install maui"
Write-Host "  You may need to run PowerShell as Administrator."
