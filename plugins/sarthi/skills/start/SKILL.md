---
name: start
description: "The front door to Sarthi. Explains what Sarthi does, asks whether the user is bringing an existing repo or starting a new one, and walks them through the whole setup. A new project starts from its requirements and its project management (MVP, model, milestones, repo, planning, issues) before any architecture or code."
disable-model-invocation: true
---

# Start

One command that takes a developer from "I have Claude Code" to "my repo runs the Sarthi cycle". Writing code is never the first step: first the requirement is understood, the work is planned, and only then is it built, one issue at a time. The human holds every gate.

Every question follows `grilling` (`../grilling/SKILL.md`): one question per message, with your recommended answer. Read the files this skill names, and only those; do not explore the plugin folders. Copy a template with `cp` and edit only its `{{...}}` placeholders; never print a whole template just to copy it.

**Guide, don't burden.** Sarthi is the guide; the human may be new to all of this. Ask only what only the human knows: the business, the users, the deadline, the budget. Decide the technical questions yourself and state the decision in one plain sentence. When the human lacks the background to weigh a trade-off, give one recommendation, not a menu. Say only what the human needs to act now: no options that don't fit, no alternatives they won't take, no lessons they didn't ask for. Keep each message short.

**Secure by default.** Security is Sarthi's commitment, not the human's homework. Build it in without asking and without explaining the mechanics: passwords only through a proven identity framework or provider (never stored or compared by hand), parameterised queries only (no SQL built from strings), HTTPS only, secrets in a vault or the platform's managed identity (never in code or config files), each customer's data kept apart and checked by a test, input validated at the boundary, failed sign-ins throttled, data encrypted at rest by the platform. Record the baseline once as an ADR, enforce what can be enforced with checks, and tell the human in one line: "Security is built in; the list is in ADR 000N." 

**Explain in use cases, not diagrams.** Whenever the human must approve a shape (the first release, the architecture, the stories), explain it as a few use cases in simple English: "The owner opens the app on their phone, signs in, and records a sale; stock goes down at once." No diagrams, library names or jargon in chat. Then ask once whether they would like a visual page of it; only after a yes, publish an artifact if the session has an artifact tool, or write one self-contained HTML file under `.scratch/` and give the path. Mermaid stays for docs and issues, which agents and GitHub read.

**Every issue delivers something that works.** A story ends in working code or a shippable deliverable a user can see. Decisions, setup and planning are not issues: they are settled here, in this session, and recorded as ADRs and in the decision log. A step only the human can do (connect a subscription, invite a pilot user) goes in the story it unblocks, as a **For you:** list at the top of its body.

```mermaid
flowchart TD
    Q{Existing repo or new?} -->|New| R["Grill the requirement<br/>at most 10 questions, deadline included"]
    R --> P["Repo, gate and board"]
    P --> A["Settle the architecture<br/>explained as use cases, approved"]
    A --> D["Decisions as ADRs,<br/>working docs"]
    D --> MS["MVP milestone and its stories<br/>story 1 is the walking skeleton"]
    MS --> PR["Setup pull request<br/>the human merges"]
    PR --> F["New session:<br/>/sarthi:feature, one story at a time"]
    Q -->|Existing| O["onboarding, checks, validate,<br/>pull request"]
    O --> PL["setup-planning, then /sarthi:ideate"]
```

## Steps

1. **Explain and ask.** In a few lines: Sarthi is a working cycle for building software with an AI agent, where the human holds every decision (plan, commit, push, merge) and the agent does the legwork inside gates and checks. Then ask two questions, one at a time:
   - "How much experience do you have building software: just graduated or up to about three years, three to eight years, or more?" This sets the level (junior, mid or senior) and the tone of everything after it, as `set-level` describes (`../set-level/SKILL.md`): for a junior, simple English, every technical question decided for them, very short messages; for a senior, terse, with technical choices named. Record it in `CLAUDE.md` when the docs are written, in `set-level`'s words, so every later session keeps it; `/sarthi:set-level` changes it at any time.
   - "Are we bringing an existing repo onto the cycle, or starting a new project?"

### A new project

