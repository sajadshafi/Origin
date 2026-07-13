# Origin.UI solution/Aspire integration

## What changed

- `src/Origin.UI/Origin.UI.esproj` was added so the existing React + Vite app
  (`src/Origin.UI/`) is a first-class project in `Origin.slnx`, using the
  `Microsoft.VisualStudio.JavaScript.Sdk`. This gives IDEs (Visual Studio, Rider)
  solution-level awareness of the JS project (npm scripts, TS checking) without
  changing any app source. It intentionally does not participate in
  `dotnet build`'s default solution configuration - `.esproj` projects are excluded
  from Build by default (same as VS's own React/JS templates), since the app is
  built/run through package-manager scripts, not MSBuild/csc.
- `aspire/Origin.AppHost/AppHost.cs` now adds `origin-ui` as a generic `AddExecutable`
  resource (`Aspire.Hosting`, no `Aspire.Hosting.NodeJs` dependency needed), running
  `<package-manager> run dev` against `src/Origin.UI` - see
  [`PackageManager.md`](PackageManager.md) for why it's `AddExecutable` and not
  `AddNpmApp` (the latter always invokes npm specifically; this template lets you pick a
  package manager at `dotnet new` time). It references and waits for `origin-api`, forwards
  the API's
  `http` endpoint into the UI process as `VITE_API_URL` (so the dev server points at
  the real API instead of the `.env` default), and exposes it on a fixed port (3000,
  matching `vite.config.ts`) with `isProxied: false` - Aspire's dev-proxy doesn't
  handle Vite's HMR WebSocket well, so the UI's own dev server is exposed directly.

## Why

The user wants `dotnet run --project aspire/Origin.AppHost` to bring up the API,
Postgres, and the UI together, and wants Origin.UI visible/manageable from the .NET
solution rather than a disconnected folder.

## How to apply / notes for future changes

- `origin-ui`'s dependency install (`pnpm install`) is **not** run by Aspire or MSBuild
  - run it manually once in `src/Origin.UI` before first launching the AppHost.
- If `vite.config.ts`'s dev server port ever changes from `3000`, update the
  `WithHttpEndpoint(port: 3000, targetPort: 3000, ...)` call in `AppHost.cs` to match.
- `VITE_ENABLE_MOCKS` (from `src/Origin.UI/.env`) still defaults to `true`, so the UI
  will use its MSW mock backend even when launched via Aspire unless that's changed
  to `false`.
