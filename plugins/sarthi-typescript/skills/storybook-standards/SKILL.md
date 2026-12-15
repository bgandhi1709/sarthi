---
name: storybook-standards
description: "Rules for Storybook stories in a TypeScript app: React, Vue or Expo. Use when adding or changing a component or screen, before building a new component (check what already exists), and when reviewing UI work."
---

# Storybook standards

Storybook is where the human and the agent look at the same components and page states, from fixed data. Load this after `typescript-app-standards` (or `expo-app-standards` for a phone app) for any UI work.

## Reuse before you build

1. Before writing a component, list what exists: read the `*.stories.*` files (or ask the Storybook MCP server when Storybook is running).
2. Use an existing component as it is. If it almost fits, add a prop and a story for the new state. A second component that does the same job needs a reason in the PR.

## What needs a story

- Every component file under `src/` has a `Name.stories.ts(x)` beside it, with one named export per state the user can reach: default, busy, disabled, error, empty, and a long label (other languages run longer than English).
- A component that has none says why in the `withoutStory` list in `src/test/stories.test.ts` (a container, a provider, a part shown only inside another screen). The test fails when a file has neither, and when the list names a file that now has a story.
- A screen that reads a hook is split in two: the container calls the hook, and a view takes everything it shows as props. Stories are for the view. Never fake a hook in a story.

## How a story is written

- Component Story Format with TypeScript: a `meta` object `satisfies Meta<typeof Component>`, then `export const Name: StoryObj<typeof meta>`. Names say the state (`SigningIn`, not `Story2`). Titles are static, `Feature/Component`.
- Drive stories with `args`; put the shared ones on the meta. A callback is `fn()` from `storybook/test`, so the press shows in Actions.
- Class names only, composite classes first, no style objects; lint applies to stories too.
- Text comes from the i18n module through the component. A long-label story is the one place a literal string is allowed, because it tests the layout.
- Fixed data only: no API, no sign-in, no storage. Anything a story needs is an arg.

## Review

- A PR that adds or changes a component lists its stories by name; the human opens each state (on a device for a phone app), so the states get reviewed, not only the happy path. Open each new or changed story yourself first.
- Stories check layout and state. They do not replace behaviour tests, and they do not check accessibility.
- Storybook stays out of release builds: build the production bundle and search it for `@storybook`, expecting no hits.
- Keep every `@storybook/*` package on one exact version. A new addon is a new library: vet it first.
