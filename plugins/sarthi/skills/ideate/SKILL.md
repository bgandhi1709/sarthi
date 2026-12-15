---
name: ideate
description: "Turn a raw idea into a milestone, a diagram, a spec and small stories in the repo's planning system."
disable-model-invocation: true
---

# Ideate

The front half of the cycle: idea in, ready stories out. Each story then runs `docs/agents/workflow.md` from step 1.

An **epic** is whatever `docs/agents/issue-tracker.md` calls one: a GitHub milestone, or an epic folder of local files. There is no epic issue type.

`to-spec`, `to-tickets` and `grill-with-docs` are user-invoked, so the Skill tool cannot fire them. Where a step names one, read its `SKILL.md` in the sibling folder of this skill (`../to-spec/SKILL.md` and so on) and follow it in place.

Every create, list and link below goes through `docs/agents/issue-tracker.md` (written by `setup-planning`); the `gh` commands shown are the GitHub form. If that file is missing, stop and suggest `/sarthi:setup-planning`.

Keep steps 1 to 6 in one unbroken context window.

## Steps

1. **Listen.** The user describes the idea in their own words. Hold questions until they say they are done, then restate the idea in three lines. Done when the user confirms the restatement.

2. **Size.** If the idea is too large for one milestone, cut it to the smallest slice a user would notice, and park the rest in `docs/ideation/decision-log.md`. Plan only that slice.

3. **Grill.** Run `grill-with-docs`, at most 15 questions. The divergence guard in `workflow.md` applies. Done when every open question has a decision, and new terms and hard-to-reverse calls are in `GLOSSARY.md` or an ADR.

4. **Epic.** List the open epics the tracker holds (on GitHub: `gh api repos/{owner}/{repo}/milestones --jq '.[] | {number,title,description}'`) and ask which one the idea belongs to. If none fits, propose a title and a one-line description, and create it once the user says yes (on GitHub: `gh api repos/{owner}/{repo}/milestones -f title=... -f description=...`; locally: a new `.scratch/<epic-slug>/` folder). Done when you have the epic.

5. **Diagram.** Draft one Mermaid diagram in chat:
   - `flowchart` showing data flow when the idea moves data between existing parts (request, queue, worker, storage, UI);
   - `flowchart` with `subgraph` boundaries, as an architecture view, when the idea adds or changes components or boundaries.

   Name nodes with `GLOSSARY.md` terms. Iterate until the user approves it. Use FigJam (`figma:figma-generate-diagram`) only when the user asks for it.

6. **Spec.** Follow `to-spec`. Add a `## Diagram` section holding the approved Mermaid block. Publish it in the epic through the tracker doc; with a GitHub board, also add it to the board (`gh project item-add <board-number> --owner <board-owner> --url <issue-url>`).

7. **Stories.** Follow `to-tickets` against the spec. Each story belongs to the spec and its epic, with its blocking edges, and starts with status `Todo` (on a GitHub board, its Status field). Done when every approved story is published with its epic and blocking edges.

8. **Record.** Append a dated entry to `docs/ideation/decision-log.md` for each decision the grill settled that no ADR holds. It ships with the first story's PR, so the decision and the code that follows it land together. Then hand over in two plain lines: the stories are on the board, and the next step is "Type `/clear`, then `/sarthi:feature <first story>`."