2. **Grill the requirement.** Understand what the first release must do before deciding how to build it. At most **10 questions**, one at a time, each with a recommendation. Work from the outside in:
   - who uses it and what one job they come to do;
   - the smallest release that proves the idea: a welcome page and a waitlist, one working flow, or a few connected features;
   - what the release must store, and what it can leave out;
   - who must sign in and why. Sign-in, roles and data isolation follow from these answers: never ask about authentication before the requirement shows a need for it;
   - **the deadline**, as its own question: the date the first release must be in users' hands. It becomes the MVP milestone's due date, so never fold it into a question with defaults;
   - other hard constraints: budget, regulations, data residency, a stack the human already knows.

   If the human brought a written brief, read it first and ask only what it leaves open. Done when you restate the first release in three to five short lines and the human confirms it. Keep it crisp: what the user can do, for whom, by when. Everything beyond it is parked, not shown: say it in one line ("8 ideas parked for later") and record the list in the decision log in step 4. Ask an open question only when it blocks the next step; otherwise record it as an assumption.

   Keep this grill on the business: no stack, framework or hosting words until step 4. If an answer rests on a technical misunderstanding, correct it in one accurate, kind sentence; never agree just to be agreeable.

   Write no code in this session. Decisions go into ADRs and the docs, the work goes into issues, and the code is built story by story through `/sarthi:feature`.

