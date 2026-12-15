---
name: start
description: "The front door to Sarthi. Explains what Sarthi does, asks whether the user is bringing an existing repo or starting a new one, and walks them through the whole setup: architecture, docs, checks, validation, commit, optional publishing and Azure, planning, and the first idea."
disable-model-invocation: true
---

# Start

One command that takes a developer from "I have Claude Code" to "my repo runs the Sarthi cycle". It routes to the other skills and holds every gate for the human. Grill one question at a time, each with your recommended answer.

```mermaid
flowchart TD
    Q{Existing repo or new?} -->|Existing| E["onboarding: inspect, assess,<br/>discover the architecture"]
    Q -->|New| N{"Shape: Sarthi template,<br/>my reference project, or questions"}
    E & N --> AP{Human approves the architecture?}
    AP -->|Refine| AP
    AP -->|Approve| G["Docs (existing) or skeleton once (new)"]
    G --> W[Workflow, hooks, stack-pack checks]
    W --> V{Validation passes?}
    V -->|No| R[Targeted repair, at most two cycles, then the human]
    R --> V
    V -->|Yes| C[Human approves the commit]
    C --> P[New only: optional publish, optional Azure]
    P --> PL[Planning: GitHub Projects, Issues, or local files]
    C -->|Existing| PL
    PL --> I["/sarthi:ideate"]
```

## Steps

1. **Explain and ask.** In a few lines: Sarthi is a working cycle for building software with an AI agent, where the human holds every decision (plan, commit, push, merge) and the agent does the legwork inside gates and checks. Then ask: "Are we bringing an existing repo onto the cycle, or starting a new project?" Done when the human has answered.

2. **Existing repo.** Run the `onboarding` skill in full (read its `SKILL.md` in the sibling folder and follow it). It inspects, assesses, discovers the actual architecture, has the human approve a target, and writes the docs. Then go to step 5.

3. **New project: choose the shape.** Ask how to shape it, with a recommendation:
   - **Sarthi template**: the proven layered .NET API with tests, CI and a local stack, from the reference architecture (`../../reference-architecture/`). Recommend it when the stack fits (.NET backend, optionally an Expo app) and the human wants to move fast. It needs the `sarthi-dotnet` pack: if it is not installed, ask the human to run `/plugin install sarthi-dotnet@sarthi` first. If that pack has no `new-from-template` skill yet, say the template is not released and offer the other two shapes.
   - **My reference project**: a codebase whose style they want; draw out its philosophy as `onboarding` step 4 does.
   - **Ask me questions**: grill the product and its constraints one question at a time (users, data, scale, stack, hosting, security), as `ideate` grills an idea.

   Then design the architecture: boundaries, domain words, modules, dependencies, resilience, testing, security. For the template, this is mostly choosing: the app's name, and which optional modules it needs. Draw it as one Mermaid diagram. The human approves or asks to refine; refine and show it again. Done when approved.

4. **New project: generate once.** Make the folder and `git init` if needed.
   - **Template:** call the Skill tool with `sarthi-dotnet:new-from-template`, passing the app's name and the chosen modules. It copies the tested sample and renames it.
   - **Reference project or questions:** write the skeleton the approved architecture describes: the projects or folders, one sample resource end to end, its tests, a CI workflow, and a one-command local run.

   Then write the docs as `onboarding` steps 4 to 9 do, in design mode: there is no existing code to discover, so the approved architecture is the target. Generate the skeleton once; from here on, failures are repaired, never regenerated.

5. **Workflow and checks.** Make sure `scripts/pre-commit.sh` and its steps are in place and wired to a hook, and that `.claude/settings.json` enables the plugin. If the stack has a pack, ask the human to install it (`/plugin install sarthi-dotnet@sarthi`, `/plugin install sarthi-react@sarthi`) and run its `install-dotnet-checks` or `install-app-checks`. Done when the checks are in the repo.

6. **Validate.** Run everything a commit and CI would run: build, tests, lint, architecture checks, and the local stack where there is one. If something fails, repair it in a targeted way: capture the output, find the failing part, make the smallest fix, rerun that check, then the whole validation. At most two repair cycles; then stop, show the human the failure and what you tried, and let them decide. Never regenerate the skeleton to fix a failure, and never weaken a check to pass it. Done when validation passes or the human has decided.

7. **Commit.** Show the human what will be committed (`git status`, a short summary per area) and ask for approval. Commit only after a yes, in the repo's message style.

8. **New project: publish (optional).** Ask whether to publish to a Git host now. GitHub is supported: after a yes, create the repository (`gh repo create`), push, and offer branch protection on the main branch. Another host: give the human the commands to run. "Not now" is a fine answer.

9. **New project: Azure (optional).** Ask whether to deploy to Azure now. After a yes, call the Skill tool with `sarthi-dotnet:bootstrap-azure` (if it is not released yet, say so and leave Azure for later): it shows the estimated cost, confirms every resource before creating it, and wires the CI deploy only when the repo is on GitHub. "Not now" is a fine answer; the human can run it later.

10. **Planning.** Run `setup-planning`: GitHub Projects, GitHub Issues only, or local files.

11. **Hand over.** Summarise what is set up, what the human chose to leave for later, and any deviations recorded as candidate issues. Then invite the first idea: `/sarthi:ideate`.
