#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
patterns_file="${SARTHI_LEAK_PATTERNS:-$HOME/.config/sarthi/leak-patterns.txt}"
if [[ ! -f "$patterns_file" ]]; then
  echo "No leak patterns at $patterns_file: one extended regex per line, kept outside the repo." >&2
  exit 1
fi
if git grep --untracked -n -i -E -f "$patterns_file" -- . ':!scripts/check-no-leaks.sh'; then
  echo "Leak check failed: the lines above name something private." >&2
  exit 1
fi
echo "Leak check passed."
