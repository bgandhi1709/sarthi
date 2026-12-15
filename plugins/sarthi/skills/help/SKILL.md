---
name: help
description: Explain Sarthi in a few plain lines, show the commands that fit your level, and say exactly what to type next in this repo.
disable-model-invocation: true
---

# Help

Read the level from `CLAUDE.md` under "Who you are working with" (junior, mid or senior); without one, treat it as junior. Answer in the tone that line sets, in at most twelve short lines.

1. **The four commands.** Show these to everyone:
   - `/sarthi:start`: set up a new project, or bring an existing one onto the cycle.
   - `/sarthi:ideate`: plan the next milestone into stories.
   - `/sarthi:feature <issue>`: build one story, end to end, in a fresh session.
   - `/sarthi:help`: this. `/sarthi:set-level` changes how much Sarthi explains and decides.

2. **The toolbox.** Only for mid and senior, in one line each:
   - planning: `grilling`, `grill-with-docs`, `domain-modeling`, `to-spec`, `to-tickets`;
   - building: `code-map`, `implement`, `tdd`, `codebase-design`, `diagnosing-bugs`;
   - shipping: `code-review`, `pr`, `retro`, `wizard`, `research`, `writing-for-agents`;
   - the stack packs' skills, if installed.

   For a junior, leave the toolbox out: `feature` and `ideate` run those skills for them.

3. **What to type next.** Work it out, in this order, and say the first that applies:
   - no `docs/agents/workflow.md` in the repo: "Type `/sarthi:start`."
   - a pull request from a story branch is open (`gh pr list --state open`): "Review pull request #N and merge it when its checks are green."
   - the current milestone has a `Todo` story with no open blocker (as `docs/agents/issue-tracker.md` defines the next story): "Type `/clear`, then `/sarthi:feature N`."
   - otherwise: "Type `/sarthi:ideate` to plan the next milestone."

4. **Where things live.** One line: the board holds the work, `docs/adr/` and `docs/ideation/decision-log.md` hold the decisions, and `CLAUDE.md` points to the rest.
