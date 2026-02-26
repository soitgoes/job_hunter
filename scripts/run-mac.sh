#!/usr/bin/env bash
# Build and run the Job Hunter app on macOS.
# Requires the MAUI workload. If Run fails with "JobHunter.app does not exist", repair the workload.
set -e
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
cd "$ROOT"

if dotnet build JobHunter/JobHunter.csproj -t:Run -f net9.0-maccatalyst18.0 -p:ValidateXcodeVersion=false 2>&1; then
  exit 0
fi

echo ""
echo "If the error is 'JobHunter.app does not exist', repair the MAUI workload and try again:"
echo "  sudo dotnet workload repair"
echo "  ./scripts/run-mac.sh"
exit 1
