# CLAUDE.md

This file guides Claude Code (and any other agent) working in this repository.

## Before making changes

1. Read `docs/` for any existing architecture decisions relevant to the area you're touching.
2. Read the relevant sections of this file for the conventions that apply.
3. If in doubt about a structural decision, prefer the option that keeps `Origin.Domain` independent of ASP.NET Core, EF Core, and `Origin.API`/`Origin.Infrastructure`.

## After making changes

If a change affects the architecture (new project, new dependency direction, new
cross-cutting pattern, a deviation from a rule in this file) — write or update a short
note under `docs/` describing what changed and why, then update this file if a
convention itself changed. Do not leave architectural decisions undocumented.

## Project layout

```
Origin.slnx
src/
  Origin.API/             HTTP entry point. Minimal APIs + MVC controllers, DI composition, features.
  Origin.Domain/          Business model. No ASP.NET Core, no EF Core, no HTTP.
  Origin.Infrastructure/  Persistence (Postgres/EF Core), Identity, JWT, Email.
  Origin.SharedKernel/    Framework-agnostic building blocks (Result pattern, reflection
                           registration, pipeline, base entity, guards, pagination). No
                           business logic, and no ASP.NET Core/EF Core package or framework
                           references - enforced at the csproj level, not just by convention.
                           See docs/sharedkernel-framework-boundary.md.
  Origin.UI/               React + Vite SPA. Included in Origin.slnx via Origin.UI.esproj
                           (Microsoft.VisualStudio.JavaScript.Sdk) for IDE integration only -
                           not part of `dotnet build`'s default solution configuration; built/run
                           via pnpm scripts (or npm/yarn - see docs/PackageManager.md).
                           Orchestrated by Origin.AppHost as an AddExecutable resource. See
                           docs/origin-ui-integration.md.
aspire/
  Origin.AppHost/         .NET Aspire orchestrator - Postgres + pgAdmin + Origin.API + Origin.UI.
  Origin.ServiceDefaults/ OpenTelemetry, health checks, resilience, service discovery.
tests/
  Origin.Domain.UnitTests/         Domain entity tests + SharedKernel unit tests.
  Origin.Infrastructure.UnitTests/ EF Core model tests, AuthService, interceptors.
  Origin.API.UnitTests/            Handler/validator unit tests.
  Origin.IntegrationTests/         Real PostgreSQL via .NET Aspire, no HTTP (needs Docker).
  Origin.FunctionalTests/          Full HTTP flows through the running API (needs Docker).
docs/
scripts/                           Rename-Template.ps1
start-app.{ps1,sh,cmd}             Prerequisite checks, then run the app - see docs/Scripts.md
add-migration.{ps1,sh,cmd}         Add a new EF Core migration
remove-migration.{ps1,sh,cmd}      Remove the last EF Core migration
```

`aspire/` is kept separate from `src/` because it is host/orchestration concern, not part of
the application itself - `Origin.API` has no reference to anything under `aspire/`; the
dependency runs the other way (`Origin.AppHost` references `Origin.API`).

## Running the app

Run `dotnet run --project aspire/Origin.AppHost` (not `Origin.API` directly) - the AppHost
provisions a Postgres container (+ pgAdmin) via .NET Aspire and injects the connection
string into `Origin.API` through service discovery (`ConnectionStrings:origindb`).
`appsettings.json`'s `origindb` connection string is only a fallback for running
`Origin.API` standalone against a local Postgres instance. The AppHost also launches
`Origin.UI`'s Vite dev server (`pnpm run dev`, or whichever package manager was chosen at
`dotnet new` time - see docs/PackageManager.md) as an `AddExecutable` resource, pointed at
the running `Origin.API` via `VITE_API_URL`. Run `pnpm install` in `src/Origin.UI`
once beforehand - Aspire does not install frontend dependencies for you.

