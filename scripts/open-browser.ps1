# Open the default browser to a URL (for Playwright recording or manual use).
# Default: ZipRecruiter jobs. Override with $env:JOB_HUNTER_BROWSER_URL.
$Url = if ($env:JOB_HUNTER_BROWSER_URL) { $env:JOB_HUNTER_BROWSER_URL } else { "https://www.ziprecruiter.com/jobs" }
Write-Host "Opening $Url in default browser..."
Start-Process $Url
