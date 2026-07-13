# Architecture

Origin is built around **Clean Vertical Slice Architecture**: features are organized
vertically (by operation, not by technical layer), while a small set of horizontal layers
keep the Domain model independent of frameworks.

## Layers

```
Origin.API            HTTP entry point - Minimal APIs + MVC controllers, DI composition, features
Origin.Domain          Business model - zero ASP.NET Core / EF Core / HTTP references
Origin.Infrastructure   Persistence (PostgreSQL/EF Core), Identity, JWT, Email
Origin.SharedKernel     Framework-agnostic building blocks - Result pattern, reflection
                        registration, base entity, guards, pagination
```

## Dependency direction (never inverted)

```
Origin.API -> Origin.Infrastructure -> Origin.Domain -> Origin.SharedKernel
Origin.API -> Origin.Domain
Origin.API -> Origin.SharedKernel
```

`Origin.Domain` references only `Origin.SharedKernel`. `Origin.Infrastructure` never
references `Origin.API`. `Origin.SharedKernel` references nothing else in the solution, and
has no ASP.NET Core or EF Core package/framework references at all - this is enforced at
the `.csproj` level, not just by convention.

## Why this shape

Full Clean Architecture (Application layer, Use Case interactors, Repository/Unit-of-Work)
solves real problems at large scale but adds ceremony that most projects never need. Pure
Vertical Slice Architecture (everything in one project, organized by feature folder) avoids
that ceremony but gives up a framework-independent Domain model. Origin takes the folder
organization from VSA and the dependency-direction discipline from Clean Architecture,
without adopting Clean Architecture's Application/Use-Case/Repository machinery:

- **No Repository/Unit-of-Work** - handlers use `DbContext` directly.
- **No mediator/dispatcher library** - handlers are concrete classes, injected and invoked
  directly by their own type.
- **No generic pipeline/decorator layer** - validation happens inline as each handler's
  first step.
- **No generic base handler or base endpoint** - every handler defines its own
  `HandleAsync(TRequest, CancellationToken)` signature.

See [`HandlerPattern.md`](HandlerPattern.md), [`VerticalSlice.md`](VerticalSlice.md), and
[`ResultPattern.md`](ResultPattern.md) for each piece in detail, and the root
[`CLAUDE.md`](../CLAUDE.md) for the full, exhaustive set of conventions this codebase
follows.

## Presentation layer is swappable

The sample `Todo` feature ships as *both* one Minimal API `IEndpoint` per operation and a
single MVC controller, gated by a `USE_CONTROLLERS` compiler constant so only one compiles
at a time (choose via `dotnet new origin --ApiStyle controller|minimal`, or the interactive
prompt if omitted). Both sit on top of an *identical* underlying
Domain/Handler/Result/validation pipeline - this is a deliberate proof that the
architecture isn't tied to either ASP.NET Core presentation style. See
[`SampleDomainAndApiStyle.md`](SampleDomainAndApiStyle.md) for how the toggle works. Pick
either style for a new feature of your own; don't mix styles within one feature.

## Where things live

| Concern | Location |
|---|---|
| HTTP endpoints/controllers, DI composition | `src/Origin.API/` |
| Business entities, invariants, domain events | `src/Origin.Domain/` |
| EF Core, Identity, JWT, Email | `src/Origin.Infrastructure/` |
| Result pattern, reflection registration, guards | `src/Origin.SharedKernel/` |
| React + Vite frontend | `src/Origin.UI/` |
| Local orchestration (Postgres, API, UI) | `aspire/Origin.AppHost/` |
| Tests | `tests/` - see [`FolderStructure.md`](FolderStructure.md) |
