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
/plugin install sarthi-react@sarthi
```

Then run the one front door:

```
/sarthi:start
```

It asks whether you are bringing an existing repo or starting a new one, and walks you through the rest:

```mermaid
flowchart TD
    S["/sarthi:start<br/>explain Sarthi, ask the goal"] --> Q{Existing repo<br/>or new?}

    Q -->|Existing| E1["Inspect code, stack,<br/>tests, CI, tech debt"]
    E1 --> E2["Assess gaps, risks,<br/>AI readiness"]
    E2 --> AR

    Q -->|New| N{How to shape it?}
    N -->|Sarthi template| T["Proven sample"]
    N -->|My reference project| R["Explore its philosophy"]
    N -->|Ask me questions| G["Guided ideation"]
    T & R & G --> AR

    AR["Architecture stage<br/>New: design the intended architecture<br/>Existing: discover the actual one,<br/>list deviations, propose a target"]
    AR --> AP{Human approves?}
    AP -->|Refine| AR
    AP -->|Approve, new| SK["Generate skeleton<br/>once only"]
    AP -->|Approve, existing| DOC["Generate context, docs, conventions<br/>deviations become candidate issues"]
    SK & DOC --> W["Configure workflow<br/>cycle, hooks, stack-pack checks"]

    W --> V["Validate<br/>build, tests, lint,<br/>architecture checks, local stack"]
    V --> VP{Passes?}
    VP -->|No| RP["Diagnose and repair the failing part<br/>rerun that check, then the full suite<br/>at most two cycles"]
    RP --> V
    RP -->|Exhausted| H["Human decides"]
    VP -->|Yes| C["Human approves the commit"]

    C --> NP{New project?}
    NP -->|Existing| PL
    NP -->|New| GH{Publish to a Git host?}
    GH -->|Yes| PUB["Create the repo and push<br/>optional branch protection"]
    GH -->|Not now| AZ
    PUB --> AZ{Deploy to Azure now?}
    AZ -->|Yes| BA["Bootstrap Azure<br/>cost shown, each create confirmed<br/>CI deploy wired only if on GitHub"]
    AZ -->|Not now| PL
    BA --> PL{"Planning: GitHub Projects,<br/>GitHub Issues, or local files"}
    PL --> I["/sarthi:ideate<br/>first idea"]
```

Each step is also a skill you can run on its own: `onboarding`, `setup-planning`, `ideate`, and the packs' `install-dotnet-checks` and `install-app-checks`. Onboarding writes `.claude/settings.json`, so everyone who opens the repo afterwards is offered the plugin without installing it by hand.

Requires Claude Code, `git`, the GitHub CLI (`gh`) and Python 3 (for the hooks).

## The skills

| Skill | Use it to |
|---|---|
| `start` | The front door: existing or new repo, through to the first idea |
| `onboarding` | Bring an existing repo onto the cycle |
| `setup-planning` | Choose GitHub Projects, GitHub Issues only, or local files for planning |
| `ideate` | Turn an idea into a milestone, a diagram, a spec and stories |
| `grilling`, `grill-with-docs` | Be interviewed until a plan has no open questions |
| `domain-modeling` | Keep `GLOSSARY.md` and the ADRs sharp |
| `to-spec`, `to-tickets`, `triage`, `wayfinder` | Specs, small tickets, triage, and maps for foggy work |
| `code-map` | Pick the right suffix, layer and recipe before adding a type |
| `implement`, `tdd` | Build one red-green slice at a time |
| `code-review` | Review a branch on three separate axes |
| `pr` | Write a PR body with evidence and merge danger |
| `retro` | Turn a session's misses into checks and standards |
| `diagnosing-bugs`, `codebase-design`, `writing-for-agents`, `wizard`, `research`, `handoff` | Debugging, module design, writing skills, human-only steps, research and session hand-offs |

## The reference architecture

[`plugins/sarthi/reference-architecture`](plugins/sarthi/reference-architecture/README.md) documents a complete, proven shape (philosophy, backend, frontend, DevOps, testing) for a .NET API, a queued worker and an Expo app on Azure. Onboarding offers it as the default for a new repo and part by part for an existing one.

## Stack packs

| Pack | Adds |
|---|---|
| `sarthi-dotnet` | `install-dotnet-checks`: architecture tests (layers, naming, one type per file, `[Authorize]` on every controller, tenant filter, JSON, options without defaults) and a .NET pre-commit step; plus `minimal-api`, `resilience` and `modern-csharp-coding-standards` |
| `sarthi-react` | `expo-app-standards`, `storybook-standards`, and `install-app-checks`: an ESLint config for module boundaries, i18n and class-name styling, a test that every component has stories, a test that class strings use the named composites, and an app pre-commit step |

Each check is installed only for the rules your repo adopted, and a failure on existing code becomes an issue, never a weaker rule.

## Roadmap

- **v3, in progress:** the `sarthi-dotnet` skills `new-from-template` (the tested sample: layered API, tests, CI, local stack) and `bootstrap-azure` (infrastructure as code, costs shown, each resource confirmed). Until they land, `/sarthi:start` offers the reference-project and questions paths for a new repo.

## Credits and licence

Much of the cycle is built on [Matt Pocock's skills](https://github.com/mattpocock/skills); see [CREDITS.md](CREDITS.md) for every source. Sarthi is MIT licensed.
