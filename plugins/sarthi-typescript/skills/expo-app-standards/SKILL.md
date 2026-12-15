---
name: expo-app-standards
description: "Rules for an Expo / React Native / TypeScript phone app built on the Sarthi reference architecture (for a web app, use typescript-app-standards). Use before adding or changing any screen, component, hook, API call or device storage in the app, and when reviewing it. Covers structure, clean code, styling, the API boundary, device storage and behaviour every screen keeps."
---

# Expo app standards

The repo's own `CODING_STANDARDS.md` and `docs/architecture/` win where they differ from this page; this page is the default they were adopted from.

## Steps

1. Read the ticket's acceptance criteria and any design it names.
2. Find the nearest existing file of the same kind under `src/` and copy its shape. A new shape needs a reason in the PR.
3. Write the code under the rules below. Done when `npm run typecheck`, `npm run lint` and `npm run format:check` pass and every rule below is true of the diff.
4. Put a **Why this way** list in the PR: one or two plain lines for each new library, hook, native module or pattern, written for someone who has never seen it.

An Expo app (React Native, TypeScript, expo-router), Android first, written by an agent and reviewed by a human who may be new to mobile. So the code is boring, small and explained: when a rule and a clever idea disagree, the rule wins.

## Structure

```text
app/                      routes only (expo-router): render a screen, nothing else
src/
  <feature>/              one folder per feature: auth, home, settings ...
    index.ts              the feature's public surface; other features import only this
    XScreen.tsx           container: calls the hooks
    XView.tsx             view: takes everything it shows as props (has the stories)
    useX.ts               logic as a hook; pure functions beside it
  shared/
    api/                  the one HTTP client, response schemas, path builders
    storage/              the one module that touches device storage
    session/              the one module that touches the sign-in SDK
    i18n/                 every word the user sees
    ui/                   shared parts: buttons, fields, headings, rows
    config.ts             reads EXPO_PUBLIC_* and refuses to start when one is missing
global.css                design tokens and composite classes
```

- One component per file, under about 100 lines. When it grows, a hook takes the logic and the component keeps the layout.
- Logic is a plain function that takes values and returns values, testable without React.
- No file called `utils`, `helpers` or `common`.

## Clean code

- TypeScript strict. No `any`, no `!`, no `as` except at the one boundary that parses data; use `unknown` and narrow.
- A fixed set of values is a string-literal union or an `as const` object, never the `enum` keyword. A map from a fixed set is `Record<Union, T>`, so a new value without an entry fails the build.
- A constant is `SCREAMING_CASE` with its unit in the name (`RETRY_AFTER_MS`), declared in the one file that uses it.
- Failure is a thrown, typed error. The API client throws `ApiError` with the server's problem code; one place turns codes into messages.
- No comments, no `console.log`, no dead code in a file you touch.
- No hard-coded text: every word lives in `src/shared/i18n/en.ts`, read through `useStrings()`. A new language is a copy of that file typed as `Strings`, so a missing key fails the build. Accessibility labels count as text.
- Every new library supports Android and iOS, is installed with `npx expo install`, has no high or critical advisory, and has a licence that fits the project's. Its reason goes in the PR's **Why this way** list.

## Styling in four layers

A screen holds layout and role names, never a look. A change goes in the lowest layer that owns it.

| Layer | Where | Holds |
|---|---|---|
| Tokens | `global.css` `@theme` | Colours, fonts, radii, text sizes |
| Composite classes | `global.css` `@utility` with `@apply`, prefixed `app-` | A named combination of tokens by its job (`app-hint`, `app-card`), not its look |
| Shared parts | `src/shared/ui/` | Structure that repeats: `PrimaryButton`, `TextField`, `ScreenHeading`, `ChoiceRow` |
| Screens | `src/<feature>/` | Layout classes plus composite and shared-part names |

Styled with class names (NativeWind), never `StyleSheet.create` or style objects. A test reads `global.css`, scans every class string in the app, and fails when a string spells out a combination a composite already names, or uses an `app-` class that does not exist. A combination used a third time becomes a composite.

## The API boundary

- All calls go through one client in `src/shared/api`: it adds the ID token, sets a timeout, and never retries a write.
- Every response is parsed with a schema (zod) at that boundary; the inferred type is used everywhere after. A response that does not parse is an `ApiError`, not a crash.
- The server is the source of truth. Fetch data; do not copy it into storage.
- Never a token or personal data in a URL, a log line or an error message.

## Device storage

Everything on a phone can be read by whoever holds it unlocked, a backup, or a rooted device. Store as little as possible.

| Data | Where |
|---|---|
| Sign-in tokens | The identity SDK's own store; the app never writes a token |
| Non-personal preferences (theme, dismissed banners, the active item's opaque id) | Async storage, through the storage module |
| A device-held key, if the product needs one | Secure store (Keystore / Keychain), through the storage module |
| Names, personal details, anything the server can serve | Nowhere: fetched each time, held in memory |
| Secrets, API keys | Nowhere |

- One module is the only importer of the storage libraries; lint forbids the import anywhere else.
- Keys are typed and versioned (`app.v1.<name>`); a read validates and falls back to the default when a value is missing, corrupt or old.
- One `clearAll()` wipes secure and plain storage together, and is tested.
- Android backup is off. No shared or external storage, no storage permission.
- A new stored value needs a line in the PR (what, why, where, when cleared) and the human's approval.

## Behaviour every screen keeps

- An async action ignores a second press and Back while it runs, drops its result after unmount, and catches its own rejection.
- A screen waiting on the server shows a status, never a blank. A rate-limit response is waited out, not shown as a failure.
- Back, close and the system back button work in every state. Nothing waits on a promise without a timeout.
- No changing `key` to reset a subtree holding heavy content; a list that can pass about 20 rows is a `FlatList`.
- Accessibility is part of done: 48 px targets, a label on every icon-only control, real buttons, 4.5:1 contrast, state never by colour alone.
- A label in a fixed-width slot shrinks (`adjustsFontSizeToFit`) rather than breaking; longer languages are tested in stories.

## Enforced by tools

ESLint carries every rule it can: `no-explicit-any`, `no-non-null-assertion`, `no-console`, restricted imports for storage, sign-in, analytics and crypto outside their one module, feature boundaries, no literal text in JSX, no `key` on a scrolling list. A rule a review caught twice becomes a lint rule.
