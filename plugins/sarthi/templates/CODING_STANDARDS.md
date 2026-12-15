# Coding standards

Read before writing code and again during review. The architecture rules below are **hard rules**: a change that breaks one is refused in review unless an ADR and a decision-log entry that change the rule land first (the divergence guard in `docs/agents/workflow.md`). Anything a linter, a test or a CI step can enforce belongs there instead; this file keeps the judgement calls.

**Consistency beats preference.** Before writing a type, open the nearest existing one of the same kind and copy its shape, naming, folder and registration. Each kind's reference type is named in [`docs/architecture/code-glossary.md`](docs/architecture/code-glossary.md).

{{PHILOSOPHY}}

## Architecture

### 1. Where code lives

| Folder or project | Owns | Never contains |
|---|---|---|
{{LAYOUT_ROWS}}

### 2. Dependency direction

{{DEPENDENCY_RULES}}

### 3. One model per boundary

{{MODEL_RULES}}

### 4. Reuse before you write

The kinds of type and their meanings are in [`docs/architecture/code-glossary.md`](docs/architecture/code-glossary.md), and the steps for each kind of change are in [`docs/architecture/recipes.md`](docs/architecture/recipes.md). Review a change against the recipe it should have followed.

- Logic two types share moves into a shared base or an injected service, never into a copy or a static helper.
- An external system has one gateway that knows nothing of what it carries.

### 5. Naming

- Every type takes a suffix from the code glossary, with that suffix's folder and registration. A new kind of type is added to the glossary in the same PR.
- Domain words come from `GLOSSARY.md` only. A new domain word goes into the glossary in the same PR.
- No `Helper`, `Manager`, `Utils` or `Misc` names: they say nothing about what the type does.
{{NAMING_RULES}}

### 6. Configuration

- No environment value in code. Every name and tuning value is written once, where the environment is defined, and reaches the app as configuration.
- A setting with no value stops the app at start-up instead of falling back silently.
{{CONFIG_RULES}}

### 7. Errors

- A failure the caller must see is one error type carrying a code. A new condition is a new code, not a new error class, and never a `null`, a `false` or a magic status from deep inside.
- Catch only a specific, expected condition, and name it. The only broad catches are the documented boundaries.

### 8. State and concurrency

- Every write is safe to repeat.
- Concurrency is the database's job (transactions, locks, unique keys), never in-memory flags.
- No loop that awaits one I/O call per item when a batch or a bounded parallel call will do.

### 9. Performance and resource use (strict)

Hard rules, checked in every `/code-review`. The **reference environment** is {{REFERENCE_ENVIRONMENT}}: what is slow or leaks there is a defect, whatever a fast machine shows.

- **No dead or repeated code.** A change deletes what it makes unused. The same logic written twice is extracted once.
- **No redundant calls.** One request per thing shown, asking only for what is read. A write returns what the caller shows next. On the server, each entity is read once per request; no query per row.
- **No leaks.** Everything started is stopped: listeners, timers, subscriptions, in-flight requests, disposables.
- **No needless work in the hot path.** Nothing slow runs during render or per request when it can run once.
- **Never trap the user.** Back, close and cancel work in every state, loading and error included. No wait without a timeout.

## Code

{{CODE_RULES}}
{{LANGUAGE_SECTIONS}}

## Tests

- Every behaviour a change adds has a test that fails without it.
- Fakes only at the external seams; storage is tested against the real thing or its official emulator.
- **A test helper that needs a new production member is a design smell.**
- Local, test and production run the same code. What a local stack fakes is configured from outside, never an `if (local)` branch.
{{TEST_RULES}}

## Security and endpoints

`/security-review` checks these before the PR (step 6 of `docs/agents/workflow.md`).

- **Every endpoint states its own access rule.** An anonymous endpoint needs an ADR first.
- **No cross-tenant reads.** Scope comes from the caller's identity, never from a request field. Another tenant's id gets 404, not 403. Never build a query, path or filter by concatenating request text.
- **Stateless and idempotent.** No per-instance memory; a repeated call is safe.
- **Bounded.** Maximum body size, lengths and counts on every input; every list is paged.
- **Rate limited per caller.**
- **Cancellable.** Every I/O call takes a cancellation token or timeout.
- **Abuse cases are walked, not just the happy path.** A change that touches sign-in, keys or a tenant's data lists who holds what and what each may get (a stolen session, a shared device, a deleted account, the logs, URLs and backups). Each row has a test or a recorded accepted cost.

## Changes that need more than code

A change to the API, infrastructure or data layout updates, in the same PR: `README.md`, the decision log, the ADR it touches, `GLOSSARY.md` for any new or renamed domain word, and any README or skill that describes it.
{{LLM_SECTION}}
