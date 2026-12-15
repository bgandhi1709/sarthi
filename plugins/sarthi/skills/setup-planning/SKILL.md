---
name: setup-planning
description: "Set up where a repo's planning lives for the Sarthi cycle: GitHub Projects (a board with labels and milestones as epics), GitHub Issues only, or local Markdown files in the repo. Writes the issue-tracker doc that the ideate, to-spec, to-tickets, triage and wayfinder skills read, so none of them depends on a particular board."
disable-model-invocation: true
---

# Set up planning

The planning skills never call a tracker directly: they read `docs/agents/issue-tracker.md` and follow it. This skill chooses the tracker, creates what it needs, and writes that file. Anything that writes to an external account is shown first and runs only after the human says yes.

The templates live in `../../templates/` from this skill's base directory.

## Steps

1. **Choose.** Ask which planning system the repo uses, with a recommendation:
   - **GitHub Projects**: issues, labels, milestones as epics and a board with a Status field. Recommend it when the repo is on GitHub and more than one person plans work.
   - **GitHub Issues only**: issues, labels and milestones, no board. Recommend it for a solo developer on GitHub who wants less ceremony.
   - **Local files**: Markdown issues under `.scratch/`, no service at all. Recommend it for a repo off GitHub, offline work, or a trial.

   Another tracker (Jira, GitLab, Azure Boards) works the same way once someone writes its `issue-tracker.md` with the same sections; offer to draft one, but say it has not been tested. Done when the human has chosen.

2. **Local files.** Copy `docs/agents/issue-tracker.local.md` to `docs/agents/issue-tracker.md`, create `.scratch/inbox/issues/`, and skip to step 6.

3. **Check GitHub access.** Run `gh auth status` and `git remote -v`. For a board, the token needs the `project` scope; if it is missing, ask the human to run `! gh auth refresh -s project` themselves. Then read what exists: `gh label list`, `gh project list --owner <owner>`, `gh api repos/{owner}/{repo}/milestones`. Done when you know the owner, the repo, and what already exists, so nothing is created twice.

4. **Propose and create.** Show one list:
   - labels: `needs-triage`, `needs-info`, `ready-for-agent`, `ready-for-human`, `wontfix` (or a mapping to the repo's existing names for these roles);
   - for GitHub Projects only, a project named after the repo, linked to it, with `Status` holding `Todo`, `In Progress`, `Done`;
   - no milestones yet: `/ideate` creates one per epic.

   After the human's yes: `gh label create <name> --description "<meaning>" --color <hex>`; `gh project create --owner <owner> --title "<title>"` then `gh project link <number> --owner <owner> --repo <owner>/<repo>`. Done when `gh label list` (and `gh project list`) show them.

5. **Write the tracker doc.** Copy `docs/agents/issue-tracker.md` from the templates and fill `OWNER`, `REPO` and, for a board, `BOARD_*`; for Issues only, delete the `## Board` section. Fill the same placeholders in `CLAUDE.md`. Write the label mapping into `docs/agents/triage-labels.md`.

6. **Hand over.** Done when `grep -rn "{{" CLAUDE.md docs/agents/` finds nothing. Tell the human planning is ready and the next step is `/sarthi:ideate` with their first idea, or `/sarthi:triage` for work already open.
