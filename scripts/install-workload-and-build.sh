#!/usr/bin/env bash
# Install MAUI workload (may require sudo) and build the full solution.
set -e
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
cd "$ROOT"

echo "Installing MAUI workload (you may be prompted for your password)..."
dotnet workload install maui

echo "Building full solution..."
dotnet build JobHunter.sln
echo "Build succeeded."
