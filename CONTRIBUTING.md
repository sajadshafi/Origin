# Contributing to Origin

Thanks for your interest in contributing. This document explains the conventions this
repository follows so contributions stay consistent with the rest of the codebase.

## Architecture principles (please read first)

Origin follows **Clean Vertical Slice Architecture** - see
[`docs/Architecture.md`](docs/Architecture.md) and [`CLAUDE.md`](CLAUDE.md) for the full
rationale. Before opening a PR that touches structure, please make sure you're not
reintroducing something the architecture deliberately avoids:

- No Repository/Unit-of-Work abstraction over `DbContext`.
- No mediator/dispatcher library (MediatR or otherwise) and no generic
  `IPipelineBehavior<,>`/decorator layer.
- No generic base handler or base endpoint.
- No business logic in `Origin.SharedKernel`.
- No ASP.NET Core or EF Core types in `Origin.Domain`.
- Every handler returns `Result`/`Result<T>`, never `bool`, `null`, or a raw HTTP type.

If you think one of these rules should change, open an issue to discuss it before writing
the code - these are intentional constraints, not oversights.

## Coding conventions

- Follow the file-per-concern naming already used throughout `Features/`:
  `{Operation}.Endpoint.cs`, `{Operation}.Handler.cs`, `{Operation}.Request.cs`,
  `{Operation}.Response.cs`, `{Operation}.Validator.cs`.
- Domain entities own their invariants via factory methods (`Todo.Create(...)`) and
  behavior methods (`todo.Rename(...)`), returning `Result`, not throwing, for expected
  failures. Reserve exceptions for genuine programmer errors (see
  `Origin.SharedKernel.Guards`).
- Keep validation inside the handler via an injected `IValidator<TRequest>` - there is no
  separate validation pipeline.
- Match the existing presentation style within a feature: don't mix a Minimal API
  `IEndpoint` and an MVC controller action in the same feature.
- Run `dotnet format` before committing C# changes.
- New `Features/{Feature}/{Operation}/` folders need no manual DI registration - the
  reflection-based scan in `Origin.API.DependencyInjection.OriginServiceCollectionExtensions`
  picks up any new `IEndpoint`/`IHandler`/`IValidator<T>` automatically.

## Naming conventions

- C# namespaces mirror folder structure exactly.
- Domain errors: `{Aggregate}Errors.{Reason}` (e.g. `TodoErrors.TitleRequired`).
- Test method names: `MethodUnderTest_Scenario_ExpectedOutcome` (e.g.
  `ChangePrice_WithNonPositivePrice_ReturnsInvalidPriceError`).

## Branch naming

```
feature/short-description
fix/short-description
docs/short-description
chore/short-description
```

## Commit messages

This repository does not require a strict commit convention, but prefers commits that:

- Use the imperative mood ("Add", "Fix", "Update", not "Added"/"Fixes").
- Explain *why* in the body when the change isn't self-evident from the diff.
- Stay scoped to one logical change per commit where practical.

## Tests

- Domain logic → `tests/Origin.Domain.UnitTests`.
- Handler/validator logic → `tests/Origin.API.UnitTests` (EF Core InMemory provider, no
  external dependencies).
- EF Core model/migration behavior against a real database → `tests/Origin.IntegrationTests`
  (requires Docker).
- Full HTTP request/response flows through the running API → `tests/Origin.FunctionalTests`
  (requires Docker, boots the real Aspire AppHost).

Run everything that doesn't need Docker with:

```bash
dotnet test tests/Origin.Domain.UnitTests
dotnet test tests/Origin.API.UnitTests
dotnet test tests/Origin.Infrastructure.UnitTests
```

New behavior should come with a test in the appropriate project. Bug fixes should include a
regression test that fails before the fix and passes after.

## Pull requests

1. Fork the repository and create a branch from `main`.
2. Make your change, following the conventions above.
3. Make sure `dotnet build` and the unit test projects pass locally.
4. Open a PR against `main` with a clear description of *what* changed and *why*. Link any
   related issue.
5. Keep PRs focused - unrelated cleanup belongs in its own PR.

## Reporting issues

Please use the issue templates under `.github/ISSUE_TEMPLATE/`. Include:

- What you expected to happen vs. what actually happened.
- Steps to reproduce (a minimal repro is ideal).
- Your environment (.NET SDK version, OS, whether you're running via Aspire or standalone).

Security issues should **not** be filed as public issues - see
[`SECURITY.md`](SECURITY.md) instead.
