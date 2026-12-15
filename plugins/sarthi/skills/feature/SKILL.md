---
name: feature
description: Build one story from the board end to end through the Sarthi working cycle, in a fresh session: branch, plan, test-first, verify, review, pull request, retro. Type /sarthi:feature <issue number>, or /sarthi:feature alone for the next story on the board.
argument-hint: "[issue number]"
disable-model-invocation: true
---

# Feature

One story, one session. The board is the memory: everything this session needs is in the issue, the repo's docs and the code, not in an earlier conversation.

Talk to the human in the tone `CLAUDE.md` records under "Who you are working with", and follow its rules: ask only what only the human knows, decide the technical rest in one plain sentence.

## Steps

1. **Start clean.** If this session already holds other work (setup, an earlier story), say: "This session already holds other work. Type `/clear`, then `/sarthi:feature <number>`." and stop.

2. **Find the story.** The issue number is `$ARGUMENTS`; without one, take the next story as `docs/agents/issue-tracker.md` defines it (the top `Todo` in the current milestone with no open blocker). Read the issue and its comments. Stop and say why if it is closed, has an open blocker (name it), or delivers nothing that works (a decision or a chore belongs in `/sarthi:ideate`, not in a story). Move it to `In Progress` on the board. Tell the human in one line which story this is and the value it delivers.

3. **Run the cycle.** Follow `docs/agents/workflow.md` from step 0 to step 11 for this story, in order, stopping at every gate it names. Along the way:
   - **For you:** when the issue opens with a **For you:** list, walk the human through each step at the moment it is needed, one at a time. For Azure, call the Skill tool with `sarthi-dotnet:bootstrap-azure` if it exists; otherwise write the infrastructure as code and a `wizard` script the human runs. Never create cloud resources yourself.
   - **The first story** (the walking skeleton) also installs the stack pack's checks (`sarthi-dotnet:install-dotnet-checks`, `sarthi-typescript:install-app-checks`), adds CI, and adds the CI check to the `main` ruleset as a required status check.
   - **The pull request:** commit only after an explicit yes, push the story branch, open the pull request with `pr`. The human merges.

4. **Close the loop.** When the human says the pull request is merged: switch to `main`, `git pull`, move the story to `Done`, and run the retro (`workflow.md` step 10) while this session still remembers the story.

5. **Hand over.** In two or three plain lines: what now works, and the exact next thing to type, for example "Type `/clear`, then `/sarthi:feature 5`." When the milestone has no open stories left: "The milestone is done. Type `/clear`, then `/sarthi:ideate` to plan the next one."
