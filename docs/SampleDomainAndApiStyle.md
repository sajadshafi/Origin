# Sample domain: Todo, and the dual API-style template mechanism

## What changed

- The original sample domain (`Products` as Minimal API endpoints, `Suppliers` as an MVC
  controller) was removed entirely - Domain entities, API features, EF configurations,
  migrations, and tests.
- A single, deliberately minimal `Todo` feature (`src/Origin.Domain/Todos/`,
  `src/Origin.API/Features/Todos/`) replaces both. It's the only sample domain this template
  ships.
- The `Suppliers` role was renamed to `Manager` (`Origin.Infrastructure.Identity.Roles`,
  `PolicyNames.RequireManager`) - it was a generic "elevated but not full-admin" role tier,
  not actually tied to the removed Suppliers feature, so it survived the domain change under
  a name that doesn't imply an e-commerce/supplier-chain context.
- The Todo feature ships **both** presentation styles Products/Suppliers used to demonstrate
  separately - a Minimal API `IEndpoint` per operation
  (`Features/Todos/{Operation}/{Operation}.Endpoint.cs`) and a single MVC controller
  (`Features/Todos/Controller/Todos.Controller.cs`) - gated by a `USE_CONTROLLERS` compiler
  constant so only one is ever compiled into a given build. This is the same technique the
  official ASP.NET Core `webapi` template uses for its own `--use-controllers` switch.
- `.template.config/template.json` makes this repository installable as a `dotnet new`
  template (`dotnet new install .`, then `dotnet new origin`) with an `ApiStyle` choice
  parameter that both sets `USE_CONTROLLERS` and physically excludes the unused style's
  files from the generated output - so a generated project never contains dead code for the
  style you didn't pick.

## Why

Shipping Products + Suppliers as the permanent sample domain made every generated project
look like an e-commerce starter kit, which is misleading for a general-purpose
architecture template - most consumers don't want to explain away a `Product`/`Supplier`
domain that has nothing to do with their actual application. `Todo` is domain-neutral,
universally understood, and small enough to delete without "making a fuss" once its
patterns have been copied into a real feature.

The dual-style toggle (rather than picking one style permanently, as Products/Suppliers
implicitly did) exists because "prove the architecture isn't tied to Minimal APIs or MVC"
was the whole point of having two sample features before - collapsing to one feature
would have lost that proof unless the *one* feature could still demonstrate both styles.
Making it a build-time/generation-time choice, instead of always shipping both active at
once, avoids a genuine problem: both styles mapping the same routes (`/api/v1/todos`)
simultaneously would throw an ambiguous-route exception at startup.

## How it works

- **Raw git clone / GitHub "Use this template" (no `dotnet new`)**: `USE_CONTROLLERS` is
  undefined by default (`Origin.API.csproj`), so the Minimal API `.Endpoint.cs` files
  compile and the MVC `Todos.Controller.cs` file's `#if USE_CONTROLLERS` guard compiles it
  out entirely. Both files physically exist in the repository, but only one produces IL -
  no route collision.
- **`dotnet new origin --ApiStyle controller`** (or `--ApiStyle minimal`, or the flag
  omitted entirely for the interactive choice prompt `dotnet new` shows for a required
  choice parameter with no default): the template engine's `sources[].modifiers[]`
  conditions in `.template.config/template.json` physically delete the *other* style's
  files from the generated output, and a `generated`/`switch` symbol sets
  `Origin.API.csproj`'s `DefineConstants` to `USE_CONTROLLERS` (or leaves it empty) to
  match - so the generated project both compiles correctly *and* contains zero unused
  files for the style you didn't pick.
- The CLI flag `dotnet new` actually derives from the `ApiStyle` symbol is `--ApiStyle`
  (PascalCase, matching the symbol's JSON key) - not `--api-style`. The template engine
  derives the flag directly from the symbol name, and the symbol name has to stay a valid
  identifier (no hyphens) because `UseControllers`/`ApiStyleDefineConstants` reference it
  inside C++-style boolean expressions, where a hyphen would parse as subtraction.

## How to apply / notes for future changes

- Copy `Features/Todos/`'s shape (Handler/Request/Response/Validator files unconditional;
  one `.Endpoint.cs` guarded by `#if !USE_CONTROLLERS`, or a controller action guarded by
  `#if USE_CONTROLLERS`) if you add a second feature that should also support both
  presentation styles. Most real features don't need this - Todo keeps it because it's the
  one place the template demonstrates the technique.
- If you add a new file that should only exist for one `ApiStyle` choice, add a matching
  `exclude` entry to the appropriate `modifiers` block in `.template.config/template.json`,
  and gate its content with the equivalent `#if`/`#if !` guard for raw-clone
  buildability.
- After using this template to remove Todo, also remove its migration column (`todos`
  table) via a new EF Core migration - don't hand-edit the checked-in `InitialCreate`
  migration.
