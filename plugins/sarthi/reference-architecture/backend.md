# Backend

A layered ASP.NET API and a worker app, in four libraries with one job each. `{App}` stands for the product's name and `{Noun}` for a resource; a **tenant** is whatever owns data in the product (a household, a company, a workspace).

## Projects and layers

```mermaid
flowchart TB
    Api["{App}.Api<br/>controllers, API models, auth, problem mapping"]
    Functions["{App}.Functions<br/>one function per subscriber"]
    Base["{App}.Base<br/>services, validators, normalizers, interactors"]
    Repository["{App}.Repository<br/>entities, DbContext, unit of work, repositories, stores"]
    Core["{App}.Core<br/>service models, every contract, generic bases,<br/>exceptions, options, enums, action types"]
    Api --> Base
    Functions --> Base
    Base --> Repository
    Repository --> Core
    Base -. "contracts only" .-> Core
```

| Project | Owns | Never contains |
|---|---|---|
| `apps/{app}-api/{App}.Api` | Controllers, API models, the API ↔ service mapping profile, the identity resolver, the exception handler, rate limits, `Program.cs` | Business rules, storage, SDK clients |
| `apps/{app}-api/{App}.Functions` | One function per subscriber, on a shared base | HTTP, business rules a service owns |
| `libs/{App}.Base` | Services, validators, normalizers, interactors | SDK types, keys, HTTP types |
| `libs/{App}.Core` | Service models, every interface, `ServiceBase<T>`, the one exception, options, enums, action types, the publisher, generic gateways | Storage implementations, entities, anything app-specific |
| `libs/{App}.Repository` | Internal entities, the `DbContext`, `UnitOfWork<TEntity>`, the tenant filter, `BaseRepository<TModel, TEntity>`, repositories, stores | Business rules, HTTP, orchestration |
| `tests/{app}-api/` | Every test project and every local stand-in | Production code |

**Dependency direction.** `Api → Base → Repository → Core`, and `Functions → Base`. Core references nothing of ours. An interface lives in Core; its implementation lives in the layer that owns the concern. The API and the worker never reference each other.

**One model per layer, never crossing.**
- *API models* are what the client sees. They never leave the API project; what a client may see is decided there alone.
- *Service models* are what services and repositories exchange: plain values, no storage detail (no key column, row version or ciphertext). A model that belongs to a tenant implements `ITenantModel`.
- *Entities* are `internal` to the repository project and never returned from it.
- Mapping is one library (Mapster), through one profile per boundary. Never hand-written `ToX`/`FromX` methods.

## The request path

```text
HTTP ─▶ Controller ─▶ (Interactor) ─▶ Service ─▶ Repository / Store ─▶ Filter, UnitOfWork ─▶ DbContext ─▶ SQL / Blob
          │ maps API model ⇄ service model    │ records Action ─▶ Publisher ─▶ broker exchange
          ▼                                   ▼
   ProblemExceptionHandler             Validator, Normalizer
                                                        queue ─▶ {Verb}{Noun}Function ─▶ Repository / Store
```

| Kind | Does | Never |
|---|---|---|
| **Controller** | Binds an API model, maps it, calls one service method, returns the status code | `try`/`catch`, business checks, a tenant id from the request |
| **Service** | Business rules, validation, normalization, the order of storage calls and event recording | SDK or ORM types, SQL, HTTP types |
| **Repository / store** | Storage only: keys, transactions, row locks, mapping; the one business rule allowed is one that needs storage atomicity (a limit enforced under a lock) | Orchestration |
| **Function** | Finishes one action type with steps that are safe to repeat | HTTP, touching the ledger itself |

**Tenant scope** comes only from the identity resolver, through `ServiceBase`, and overwrites a model's tenant id on every write. Every query on tenant data starts from the implicit tenant filter. A caller who sends another tenant's id gets 404, not 403.

## The suffix glossary

Every class takes a suffix. The suffix is a contract: meaning, folder, base, registration. Architecture tests enforce the ones marked *(tested)*.

