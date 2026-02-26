#!/usr/bin/env bash
# Build Job Hunter. Tries full solution first; if MAUI workload is missing, builds Core + Tests only.
set -e
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
cd "$ROOT"

echo "Building solution..."
if dotnet build JobHunter.sln; then
  echo "Build succeeded (full solution including MAUI app)."
  exit 0
fi

echo "Full solution build failed (MAUI workload may be missing). Building Core + Tests only..."
dotnet build JobHunter.Core.Tests.sln
echo "Build succeeded (Core + Tests). To build the MAUI app, run: ./scripts/install-workload-and-build.sh"
echo "  (You may need: sudo dotnet workload install maui)"
