#!/usr/bin/env bash
set -euo pipefail

grep -q '^{{APP_DIR}}/' <<<"$STAGED" || exit 0

echo "pre-commit: app changes. Typecheck, lint, format, unit tests"
cd {{APP_DIR}}
npm run typecheck --silent
npm run lint --silent
npm run format:check --silent
npx jest --silent
