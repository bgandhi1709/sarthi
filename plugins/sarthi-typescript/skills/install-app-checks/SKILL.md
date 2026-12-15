---
name: install-app-checks
description: "Install the Sarthi frontend checks into a TypeScript app, for its framework: React with Vite, Vue or Expo. An ESLint config that enforces module boundaries, storage and sign-in in one module each, and no literal text or style objects; a test that every component has stories; and a pre-commit step. Use in the walking-skeleton story, after onboarding adopted the frontend rules, or when a retro turns a rule into a check."
---

# Install the app checks

The templates live in `../../templates/` from this skill's base directory. Copy them with `cp` and fill only their `{{...}}` placeholders.

## Steps

1. **Detect the framework** from the app's `package.json`: `expo` or `react-native` means **Expo**; `vue` means **Vue**; otherwise `react` means **React**. Done when you know the framework, the app folder, its feature folders under `src/`, the sign-in packages, and the npm scripts. Fill `{{FEATURES}}`, `{{SESSION_PACKAGES}}` and `{{APP_DIR}}` from them.

2. **Copy the checks for that framework.**

   | Template | Framework | Guards | Needs |
   |---|---|---|---|
   | `eslint.react.config.js` as `eslint.config.js` | React | No `any`, `!` or `console`; hooks rules; browser storage only in `src/shared/storage`; sign-in packages only in `src/shared/session`; features import each other only through `index.ts`; no literal text or style objects in JSX | `eslint`, `@eslint/js`, `typescript-eslint`, `eslint-plugin-react-hooks` |
   | `eslint.vue.config.js` as `eslint.config.js` | Vue | The same, plus `<script setup lang="ts">` only, no bare strings and no inline styles in templates | `eslint`, `@eslint/js`, `typescript-eslint`, `eslint-plugin-vue` |
   | `eslint.expo.config.js` as `eslint.config.js` | Expo | The same for React Native, plus no `StyleSheet` and no `key` on a scroll view | `eslint-config-expo` |
   | `src/test/stories.test.ts` | all | Every component has a story, or a listed reason | Storybook; with Vitest, `test.globals: true` |
   | `src/test/classStrings.test.ts` | Expo | No class string spells out a composite `global.css` names | NativeWind with `@utility` composites; fill `{{PREFIX}}` |
   | `scripts/pre-commit.d/app.sh` | all | Typecheck, lint, format and tests on app changes | `typecheck`, `lint`, `format:check` and `test` scripts |

   If the app already has an ESLint config, merge these rules into it instead of replacing it. Check every new dev dependency for its licence and known vulnerabilities before installing it. Keep the pre-commit step executable. Done when `npm run lint` and `npm test` run.

3. **Fix or list failures.** A failure on existing code is a finding, not a reason to weaken a rule: fix it in this story, or list it (a `withoutStory` entry with its reason, an ESLint override for one file) with an issue on the board to remove it. Done when lint and tests are green and every exemption has an issue.

4. **Record.** Add one line to `CODING_STANDARDS.md` naming which rules ESLint and the tests now enforce, so review stops checking them by hand.
