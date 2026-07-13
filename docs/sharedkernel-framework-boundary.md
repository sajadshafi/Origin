# Origin.SharedKernel is now actually framework-agnostic

## What changed

- `IEndpoint`, `EndpointRegistration` (`AddOriginEndpoints`/`MapOriginEndpoints`),
  `ResultExtensions`, and `MvcResultExtensions` moved out of `Origin.SharedKernel` into
  `Origin.API` (`Origin.API.Abstractions.IEndpoint`,
  `Origin.API.DependencyInjection.EndpointRegistration`,
  `Origin.API.Extensions.ResultExtensions`/`MvcResultExtensions`).
- `Origin.SharedKernel.csproj`'s `<FrameworkReference Include="Microsoft.AspNetCore.App" />`
  was removed entirely and replaced with a plain
  `Microsoft.Extensions.DependencyInjection.Abstractions` `PackageReference` (needed by
  `HandlerRegistration`/`ValidatorRegistration`, which only touch `IServiceCollection`,
  not ASP.NET Core itself).
- `MvcResultExtensions.ToActionResult<TValue>` gained an optional `createdLocation`
  parameter so MVC controllers can return `201 Created` with a `Location` header the same
  way Minimal API endpoints already did via `TypedResults.Created(...)` - this fixed
  `SuppliersController.CreateAsync` previously returning `200 OK` for a create operation.

## Why

`Origin.SharedKernel` referenced `Microsoft.AspNetCore.App` (the entire ASP.NET Core
framework) via `FrameworkReference`, which - because `Origin.Domain` depends on
`Origin.SharedKernel` - meant the framework reference was transitively available to
`Origin.Domain` too. That contradicted this file's own claim that `Origin.Domain` has
"No ASP.NET Core, no EF Core, no HTTP" and that `Origin.SharedKernel` is
"framework-agnostic." Nothing in `Origin.Domain` actually used ASP.NET Core types, but the
project reference made it possible, and the boundary wasn't enforced at the level that
matters (project references), only by convention.

## How to apply / notes for future changes

- `Origin.SharedKernel` must never gain a `PackageReference`/`FrameworkReference` to
  anything under the `Microsoft.AspNetCore.*` or `Microsoft.EntityFrameworkCore.*`
  namespaces. If a new cross-cutting concern needs ASP.NET Core types (a new
  `IResult`/`IActionResult` extension, a new `IEndpoint`-like marker), it belongs in
  `Origin.API`, not `Origin.SharedKernel`, even if it feels "shared" across features -
  every current consumer of `IEndpoint`/`ResultExtensions`/`MvcResultExtensions` already
  lives inside `Origin.API`, so nothing was actually lost by moving them.
- `Origin.SharedKernel.Abstractions.IHandler`, `IDomainEventDispatcher`,
  `IDomainEventHandler<T>`, `IEmailService`, and `IModule` stay in `Origin.SharedKernel` -
  none of them reference ASP.NET Core.
- `Origin.SharedKernel.Entities.BaseEntity<TId>.CreatedOn`/`ModifiedOn` are now
  `{ get; private set; }` instead of `{ get; set; }`. EF Core still writes them via
  `entry.Property(nameof(IEntity.CreatedOn)).CurrentValue = ...` in
  `AuditingInterceptor` (EF's change-tracker-based property access works regardless of
  CLR accessibility), so this is a pure encapsulation fix with no persistence impact -
  application code just can no longer overwrite audit timestamps directly.
