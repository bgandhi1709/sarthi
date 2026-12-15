---
name: implement
description: "Implement a piece of work based on a spec or set of tickets."
disable-model-invocation: true
---

Implement the work described by the user in the spec or tickets.

Use /tdd where possible, at pre-agreed seams.

Run typechecking regularly, single test files regularly, and the full test suite once at the end.

Once done, use /code-review to review the work.

Leave the changes uncommitted on the story branch. Committing, pushing the branch and opening the PR happen at `docs/agents/workflow.md` step 7, after the human's explicit yes; the human merges.
