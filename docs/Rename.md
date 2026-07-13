# Renaming this template

Whether you generated the project via `dotnet new origin` or clicked **Use this template**
on GitHub, you only need to rename the solution before you start building - everything else
keeps working. This is done with one script:

```powershell
./scripts/Rename-Template.ps1 -NewName "Acme"
```

**If you used `dotnet new origin`, you don't need to run this yourself** - it runs
automatically as a post-generation step, using the `-n`/`--name` value you already gave
`dotnet new` (no `-NewName` needed). You'll see a one-time confirmation prompt:

```
Template is configured to run the following action:
Description: Rename the generated project from 'Origin' to the name passed via -n/--name ...
Actual command: pwsh -NoProfile -ExecutionPolicy Bypass -File scripts/Rename-Template.ps1
Do you want to run this action [Y(yes)|N(no)]?
```

Answer `Y` and it's done - no arguments to remember, no separate command to run. Answer `N`
(or it fails - e.g. no PowerShell 7+/`pwsh` on `PATH`) and you get the manual instructions
below as a fallback; nothing is left half-done either way. **Scripting `dotnet new origin`
non-interactively?** Pipe an explicit answer into stdin (`echo Y | dotnet new origin ...`) -
an empty/closed stdin makes the prompt retry forever instead of failing fast, since the
`dotnet new` CLI has no flag to skip this confirmation (a known upstream limitation, see
[dotnet/templating#765](https://github.com/dotnet/templating/issues/765)).

If you clicked **Use this template** on GitHub instead (a plain clone - the `dotnet new`
engine never runs), run the script yourself, exactly as shown above - `-NewName` is required
in that case since there's no `dotnet new` invocation to infer it from.

Requires PowerShell 7+ (`pwsh`), which is cross-platform - this works on Windows, macOS, and
Linux. If you used `dotnet new origin`, the template engine's `--ApiStyle` choice already
determined which `Todos/` files exist before this script runs; it only renames whatever's
there, it doesn't know about API styles. See
[`SampleDomainAndApiStyle.md`](SampleDomainAndApiStyle.md) for that part.

## What it does

1. Renames every file/folder under `src/`, `tests/`, and `aspire/` whose name starts with
   `Origin` (`Origin.API` → `Acme.API`, `Origin.slnx` → `Acme.slnx`, etc.).
2. Rewrites `namespace`/`using` declarations, `<ProjectReference>` paths, and the .NET
   Aspire-generated `Projects.Origin_AppHost` type reference (used in
   `Origin.FunctionalTests`/`Origin.IntegrationTests`) to match.
3. Updates `Directory.Build.props`'s `ProductName`.
4. Rewrites standalone `Origin` tokens across `.cs`, `.csproj`, `.md`, `.json`, `.yml`, `.ps1`,
   `.sh`, and `.cmd` files - project names and namespace-style references, not the English
   word "origin" that shows up in CORS-related code/docs (`AllowedOrigins`, "the request's
   origin", etc.), which the script's regex deliberately leaves untouched.

`-NewName` is optional - if you omit it, the script derives it from the containing folder's
own name (must already be a valid PascalCase name, e.g. running it inside a folder named
`Acme` behaves exactly like `-NewName "Acme"`). This is what lets the `dotnet new`
post-generation action above call it with zero arguments: `dotnet new origin -n Acme -o
./Acme` already puts the output in a folder named `Acme`.

## What it does NOT do (by design)

- **Compound identifiers.** Method/class names where `Origin` is embedded mid-word -
  `AddOriginEndpoints`, `OriginServiceCollectionExtensions`,
  `OriginCorsServiceCollectionExtensions`, `AddOrigin()`, `MapOriginEndpoints()` - keep
  `Origin` in their name. This is deliberate: reliably rewriting mid-word occurrences without
  false positives elsewhere in the codebase is not something a regex-based script can do
  safely. These are cosmetic only and don't need to change for the template to work -
  rename them by hand with your IDE's Find & Replace if you want full consistency.
- **The database name.** `origindb` (the connection string key and the database resource
  name in `aspire/{YourName}.AppHost/AppHost.cs`) is left as-is. Rename it yourself in
  `appsettings.json`'s `ConnectionStrings` section and `AppHost.cs`'s `postgres.AddDatabase("origindb")`
  call if you want it to match your new product name.
- **`UserSecretsId`.** The GUID in `{YourName}.API.csproj` is a random identifier, not
  branding - no need to change it, though you can regenerate one with `dotnet user-secrets init`.

## After running the script

```bash
dotnet build YourName.slnx
```

Fix anything the build reports (should be nothing, but always verify), then review
`git diff` before committing. If you're renaming something other than the top-level product
name (e.g. you want `Acme.Inventory` instead of `Acme.Domain`), do that as a separate,
deliberate rename afterward - this script only handles the one substitution described above.

## Doing it by hand instead

If you'd rather not run a script, the same result can be achieved by:

1. Renaming `Origin.slnx` and every `Origin.*` project folder/`.csproj` file to your new
   prefix.
2. Find-and-replace `namespace Origin` → `namespace {YourName}` and
   `using Origin` → `using {YourName}` across `.cs` files (most IDEs can do this as a single
   "Rename Namespace" refactor once the folders above are renamed).
3. Updating `<ProjectReference Include="...Origin.X.csproj" />` paths to match.
4. Updating `Projects.Origin_AppHost` references in
   `tests/Origin.FunctionalTests/OriginAppFixture.cs` and
   `tests/Origin.IntegrationTests/PostgresAppFixture.cs`.
