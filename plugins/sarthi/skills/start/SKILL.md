---
name: start
description: "The front door to Sarthi. Explains what Sarthi does, asks whether the user is bringing an existing repo or starting a new one, and walks them through the whole setup. A new project starts from its requirements and its project management (MVP, model, milestones, repo, planning, issues) before any architecture or code."
disable-model-invocation: true
---

# Start

One command that takes a developer from "I have Claude Code" to "my repo runs the Sarthi cycle". Writing code is never the first step: first the requirement is understood, the work is planned, and only then is it built, one issue at a time. The human holds every gate.

Every question follows `grilling` (`../grilling/SKILL.md`): one question per message, with your recommended answer. Read the files this skill names, and only those; do not explore the plugin folders.

```mermaid
flowchart TD
    Q{Existing repo or new?} -->|New| R["Grill the requirement<br/>at most 10 questions: the smallest first release"]
    R --> M["Domain model<br/>glossary and one diagram"]
    M --> MS["Milestones<br/>MVP first"]
    MS --> P["Repo and planning<br/>git, optional GitHub, tracker, epics"]
    P --> A["Architecture<br/>shape, stack, approval, docs"]
    A --> I["First milestone<br/>spec and stories; story 1 is the walking skeleton"]
    I --> B["Build story 1 through the cycle<br/>plan, test-first, validate, review, commit"]
    B --> AZ["Azure, optional"]
    Q -->|Existing| O["onboarding, checks, validate, commit"]
    O --> PL["setup-planning, then ideate"]
```

## Steps

1. **Explain and ask.** In a few lines: Sarthi is a working cycle for building software with an AI agent, where the human holds every decision (plan, commit, push, merge) and the agent does the legwork inside gates and checks. Then ask: "Are we bringing an existing repo onto the cycle, or starting a new project?"

### A new project

2. **Grill the requirement.** Understand what the first release must do before deciding how to build it. At most **10 questions**, one at a time, each with a recommendation. Work from the outside in:
   - who uses it and what one job they come to do;
   - the smallest release that proves the idea: a welcome page and a waitlist, one working flow, or a few connected features;
   - what the release must store, and what it can leave out;
   - who must sign in and why. Sign-in, roles and data isolation follow from these answers: never ask about authentication before the requirement shows a need for it;
   - hard constraints: deadline, budget, regulations, data residency, a stack the human already knows.

   If the human brought a written brief, read it first and ask only what it leaves open. Done when you restate the first release in five lines or fewer and the human confirms it. Everything the brief wants beyond the first release goes on a **later** list, not into the first milestone.

3. **Model the domain.** From the answers, draft the domain words (each with a one-line meaning and the synonyms to avoid, in the `domain-modeling` format: `../domain-modeling/SKILL.md`) and one Mermaid diagram of the main things and how they relate. Keep only what the first release needs. Done when the human approves both.

4. **Propose milestones.** Three to six milestones, each one line of outcome a user could notice, in order. The first is the **MVP**: the smallest release from step 2, starting with a walking skeleton (the app runs, deploys and shows one real thing end to end). Later milestones come from the later list. Done when the human approves the list.

5. **Repo and planning.**
   - Make the folder and `git init` if needed.
   - Ask whether to create the remote now. GitHub is supported: after a yes, `gh repo create` (private unless the human says otherwise); another host, give the human the commands. "Not now" is fine.
   - Run `setup-planning` (`../setup-planning/SKILL.md`): GitHub Projects, GitHub Issues only, or local files.
   - Create the approved milestones as epics in the chosen tracker.
   - Write `GLOSSARY.md` from step 3 and start `docs/ideation/decision-log.md` with the requirement decisions from step 2.

   Done when the tracker holds the milestones and the human has seen them.

6. **Architecture.** Now decide how to build it. Ask how to shape it, with a recommendation:
   - **Sarthi template**: the proven layered .NET API with tests, CI and a local stack (`../../reference-architecture/README.md`). It needs the `sarthi-dotnet` pack (`/plugin install sarthi-dotnet@sarthi`); if that pack has no `new-from-template` skill yet, say the template is not released and offer the other two.
   - **My reference project**: a codebase whose style the human wants; draw out its philosophy as `onboarding` step 4 does (`../onboarding/SKILL.md`).
   - **Ask me questions**: grill the stack and the architecture, at most 10 questions, starting from what the requirement and the model already settle.

   Design the architecture the first release needs, and no more: boundaries, modules, dependencies, testing and security, as one Mermaid diagram. The human approves or asks to refine. Then write the docs as `onboarding` steps 5 to 9 do, in design mode (no existing code to discover), record each hard-to-reverse choice as an ADR, and install the stack pack's checks if one fits (`install-dotnet-checks`, `install-app-checks`). Done when the docs are written and the human has approved the architecture.

7. **Plan the first milestone.** Run `ideate` (`../ideate/SKILL.md`) on the MVP milestone: its spec, a diagram, and small stories with blocking edges, published in the tracker. **Story 1 is the walking skeleton**: the projects or folders, one real thing end to end, its tests, CI, and a one-command local run. Done when the stories are in the tracker and the human has approved them.

8. **Build story 1 through the cycle.** Follow `docs/agents/workflow.md` from step 1 for story 1, like any other story: plan approved in chat, test-first, then validate everything a commit and CI would run.
   - **Template:** the skeleton comes from the `sarthi-dotnet:new-from-template` skill (Skill tool), passing the app's name and the chosen modules.
   - **Otherwise:** write it from the approved architecture.
   - **Repair, never regenerate.** When validation fails: capture the output, find the failing part, make the smallest fix, rerun that check, then the whole validation. At most two repair cycles; then stop, show the human the failure and what you tried, and let them decide. Never weaken a check to pass it.
   - **Commit** only after the human approves what will be committed. Push only when the human says so.

9. **Azure (optional).** Ask whether to deploy to Azure now. After a yes, call the Skill tool with `sarthi-dotnet:bootstrap-azure` (if it is not released yet, say so and leave Azure for later). "Not now" is fine.

10. **Hand over.** Summarise what is set up and what was left for later, show the next story in the tracker, and say the cycle continues there: one story at a time through `docs/agents/workflow.md`.

### An existing repo

2. **Onboard.** Follow `onboarding` in full (`../onboarding/SKILL.md`): it inspects, assesses, discovers the actual architecture, has the human approve a target, and writes the docs.

3. **Checks and validation.** Make sure `scripts/pre-commit.sh` and its steps are wired to a hook and `.claude/settings.json` enables the plugin. If the stack has a pack, ask the human to install it and run its `install-dotnet-checks` or `install-app-checks`. Validate as in new-project step 8, with the same repair rule, and commit only after the human approves.

4. **Plan.** Run `setup-planning`, then put the deviations the human chose to fix in the tracker as issues.

5. **Hand over.** Summarise, and invite the first idea: `/sarthi:ideate`.