`./start-app.{sh,ps1,cmd}` at the repo root wraps that same `dotnet run` command
with prerequisite checks (`dotnet` SDK, a running Docker/Podman, `dotnet ef`) and a check
for pending EF Core model changes (`dotnet ef migrations has-pending-model-changes`) -
offering to scaffold a migration before starting rather than letting the app start and
fail on the first request that touches the changed table. `./add-migration.{sh,ps1,cmd}`
and `./remove-migration.{sh,ps1,cmd}` wrap the corresponding `dotnet ef migrations`
commands with the same prerequisite checks and migration-name validation. See
docs/Scripts.md. These scripts are optional convenience - the raw `dotnet run`/`dotnet ef`
commands documented above and elsewhere still work unchanged.

## Dependency direction (mandatory, never invert)

```
Origin.API -> Origin.Infrastructure -> Origin.Domain -> Origin.SharedKernel
Origin.API -> Origin.Domain
Origin.API -> Origin.SharedKernel
```

`Origin.Domain` references only `Origin.SharedKernel`. `Origin.Infrastructure` never
references `Origin.API`. `Origin.SharedKernel` references nothing in this solution.

## Vertical Slice Architecture

Each business feature lives under `Origin.API/Features/{Feature}/{Operation}/` with
files named `{Operation}.Endpoint.cs`, `{Operation}.Handler.cs`, `{Operation}.Request.cs`,
`{Operation}.Response.cs`, `{Operation}.Validator.cs`. Shared feature-level concerns
(errors, messages, Mapster config) live in `{Feature}/Shared/`.