**API layer**
- **`{Nouns}Controller`** *(tested: versioned, ends in Controller)*: the HTTP surface of one resource, on `ResourceControllerBase<TModel, TServiceModel>`. A singular name for a resource the caller has one of. Declares `[Authorize]` itself.
- **Model** *(tested: only in `{App}.Api.Models`)*: `{Noun}Model` out; `{Noun}AddModel`, `{Noun}UpdateModel`, `{Noun}SaveModel` in; `{Noun}{Verb}Request` for a command that is not a resource. Shape rules only (`[Required]`, `[StringLength]`).
- **`ApiProfile`**: the one mapping register for API ⇄ service models.
- **`HttpIdentityResolver`**: the caller from the token, behind Core's `IIdentityResolver`.
- **`ProblemExceptionHandler`**: the one place the app's exception becomes a problem response. A new error code adds one line here.

**Worker**
- **`{Verb}{Noun}Function`** *(tested: one per action type, named after it)*: one subscriber on its own queue, on `ActionFunction<{Verb}{Noun}Payload>`. The base decodes the message, skips one already done, records the done marker, and returns a message that has used its retries to be parked. The broker, not code, decides which function gets a message: no dispatcher.

**Service layer**
- **`I{Noun}Service` / `{Noun}Service`** *(tested: own interface)*: business operations on one service model inside the caller's tenant, on `ServiceBase<{Noun}, I{Noun}Repository>`. Override only what differs. A model with no rule beyond tenant scoping has **no** service class: the open generic `IServiceBase<T>` serves it.
- **`{UseCase}Interactor`**: one use case over several services in a fixed order, when one service would otherwise depend on its peers. Depends on services, never repositories. Added only when needed, never by default.
- **`{Noun}Validator : IValidator<{Noun}>`** *(tested: named after its model)*: checks one model and throws the app's exception on the first failure.
- **`{Noun}TextNormalizer`**: puts input into its stored form (trim, collapse whitespace, empty to null) before validation.

**Core**
- **Service model** (`{Noun}`), **contracts** (`I{Noun}Repository`, `I{Noun}Store`), **bases** (`ServiceBase<T>`, `IServiceBase<T>`, `IRepositoryBase<T>`).
- **`{Noun}Calculator`**: pure computation shared by services, behind an interface. How shared logic stays out of static helpers.
- **`{Noun}Generator`**: the one source of random values (codes, nonces), behind an interface so tests can fix them.
- **`IJsonService`** *(tested: the only caller of the serializer)*: JSON is data. Read it into the class with its shape, change the object, write it back; never walk a JSON node tree.
- **Layout** *(tested: the only code naming storage paths)*: fixed path and schema names, loaded from an embedded file. A contract with stored data, so not a setting.
- **`IActionLedger`** and **action types**: `ActionType` enum with kebab-case wire names *(tested: pinned)*, `{Verb}{Noun}Payload` per type, `ActionMessage` envelope carrying the trace parent, `IActionPublisher` (record, then send).
- **Generic gateway** (`I{Resource}Service` or `I{Resource}Client`) *(tested: each SDK client has one owner)*: the one gateway to an external resource, knowing nothing of what it carries.
- **`{App}Exception`** with **`{App}ErrorCode`**: the one exception for a failure the caller must see. A new condition is a new code, never a new exception class.
- **`{Section}Options`** *(tested: section name, no defaults)*: one validated configuration section, `ValidateOnStart()` in the host.
- **`{Layer}Module.Add{App}{Layer}()`**: the one DI registration per project, using `TryAdd*` so a host or test can replace a service.
- **Enums** (`{Noun}Type`, `{Noun}Status`, `{Noun}Code`), all in `{App}.Core.Constants`. Never a static class of string constants.

**Repository layer**
- **`{Noun}Repository`** *(tested: named after its model and entity)*: on `BaseRepository<{Noun}, {Noun}Entity>`, supplying only a not-found code and an id match unless a storage rule differs.
- **`{Noun}Entity`** *(tested: internal)*: one table's row shape.
- **`{App}Context`** *(tested: held only by the unit of work)*: the EF Core `DbContext`.
- **`UnitOfWork<TEntity>`**: the only class that sends SQL: untracked queries, adds, set-based updates and deletes, `TryAddAsync` (false on a duplicate key), transactions, row locks.
- **`BaseDataFilter<TEntity>`** *(tested: every tenant query goes through it)*: the implicit tenant filter; the tenant id is passed in, never read from the request, because workers have no caller.
- **`{Noun}Store`** *(tested: the only blob client holders)*: the blob counterpart of a repository.
- **`{Kind}Document`**: the stored shape of a document-DB item, read by id and partition, never by query.

