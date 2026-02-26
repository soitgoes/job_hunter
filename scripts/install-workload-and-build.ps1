# Install MAUI workload (may require Administrator) and build the full solution.
$ErrorActionPreference = "Stop"
$Root = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
Set-Location $Root

Write-Host "Installing MAUI workload (run as Administrator if prompted)..."
& dotnet workload install maui

Write-Host "Building full solution..."
& dotnet build JobHunter.sln
Write-Host "Build succeeded."
