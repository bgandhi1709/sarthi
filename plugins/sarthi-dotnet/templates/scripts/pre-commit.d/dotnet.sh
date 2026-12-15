#!/usr/bin/env bash
set -euo pipefail

grep -qE '\.(cs|csproj|props|slnx|sln|editorconfig)$|^NuGet.config$|^global.json$' <<<"$STAGED" || exit 0

echo "pre-commit: .NET changes. Build (warnings are errors), format, unit tests"
dotnet build {Solution} --nologo -v q
dotnet format {Solution} --verify-no-changes --no-restore -v q || {
  echo "Formatting differs. Fix it with: dotnet format {Solution}" >&2
  exit 1
}
seed=${TEST_SEED:-$RANDOM}
echo "pre-commit: test order seed ${seed}"
dotnet test --solution {Solution} --no-build --filter-not-trait "Category=E2E" --ignore-exit-code 8 --seed "$seed"
