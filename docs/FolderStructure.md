# Folder Structure

```
Origin.slnx
Directory.Build.props        Shared MSBuild properties + template metadata
Directory.Packages.props     Central package version management
global.json                  Pinned .NET SDK version
.template.config/            dotnet new template.json - see docs/SampleDomainAndApiStyle.md

src/
  Origin.API/
    Features/                One folder per business feature
      Todos/{Operation}/     {Operation}.Endpoint.cs (Minimal API, #if !USE_CONTROLLERS)
                               / .Handler.cs / .Request.cs / .Response.cs / .Validator.cs
      Todos/Controller/      Todos.Controller.cs (MVC, #if USE_CONTROLLERS) - see
                               docs/SampleDomainAndApiStyle.md
      Authentication/        Login, RegisterUser, RefreshToken, Logout, ValidateToken, GetCurrentUser
    DependencyInjection/      Reflection-based registration, CORS
    Middlewares/              GlobalExceptionHandler
    Abstractions/             IEndpoint
    Extensions/               ResultExtensions, MvcResultExtensions
    Program.cs

  Origin.Domain/
    Todos/                    Todo aggregate: entity, definition, errors, events, constants -
                               the only sample domain this template ships, intentionally minimal

  Origin.Infrastructure/
    Persistence/               ApplicationDbContext, EntityConfigurations, Migrations, interceptors
    Identity/                  ApplicationUser, ApplicationRole, Roles, IdentitySeeder
    Authentication/             IAuthService/AuthService, JwtOptions, PolicyNames
    Email/                     IEmailService/SmtpEmailService

  Origin.SharedKernel/
    Results/                   Result, Result<T>, Error, ErrorType
    Entities/                  BaseEntity<TId>, IEntity, IAuditable
    Guards/                    Guard, GuardExtensions
    Pagination/                 PagedResponse<T>, PaginationDefaults
    Reflection/                 AssemblyScanner, HandlerRegistration, ValidatorRegistration
    Abstractions/               IHandler, IDomainEventDispatcher/Handler, IEmailService, IModule

  Origin.UI/                    React + Vite SPA (see src/Origin.UI/README.md)

aspire/
  Origin.AppHost/                Postgres + pgAdmin + Origin.API + Origin.UI orchestration
  Origin.ServiceDefaults/         OpenTelemetry, health checks, resilience, service discovery

tests/
  Origin.Domain.UnitTests/         Pure Domain entity tests + SharedKernel unit tests. No I/O.
  Origin.Infrastructure.UnitTests/  EF Core model tests, AuthService, DomainEventDispatcher,
                                     AuditingInterceptor. InMemory provider or no DB at all.
  Origin.API.UnitTests/             Handler/validator unit tests. EF Core InMemory provider.
  Origin.IntegrationTests/          Real PostgreSQL via .NET Aspire, no HTTP. Requires Docker.
  Origin.FunctionalTests/            Full HTTP flows through the real running API via .NET
                                     Aspire. Requires Docker.

docs/                            Architecture and contributor documentation (this folder)
scripts/                         Rename-Template.ps1

start-app.{ps1,sh,cmd}   Check prerequisites (dotnet, container runtime, dotnet-ef,
                                  pending EF model changes), then run the app - see Scripts.md
add-migration.{ps1,sh,cmd}       Add a new EF Core migration
remove-migration.{ps1,sh,cmd}    Remove the last EF Core migration
```

## Test tier summary

| Project | Needs a database? | Needs HTTP/the running API? | Needs Docker? |
|---|---|---|---|
| `Origin.Domain.UnitTests` | No | No | No |
| `Origin.Infrastructure.UnitTests` | InMemory only (some tests) | No | No |
| `Origin.API.UnitTests` | InMemory only | No | No |
| `Origin.IntegrationTests` | Real PostgreSQL | No | Yes |
| `Origin.FunctionalTests` | Real PostgreSQL | Yes, full HTTP | Yes |

Run the three `*.UnitTests` projects for fast local feedback; run
`Origin.IntegrationTests`/`Origin.FunctionalTests` when Docker is available (e.g. in CI, or
locally before a release).
