## What does this PR do?

<!-- Describe the change and why it's needed. Link any related issue. -->

Fixes #

## Type of change

- [ ] Bug fix
- [ ] New feature (new Vertical Slice / feature operation)
- [ ] Documentation
- [ ] Refactor (no behavior change)
- [ ] Chore / tooling

## Architecture checklist

- [ ] Follows the existing `{Operation}.Endpoint/.Handler/.Request/.Response/.Validator.cs`
      naming convention (if adding/changing a feature operation)
- [ ] Handlers return `Result`/`Result<T>`, not `bool`/`null`/a raw HTTP type
- [ ] No Repository/Unit-of-Work, mediator library, generic pipeline, or business logic
      added to `Origin.SharedKernel`
- [ ] `Origin.Domain` still has no ASP.NET Core / EF Core references
- [ ] New feature requires no manual DI registration (relies on the existing reflection scan)

## Testing

- [ ] Added/updated tests in the appropriate project (`Origin.Domain.UnitTests` /
      `Origin.API.UnitTests` / `Origin.Infrastructure.UnitTests` / `Origin.IntegrationTests` /
      `Origin.FunctionalTests`)
- [ ] `dotnet build` passes locally
- [ ] Unit test projects pass locally (`dotnet test` on the three `*.UnitTests` projects)

## Screenshots (UI changes only)

<!-- Before/after screenshots if this touches Origin.UI -->
