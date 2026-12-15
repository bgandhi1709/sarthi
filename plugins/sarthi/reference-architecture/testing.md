# Testing

Tests prove the code does what the tests say; verification proves the product does what the user needs. This architecture needs both, plus a third kind: tests that guard the architecture itself.

## Where tests live

```text
tests/{app}-api/
  {App}.Api.Tests                    unit and in-process API tests, plus Architecture/
  {App}.Functions.Tests              each function run for real over the storage emulator
  {App}.Api.Test.Integration         end-to-end tests against the Docker stack
  {App}.Api.Test.Integration.Host    the Docker host and its stand-ins
client/<app>/src/**/__tests__        app tests beside the code they test
```

`apps/` and `libs/` hold production code only; test folders mirror the production folders. Internals are reached with `InternalsVisibleTo`.

## Backend

- **In-process API tests** run the real API through `WebApplicationFactory` with `ConfigureTestServices`, which applies after the API's own registrations, so the production image never contains a stand-in.
- **Real storage.** Storage behaviour is tested against the official emulators (Azurite for blobs, the SQL and document-DB containers), never a fake. Fakes are allowed only at the external seams, such as the publishing gateway, where tests assert the messages that were published.
- **Every override is tested**: each service override, repository override and function.
- **Wire names are pinned**: every action type's wire name and every problem code has a test that fails when it changes, because clients and stored messages depend on them.
- **Random order.** Tests run in a random order with the seed printed, so an order-dependent failure replays exactly.
- **A test helper that needs a new production member is a design smell**: write the rows or call the internals from the helper instead.

## Architecture tests

The mechanical half of the coding standards, as tests. They must pass unchanged; a change that needs one edited is a divergence and needs an ADR first.

| Guards | Example test |
|---|---|
| Layer references | each layer references only the layers below it |
| Visibility | entities are internal to the repository |
| Ownership | each SDK client is held only by its owner; SQL types stay in the repository; the serializer is called only by the JSON service |
| Tenant safety | every query on tenant data goes through the tenant filter |
| Security | every controller declares `[Authorize]` or `[AllowAnonymous]` itself; no controller is anonymous without an ADR |
| Naming | interfaces start with `I`; services end in `Service` and have an interface; repositories are named after their model and entity; validators after their model; no banned suffixes |
| Layout | one type per file, named after it, namespace matching the folder; API models only in the models namespace |
| Configuration | every options class has a section name and no defaults |
| Messaging | every action type has one function and one payload named after it; every queue is bound by its wire name; unroutable keys end in the parking queue; retry delay times limit stays under the done-marker expiry |
| Crypto | primitives used only by the crypto service and the code generator |

## App

- Testing Library (React, Vue or React Native) drives pages with the API and the sign-in session faked; tests assert what the user sees (text, disabled buttons, navigation), not component internals.
- Every device-storage rule has a test: missing, corrupt, old version, cleared.
- Structural tests read the source: every component has stories or a listed reason; no class string spells out an existing composite.
- Pure helpers live in their own modules so tests can mock the API client as a whole.

## Verification

After the tests pass, the change is run for real, on the reference device or a deployed environment, from a clean slate.

1. Write every scenario run, one row each: where it ran, how it was checked (screen text, screenshot, logs), and Pass, Fail or Not run.
2. Map **each acceptance criterion** to the scenarios that prove it, or mark it for the human to check.
3. **Review the tests written first against what the run showed.** For each assumption a test or fake made (an error code, a timing, a response shape), say whether the real run confirmed or contradicted it; fix a wrong test and add the missing one in the same PR.
4. A criterion with no scenario, or a Fail, is stated plainly and blocks the PR.

The report goes in the PR body. Never claim something works on a device it was not run on.

## Review

`/code-review` runs three reviewers in parallel against the branch diff: **Standards** (the documented rules plus a fixed baseline of code smells), **Spec** (what the issue asked, what is missing, what was not asked for) and **Performance** (redundant calls, leaks, needless re-renders, ways to trap the user, judged on the reference environment). They report separately, so one axis never masks another.
