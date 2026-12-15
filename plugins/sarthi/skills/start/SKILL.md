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
    Q{Existing repo or new?} -->|New| R["Grill the requirement<br/>at most 10 questions, deadline included"]
    R --> P["Repo and project management<br/>git, GitHub repo, planning"]
    P --> D["Record the decisions<br/>ADRs and the decision log"]
    D --> MS["Milestones<br/>MVP first, with its due date"]
    MS --> I["Plan the MVP as issues<br/>spec, domain diagram, stories;<br/>story 1 is the walking skeleton"]
    I --> B["Build story 1 through the cycle<br/>its grill decides the architecture"]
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
   - **the deadline**, as its own question: the date the first release must be in users' hands. It becomes the MVP milestone's due date, so never fold it into a question with defaults;
   - other hard constraints: budget, regulations, data residency, a stack the human already knows.

   If the human brought a written brief, read it first and ask only what it leaves open. Done when you restate the first release in five lines or fewer and the human confirms it. Everything the brief wants beyond the first release goes on a **later** list.

   Until step 7, write no product files: no glossary, no diagrams in files, no code. Decisions go into ADRs and the work goes into issues.

3. **Repo and project management.**
   - Make the folder and `git init` if needed.
   - Recommend creating the GitHub repository now, so the work can be planned as issues (`gh repo create`, private unless the human says otherwise). Another host: give the human the commands. If the human says not now, plan in local files.
   - Run `setup-planning` (`../setup-planning/SKILL.md`), recommending GitHub Projects.

   Done when the repo and the tracker exist.

4. **Record the decisions.** Write the decisions the grill settled before anything else is built:
   - `docs/adr/0001-adopt-the-sarthi-working-cycle.md` from `../../templates/docs/adr/adopt-the-sarthi-working-cycle.md`;
   - one ADR for each hard-to-reverse requirement decision (who signs in, what data is kept and where, how content is sourced), each with its context, the decision and the options rejected;
   - every other decision as a numbered, dated entry in `docs/ideation/decision-log.md`.

   Show them, and commit them only after the human approves (`docs: record the first release decisions`). Done when the decisions are committed.

5. **Milestones.** Three to six milestones, each one line of outcome a user could notice, in order. The first is the **MVP**: the first release from step 2, with the deadline as its due date. Later milestones come from the later list. After the human approves the list, create them as epics in the tracker (on GitHub, milestones with due dates). Done when the tracker shows them.

6. **Plan the MVP as issues.** Run `ideate` (`../ideate/SKILL.md`) on the MVP milestone, skipping its grill for anything step 2 already settled. The spec issue carries the domain model: the main terms with one-line meanings and one Mermaid diagram of the things the release needs and how they relate. Then small stories as issues, with blocking edges. **Story 1 is the walking skeleton**: the app runs locally and in CI and shows one real thing end to end. Done when the spec and stories are in the tracker and the human has approved them.

7. **Build story 1 through the cycle.** Follow `docs/agents/workflow.md` from step 1, using `../../templates/docs/agents/workflow.md` until the repo has its own. Story 1's grill decides the architecture: ask how to shape it, with a recommendation:
   - **Sarthi template**: the proven layered .NET API with tests, CI and a local stack (`../../reference-architecture/README.md`). It needs the `sarthi-dotnet` pack (`/plugin install sarthi-dotnet@sarthi`); if that pack has no `new-from-template` skill yet, say the template is not released and offer the other two.
   - **My reference project**: a codebase whose style the human wants; draw out its philosophy as `onboarding` step 4 does (`../onboarding/SKILL.md`).
   - **Ask me questions**: grill the stack and the architecture, at most 10 questions, starting from what the decisions already settle.

   The human approves the architecture as one Mermaid diagram; record it as ADRs. Then, as part of story 1: write the repo's docs as `onboarding` steps 8 and 9 do (CLAUDE.md, workflow, coding standards, the glossary from the spec's terms, the code map), install the stack pack's checks if one fits, and build the skeleton (from `sarthi-dotnet:new-from-template` for the template, otherwise from the approved architecture).
   - **Repair, never regenerate.** When validation fails: capture the output, find the failing part, make the smallest fix, rerun that check, then the whole validation. At most two repair cycles; then stop, show the human the failure and what you tried, and let them decide. Never weaken a check to pass it.
   - **Commit** only after the human approves, and close story 1 through the tracker. Push only when the human says so.

8. **Azure (optional).** Ask whether to deploy to Azure now. After a yes, call the Skill tool with `sarthi-dotnet:bootstrap-azure` (if it is not released yet, say so and leave Azure for later). "Not now" is fine.

9. **Hand over.** Summarise what is set up and what was left for later, show the next story in the tracker, and say the cycle continues there: one story at a time through `docs/agents/workflow.md`.

### An existing repo

2. **Onboard.** Follow `onboarding` in full (`../onboarding/SKILL.md`): it inspects, assesses, discovers the actual architecture, has the human approve a target, and writes the docs.

3. **Checks and validation.** Make sure `scripts/pre-commit.sh` and its steps are wired to a hook and `.claude/settings.json` enables the plugin. If the stack has a pack, ask the human to install it and run its `install-dotnet-checks` or `install-app-checks`. Validate as in new-project step 8, with the same repair rule, and commit only after the human approves.

4. **Plan.** Run `setup-planning`, then put the deviations the human chose to fix in the tracker as issues.

5. **Hand over.** Summarise, and invite the first idea: `/sarthi:ideate`.
