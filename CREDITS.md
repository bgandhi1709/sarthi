# Credits

Sarthi stands on other people's work. Every adapted file keeps its original licence, listed here.

## Adapted and included

| Skills | Source | Licence | What changed |
|---|---|---|---|
| `grilling`, `grill-with-docs`, `domain-modeling`, `to-spec`, `to-tickets`, `implement`, `tdd`, `code-review`, `pr`, `retro`, `diagnosing-bugs`, `codebase-design`, `writing-for-agents`, `wizard`, `research` | [mattpocock/skills](https://github.com/mattpocock/skills) by Matt Pocock | MIT, see [`licenses/mattpocock-skills.txt`](licenses/mattpocock-skills.txt) | Trimmed and tuned while building a production app with them: one question at a time with a recommendation, a Performance axis in code review, the human approving commits and merging pull requests, no labels, setup pointing at `start` |
| The visuals menu in `pr` | [`show-me`](https://github.com/humanlayer/humanlayer) by Dex Horthy (HumanLayer) | Apache-2.0 | Aimed at a diff instead of a live conversation; see [`plugins/sarthi/skills/pr/CREDITS.md`](plugins/sarthi/skills/pr/CREDITS.md) |
| `minimal-api`, `resilience` (in `sarthi-dotnet`) | [codewithmukesh/dotnet-claude-kit](https://github.com/codewithmukesh/dotnet-claude-kit) by Mukesh Murugan | MIT, see [`licenses/codewithmukesh-dotnet-claude-kit.txt`](licenses/codewithmukesh-dotnet-claude-kit.txt) | Unchanged |
| `modern-csharp-coding-standards` (in `sarthi-dotnet`) | [Aaronontheweb/dotnet-skills](https://github.com/Aaronontheweb/dotnet-skills) by Aaron Stannard | MIT, see [`licenses/aaronontheweb-dotnet-skills.txt`](licenses/aaronontheweb-dotnet-skills.txt) | Unchanged |
| `block-dangerous-git` hook | `git-guardrails-claude-code` in mattpocock/skills | MIT | Rewritten in Python, wired as a plugin hook instead of a setup skill |

## Written for Sarthi

`onboarding`, `setup-planning`, `code-map`, `ideate`, the `deny-pkill-f` hook, the reference architecture, `install-dotnet-checks`, `bootstrap-azure`, `install-app-checks`, `typescript-app-standards`, `expo-app-standards`, `storybook-standards`, `start`, `feature`, `help`, `set-level`, and every template under `plugins/*/templates/`.

## Recommended, not included

These are worth installing from their own sources. They are not copied here, either because they belong in a stack pack or because no licence file was found.

| Skill | Source |
|---|---|
| `vercel-react-best-practices`, `vercel-composition-patterns` | [vercel-labs/agent-skills](https://github.com/vercel-labs/agent-skills) |
| `uncle-bob-clean-code` | [chadgrant/skills](https://github.com/chadgrant/skills) |
| `ponytail` (reach for the simplest thing that works) | community skill, published in several repos |
