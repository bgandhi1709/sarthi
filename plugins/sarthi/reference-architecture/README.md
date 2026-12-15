# The Sarthi reference architecture

A complete, proven shape for a product built by a small team with an AI agent: a layered .NET API, a queued worker, a TypeScript web app (React with Vite by default), infrastructure as code, and a test suite that guards the architecture itself. It was extracted from a production app built by one engineer with Claude Code, and every rule here earned its place by catching a real mistake.

It is an **offer, not a mandate**. `/sarthi:onboarding` proposes it as the default when a repo has no settled shape of its own, or part by part when it has. Code that is already consistent wins. The stack packs (`sarthi-dotnet`, `sarthi-typescript`) carry the skills that build and review code in this shape.

| Read | For |
|---|---|
| [Philosophy](philosophy.md) | The principles every other page follows |
| [Backend](backend.md) | The layered API, the worker, the suffix glossary and the recipes |
| [Frontend](frontend.md) | The mobile app: structure, styling, API boundary, device storage, Storybook |
| [DevOps](devops.md) | Infrastructure as code, environments, CI/CD, secrets, telemetry, the local stack |
| [Testing](testing.md) | What is tested where, architecture tests, verification on real devices |

## The system

```mermaid
flowchart LR
    subgraph Device
        App["Web app<br/>React · Vite · TypeScript"]
    end
    IdP["Identity provider<br/>(OAuth sign-in)"]
    subgraph Cloud["Cloud (one resource group per environment)"]
        API["API<br/>ASP.NET · .NET"]
        Broker["Message broker<br/>(RabbitMQ-compatible)"]
        Worker["Worker<br/>Functions, one per subscriber"]
        SQL[("Relational DB<br/>tenant data")]
        Docs[("Document DB<br/>shared read-mostly content")]
        Blob[("Blob storage<br/>files")]
        KV["Key vault<br/>secrets"]
        Tel["Telemetry<br/>one trace end to end"]
    end
    App -- "ID token" --> IdP
    App -- "HTTPS + token" --> API
    API --> SQL & Docs & Blob
    API -- "record, then publish action" --> Broker
    Broker -- "one queue per subscriber" --> Worker
    Worker --> SQL & Blob
    API & Worker -. managed identity .-> KV
    API & Worker -. OpenTelemetry .-> Tel
```

| Area | Choice | Why |
|---|---|---|
| App | A TypeScript web app: React with Vite by default; Vue, or Expo for a phone app, as variants | Most products start on the web; TypeScript end to end, and an agent writes it well |
| Sign-in | A hosted identity provider (OAuth), or the framework's own identity with hashed passwords | Never store or compare passwords by hand |
| API | ASP.NET on .NET, in containers on Azure Container Apps that scale to zero | Strong typing end to end; costs nothing idle; the same container runs locally and in the cloud |
| Background work | A broker plus one serverless function per subscriber | Slow or must-finish work outlives the request |
| Storage | Each kind of data where it fits: relational for tenant data, a document DB for shared content, blobs for files | No store is forced to do another's job |
| Database default | SQL Server: in Docker locally, Azure SQL Database on its free offer in Azure | It fits relational data, EF Core and .NET best, and a pilot stays within the free offer |
| Infrastructure | Bicep, deployed by GitHub Actions | One file per environment holds every value |
| Telemetry | OpenTelemetry into one Application Insights | One trace from the tap to the worker |

## How it is used

1. **Onboarding** reads this folder as a reference project: for each part (layers, naming, errors, storage, styling, tests) it asks whether to adopt it, with a recommendation based on the repo's current code.
2. **The stack packs** turn the adopted parts into `CODING_STANDARDS.md` rules, `docs/architecture/` recipes and architecture tests.
3. **Bootstrap** (v3) will create a new repo in exactly this shape on Azure, with a sample resource end to end.
