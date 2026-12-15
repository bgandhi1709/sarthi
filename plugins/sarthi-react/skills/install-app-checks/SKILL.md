---
name: install-app-checks
description: "Install the Sarthi app checks into an Expo / React Native app: an ESLint config that enforces module boundaries, i18n and class-name styling; a test that every component has stories; a test that class strings use the composites global.css names; and an app pre-commit step. Use after onboarding adopted any part of the frontend reference architecture, or when a retro turns an app rule into a check."
disable-model-invocation: true
---

# Install the app checks

The templates live in `../../templates/` from this skill's base directory. Install only the checks for rules the repo adopted, as recorded in `CODING_STANDARDS.md`.

| Template | Guards | Needs |
|---|---|---|
| `eslint.config.js` | No `any`, `!` or `console`; storage and session packages imported only by their one module; features import each other only through `index.ts`; no literal text in JSX; no `StyleSheet` or style objects; no `key` on a scroll view | `eslint-config-expo`, feature folders under `src/` |
| `src/test/stories.test.ts` | Every component has a story, or a listed reason | Storybook |
| `src/test/classStrings.test.ts` | No class string spells out a composite `global.css` names; no unknown prefixed class | NativeWind with `@utility` composites |
| `scripts/pre-commit.d/app.sh` | Typecheck, lint, format and tests on app changes | `typecheck`, `lint`, `format:check` scripts |

## Steps

1. **Map the app.** Find the app folder, its feature folders under `src/`, the package that holds the sign-in session, the composite-class prefix in `global.css` (or agree one with the human, such as `app-`), and the npm scripts. Done when you can fill `{{FEATURES}}`, `{{SESSION_PACKAGES}}`, `{{PREFIX}}` and `{{APP_DIR}}`.

2. **Choose.** Show the human the table with a recommendation per row. If the app already has an ESLint config, merge these rules into it instead of replacing it. Done when each row is in or out.

3. **Copy and fill.** Copy the chosen files, filling the placeholders. Keep the pre-commit step executable and run `scripts/pre-commit.sh` from the repo's hook. Check every new dev dependency for its licence and known vulnerabilities before installing it. Done when `npm run lint` and the tests run.

4. **Triage failures.** A failure on existing code is a finding, not a reason to weaken a rule. For each, ask the human: fix it now, or list it (a `withoutStory` entry with its reason, an ESLint override for one file) with an issue to remove it. Done when lint and tests are green and every exemption has an issue.

5. **Record.** Add one line to `CODING_STANDARDS.md` naming which rules ESLint and the tests now enforce, so review stops checking them by hand.
