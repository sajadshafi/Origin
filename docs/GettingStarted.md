# Getting Started

## Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) matching the version pinned in
  [`global.json`](../global.json)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (for the Postgres
  container .NET Aspire provisions, and for `Origin.IntegrationTests`/`Origin.FunctionalTests`)
- [Node.js](https://nodejs.org/) + pnpm (for `Origin.UI`)

## 1. Generate and rename (template users only)

If you're starting a new project from this template, decide how you want the sample `Todo`
feature exposed - Minimal API or MVC controller (see
[`SampleDomainAndApiStyle.md`](SampleDomainAndApiStyle.md)) - and which package manager
`Origin.UI`/`Origin.AppHost` should use (see [`PackageManager.md`](PackageManager.md)) -
then either:

```bash
# Option A: dotnet new (lets you pick the API style and package manager)
dotnet new install .
dotnet new origin -n YourAppName -o ./YourAppName --ApiStyle controller --PackageManager pnpm
cd YourAppName
```

Omit either flag to be prompted interactively instead; run `dotnet new origin -h` to see
every available choice for both. Generation also renames the project from "Origin" to
`YourAppName` automatically - you'll get a one-time `Do you want to run this action
[Y(yes)|N(no)]?` prompt for that step; answer `Y`. See [`Rename.md`](Rename.md) for exactly
what it changes and what to do if you're scripting generation non-interactively.

Or, if you clicked **Use this template** on GitHub instead (always gives you the Minimal
API style and pnpm, since that's what's compiled without the template engine), just clone
as usual, then run the rename script yourself before anything else - there's no `dotnet new`
step to auto-run it for you:

```powershell
./scripts/Rename-Template.ps1 -NewName "YourAppName"
```

Skip this step if you're just exploring the template as-is.

## 2. Install frontend dependencies

```bash
cd src/Origin.UI
pnpm install
cd ../..
```

Aspire does **not** install these dependencies for you - this is a one-time manual step.

## 3. Set the JWT secret

```bash
dotnet user-secrets set "Jwt:Secret" "<a long random value, at least 32 bytes>" --project src/Origin.API
```

`Origin.API` fails to start without this (or without `Jwt:Secret` supplied another way) -
see [`Authentication.md`](Authentication.md).

## 4. Run everything

```bash
./start-app.sh      # macOS/Linux
./start-app.ps1     # PowerShell (Windows/macOS/Linux)
start-app.cmd       # Windows cmd.exe
```

This checks the .NET SDK, a running container runtime (Docker or Podman), and the `dotnet
ef` tool are all present, warns you about pending EF Core model changes and offers to
scaffold a migration before continuing, then runs `dotnet run --project aspire/Origin.AppHost`.
See [`Scripts.md`](Scripts.md) for exactly what it checks and why.

If you'd rather skip the checks, the underlying command is:

```bash
dotnet run --project aspire/Origin.AppHost
```

Either way, this provisions a Postgres container (+ pgAdmin) via .NET Aspire, applies EF
Core migrations, seeds roles, starts `Origin.API`, and starts `Origin.UI`'s Vite dev server -
all wired together with the correct connection strings and API URL automatically. Open the
Aspire dashboard URL printed in the console to see all resources and their logs.

`Origin.UI` will be available at `http://localhost:3000`.

## Running `Origin.API` standalone (without Aspire)

Only do this if you already have a local PostgreSQL instance running and configured in
`src/Origin.API/appsettings.json`'s `ConnectionStrings:origindb` (the Aspire-injected
connection string is only used when running via the AppHost):

```bash
dotnet run --project src/Origin.API
```

## Running tests

Fast, no external dependencies:

```bash
dotnet test tests/Origin.Domain.UnitTests
dotnet test tests/Origin.API.UnitTests
dotnet test tests/Origin.Infrastructure.UnitTests
```

Requires Docker (boots a real Postgres and/or the full API via .NET Aspire):

```bash
dotnet test tests/Origin.IntegrationTests
dotnet test tests/Origin.FunctionalTests
```

## Default seeded accounts

On first startup, roles (`SuperAdmin`, `Admin`, `Manager`, `User`) are seeded automatically.
No admin user is seeded by default - register an account via `/api/v1/auth/register` (or the
UI's Register page) to get one with the baseline `User` role, which is all the sample Todo
feature requires. See [`Authentication.md`](Authentication.md) for the full authorization
model.

## Next steps

- [`Architecture.md`](Architecture.md) - how the layers fit together
- [`VerticalSlice.md`](VerticalSlice.md) - how to add a new feature
- [`Scripts.md`](Scripts.md) - `start-app`/`add-migration`/`remove-migration` scripts
- [`PackageManager.md`](PackageManager.md) - how the package-manager choice works
- [`docs/`](.) - the rest of the documentation set
