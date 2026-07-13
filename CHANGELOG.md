# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Changed

- **Sample domain**: replaced Products/Suppliers with a single, deliberately minimal `Todo`
  CRUD feature (backend and frontend) - see `docs/SampleDomainAndApiStyle.md`. The `Supplier`
  role was renamed `Manager`.
- **`Origin.UI`**: the frontend now implements the real Todo feature (list, create, edit,
  delete, completion toggle) matching the backend's actual contract, replacing the
  Products/Suppliers demo UI it previously shipped with unchanged.

### Added

- **`dotnet new` template**: this repository installs as a real `dotnet new` template
  (`dotnet new install .` / `dotnet new origin`), with an `--ApiStyle` choice (Minimal API
  endpoints vs. a single MVC controller for the Todo feature - both fully implemented,
  gated by a `USE_CONTROLLERS` compiler constant) and a `--PackageManager` choice
  (pnpm/npm/yarn for `Origin.UI`, wired through `Origin.AppHost`'s `AddExecutable` call).
  See `docs/SampleDomainAndApiStyle.md` and `docs/PackageManager.md`.
- **Automatic rename on `dotnet new origin`**: generation now runs
  `scripts/Rename-Template.ps1` automatically as a post-generation action (using the `-n`
  value already given to `dotnet new`, no extra arguments) - see `docs/Rename.md`. The
  script itself gained an optional `-NewName` (defaults to the containing folder's name)
  and retry-with-backoff around file operations (transient AV/indexer locks on Windows).
- **Repo scripts**: `add-migration`/`remove-migration`/`start-app` at the repo root
  (`.ps1`/`.sh`/`.cmd`) - see `docs/Scripts.md`. `start-app` checks for pending EF Core
  model changes before running and offers to scaffold a migration.

### Fixed

- **Critical**: `Origin.API` did not compile from a genuinely clean checkout (missing
  project-wide `<Using Include>` items and several per-file `using` directives) - masked
  for an extended period by stale incremental build state. Fixed; verified with a fully
  clean `obj`/`bin` rebuild.
- `Rename-Template.ps1`: a case-insensitive variable name collision (`$NewName` the
  parameter vs. `$newName` a loop-local) corrupted every rename after the first file/folder.
  Fixed and verified against a real generated project.
- **`Origin.UI` never actually integrated with `Origin.API`** - it was built against an
  assumed contract that didn't match the real backend anywhere: a `{ message, data }`
  success envelope that doesn't exist (the backend returns the value directly), a missing
  `/api/v1` prefix on `VITE_API_URL`, `PagedResult<T>` field names (`limit`/`total` vs. the
  real `pageSize`/`totalCount`), `AuthTokens` (`expiresAt` vs. separate
  `accessTokenExpiration`/`refreshTokenExpiration`), a `POST /auth/login` response
  assumed to include the user (it returns tokens only - `GET /auth/me` is a required
  follow-up call), `AuthUser` (`name`/`permissions` vs. the real `firstName`/`lastName`
  with no permission-code concept), and the role set (`Admin/Manager/Staff` vs. the real
  `Super Admin/Admin/Manager/User`). Fixed everywhere (types, `http.ts`, `client.ts`,
  `token-storage.ts`, `use-login.ts`, MSW mocks, `useTableQueryState`, nav gating) and
  verified against a live `dotnet run --project aspire/Origin.AppHost` run - register,
  login, `/auth/me`, and full Todo CRUD all confirmed byte-for-byte against the real API,
  not just inferred from source. See `src/Origin.UI/docs/architecture.md` §8. The sidebar's
  Todos entry and its Create/Edit/Delete buttons were also silently ungated - they were
  hidden behind `todos.*` permission codes the backend never grants (it authorizes by role
  only), which would have made the feature completely unusable against the real API.

## [1.0.0] - 2026-07-11

### Added

- Initial public release of the Origin architecture template.
- **Architecture**: Vertical Slice Architecture across `Origin.API`, with a framework-agnostic
  `Origin.Domain` and `Origin.SharedKernel`, and persistence/identity concerns isolated in
  `Origin.Infrastructure`.
- **Handler Pattern**: a pure marker `IHandler` interface with per-operation concrete handlers,
  registered by reflection - no MediatR, no generic pipeline/dispatcher.
- **Result Pattern**: `Result`/`Result<T>` with centralized `ErrorType` → HTTP status mapping
  for both Minimal API (`ResultExtensions.ToProblem`) and MVC (`MvcResultExtensions.ToActionResult`)
  presentation styles.
- **Sample domain**: Products and Suppliers CRUD (Products via Minimal API endpoints, Suppliers
  via a single MVC controller, deliberately demonstrating both presentation styles on identical
  underlying handlers).
- **Authentication**: ASP.NET Core Identity, JWT access tokens, Data Protection-backed refresh
  tokens with rotation and reuse detection, and role-based authorization policies
  (`SuperAdmin`/`Admin`/`Supplier`/`User`).
- **Persistence**: EF Core with PostgreSQL (Npgsql), snake_case naming convention, and
  migration-based schema management.
- **Orchestration**: .NET Aspire AppHost wiring Postgres, pgAdmin, the API, and `Origin.UI`
  (React + Vite) together for local development.
- **Testing**: `Origin.Domain.UnitTests`, `Origin.Infrastructure.UnitTests`,
  `Origin.API.UnitTests` (no external dependencies), `Origin.IntegrationTests` (real
  Postgres, no HTTP), and `Origin.FunctionalTests` (full HTTP flows through the running API).
- Template-readiness: centralized product metadata in `Directory.Build.props`, an automated
  rename script (`scripts/Rename-Template.ps1`), and documentation under `docs/`.

[Unreleased]: https://github.com/your-org/origin/compare/v1.0.0...HEAD
[1.0.0]: https://github.com/your-org/origin/releases/tag/v1.0.0