**Kinds this architecture does not use**, by decision: `*Helper`, `*Utils`, `*Manager`, `*Dto`, `*View`, `*Record` (say nothing, or duplicate a layer's model); `*Middleware` (the framework's built-ins plus the exception handler); `*Job` with a scheduler (an event and a function instead; no timers). A new conventional kind (`*Factory`, `*Converter`) is introduced behind an interface, in the layer that owns the concern, and added to the glossary in the same PR.

## Events: record, then publish

Slow or must-finish work never runs in the request.

```mermaid
sequenceDiagram
    participant C as Controller
    participant S as Service
    participant L as Ledger (SQL)
    participant B as Broker
    participant F as {Verb}{Noun}Function
    C->>S: DeleteAsync(id)
    S->>L: record action (the commit point)
    S-->>C: 202 Accepted
    S->>B: publish under its wire name (logged, never throws)
    B->>F: deliver to each subscriber's own queue
    F->>F: skip if already done; do idempotent steps
    F->>L: record done marker
    Note over L,B: an unconfirmed or unfinished action is resent at start-up;<br/>a message past its retry limit is parked and alarms
```

- Each subscriber has its own queue bound to the exchange by the action's wire name, with its own delay queue for retries and a parking queue at the limit. The topology is one JSON file, applied by the release and checked by tests.
- The ledger row is written before the publish, so a crash between the two loses nothing: the API resends rows the broker never confirmed.
- The trace parent travels on the message, so one request is one trace through the worker.

## Recipes

Every kind of change has ordered steps, ending in a **Done** list.

| Change | Recipe |
|---|---|
| A new verb on an existing resource | Service method (or override), validator rule, repository method if storage differs, input model, controller action |
| A new resource with its own id | Service model, entity, repository (always), service only if it has rules, API models, controller, registrations, tests |
| Slow, must-finish or long-lived work | Action type and wire name, payload, queue in the topology, function, publisher call in the service |
| A use case over several services | Interactor, called by its controller |
| A new input rule | Validator, with a test per rule |
| A new setting | Options property with no default, value in each environment's parameter file, passed by the template |
| A new external system | One generic gateway in Core, its implementation, a stand-in configured from outside for tests |

**Reuse or create.** A plain resource reuses `IServiceBase<T>`; a service method reuses a base operation by overriding it; an error reuses an existing code only when it fits exactly; a service never injects another model's repository (it uses that model's service, or it is time for an interactor).

## Rules that keep it honest

- **Configuration.** No environment value in code or `appsettings.json`. Every name and tuning value is written once in the environment's parameter file (secrets in the key vault) and reaches the app as an environment variable. Storage formats, wire contracts and product limits are never configurable: they are enums or the layout, and changing one is a code change with tests or a migration.
- **Errors.** Catch only a named, expected condition (`when (IsLostRace(ex))`). The only broad catches are the documented boundaries: the publisher's send, the resender, the worker trigger.
- **Concurrency.** Transactions, row locks and unique keys. No `volatile bool` check-then-set; use idempotence, `Lazy<T>` or a semaphore. No `foreach` that awaits one I/O call per item: batch it, `Task.WhenAll` a small fixed set, or `Parallel.ForEachAsync` with a fixed degree.
- **Security.** Every controller declares `[Authorize]` itself (no fallback policy, so a forgotten attribute fails a test). Inputs bounded, lists paged, rate limits keyed by a hash of the caller. Every I/O call takes the cancellation token. Abuse cases are walked for anything touching sign-in, keys or tenant data.
- **Logging.** One source-generated `[LoggerMessage]` class per project, event ids unique across the solution, ids and counts only, never user text.
- **Outbound calls.** One attempt for writes; retries only for idempotent reads or explicit transient codes, bounded, with backoff. Calls to a paid AI API carry a budget check, the cheapest adequate model and prompt caching on a stable prefix.
