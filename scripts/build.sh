#!/bin/bash
set -e

echo "🚀 Building DesafioBackend..."

dotnet build DesafioBackend.sln --configuration Release

echo "✅ Build completed successfully!"


