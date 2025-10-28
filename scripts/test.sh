#!/bin/bash
set -e

echo "🧪 Running tests..."

dotnet test DesafioBackend.sln --logger "console;verbosity=normal"

echo "✅ Tests completed!"


