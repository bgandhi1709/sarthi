---
name: bootstrap-azure
description: "Put a .NET app on Azure the Sarthi way: Bicep for the whole environment, a bootstrap wizard the human runs once (identities, the GitHub sign-in trust, roles, a budget alert), a preflight check, and a GitHub Actions workflow that builds, deploys from main and smoke-tests. Container Apps that scale to zero and Azure SQL on its free offer; managed identities and RBAC, no keys or passwords. Use in the story that first deploys the app, or when the human asks to deploy to Azure."
---

# Bootstrap Azure

Sarthi writes the infrastructure; the human creates it. Never run `az` commands that create, change or delete anything yourself: the human runs `infra/bootstrap.sh`, and CI deploys. Talk in the tone `CLAUDE.md` records under "Who you are working with".

The templates live in `../../templates/` from this skill's base directory. Copy them with `cp` and fill only their named placeholders: `{{app}}` (short lowercase name), `{{env}}` (`dev`, `uat` or `prod`), `{{LOCATION}}`, `{{OWNER}}`, `{{REPO}}`, `{{BUDGET}}` (monthly, in the billing currency), `{{Solution}}`, `{{TEST_COMMAND}}`, `{{DOCKERFILE}}`, `{{DATA_PROJECT}}` (the project with the EF Core migrations), `{{API_PROJECT}}`. GitHub's own `${{ ... }}` expressions stay as they are.

## The shape

| Part | What | Principle |
|---|---|---|
| `infra/main.bicep` | Log Analytics (daily cap), Application Insights (local auth off), Azure SQL (Entra-only, free offer, auto-pause), a Container Apps environment and the app (0 to 1 replicas, HTTPS only, readiness probe on `/health`) | One template for the whole environment; it reads the app identity, never creates identities or roles |
| `infra/params/{app}.{env}.bicepparam` | Every name and tuning value for one environment; the image comes from CI | One parameter file per environment; nothing environment-specific in code |
| `infra/bootstrap.sh` | A wizard, once per environment, by an Owner: registers providers, creates the resource group, the app and deploy identities, the GitHub trust (OpenID Connect, bound to the environment), the roles, the budget alert, and the GitHub variables | Bootstrap is separate from deploy: roles need Owner, the deploy identity has Contributor on the resource group only |
| `infra/budget.bicep` | Alerts at 50% of the budget and when the month is forecast to go over | The email is asked at a prompt and stays in Azure, never in the repo |
| `infra/migrate-sql.sh` | In CI, as the deploy identity: opens the firewall to the runner for the run only, waits for a paused database to wake, applies the EF Core migration bundle, and grants the app identity read and write | The schema changes before the new image goes live; a database that does not exist yet is skipped, and the release runs it again after the template |
| `infra/preflight.sh` | Before every deploy: the resource group, the identity and its role exist, no placeholder is left; each failure prints its fix | Preflight fails with the fix |
| `.github/workflows/deploy.yml` | Pull requests build, test and lint the Bicep; `main` builds the image to GHCR, signs in with OpenID Connect, runs preflight and what-if, deploys, and smoke-tests `/health` with a bounded retry for the cold start | Only `main` deploys, one release at a time, behind a GitHub environment |

## Rules the infrastructure keeps

When you add to or change these files, keep every rule. If a story needs to break one, stop and ask the human to record the decision first.

- **Identities, not keys.** Every service is reached with a managed identity and a role. Local auth is off wherever the service allows it (Application Insights, and SQL is Entra-only). No password, SQL login, connection-string key or storage key exists.
- **Least privilege, two identities.** The deploy identity has Contributor on its resource group only, and is the database's Entra admin so it can migrate. The app identity has read and write on the data (`db_datareader`, `db_datawriter`) and `Monitoring Metrics Publisher`, nothing more.
- **Roles are bootstrap's job.** The template creates no identities and no role assignments; it reads the identities with `existing`. A new role goes into `bootstrap.sh`, and its check into `preflight.sh`.
- **No stored cloud credentials.** CI signs in with OpenID Connect, trusted only for the GitHub environment. The values GitHub keeps are ids, as variables.
- **Secrets in a vault.** When a third party issues a secret, add a Key Vault with RBAC, give the app identity `Key Vault Secrets User`, create the secret as a placeholder in bootstrap and have the human paste it at a hidden prompt, and pass it to the app as a Key Vault secret reference. Never in a file, a parameter, a CI secret or the shell history.
- **One template, one parameter file per environment.** Every name and tuning value lives in the parameter file; the app reads its settings from environment variables the template sets.
- **Cost stays near zero.** Scale to zero, the SQL free offer with auto-pause, a daily log cap, and a budget alert. A paid tier is a recorded decision.
- **What-if before create.** CI previews every change before it applies it; only `main` deploys.
- **Encrypted in transit.** HTTPS only, TLS 1.2 or later, encrypted SQL connections.

## Steps

1. **Check the fit.** This shape needs a .NET API in a container, SQL Server as the database, and GitHub. Read the repo's ADRs: if they chose another host or database, say so in one plain sentence and ask whether to record a new decision before going on. Done when the shape fits the recorded decisions.

2. **Make the app ready.** The app must: listen on port 8080 (the .NET container default); answer `GET /health` with 200 without touching the database; read its connection string from `ConnectionStrings__Default` (the template's uses `Authentication=Active Directory Managed Identity`); keep its EF Core migrations in `{{DATA_PROJECT}}` with `dotnet-ef` in the local tool manifest, and never migrate at start, because the app identity cannot change the schema; send telemetry with `UseAzureMonitor` and a `ManagedIdentityCredential` built from `AZURE_CLIENT_ID`, and send nothing when `APPLICATIONINSIGHTS_CONNECTION_STRING` is absent, so the local stack needs no setting; and have a Dockerfile. Done when `docker build` succeeds and the container answers `/health` locally.

3. **Copy and fill** `infra/main.bicep`, `infra/budget.bicep`, `infra/bootstrap.sh`, `infra/preflight.sh`, `infra/migrate-sql.sh`, `.github/workflows/deploy.yml`, and `infra/params/app.env.bicepparam` as `infra/params/{app}.{env}.bicepparam`. Keep the scripts executable. Done when no named placeholder is left.

4. **Validate offline.** Nothing here touches Azure:
   - `az bicep lint --file infra/main.bicep` and `infra/budget.bicep`;
   - `az bicep build-params --file infra/params/{app}.{env}.bicepparam --stdout`;
   - `bash -n` on the three scripts, and `shellcheck` if it is installed;
   - `infra/bootstrap.sh --dry-run`, which prints every command it would run and changes nothing.

   Repair, never regenerate: fix the smallest thing, rerun that check, at most two cycles, then show the human. Done when every check passes.

5. **Tell the human what it creates and costs.** In plain words: the list from the dry run, and that a pilot should cost about nothing: Container Apps scale to zero within the monthly free grant, Azure SQL's free offer pauses the database when its monthly free amount is used, logs are capped at 0.1 GB a day, identities and the budget alert are free. Add: "Prices change; the wizard links Azure's pricing page." If the repo is private, add that GHCR packages of a private repo are private, so the app cannot pull its image until the package is made public or a registry credential is added: ask which.

6. **Hand over.** Put the human's steps in the story's **For you:** list, then say them: "Run `infra/bootstrap.sh --dry-run` to see every step, then `infra/bootstrap.sh` to do it. Then merge this pull request: the deploy runs from `main` and prints the app's address." Never run `bootstrap.sh` without `--dry-run` yourself.
