# DevOps

Everything that exists in the cloud is written down in the repo, every value is written once, and nothing ships that the pipeline did not build, test and check.

## Infrastructure as code

```text
infra/
  main.bicep                       the whole environment, one file
  params/{app}.<env>.bicepparam    every name and tuning value for one environment
  bootstrap.sh                     once per environment, by an Owner: identity, key vault, roles, providers
  preflight.sh                     before every release: roles, secrets and providers present, with the fix printed
  migrate-sql.sh                   applies numbered SQL scripts as the deploy identity
  topology.json                    the broker's exchanges, queues and bindings
```

- **One template, one parameter file per environment.** The template passes each value to the apps as an environment variable. Apps read nothing environment-specific from code or `appsettings.json`.
- **Bootstrap is separate from deploy.** Role assignments and provider registrations need Owner rights; the deploy identity has Contributor only. `bootstrap.sh` is safe to re-run and creates a secret only when it is missing.
- **Preflight fails with the fix.** A missing role, provider or placeholder secret stops the release with the exact command that fixes it.
- **Scale to zero.** Container apps run 0 to 1 replicas; the worker has no ingress and is woken by one scale rule per subscriber queue. Databases use free or serverless tiers that pause when idle. A cold wake is retried within a bounded budget.
- **What-if before create.** Every change to the template is previewed (`az deployment group what-if`) in CI before it deploys.

## Identity and secrets

- One user-assigned managed identity per environment, attached to both apps. Data-plane access by role (blob, document DB, key vault, telemetry), not by key: local auth is off wherever the service allows it.
- Secrets live in the key vault and reach apps as secret references. A secret only a third party can issue is created as a placeholder by bootstrap and pasted once at a hidden prompt, never into a file, a shell history or a CI secret.
- CI signs in to Azure with OpenID Connect federation: no stored cloud credentials.

## CI/CD

```mermaid
flowchart LR
    PR["push / pull request"] --> BT["Build and test<br/>warnings are errors · guardrails · unit and in-process tests"]
    PR --> E2E["E2E on Docker<br/>the whole stack, real emulators"]
    PR --> IC["Infra check<br/>Bicep lint · what-if"]
    BT & E2E --> IMG["Build image<br/>push only from main"]
    IMG & IC --> DEP["Deploy (main only, protected environment)"]
    DEP --> P1["preflight"] --> P2["apply broker topology"] --> P3["migrate DB"] --> P4["deploy template with new images"] --> P5["smoke"]
```

- Pull requests run the same build, tests and checks as `main`; only `main` deploys, behind an environment that needs approval.
- One release at a time (`concurrency` without cancel), so two deploys never interleave.
- The database is migrated before the new images go live, so new code never meets an old schema.
- **Guardrails step:** script file modes, no test code under production folders, no new comments, any repo-specific checks a retro added.
- The mobile app has its own workflow: typecheck, lint, format, tests, `expo-doctor`, and a release build behind a manual, approved run.
- After a branch merges, its workflow runs and deployment records are cleaned up, so Actions shows only what matters.

## Telemetry

- OpenTelemetry in both apps, exported to one workspace-based Application Insights with no ingestion key (the identity signs in).
- The trace parent is stored with each recorded action and carried on the message, so one user request is one trace across the API, the broker and the worker. A resend is its own trace, linked to the original.
- Cloud role names come from `OTEL_SERVICE_NAME`, set by the template. Retention and a daily ingestion cap are parameters, so a noisy bug cannot run up a bill.
- Telemetry is off when the connection string is absent, so the local stack needs no setting.

## The local stack

- `deploy/local/docker-compose.yml` runs the API, the worker, the broker and the official emulators (blob storage, the document DB, SQL, the identity provider) over HTTPS with a local certificate.
- Local and cloud run the same code: anything the stack fakes is configured from outside. There is no `if (local)` branch in `Program.cs`.
- A setup script creates the certificate and seeds test data; a verify script brings everything up from a clean slate and takes it all down afterwards, including caches and images, so a stale container never shows old code.

## Git hooks

A pre-commit hook runs only what the commit touches: for .NET, build with warnings as errors, `dotnet format --verify-no-changes` and the unit tests (in random order, with the seed printed); for the app, typecheck, lint, format and Jest; for everything, the no-new-comments check. CI runs the same and more, so a failure shows on the laptop first.
