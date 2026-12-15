---
name: setup-board
description: "Set up a repo's GitHub board for the Sarthi cycle: the five triage labels, a GitHub Project with a Status field, milestones as epics, and the issue-tracker doc that the ideate, to-spec, to-tickets, triage and wayfinder skills read."
disable-model-invocation: true
---

# Set up the board

Creates what the planning skills expect to find on GitHub, then records it in `docs/agents/issue-tracker.md`. Every create is shown first and runs only after the human says yes: this writes to their GitHub account.

## Steps

1. **Check access.** Run `gh auth status` and `git remote -v`. The token needs the `project` scope; if it is missing, ask the human to run `! gh auth refresh -s project` themselves. Done when you know the owner, the repo and that `gh` can write to both.

2. **Read what exists.** `gh label list`, `gh project list --owner <owner>`, `gh api repos/{owner}/{repo}/milestones`. Done when you know which labels, projects and milestones are already there, so nothing is created twice.

3. **Propose.** Show one list of everything you would create:
   - labels: `needs-triage`, `needs-info`, `ready-for-agent`, `ready-for-human`, `wontfix`. If the repo already uses other names for these roles, propose mapping to them instead of adding new ones;
   - a GitHub Project named after the repo, linked to it, with its `Status` field holding `Todo`, `In Progress`, `Done` (the default for a new project);
   - no milestones yet: `/ideate` creates one per epic when the first idea arrives.

   Done when the human has said yes, or changed the list.

4. **Create.** Labels with `gh label create <name> --description "<meaning>" --color <hex>`. The project with `gh project create --owner <owner> --title "<title>"`, then `gh project link <number> --owner <owner> --repo <owner>/<repo>`. Done when `gh label list` and `gh project list` show them.

5. **Record.** Fill the `OWNER`, `REPO` and `BOARD_*` placeholders in `docs/agents/issue-tracker.md` and `CLAUDE.md` (copy the templates from `../../templates/`, relative to this skill's base directory, first if `/sarthi:onboarding` has not run). Write the label mapping into `docs/agents/triage-labels.md`. Done when `grep -rn "{{" CLAUDE.md docs/agents/` finds nothing.

6. **Hand over.** Tell the human the board is ready and the next step is `/sarthi:ideate` with their first idea, or `/sarthi:triage` for the issues already open.