3. **Repo and project management.**
   - **Name the product.** Suggest a short name from the requirement (not the folder's name) and ask once. It names the repo, the solution and the code's namespaces.
   - **Git.** `git init -b main` if needed. If `git config user.name` or `user.email` is empty, ask once, recommending this repo only with the GitHub no-reply address (`gh api user --jq '"\(.id)+\(.login)@users.noreply.github.com"'`), never a personal email the human did not give.
   - **The first commit** is empty, on `main`: `git commit --allow-empty -m "Initial commit"`. Everything after it goes on a branch.
   - **GitHub.** Recommend creating the repository now, private unless the human says otherwise: `gh repo create <name> --private --source . --remote origin`, then `git push -u origin main` (the guard allows only this first push to `main`). Another host: give the human the commands. If the human says not now, plan in local files.
   - **The gate on `main`.** Protect it so it changes only through a pull request with green checks: create a ruleset with `gh api repos/<owner>/<name>/rulesets -X POST --input -` holding `{"name":"main","target":"branch","enforcement":"active","conditions":{"ref_name":{"include":["~DEFAULT_BRANCH"],"exclude":[]}},"rules":[{"type":"deletion"},{"type":"non_fast_forward"},{"type":"pull_request","parameters":{"required_approving_review_count":0,"dismiss_stale_reviews_on_push":false,"require_code_owner_review":false,"require_last_push_approval":false,"required_review_thread_resolution":true}}]}`. Story 1 adds the CI checks to it once CI exists. If GitHub answers "Repository has been locked" right after the repo was created or made public, wait a few seconds and retry. If GitHub refuses (a private repo on a free plan cannot enforce rules), say in one line: "GitHub won't enforce this on a free private repo; Sarthi's guard still refuses to commit or push to main, and you merge only on green."
   - **Planning.** Run `setup-planning` (`../setup-planning/SKILL.md`), recommending GitHub Projects. Tell the human in one line that the board is the memory: every new session starts by reading the next story on it.
   - **A branch for the setup.** Create `docs/plan-<name>` now; the decisions and docs of steps 5 and 6 are committed there and reach `main` through a pull request.

   Done when the repo, its gate and the board exist and the setup branch is checked out.

4. **Settle the architecture.** Decide how it will be built, here in this session, before any story exists. Ask how to shape it, with a recommendation:
   - **Sarthi template**: the proven layered .NET API with tests, CI and a local stack (`../../reference-architecture/README.md`). It needs the `sarthi-dotnet` pack (`/plugin install sarthi-dotnet@sarthi`); if that pack has no `new-from-template` skill yet, say the template is not released and offer the other two.
   - **My reference project**: a codebase whose style the human wants; draw out its philosophy as `onboarding` step 4 does (`../onboarding/SKILL.md`).
   - **Ask me questions**: grill the stack, at most 5 questions, starting from what the requirement already settles.

   Sarthi owns the technical judgment: layers, data isolation, Docker, CI and deploy, cost. Ask the human only what they can answer (a stack they know, the budget); decide the rest, explain each choice in one plain sentence, and explain the whole as use cases in simple English (above). Choose each part from the requirement first and cost second: data with totals, money and relations (stock, sales, orders) goes to a relational database: with .NET, always SQL Server (Docker locally, Azure SQL Database on its free offer), without asking; the app always runs as containers on Azure Container Apps (scale to zero, within the free grant), deployed by GitHub Actions, without asking about hosting or DevOps; a document store only when the data really is documents. Offer only options that fit the requirement; an option that fits the price but not the data only confuses the human. Done when the human approves it.

5. **Record the decisions and write the working docs.** Copy templates with `cp` and fill only their `{{...}}` placeholders.
   - `docs/adr/0001-adopt-the-sarthi-working-cycle.md` from `../../templates/docs/adr/adopt-the-sarthi-working-cycle.md`;
   - one ADR for each hard-to-reverse decision (who signs in, how data is kept apart, the stack, where it runs, the security baseline), each with its context, the decision and the options rejected;
   - every other decision as a numbered, dated entry in `docs/ideation/decision-log.md`, with the parked ideas listed at the end;
   - the working docs, in design mode (no code to discover yet): apply the code defaults and fill the working rules without asking (`onboarding` steps 5 and 6, `../onboarding/SKILL.md`), then write `CLAUDE.md` (with the experience level from step 1), `CODING_STANDARDS.md`, `docs/agents/workflow.md`, `GLOSSARY.md` and the code map as `onboarding` steps 8 and 9 do.

   Done when every file is written and no `{{` placeholder is left.

6. **The MVP milestone and its stories.** Plan only what is next; planning every milestone up front is waterfall. Create one milestone, the MVP, with the deadline as its due date. Run `ideate` (`../ideate/SKILL.md`) on it, skipping its grill for anything already settled: the spec carries the domain terms and one diagram; the stories each deliver working code a user can see, in build order with blocking edges, each opening with its business value. **Story 1 is the walking skeleton**: the app runs locally and in CI, shows one real thing end to end, and carries the stack pack's checks; if the human wants Azure, its **For you:** list holds the subscription steps. Put every story on the board in order, story 1 first. Later ideas stay parked in the decision log until the MVP ships. Done when the board shows the stories and the human has approved them.

7. **The setup pull request.** Show the list of files and ask for an explicit yes (a question is not a yes). Then commit on the setup branch, push it, and open a pull request with `pr` (`../pr/SKILL.md`). The human merges it. Done when the pull request is open.

8. **Hand over.** Building happens one story per fresh session, never in this one. In three or four plain lines: what exists now (the plan, the docs, the board), that the app goes live through the stories starting with story 1, and the exact next steps: "Merge pull request #N. Then type `/clear` and `/sarthi:feature <story 1>`."

### An existing repo

2. **Onboard.** Follow `onboarding` in full (`../onboarding/SKILL.md`): it inspects, assesses, discovers the actual architecture, has the human approve a target, and writes the docs.

3. **Checks and validation.** Work on a branch (`docs/adopt-sarthi`), never on `main`. Make sure `scripts/pre-commit.sh` and its steps are wired to a hook and `.claude/settings.json` enables the plugin. If the stack has a pack, ask the human to install it and run its `install-dotnet-checks` or `install-app-checks`. Run everything a commit and CI would run. **Repair, never regenerate**: when a check fails, capture the output, make the smallest fix, rerun that check, then everything; at most two repair cycles, then show the human the failure and what you tried. Never weaken a check to pass it.

4. **Plan.** Run `setup-planning`, then put the deviations the human chose to fix on the board as stories, each delivering a change that works.

5. **The pull request.** Show the list of files and ask for an explicit yes, then commit, push the branch and open a pull request with `pr`. The human merges.

6. **Hand over.** In three plain lines: what is set up, and the exact next step: "Merge pull request #N. Then type `/clear` and `/sarthi:ideate` for your next idea, or `/sarthi:feature <number>` for a story already on the board."
