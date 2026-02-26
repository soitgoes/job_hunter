# Build and run the Job Hunter app on Windows. Requires MAUI workload: dotnet workload install maui
$ErrorActionPreference = "Stop"
$Root = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
Set-Location $Root
dotnet run --project JobHunter\JobHunter.csproj -f net9.0-windows10.0.19041.0