- Endpoints: bind request, call handler, convert `Result` to an HTTP response. Nothing else.
- Handlers: orchestrate — validate the request (via an injected `IValidator<TRequest>`,
  called inline as the handler's own first step), map Request to a Domain Definition,
  call the entity's factory/behavior methods, persist via `DbContext`, map the entity to
  a Response. Handlers never touch `HttpContext`.
- Domain entities own their invariants via factory methods (`Todo.Create(...)`) and
  behavior methods (`todo.Rename(...)`), returning `Result`/`Result<T>`, not exceptions,
  for expected failures.

## Handlers (`IHandler`)

`IHandler` is a **pure marker interface** (`public interface IHandler;`) - it declares no
members. A handler implements it and defines its own `HandleAsync(TRequest, CancellationToken)`
method with whatever request/response types it needs; there is no generic
`IHandler<TRequest,TResponse>` contract, no dispatcher, and no MediatR-style indirection.
Handlers are registered by **concrete type** (`services.AddScoped(handlerType)` for every
class assignable to `IHandler`, done once via reflection in `HandlerRegistration.AddOriginHandlers`)
and are injected and invoked by that concrete type everywhere - Minimal API endpoints and
MVC controller actions alike:

```csharp
// Minimal API endpoint
app.MapPost("/api/v1/todos", async (
    CreateTodoRequest request,
    [FromServices] CreateTodoHandler handler,
    CancellationToken cancellationToken) => { ... });

// MVC controller action
[HttpPost]
public async Task<IActionResult> CreateAsync(
    [FromBody] CreateTodoRequest request,
    [FromServices] CreateTodoHandler handler,
    CancellationToken cancellationToken) => ...
```

If a handler's request has a validator, inject `IValidator<TRequest>` into the handler and
validate as the first step of `HandleAsync`, returning `Result.Failure(...)` on failure -
exactly like every other expected-failure branch. There is no separate validation
pipeline/behavior layer; keeping validation inside the handler (rather than a decorator
wrapping an interface no handler actually shares) is what keeps dispatch simple and explicit.

## Presentation layer is swappable (Minimal APIs vs MVC)

`Features/Todos/` implements the *identical* architecture (Domain aggregate + Definition
Pattern, handlers, validators, Mapster, EF Core) behind two different HTTP adapters,
deliberately, to prove Origin isn't tied to either - gated by a `USE_CONTROLLERS` compiler
constant so only one is ever compiled in:

- **Minimal API** (default) — one `{Operation}.Endpoint.cs`
  (`Origin.API.Abstractions.IEndpoint`) per operation under `Features/Todos/{Operation}/`,
  each wrapped in `#if !USE_CONTROLLERS`, registered via `AddOrigin()`'s reflection scan.
  Endpoint method-injects the concrete handler (`[FromServices] CreateTodoHandler handler`)
  and converts `Result` with `result.ToProblem()`
  (`Origin.API.Extensions.ResultExtensions`) / `TypedResults.Ok(...)`.
- **MVC** — a single `Features/Todos/Controller/Todos.Controller.cs` MVC controller for the
  whole feature, wrapped in `#if USE_CONTROLLERS`, registered via ASP.NET Core's own
  `AddControllers()`/`MapControllers()` (not the `IEndpoint` reflection scan - controllers
  were never part of that scan and don't need to be). Every action uses **method
  injection** of the concrete handler (`[FromServices] CreateTodoHandler handler` as an
  action parameter) instead of constructor injection, and returns `result.ToActionResult()`
  (`Origin.API.Extensions.MvcResultExtensions`) - the MVC equivalent of `ToProblem()`.
  `ToActionResult<TValue>` takes an optional `createdLocation` so a create action can
  return `201 Created` with a `Location` header the same way `TypedResults.Created(...)`
  does on the Minimal API side.

`USE_CONTROLLERS` is undefined by default (Minimal API wins) so a raw clone always builds;
`.template.config/template.json`'s `ApiStyle` choice parameter sets it (and physically
strips the unused style's files) when generated via `dotnet new origin`. See
docs/SampleDomainAndApiStyle.md. When adding a feature that doesn't need this dual-style
demonstration, either presentation style is legitimate on its own - just don't mix styles
within one feature (an `IEndpoint` calling into a controller, or vice versa).

## Result Pattern

Every handler returns `Result` or `Result<T>` — never `bool`, `null`, or a raw HTTP type.
Endpoints call `result.ToProblem()` on failure and `TypedResults.Ok(result.Value)` (or
equivalent) on success. Expected failures (validation, not found, conflict, unauthorized)
are `Result.Failure(...)`; only genuinely unexpected failures throw, and those are caught
by `GlobalExceptionHandler` and converted to a 500 ProblemDetails response.

## Reflection-based registration

`services.AddOrigin()` in `Program.cs` scans **only** the `Origin.API` assembly to
register every `IEndpoint` (`Origin.API.DependencyInjection.EndpointRegistration`, using
`Origin.SharedKernel.Reflection.AssemblyScanner`), every concrete `IHandler` implementation
(`Origin.SharedKernel.Reflection.HandlerRegistration`, by its own type, scoped), and every
FluentValidation validator (`Origin.SharedKernel.Reflection.ValidatorRegistration`). The
scanner itself (`AssemblyScanner`) is framework-agnostic and lives in `Origin.SharedKernel`;
`EndpointRegistration` lives in `Origin.API` because `IEndpoint` is an ASP.NET Core-shaped
contract (see docs/sharedkernel-framework-boundary.md). Creating a new feature following the
naming conventions above requires no manual DI registration. MVC controllers are discovered
separately, by ASP.NET Core's own `AddControllers()` - they were never part of this
reflection scan.

## Authentication tokens

`Origin.Infrastructure.Authentication.IAuthService` is the single source of truth for
issuing and validating tokens:

- Access tokens are standard signed JWTs (`GenerateAccessTokenAsync`), signed with
  `Jwt:Secret` (see "Configuration secrets" below).
- Refresh tokens are **not** stored in their own table — `GenerateRefreshTokenAsync`
  protects a `ClaimsPrincipal` + `AuthenticationProperties` into an `AuthenticationTicket`
  via ASP.NET Core Data Protection (`BearerTokenOptions.RefreshTokenProtector`, configured
  for `IdentityConstants.BearerScheme` purely as a named options container - the built-in
  Identity Bearer scheme itself is never enabled). Every call also embeds a fresh random
  token id in the ticket and writes it to `ApplicationUser.CurrentRefreshTokenId` (the one
  extra column this pattern needs) - so only the most-recently-issued refresh token is ever
  valid: rotation. `ValidateRefreshTokenAsync` unprotects the ticket, checks expiry,
  revalidates the embedded security stamp via `SignInManager.ValidateSecurityStampAsync`,
  and rejects the token if its embedded id doesn't match `CurrentRefreshTokenId` - on
  mismatch (a rotated-out or forged token being replayed) it also rotates the security stamp
  and clears `CurrentRefreshTokenId`, revoking every outstanding session for that user:
  reuse detection. See docs/authorization-and-security-hardening.md.
- Logout (`LogoutHandler`) calls `UserManager.UpdateSecurityStampAsync` and clears
  `CurrentRefreshTokenId`, which immediately invalidates every outstanding refresh token for
  that user. Access tokens remain valid until they expire naturally.

Do not reintroduce a *refresh-token table* (one row per issued token) - `CurrentRefreshTokenId`
is a single column on `users` tracking only "the current valid token id," not a token history,
and that distinction is intentional; do not expand it into a full token-log table without a
real incident/requirement driving it.

## Authorization

`Origin.Infrastructure.Authentication.PolicyNames` defines the policies
(`RequireSuperAdmin`, `RequireAdmin`, `RequireManager`, `RequireUser`), registered via
`AddAuthorizationBuilder()` in `AddInfrastructure` against the roles in
`Origin.Infrastructure.Identity.Roles`. Every endpoint/controller action must use
`.RequireAuthorization(PolicyNames.X)` / `[Authorize(Policy = PolicyNames.X)]` - never a
bare `.RequireAuthorization()`/`[Authorize]` with no policy, and never a hardcoded role or
policy string. `RegisterUserHandler` assigns every new account `Roles.User` so it can satisfy
`RequireUser`; `IdentitySeeder.SeedRolesAsync` runs on every startup (not just
`Development`) so the roles a policy checks against always exist. See
docs/authorization-and-security-hardening.md.

## Configuration secrets and CORS

`Jwt:Secret` must never be committed to `appsettings.json` (it is blank there) - set it via
`dotnet user-secrets set "Jwt:Secret" "<value>"` for local development (`Origin.API.csproj`
has a `UserSecretsId`) and via the deployment environment's own secret store otherwise.
`AddInfrastructure` validates `Jwt:Secret`/`Issuer`/`Audience` on startup
(`ValidateOnStart()`) and fails fast if the secret is missing or shorter than 32 bytes -
do not weaken or remove that validation. Identity's password policy requires 8+ characters
with upper/lower/digit/non-alphanumeric (`AddInfrastructure`). CORS is restricted to the
origins in `Cors:AllowedOrigins` (defaults to Origin.UI's dev server,
`http://localhost:3000`) via `AddOriginCors`/`UseCors` - never switch to `AllowAnyOrigin()`.
See docs/authorization-and-security-hardening.md.

## EF Core: entity configurations and naming

Every `IEntityTypeConfiguration<T>` lives under
`Origin.Infrastructure/Persistence/EntityConfigurations/{Aggregate}/`, implementing
`IEntityConfiguration<T>` (a thin marker specialization used purely for consistency).
Identity's own tables (`ApplicationUser`, `ApplicationRole`, and the
`IdentityUserRole<Guid>`/`IdentityUserClaim<Guid>`/etc. join types) are all configured by
a single `IdentityEntitiesConfiguration` class that implements `IEntityConfiguration<T>`
once per Identity entity type - `ModelBuilder.ApplyConfigurationsFromAssembly` applies
every closed interface a class implements, so one class can configure many entity types.

The database uses `EFCore.NamingConventions`' `UseSnakeCaseNamingConvention()` for
columns/keys/indexes automatically, but **table names and any index explicitly named by
IdentityDbContext's own `OnModelCreating` are not touched by the convention** - those
must be re-mapped by hand (`builder.ToTable("users")`,
`builder.HasIndex(...).HasDatabaseName("ix_users_normalized_email")`, etc.) in
`IdentityEntitiesConfiguration`. If you add a new entity, you generally only need
`ToTable(...)` if you want to be explicit; columns default to snake_case automatically.

## Forbidden patterns

No Repository/Unit-of-Work abstraction over `DbContext`, no mediator/dispatcher library,
no generic base handler/endpoint, no business logic in `Origin.SharedKernel`, no EF Core
or ASP.NET Core types in `Origin.Domain`.

## Known deviations from the reference spec (intentional, documented)

- `Result<T>.Value` is used instead of `Data`, and `Error.Description` instead of
  `Error.Message` — cosmetic naming kept for consistency with the code already written
  before this pass; both are otherwise spec-compliant.
- A `Users`/`Orders` Domain aggregate is not implemented — nothing in the current feature
  set needs it yet, and the spec explicitly discourages speculative abstractions.
- There is deliberately no handler pipeline/behavior/decorator layer (no
  `IPipelineBehavior<,>`, no `ValidationBehavior`/`LoggingBehavior`/`PerformanceBehavior`).
  `IHandler` is a pure marker; validation happens inline inside each handler via an
  injected `IValidator<TRequest>`. This was an explicit simplification away from an
  earlier MediatR-like pipeline - see "Handlers (`IHandler`)" above. If cross-cutting
  concerns (logging, timing, transactions) are needed later, prefer adding them
  explicitly inside handlers over reintroducing a decorator pipeline.
- `ChangePassword`, `ForgotPassword`, `ResetPassword`, and `AssignRole` endpoints are not
  implemented yet (only `Login`, `RegisterUser`, `RefreshToken`, `Logout`, `ValidateToken`,
  `GetCurrentUser` exist). Follow the existing `Authentication/*` folders as the template
  when adding them.
- Refresh-token reuse detection is handled by the single `CurrentRefreshTokenId` column
  described above (security-stamp rotation + that column), not a per-token revocation table -
  see "Authentication tokens" above and docs/authorization-and-security-hardening.md.

## Testing

Five test projects, split by what they need (see docs/FolderStructure.md for the full
tier table):

- `Origin.Domain.UnitTests` covers pure Domain entities (`Todos/`) and framework-agnostic
  `Origin.SharedKernel` pieces (Result pattern, reflection, guards) - anything with zero
  ASP.NET Core dependency.
- `Origin.Infrastructure.UnitTests` covers EF Core model tests (table/column/index naming,
  via `DbContextOptionsBuilder` against a syntactically valid connection string - never
  opens a real connection), `AuthService` (refresh-token rotation/reuse detection),
  `DomainEventDispatcher`, and `AuditingInterceptor` (EF Core InMemory provider).
- `Origin.API.UnitTests` covers handlers (mocking `UserManager<ApplicationUser>`/
  `SignInManager<ApplicationUser>` with NSubstitute since they have no interface but are
  designed to be substitutable; handlers use EF Core's InMemory provider), FluentValidation
  validators (via `FluentValidation.TestHelper`), and `ResultExtensions.ToProblem()`/
  `MvcResultExtensions.ToActionResult()`'s HTTP status mapping.
- `Origin.IntegrationTests` boots a real PostgreSQL instance via `Aspire.Hosting.Testing`
  (reusing the real `Origin.AppHost`, waiting only for the `postgres` resource) and
  exercises the real EF Core model/migrations directly - no HTTP involved. Requires Docker.
- `Origin.FunctionalTests` boots the actual `Origin.AppHost` (API + a real Postgres
  container) via `Aspire.Hosting.Testing` and hits the running API over real HTTP.
  Requires Docker.

`Origin.IntegrationTests`/`Origin.FunctionalTests` require Docker; skip or ignore them in
environments without it.
