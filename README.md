<div align="center">

# Origin

**An opinionated .NET template: Vertical Slice Architecture, the Handler Pattern, the
Result Pattern, JWT auth with rotating refresh tokens, EF Core + PostgreSQL, and a
React + Vite UI — click "Use this template" and start building.**

[![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)](global.json)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)
[![Build](https://img.shields.io/badge/build-passing-brightgreen)](#)

[Getting Started](#getting-started) •
[Architecture](#architecture) •
[Features](#features) •
[Documentation](docs/) •
[Contributing](CONTRIBUTING.md)

</div>

---

## What is this?

Origin is a production-shaped starting point for a .NET + React application, not a
toy sample. It ships with working authentication, a real database, one deliberately minimal
CRUD feature (`Todo`) you can delete once you've copied its shape, and a documented set of
conventions for adding more. It also installs as a real `dotnet new` template, so you can
choose Minimal APIs or MVC controllers for that sample feature at generation time - both are
fully implemented and proven interchangeable on the identical underlying pipeline; see
[Using this as a template](#using-this-as-a-template).

It exists because most ".NET starter template" options fall into one of two camps:
a minimal API skeleton with no real structure, or a full Clean Architecture scaffold with
MediatR, generic repositories, and an Application layer that adds real ceremony for
small-to-medium projects. Origin takes a third path — see
[`docs/Architecture.md`](docs/Architecture.md) for the full reasoning.

> **New here?** Jump straight to [Getting Started](#getting-started), or read
> [`docs/GettingStarted.md`](docs/GettingStarted.md) for the detailed walkthrough.

## Screenshots

> _Screenshots go here once the UI is captured — see
> [`docs/RepositoryMetadata.md`](docs/RepositoryMetadata.md) for social-preview-image
> guidance too._

| Login | Dashboard |
|---|---|
| `docs/images/login.png` | `docs/images/dashboard.png` |

## Architecture

```
Origin.API -> Origin.Infrastructure -> Origin.Domain -> Origin.SharedKernel
Origin.API -> Origin.Domain
Origin.API -> Origin.SharedKernel
```

- **Vertical Slice Architecture** — each feature lives in one folder
  (`Features/{Feature}/{Operation}/`), not scattered across `Controllers/`/`Services/`/
  `Repositories/`.
- **Handler Pattern** — a pure marker `IHandler` interface, no MediatR, no generic
  dispatcher. Handlers are injected and invoked by their concrete type.
- **Result Pattern** — every handler returns `Result`/`Result<T>`; expected failures are
  values, not exceptions.
- **Clean dependency direction** — `Origin.Domain` has zero ASP.NET Core/EF Core
  references, enforced at the `.csproj` level.
- **Reflection-based registration** — new features need zero manual DI wiring.
- **Presentation-layer agnostic, by proof, not just claim** — the sample `Todo` feature
  ships as both a Minimal API `IEndpoint`-per-operation implementation and a single MVC
  controller, on the identical Domain/Handler/Result pipeline underneath. Pick one with
  `dotnet new origin --ApiStyle controller|minimal` (or the interactive prompt if you omit
  it) — see [`docs/SampleDomainAndApiStyle.md`](docs/SampleDomainAndApiStyle.md).

Full write-up: [`docs/Architecture.md`](docs/Architecture.md) ·
[`docs/HandlerPattern.md`](docs/HandlerPattern.md) ·
[`docs/VerticalSlice.md`](docs/VerticalSlice.md) ·
[`docs/ResultPattern.md`](docs/ResultPattern.md)

## Technologies

| | |
|---|---|
| **Backend** | ASP.NET Core (Minimal APIs + MVC), .NET 10 |
| **Database** | PostgreSQL via EF Core (Npgsql, snake_case naming convention) |
| **Auth** | ASP.NET Core Identity, JWT bearer tokens, Data Protection-backed refresh tokens |
| **Validation** | FluentValidation |
| **Mapping** | Mapster |
| **Orchestration** | .NET Aspire (Postgres, pgAdmin, API, UI) |
| **Frontend** | React + Vite + TypeScript |
| **Testing** | xUnit, FluentAssertions, NSubstitute, EF Core InMemory, Aspire.Hosting.Testing |

## Solution structure

```
Origin.slnx
src/
  Origin.API/             HTTP entry point — Minimal APIs + MVC controllers, DI composition, features
  Origin.Domain/          Business model — zero ASP.NET Core / EF Core / HTTP references
  Origin.Infrastructure/  Persistence (Postgres/EF Core), Identity, JWT, Email
  Origin.SharedKernel/    Result pattern, reflection registration, base entity, guards, pagination
  Origin.UI/              React + Vite SPA
aspire/
  Origin.AppHost/         .NET Aspire orchestrator — Postgres + pgAdmin + Origin.API + Origin.UI
  Origin.ServiceDefaults/ OpenTelemetry, health checks, resilience, service discovery
tests/
  Origin.Domain.UnitTests/         Pure Domain entity tests + SharedKernel unit tests
  Origin.Infrastructure.UnitTests/ EF Core model tests, AuthService, interceptors
  Origin.API.UnitTests/            Handler/validator unit tests (EF Core InMemory)
  Origin.IntegrationTests/         Real PostgreSQL via .NET Aspire, no HTTP (needs Docker)
  Origin.FunctionalTests/          Full HTTP flows through the running API (needs Docker)
docs/                     Architecture and contributor documentation
scripts/                  Rename-Template.ps1
start-app.{ps1,sh,cmd}   Run prerequisite checks (dotnet, container runtime,
                                  dotnet-ef, pending EF model changes), then start the app
add-migration.{ps1,sh,cmd}       Add a new EF Core migration
remove-migration.{ps1,sh,cmd}    Remove the last EF Core migration
```

Full breakdown, including what lives in every subfolder:
[`docs/FolderStructure.md`](docs/FolderStructure.md).

## Features

- ✅ **Authentication** — register, login, JWT + rotating refresh tokens with reuse
  detection, logout, token validation, current-user profile. See
  [`docs/Authentication.md`](docs/Authentication.md).
- ✅ **Role-based authorization** — `SuperAdmin`/`Admin`/`Manager`/`User` roles, seeded on
  startup, enforced via named policies (never a bare `[Authorize]`).
- ✅ **Todo** — full CRUD, intentionally the smallest possible worked example of "add a new
  feature." Ships as both Minimal API endpoints and an MVC controller (choose one via
  `dotnet new`) — delete it once you've copied its shape into your own feature.
- ✅ **Result Pattern** — consistent `ErrorType → HTTP status` mapping for both
  presentation styles.
- ✅ **UI dashboard/CRUD pages** — auth pages plus a full Todo dashboard (list, create,
  edit, delete, completion toggle) built on the same MSW-mocked frontend, mirroring the
  backend's actual Todo contract. See [`src/Origin.UI/README.md`](src/Origin.UI/README.md).

## Getting Started

**Prerequisites:** [.NET SDK](https://dotnet.microsoft.com/download) (version pinned in
[`global.json`](global.json)), [Docker Desktop](https://www.docker.com/products/docker-desktop/),
[Node.js](https://nodejs.org/) + pnpm (or npm/yarn — see
[Using this as a template](#using-this-as-a-template)).

```bash
# 1. Install the UI's dependencies (one-time)
cd src/Origin.UI && pnpm install && cd ../..

# 2. Set the JWT signing secret (required — the API fails fast without it)
dotnet user-secrets set "Jwt:Secret" "<a long random value, at least 32 bytes>" --project src/Origin.API

# 3. Run everything — Postgres, pgAdmin, the API, and the UI dev server
./start-app.sh      # macOS/Linux
./start-app.ps1     # PowerShell (Windows/macOS/Linux)
start-app.cmd       # Windows cmd.exe
```

`start-app.*` checks that the .NET SDK, a running container runtime (Docker or
Podman), and the `dotnet ef` tool are all present — installing/starting what it can — and
warns you about pending EF Core model changes (offering to scaffold a migration) *before*
starting the app, instead of letting you find out via a 500 on the first API call. See
[`docs/Scripts.md`](docs/Scripts.md). You can still run `dotnet run --project aspire/Origin.AppHost`
directly if you'd rather skip the checks.

Open the Aspire dashboard URL printed in the console to see every resource and its logs.
`Origin.UI` is served at `http://localhost:3000`.

Full walkthrough (including running `Origin.API` standalone, seeded accounts, and test
commands): [`docs/GettingStarted.md`](docs/GettingStarted.md).

### Running locally without Aspire

If you already have a local PostgreSQL instance, set `ConnectionStrings:origindb` and run
`dotnet run --project src/Origin.API` directly — Aspire's dashboard/orchestration is a
convenience, not a requirement.

### Docker

.NET Aspire already provisions Postgres (+ pgAdmin) as Docker containers when you run the
AppHost — no separate Docker setup is required for local development. A standalone
`docker-compose.yml` that runs the API, database, and UI without .NET Aspire is on the
[Roadmap](#roadmap) for users who want a non-Aspire container-only workflow (e.g. for a
lightweight CI environment).

## Using this as a template

Two ways to start a new project from this repository:

**As a `dotnet new` template** (recommended - lets you choose the Todo feature's API style
and Origin.UI's package manager):

```bash
dotnet new install .                                    # from a clone of this repo
dotnet new origin -n YourAppName -o ./YourAppName        # prompts for both choices if omitted
# or non-interactively:
dotnet new origin -n YourAppName -o ./YourAppName --ApiStyle controller --PackageManager pnpm
cd YourAppName
```

Run `dotnet new origin -h` to see every choice for both `--ApiStyle` and
`--PackageManager`. Generation renames the project from "Origin" to `YourAppName`
automatically as its last step - answer `Y` at the one-time confirmation prompt. See
[`docs/Rename.md`](docs/Rename.md) if you're scripting this non-interactively (the prompt
has no CLI flag to skip; an empty stdin makes it hang instead of failing fast).

**As a GitHub template repository** (click **Use this template** on GitHub, gets you the
Minimal API style by default since that's what's compiled without the template engine):

```powershell
./scripts/Rename-Template.ps1 -NewName "YourAppName"
```

See [`docs/Rename.md`](docs/Rename.md) for exactly what the rename script changes (and what
it deliberately leaves alone), and
[`docs/SampleDomainAndApiStyle.md`](docs/SampleDomainAndApiStyle.md) for how the API-style
choice mechanism works.

## Documentation

| Doc | Covers |
|---|---|
| [`docs/GettingStarted.md`](docs/GettingStarted.md) | First-run setup, seeded accounts, running tests |
| [`docs/Architecture.md`](docs/Architecture.md) | Layers, dependency direction, why this shape |
| [`docs/FolderStructure.md`](docs/FolderStructure.md) | What lives where, test tier summary |
| [`docs/HandlerPattern.md`](docs/HandlerPattern.md) | `IHandler`, registration, usage |
| [`docs/VerticalSlice.md`](docs/VerticalSlice.md) | File layout, adding a new feature |
| [`docs/ResultPattern.md`](docs/ResultPattern.md) | `Result`/`Error`, HTTP status mapping |
| [`docs/Authentication.md`](docs/Authentication.md) | JWT, refresh rotation, roles, policies |
| [`docs/Rename.md`](docs/Rename.md) | Using this repository as a template |
| [`docs/SampleDomainAndApiStyle.md`](docs/SampleDomainAndApiStyle.md) | Why Todo, and how the `--ApiStyle` mechanism works |
| [`docs/PackageManager.md`](docs/PackageManager.md) | How the `--PackageManager` mechanism works |
| [`docs/RepositoryMetadata.md`](docs/RepositoryMetadata.md) | GitHub topics, release strategy |
| [`docs/Scripts.md`](docs/Scripts.md) | `start-app`/`add-migration`/`remove-migration` scripts |
| [`CLAUDE.md`](CLAUDE.md) | The complete, exhaustive convention reference |

## Roadmap

- [ ] Standalone `docker-compose.yml` (API + DB + UI, no Aspire dependency)
- [ ] `ChangePassword` / `ForgotPassword` / `ResetPassword` / `AssignRole` endpoints

Tracked as GitHub issues — see [Contributing](#contributing) if you'd like to pick one up.

## Contributing

Contributions are welcome. Please read [`CONTRIBUTING.md`](CONTRIBUTING.md) first — it
covers coding conventions, architecture principles you shouldn't reintroduce (no
Repository/UoW, no mediator library, no generic pipeline), naming/branch/commit
conventions, and the PR process. Also see [`CODE_OF_CONDUCT.md`](CODE_OF_CONDUCT.md).

## Support

Questions, bugs, and feature requests: see [`SUPPORT.md`](SUPPORT.md). Security issues:
see [`SECURITY.md`](SECURITY.md) — please don't file those as public issues.

## License

[MIT](LICENSE) © Origin Contributors
