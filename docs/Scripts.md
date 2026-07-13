# Scripts

Three tasks have a script at the repo root, each shipped as a `.ps1` (PowerShell 7+,
cross-platform), a `.sh` (bash, Linux/macOS), and a `.cmd` (Windows `cmd.exe`) - use
whichever matches your shell. The `.cmd` files are thin wrappers that call the `.ps1`
scripts via `powershell.exe`/`pwsh` (Windows always ships one of the two), so the actual
logic lives in exactly one place per platform family (PowerShell, bash) instead of three.

| Script | Purpose |
|---|---|
| `add-migration.{ps1,sh,cmd}` | Adds a new EF Core migration |
| `remove-migration.{ps1,sh,cmd}` | Removes the most recently added migration |
| `start-app.{ps1,sh,cmd}` | Verifies prerequisites, then runs the app |

`Scripts.Common.ps1` / `scripts-common.sh` hold the shared helper functions (dotnet/dotnet-ef
checks, migration name validation) both scripts source - not meant to be run directly.

## `add-migration`

```bash
./add-migration.sh AddTodoDueDate
```
```powershell
./Add-Migration.ps1 -Name AddTodoDueDate
```

Runs `dotnet ef migrations add <Name> --project src/Origin.Infrastructure --startup-project
src/Origin.API --output-dir Persistence/Migrations` after checking the .NET SDK and `dotnet
ef` tool are installed (attempting `dotnet tool install --global dotnet-ef` if the tool is
missing) and validating the migration name (must start with a letter, contain only letters/
digits/underscores - no spaces). Prompts for a name if you don't pass one.

## `remove-migration`

```bash
./remove-migration.sh          # normal removal
./remove-migration.sh --force  # revert a migration already applied to the database
```
```powershell
./Remove-Migration.ps1
./Remove-Migration.ps1 -Force
```

Runs `dotnet ef migrations remove` against the same two projects. `--force`/`-Force` is
passed straight through to the EF CLI - only use it if you know the migration you're
removing has already been applied and you're prepared to revert it.

## `start-app`

The one most worth understanding, since it exists to catch a specific recurring mistake:
changing a Domain entity, forgetting to add a migration, and only finding out when an API
call throws because the database schema doesn't match the EF Core model anymore.

```bash
./start-app.sh
```
```powershell
./Start-App.ps1
```

In order:

1. **`.NET SDK`** - checks `dotnet` is on `PATH`; if not, points you to
   https://dotnet.microsoft.com/download and exits.
2. **Container runtime** - detects Docker or Podman (checks both, prefers whichever is
   found first); if neither is installed, points you to the relevant install page and
   exits. If found but not running, tries to start it (`systemctl start docker`/`podman
   machine start`/opening Docker Desktop, depending on platform) and polls for up to 90
   seconds before giving up with instructions to start it manually. This step exists
   because .NET Aspire needs a running container runtime to provision the Postgres
   container - see [`GettingStarted.md`](GettingStarted.md).
3. **`dotnet ef` tool** - same check/install-attempt as `add-migration`.
4. **Pending EF Core model changes** - runs `dotnet ef migrations has-pending-model-changes`.
   If it reports pending changes (exit code non-zero), you're prompted:
   - **Yes**: enter a migration name (validated the same way as `add-migration`), a new
     migration is scaffolded, then the app starts.
   - **No/anything else**: the script exits *without* starting the app. This is
     deliberate - starting anyway would just move the failure from "obvious, at start
     time" to "confusing, on the first request that touches the changed table."
5. **Run** - `dotnet run --project aspire/Origin.AppHost`.

You can always skip straight to step 5 with `dotnet run --project aspire/Origin.AppHost`
directly if you've already verified everything yourself.

## Why not just document the `dotnet ef` commands?

Early versions of this template just documented the raw commands (see
[`VerticalSlice.md`](VerticalSlice.md) for the one-liner). The scripts exist for the same
reason [`Rename-Template.ps1`](Rename.md) does: a documented multi-step manual process gets
skipped under time pressure, and the specific failure mode here (pending model changes
producing a runtime error instead of a build error) is easy to not notice until it's
confusing. The scripts are optional convenience, not a new required step - the underlying
`dotnet ef`/`dotnet run` commands still work exactly as documented elsewhere.
