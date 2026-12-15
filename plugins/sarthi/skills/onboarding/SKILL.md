---
name: onboarding
description: "Move an existing repo onto the Sarthi working cycle: read its code (and optionally a reference project the team admires), grill the human on what was found, then write the repo's own CLAUDE.md, workflow, coding standards, glossary, code map, recipes and first ADR."
argument-hint: "Optional: path or URL of a reference project whose style you want to adopt"
disable-model-invocation: true
---

# Onboarding

Turns a repo the team already works in into one an agent can work in to the team's own standard, in one sitting. Everything written comes from the code and the human's answers; nothing is copied from another project.

The templates live in `../../templates/` from this skill's base directory. Each `{{PLACEHOLDER}}` in them is filled from what this skill finds; a section the repo has nothing for is deleted, not left empty.

Grill one question at a time, each with your recommended answer, never a numbered batch. The human decides; you propose.

## Steps

1. **Check the ground.** Run `git status` and `git remote -v`. If the tree is dirty, stop and ask the human to commit or stash first, so every file this skill writes shows up as its own diff. List what already exists of `CLAUDE.md`, `AGENTS.md`, `CODING_STANDARDS.md`, `CONTRIBUTING.md`, `GLOSSARY.md`, `docs/adr/`, `.claude/`. Done when you know which files you will create and which you will merge into (never overwrite one: show the merge and ask).

2. **Read the repo.** Search before you read, and read excerpts, not whole trees.
   - Stack: languages, frameworks, package managers, from the manifests (`*.csproj`, `*.sln*`, `package.json`, `pyproject.toml`, `go.mod`, `pom.xml` and so on).
   - Layout: top-level folders and what each owns; projects and their references, so you can draw the dependency direction.
   - Kinds of type: the suffixes and folders that repeat (`*Controller`, `*Service`, `*Repository`, `use*` hooks, `*Screen`), with one clean reference example of each.
   - Domain words: the nouns in entity, model, table and route names.
   - Tests: framework, where they live, how they run, what they fake.
   - Build, run and verify commands, from scripts, the README, the CI workflows.
   - Habits: commit message style, branch names, PR template, from `git log --oneline -50` and `.github/`.
   - Existing guardrails: linters, formatters, analyzers, pre-commit hooks, CI checks.

   Done when you can state the stack, the layout, the dependency direction, the kinds of type and the test command in a short summary. Show that summary to the human and correct it with them before going on.

3. **Assess and discover the architecture.** From what step 2 found, draw the architecture the code actually has as one Mermaid diagram (layers or modules, dependency direction, the request path), and list:
   - **deviations:** places where the code breaks its own dominant pattern (a type in the wrong folder, a layer reaching past its neighbour, a second way of doing what one class already does), each with file paths;
   - **AI readiness:** whether the build and tests run with one command, whether CI checks pull requests, which guardrails exist, which decisions are written down and which live only in people's heads.

   Done when the human has seen the diagram and both lists, and corrected what you misread.

