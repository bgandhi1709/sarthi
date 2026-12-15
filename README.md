# Sarthi

*Sarthi* is the charioteer. In the Mahabharata, Krishna drives Arjuna's chariot: Arjuna holds the bow and makes every call, and the Sarthi steers, advises and keeps him steady.

That is the relationship this kit sets up between you and an AI coding agent. You hold the decisions: the plan, the commit, the push, the merge. The agent does the legwork at speed, inside a working cycle with gates you control and feedback loops that turn every miss into a check. The goal is confidence: shipping fast without lowering the bar.

Sarthi was extracted from a production app built by one engineer with Claude Code, and made generic so any team can move to the same way of working in an afternoon.

## What you get

- **A working cycle.** Ticket, grill, plan, implement (test-first), verify for real, security review, three-axis code review (standards, spec, performance), PR, doc sync, retro.
- **A divergence guard.** When a request departs from a recorded decision, the agent stops and asks before writing code.
- **Your own docs, from your own code.** `/sarthi:onboarding` reads your repo, and optionally a reference project whose style you admire, then grills you one question at a time and writes your `CLAUDE.md`, coding standards, glossary, code map, recipes and first ADR, and turns the plugin on for your whole team.
- **Planning where you want it.** `/sarthi:setup-planning` sets up GitHub Projects, GitHub Issues only, or local Markdown files; `/sarthi:ideate` turns an idea into an epic, a diagram, a spec and small stories there.
- **Guardrails.** Hooks stop the agent from pushing, hard-resetting or force-cleaning on its own; those stay with you.

## Install

In Claude Code, inside the repo you want to move over:

```
/plugin marketplace add bgandhi1709/sarthi
/plugin install sarthi@sarthi
```

Add a stack pack if your repo has that stack:

```
/plugin install sarthi-dotnet@sarthi
/plugin install sarthi-typescript@sarthi
```

Then run the one front door:

```
/sarthi:start
```

It asks whether you are bringing an existing repo or starting a new one. A new project starts from its requirement and its plan, never from code: what the first release must do and by when, the repo and the board, the architecture, the decisions as ADRs, and then one milestone, the MVP, with stories that each deliver working code. No waterfall: later milestones wait until the MVP ships.

```mermaid
flowchart TD
    S["/sarthi:start<br/>your level, then the goal"] --> Q{Existing repo<br/>or new?}

    Q -->|New| R["Grill the requirement<br/>at most 10 questions, deadline included"]
    R --> P["Repo, gate on main, board"]
    P --> A{"Settle the architecture<br/>Sarthi template, my reference project,<br/>or questions"}
    A --> AP{Human approves?}
    AP -->|Refine| A
    AP -->|Approve| DE["Decisions as ADRs,<br/>working docs"]
    DE --> MS["MVP milestone and its stories<br/>story 1 is the walking skeleton"]
    MS --> PR["Setup pull request<br/>the human merges"]

    Q -->|Existing| E1["Inspect, assess,<br/>discover the actual architecture"]
    E1 --> E2{Human approves<br/>the target?}
    E2 -->|Refine| E1
    E2 -->|Approve| E3["Docs, checks, board,<br/>pull request the human merges"]

    PR --> F["New session: /sarthi:feature N<br/>branch, plan, test-first, verify,<br/>review, pull request, retro"]
    E3 --> F
    F -->|next story| F
    F -->|milestone done| I["/sarthi:ideate<br/>the next milestone"]
    I --> F
```

Sarthi works for you at your level: `start` asks how much experience you have, and `/sarthi:set-level junior|mid|senior` changes it. A junior gets simple English and has the technical decisions made for them; a senior gets terse answers and the whole toolbox. Setup writes `.claude/settings.json`, so everyone who opens the repo afterwards is offered the plugin without installing it by hand.

Requires Claude Code, `git`, the GitHub CLI (`gh`) and Python 3 (for the hooks).

## The skills

Four commands are all you need:

| Command | Use it to |
|---|---|
| `/sarthi:start` | Set up a new project, or bring an existing repo onto the cycle |
| `/sarthi:ideate` | Plan the next milestone into stories on the board |
| `/sarthi:feature <issue>` | Build one story end to end, in a fresh session: branch, plan, test-first, verify, review, pull request, retro |
| `/sarthi:help` | See what to type next; `/sarthi:set-level` changes how much Sarthi explains |

These run the rest for you. Mid-level and senior engineers can also call the toolbox directly:

| Skill | Use it to |
|---|---|
| `onboarding`, `setup-planning` | The two halves of `start` for an existing repo: the docs, and the board |
| `grilling`, `grill-with-docs`, `domain-modeling` | Be interviewed until a plan has no open questions; keep `GLOSSARY.md` and the ADRs sharp |
| `to-spec`, `to-tickets` | Write a spec, and split it into small stories |
| `code-map`, `implement`, `tdd`, `codebase-design` | Pick the right recipe, build one red-green slice at a time, design deep modules |
| `code-review`, `pr`, `retro` | Review a branch on three axes, write the pull request, turn misses into checks |
| `diagnosing-bugs`, `wizard`, `research`, `writing-for-agents` | Debug, script human-only steps, research, and write skills |

## The reference architecture

[`plugins/sarthi/reference-architecture`](plugins/sarthi/reference-architecture/README.md) documents a complete, proven shape (philosophy, backend, frontend, DevOps, testing) for a .NET API, a queued worker and an Expo app on Azure. Onboarding offers it as the default for a new repo and part by part for an existing one.

## Stack packs

| Pack | Adds |
|---|---|
| `sarthi-dotnet` | `install-dotnet-checks`: architecture tests (layers, naming, one type per file, `[Authorize]` on every controller, tenant filter, JSON, options without defaults) and a .NET pre-commit step; `bootstrap-azure`: Bicep, a bootstrap wizard you run (with `--dry-run`), a migrator and a deploy workflow, on Container Apps and Azure SQL's free offer with managed identities, roles and no stored keys; plus `minimal-api`, `resilience` and `modern-csharp-coding-standards` |
| `sarthi-typescript` | `typescript-app-standards` (React with Vite by default, or Vue), `expo-app-standards` for phone apps, `storybook-standards`, and `install-app-checks`: it detects the framework and installs an ESLint config for module boundaries, storage and sign-in in one module, and no literal text or style objects, a test that every component has stories, and an app pre-commit step |

Each check is installed only for the rules your repo adopted, and a failure on existing code becomes an issue, never a weaker rule.

## Roadmap

- **v3, in progress:** the `sarthi-dotnet` skill `new-from-template` (the tested sample: layered API, tests, CI, local stack). `bootstrap-azure` has landed. Until the template lands, `/sarthi:start` offers the reference-project and questions paths for a new repo.

## Changing Sarthi

Load your working copy for one session with `claude --plugin-dir ./plugins/sarthi` (add `--plugin-dir` for each pack you use). A running session keeps the skills it loaded at start, and `/clear` does not reload them: quit and relaunch after every change. Run `python3 plugins/sarthi/hooks/test_hooks.py` and `claude plugin validate . --strict` before you commit.

## Credits and licence

Much of the cycle is built on [Matt Pocock's skills](https://github.com/mattpocock/skills); see [CREDITS.md](CREDITS.md) for every source. Sarthi is MIT licensed.
