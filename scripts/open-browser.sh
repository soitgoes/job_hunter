#!/usr/bin/env bash
# Open the default browser to a URL (for Playwright recording or manual use).
# Default: ZipRecruiter jobs. Override with JOB_HUNTER_BROWSER_URL.
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
URL="${JOB_HUNTER_BROWSER_URL:-https://www.ziprecruiter.com/jobs}"

echo "Opening $URL in default browser..."
if command -v xdg-open >/dev/null 2>&1; then
  xdg-open "$URL"
elif command -v open >/dev/null 2>&1; then
  open "$URL"
else
  echo "Could not detect open command. Open this URL in your browser: $URL"
fi