4. **Read the reference project.** Ask: "Is there a codebase whose style you want this repo to grow towards?" If the human names none, offer the **Sarthi reference architecture** (`../../reference-architecture/` from this skill's base directory: philosophy, backend, frontend, DevOps, testing) as the default, and recommend it most strongly when the repo is new or has no settled shape. Walk it part by part (layers, naming, errors, configuration, storage, styling, tests, CI), each with a recommendation; where the repo's own code is already consistent, recommend keeping the repo's way.

   For a named project: clone it into a temporary folder outside this repo and draw out its philosophy, not its code: how it layers, how it names, how it handles errors, configuration and tests, what it refuses to do. Done when you have a short list of principles, each with one example from the reference, and the human has kept or dropped each one. Never write the reference project's name or code into this repo unless the human says so.

5. **Apply the Sarthi defaults.** These come from the codebase Sarthi was extracted from. Put them into `CODING_STANDARDS.md` under `## Code` without asking. Ask only about a default the existing code clearly contradicts, in one plain sentence ("Your code explains itself with many comments; keep doing that?"). In a new project, never ask:
   - write less code: a small, safe, well-known package before hand-written boilerplate, its licence and known vulnerabilities checked first;
   - a fixed set of values is an enum, not a bag of string constants;
   - types short and single-purpose;
   - no comments: rename, extract or simplify instead, and put the reason for a decision in an ADR or the decision log (recommend this only where the code already has few comments; where it documents heavily, recommend keeping that habit and say so);
   - no checks the platform already enforces.

   Tell the human in one plain sentence that the code rules are written and where. Done when they are in `CODING_STANDARDS.md`.

6. **Fill the gaps.** Fill what the code and the requirement already settle yourself: the slowest environment the product must serve well (the reference environment), how a change is verified for real (a local stack, a staging URL, a device), what may never be committed, who reviews, the main branch. The developer's level fills `{{WORKING_WITH}}` in `CLAUDE.md` with `set-level`'s line for it (`../set-level/SKILL.md`): from `start` if it asked, otherwise ask it first. Ask only what you cannot work out, one question at a time, in simple English; in a new project there is usually nothing to ask. Done when every placeholder in the templates has an answer or is marked for deletion.

7. **Approve the target architecture.** Show the actual architecture beside the target: the actual one with the reference principles and defaults the human kept applied to it. For each deviation, propose one handling: fix it soon, live with it and record why, or make it the new rule. The target never asks for a rewrite; it says where new code goes and how old code converges. The human approves or asks to refine; refine and show it again. Done when the human approves.

8. **Write the docs.** Copy each template into the repo, fill it, and delete sections with nothing to say:
   - `CLAUDE.md`: navigation pointers only. Merge into an existing one; keep it short.
   - `.claude/settings.json`: the Sarthi marketplace under `extraKnownMarketplaces` and `sarthi@sarthi` under `enabledPlugins`, so every teammate who opens the repo is offered the plugin. Merge into an existing file key by key; never drop a setting that is already there.
   - `docs/agents/workflow.md`: the cycle with this repo's test command, verify method and main branch. Fill the routing table with the skills this repo needs (see step 9).
   - `CODING_STANDARDS.md`: the layout table, dependency rules and model rules as found in the code, plus the reference project's principles the human kept, plus one section per language. Write only rules the code already mostly follows; list rules it breaks today as findings in step 10, not as standards.
   - `GLOSSARY.md`: the domain words, each with a one-line meaning and the synonyms to avoid. Follow the `domain-modeling` skill's format.
   - `docs/architecture/code-glossary.md`: one entry per kind of type, with its suffix, folder, base type, what it never does and its reference example.
   - `docs/architecture/recipes.md`: the three to six kinds of change this repo sees most (new endpoint, new screen, new table), each as ordered steps that name the reference types.
   - `docs/agents/domain.md`: as it is.
   - `scripts/pre-commit.sh`: the runner that calls every `scripts/pre-commit.d/*.sh` with the staged file list. Wire it to the repo's hook manager (Husky, `pre-commit`, or `core.hooksPath`) and show the human how. Add `pre-commit.d/no-new-comments.sh` only if the human kept the no-comments default. The stack packs add their own steps (`install-dotnet-checks`, `install-app-checks`).
   - `docs/adr/adopt-the-sarthi-working-cycle.md`, renamed to the next free ADR number and rewritten in the repo's existing ADR format when it has one; and `docs/ideation/decision-log.md`, dated today.

   The generic rules in the templates (security, performance, tests) are proposals: keep each only where it applies to this repo, and rewrite it in the repo's own terms. Before a rule goes in, find the code that shows it holds and name that file or test; a rule you cannot show is a question for the human, not a standard.

   Done when `grep -rn "{{" CLAUDE.md CODING_STANDARDS.md GLOSSARY.md docs/` finds only the placeholders `setup-planning` fills (`OWNER`, `REPO`, `BOARD_*`).

9. **Route the skills.** Match the stack to skills and record them in the routing table. Prefer the optional Sarthi packs when they fit (`sarthi-dotnet` for C#, `sarthi-typescript` for TypeScript frontends: React, Vue or Expo): say how to install them (`/plugin install sarthi-dotnet@sarthi`, `/plugin install sarthi-typescript@sarthi`), and recommend running their `install-dotnet-checks` or `install-app-checks` after onboarding so the adopted rules become checks; for anything else, name a well-known public skill and its source, and ask before adding it. Check each package or skill you suggest for its licence and known vulnerabilities. Done when every area the repo touches has a row.

10. **Report.** End with three short lists: what you wrote; where the code breaks its own new standards today, such as a type whose suffix does not match its folder (each a candidate issue, not a fix); which mechanical rules should become checks (a linter rule, a hook, a CI step) rather than standards. The deviations the human chose to fix become candidate issues. If `/sarthi:start` called this skill, return to it for the checks, validation and commit. Otherwise tell the human the next steps: the stack packs' `install-dotnet-checks` or `install-app-checks`, then `/sarthi:setup-planning`, then `/sarthi:ideate` for the first piece of work.
