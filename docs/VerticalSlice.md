# Vertical Slice Architecture

Each business feature lives entirely under `src/Origin.API/Features/{Feature}/{Operation}/`,
one folder per operation, instead of being split across technical layers
(`Controllers/`, `Services/`, `Repositories/`, `DTOs/`). Everything needed to understand or
change one operation lives in one place.

## File layout

```
Features/
  Todos/
    CreateTodo/
      CreateTodo.Endpoint.cs     Minimal API route + Result -> HTTP mapping (#if !USE_CONTROLLERS)
      CreateTodo.Handler.cs      Orchestration (validate, call Domain, persist, map)
      CreateTodo.Request.cs      Input DTO
      CreateTodo.Response.cs     Output DTO
      CreateTodo.Validator.cs    FluentValidation rules
    UpdateTodo/
      ...
    Controller/
      Todos.Controller.cs        MVC controller for the whole feature (#if USE_CONTROLLERS)
    Shared/
      Todo.Errors.cs             Feature-level Error instances
      Todo.Mappings.cs           Mapster IRegister config
```

Shared feature-level concerns (errors, Mapster config) live in `{Feature}/Shared/` - not
duplicated per operation, not hoisted into a cross-feature shared folder. The `Controller/`
folder plus per-operation `.Endpoint.cs` files existing side by side is specific to `Todos/` -
see [`SampleDomainAndApiStyle.md`](SampleDomainAndApiStyle.md) for why (only one style ever
compiles into a given build).

## Why this instead of layered folders

A layered structure (`Controllers/TodosController.cs`,
`Services/TodoService.cs`, `Repositories/TodoRepository.cs`,
`DTOs/CreateTodoDto.cs`) scatters one change across four folders and forces you to guess
at a class name to navigate there. A vertical slice puts the whole operation in one folder,
so adding, understanding, or removing a feature touches one place. See
[`Architecture.md`](Architecture.md) for how this combines with Clean Architecture's
dependency-direction discipline.

## Adding a new feature end-to-end

1. Create `Features/{NewFeature}/{Operation}/` with the five files above (a single
   `.Endpoint.cs` or a controller action - not both, unless you deliberately want the
   dual-style demonstration `Todos/` uses).
2. Add a `Domain.{Aggregate}` entity under `src/Origin.Domain/{Aggregate}/` if the feature
   introduces a new business concept (factory method + behavior methods returning `Result`).
3. Add an `IEntityTypeConfiguration<T>` under
   `src/Origin.Infrastructure/Persistence/EntityConfigurations/{Aggregate}/` and a migration
   via `./add-migration.sh {Name}` / `./Add-Migration.ps1 -Name {Name}` (see
   [`Scripts.md`](Scripts.md)), or the raw `dotnet ef migrations add ...` command.
4. No manual DI registration is needed - the endpoint, handler, and validator are picked up
   automatically by the reflection scan (see [`HandlerPattern.md`](HandlerPattern.md)).
5. Add tests to `tests/Origin.Domain.UnitTests` (entity behavior) and
   `tests/Origin.API.UnitTests` (handler/validator behavior).

The `Todos/` feature is intentionally the smallest possible worked example of this exact
process - copy its shape (minus the dual-style toggle, unless you want it) for your own
first feature, then delete `Todos/` once you've internalized the pattern.

## Presentation style per feature

A feature is normally either all-Minimal-API (`IEndpoint` per operation) or all-MVC (one
controller) - never mixed within a single feature. `Todos/` is the one deliberate exception,
supporting both behind a compile-time switch specifically to prove the two styles are
interchangeable; see [`SampleDomainAndApiStyle.md`](SampleDomainAndApiStyle.md). Both styles
convert the same `Result`/`Result<T>` to HTTP the same way; see
[`ResultPattern.md`](ResultPattern.md).
