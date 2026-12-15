## Working with this repo

### Who you are working with

{{WORKING_WITH}}

### Working cycle

One story per fresh session, started with `/sarthi:feature <issue>`: grill, plan, implement, verify, security, review, pull request, doc sync, retro, with a routing table of skills and token rules. `/sarthi:help` says what to type next. If a request departs from a recorded decision, stop and grill first (the divergence guard). See `docs/agents/workflow.md`.

### Issue tracker

GitHub Issues via the `gh` CLI (`{{OWNER}}/{{REPO}}`), with the board, milestones as epics, and no labels. See `docs/agents/issue-tracker.md`.

### Ideation

A new idea runs `/ideate`: listen, grill, milestone, diagram, spec, stories on the board.

### Coding standards

Read during review. See `CODING_STANDARDS.md`. Kinds of type and the steps for each change: `docs/architecture/`.

### Domain docs

`GLOSSARY.md` and `docs/adr/` at the repo root. See `docs/agents/domain.md`.
