---
name: typescript-app-standards
description: "Rules for a TypeScript web app on the Sarthi reference architecture: React with Vite (the default) or Vue. Use before adding or changing any page, component, hook, composable, API call or browser storage, and when reviewing it. Covers structure, clean code, styling, the API boundary, storage and behaviour every page keeps. For an Expo app, use expo-app-standards."
---

# TypeScript app standards

The repo's own `CODING_STANDARDS.md` and `docs/architecture/` win where they differ from this page; this page is the default they were adopted from.

## Steps

1. Read the story's acceptance criteria and any design it names.
2. Find the nearest existing file of the same kind under `src/` and copy its shape. A new shape needs a reason in the PR.
3. Write the code under the rules below. Done when `npm run typecheck`, `npm run lint`, `npm run format:check` and `npm test` pass and every rule below is true of the diff.
4. Put a **Why this way** list in the PR: one or two plain lines for each new library, hook, composable or pattern, written for someone who has never seen it.

A TypeScript app, written by an agent and reviewed by a human who may be new to the framework. So the code is boring, small and explained: when a rule and a clever idea disagree, the rule wins.

| Variant | When | Stack |
|---|---|---|
| **React + Vite** (the default) | A web app | React, Vite, React Router, Vitest and Testing Library |
| **Vue** | The team knows Vue | Vue 3 with `<script setup lang="ts">`, Vite, Vue Router, Vitest |
| **Expo** | A phone app | React Native, expo-router, NativeWind, Jest; Android first |

The rules below hold in every variant; the variant sections add what differs.

## Structure

```text
src/
  <feature>/              one folder per feature: auth, sales, stock ...
    index.ts              the feature's public surface; other features import only this
    XPage                 container: calls the hooks or composables (XScreen in Expo)
    XView                 view: takes everything it shows as props (has the stories)
    useX.ts               logic as a hook or composable; pure functions beside it
  shared/
    api/                  the one HTTP client, response schemas, path builders
    storage/              the one module that touches browser or device storage
    session/              the one module that touches sign-in
    i18n/                 every word the user sees
    ui/                   shared parts: buttons, fields, headings, rows
    config.ts             reads the build-time settings and refuses to start when one is missing
```

- One component per file, under about 100 lines. When it grows, a hook or composable takes the logic and the component keeps the layout.
- Logic is a plain function that takes values and returns values, testable without the framework.
- No file called `utils`, `helpers` or `common`.

## Clean code

- TypeScript strict. No `any`, no `!`, no `as` except at the one boundary that parses data; use `unknown` and narrow.
- A fixed set of values is a string-literal union or an `as const` object, never the `enum` keyword. A map from a fixed set is `Record<Union, T>`, so a new value without an entry fails the build.
- A constant is `SCREAMING_CASE` with its unit in the name (`RETRY_AFTER_MS`), declared in the one file that uses it.
- Failure is a thrown, typed error. The API client throws `ApiError` with the server's problem code; one place turns codes into messages.
- No comments, no `console.log`, no dead code in a file you touch.
- No hard-coded text: every word lives in `src/shared/i18n/en.ts`. A new language is a copy of that file typed as `Strings`, so a missing key fails the build. Accessibility labels count as text.
- Every new library has no high or critical advisory and a licence that fits the project's. Its reason goes in the PR's **Why this way** list.

## Styling in four layers

A page holds layout and role names, never a look. A change goes in the lowest layer that owns it.

| Layer | Holds |
|---|---|
| Tokens | Colours, fonts, radii, text sizes, as CSS variables or theme values |
| Composite classes | A named combination of tokens by its job (`app-hint`, `app-card`), not its look |
| Shared parts | Structure that repeats, in `src/shared/ui/`: `PrimaryButton`, `TextField`, `PageHeading` |
| Pages | Layout plus composite and shared-part names |

No inline style objects. A combination used a third time becomes a composite.

## The API boundary

- All calls go through one client in `src/shared/api`: it sends the credentials, sets a timeout, and never retries a write.
- Every response is parsed with a schema (zod) at that boundary; the inferred type is used everywhere after. A response that does not parse is an `ApiError`, not a crash.
- The server is the source of truth. Fetch data; do not copy it into storage.
- Never a token or personal data in a URL, a log line or an error message.

## Storage

Whatever the app stores, whoever holds the browser or the phone can read. Store as little as possible.

| Data | Where |
|---|---|
| Sign-in | A secure, HTTP-only cookie the server sets (web), or the identity SDK's own store (Expo); the app never writes a token |
| Non-personal preferences (theme, dismissed banners) | Browser or device storage, through the storage module |
| Names, personal details, anything the server can serve | Nowhere: fetched each time, held in memory |
| Secrets, API keys | Nowhere: the frontend holds no secret |

- One module is the only reader and writer of storage; lint forbids it anywhere else.
- Keys are typed and versioned (`app.v1.<name>`); a read validates and falls back to the default when a value is missing, corrupt or old.
- A new stored value needs a line in the PR (what, why, where, when cleared) and the human's approval.

## Behaviour every page keeps

- An async action ignores a second click while it runs, drops its result after the page closes, and catches its own rejection.
- A page waiting on the server shows a status, never a blank. A rate-limit response is waited out, not shown as a failure.
- Back works in every state. Nothing waits on a promise without a timeout.
- Accessibility is part of done: real buttons and labels, 44 px targets, keyboard reachable, 4.5:1 contrast, state never by colour alone.

## Storybook

- Every component file has a story file beside it, with one named export per state the user can reach: default, busy, disabled, error, empty, long label. A file without one is listed with its reason in a test that fails on a file with neither.
- A page that reads a hook is a container over a view; stories are for the view, driven by `args`, with fixed data only (no API, no sign-in, no storage).
- Storybook stays out of the production bundle.

## React + Vite

- Routes in `src/app/routes.tsx` render a page and nothing else.
- Data loading goes through the API client inside a hook (`useSales()`); no fetch in a component.
- Styling: CSS modules or Tailwind; composites are classes in one stylesheet (`@utility` with Tailwind).
- Tests: Vitest and Testing Library, testing what the user sees and does.

## Vue

- `<script setup lang="ts">` in every component; logic in composables (`useSales()`), state in a store only when two features share it.
- No bare strings in templates (`vue/no-bare-strings-in-template`).
- Tests: Vitest and Vue Test Utils.

## Enforced by tools

ESLint carries every rule it can: `no-explicit-any`, `no-non-null-assertion`, `no-console`, storage and sign-in only in their one module, feature boundaries, no literal text in the markup. The `sarthi-typescript` pack installs the config for the variant. A rule a review caught twice becomes a lint rule.
