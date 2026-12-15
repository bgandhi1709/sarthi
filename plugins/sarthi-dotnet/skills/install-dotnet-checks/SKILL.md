---
name: install-dotnet-checks
description: "Install the Sarthi .NET checks into a repo: architecture tests that hold the layered reference architecture in place (layers, naming, one type per file, authorization, tenant filter, JSON, options without defaults) and a .NET pre-commit step. Use after onboarding adopted any part of the backend reference architecture, or when a retro turns a .NET rule into a check."
disable-model-invocation: true
---

# Install the .NET checks

The templates live in `../../templates/` from this skill's base directory. Each test guards one rule of the backend reference architecture; install only the tests for rules this repo adopted, as recorded in `CODING_STANDARDS.md`.

| Template | Guards | Needs |
|---|---|---|
| `AppAssemblies.cs` | Loads the four layer assemblies by name, finds the repo root | Always, with any test below |
| `LayerTests.cs` | Layer references, internal entities, SQL types in the repository only, each client held by its owner, options with a section name and no defaults | The four-layer split |
| `NamingTests.cs` | Banned suffixes, `I` prefixes, services, repositories, stores, validators, versioned controllers, API models' namespace, one type per file | The suffix glossary |
| `AuthorizationTests.cs` | Every controller declares `[Authorize]` itself; none is anonymous | ASP.NET controllers |
| `TenantFilterTests.cs` | Every query on tenant data goes through `Implicit(...)` | A tenant filter in the repository |
| `JsonTests.cs` | Only `JsonService` calls the serializer | An `IJsonService` |
| `scripts/pre-commit.d/dotnet.sh` | Build with warnings as errors, `dotnet format`, unit tests in random order | Always |

## Steps

1. **Map the repo.** Find the solution file and the projects for Core, Repository, Base and Api (they may have other names: map each to its layer). Find or create the API test project. Done when you can fill `{App}` (the assembly-name prefix) and `{Solution}` (the solution file name), or know which layer names differ.

2. **Choose.** Show the human the table above with a recommendation per row, based on `CODING_STANDARDS.md` and the code. Done when each row is in or out.

3. **Copy and rename.** Copy the chosen tests into `<test project>/Architecture/`, replacing `{App}` and `{Solution}`. Where a layer's assembly or namespace differs from `{App}.<Layer>`, edit `AppAssemblies.cs` and the namespace strings to match. Add `ClientOwners` rows for each SDK client the repo uses (its owner class, or `*Suffix`). The test project needs `<FrameworkReference Include="Microsoft.AspNetCore.App" />`, xUnit v3, `<Using Include="Xunit" />`, and project references to the Api and Repository projects. Copy `dotnet.sh` into `scripts/pre-commit.d/`, keep it executable, and run `scripts/pre-commit.sh` from the repo's hook. Done when the solution builds.

4. **Run.** Run the tests (`dotnet test`, or `dotnet run --project <test project>` for an xUnit v3 project on the Microsoft Testing Platform). Done when they run.

5. **Triage failures.** A failing test on existing code is a finding, not a reason to weaken the test. For each, ask the human: fix the code now, or list the offender in the test's exception list (`OutsideAnyTenant`, a banned-suffix exemption) with an issue to remove it. Never delete a rule to make the suite pass. Done when the suite is green and every exemption has an issue.

6. **Record.** Add one line to `CODING_STANDARDS.md` naming the architecture tests as the enforcement of the rules they guard, and add the tests to `docs/architecture/code-glossary.md` beside each kind they check, marked *(tested)*.
