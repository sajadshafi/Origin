# Handler Pattern

`IHandler` is a **pure marker interface**:

```csharp
public interface IHandler;
```

It declares no members. A handler implements it and defines its own
`HandleAsync(TRequest, CancellationToken)` method with whatever request/response types it
needs. There is no generic `IHandler<TRequest, TResponse>` contract, no dispatcher, and no
MediatR-style indirection.

## Why not MediatR / a generic dispatcher?

A mediator library buys you a uniform `Send(request)` call site, at the cost of: an extra
layer of indirection between "call site" and "the code that runs," a generic pipeline
mechanism if you want cross-cutting concerns (logging, validation, transactions), and often
a registration/assembly-scanning step per handler anyway. Origin skips the indirection
entirely - callers inject and invoke the concrete handler type directly, so "what runs when
I call this" is always one `Ctrl+Click` away, not resolved through a runtime dispatch table.

## Registration

Handlers are registered by **concrete type**, once, via reflection
(`HandlerRegistration.AddOriginHandlers`, invoked from `Program.cs`'s `AddOrigin()`):

```csharp
foreach (var handlerType in AssemblyScanner.GetConcreteTypesAssignableTo(typeof(IHandler), assembly))
{
    services.AddScoped(handlerType);
}
```

No manual `services.AddScoped<CreateTodoHandler>()` line is needed for a new handler -
implementing `IHandler` is enough.

## Usage

Handlers are injected and invoked by their **concrete type** everywhere - Minimal API
endpoints and MVC controller actions alike. The sample `Todo` feature ships both, gated by
a compiler constant so only one exists in a given build (see
[`SampleDomainAndApiStyle.md`](SampleDomainAndApiStyle.md)) - the handler itself
(`CreateTodoHandler`) is identical either way:

```csharp
// Minimal API endpoint
app.MapPost("/api/v1/todos", async (
    CreateTodoRequest request,
    [FromServices] CreateTodoHandler handler,
    CancellationToken cancellationToken) =>
{
    var result = await handler.HandleAsync(request, cancellationToken);
    return result.IsSuccess ? TypedResults.Created(...) : result.ToProblem();
});

// MVC controller action
[HttpPost]
public async Task<IActionResult> CreateAsync(
    [FromBody] CreateTodoRequest request,
    [FromServices] CreateTodoHandler handler,
    CancellationToken cancellationToken)
{
    var result = await handler.HandleAsync(request, cancellationToken);
    return result.ToActionResult();
}
```

## What a handler does

A handler orchestrates a single operation, in order:

1. **Validate** the request via an injected `IValidator<TRequest>`, as the handler's own
   first step - there is no separate validation pipeline/behavior.
2. **Map** the request to a Domain Definition (a plain record).
3. **Call** the entity's factory method (`Todo.Create(...)`) or behavior method
   (`todo.Rename(...)`), which returns `Result`/`Result<T>`.
4. **Persist** via `DbContext` if the domain operation succeeded.
5. **Map** the entity to a Response (via Mapster) and return `Result.Success(response)`.

Handlers never touch `HttpContext` - that stays entirely in the endpoint/controller.

## Adding a new handler

1. Create `Features/{Feature}/{Operation}/{Operation}.Handler.cs` implementing `IHandler`.
2. Add matching `.Request.cs` / `.Response.cs` / `.Validator.cs` / `.Endpoint.cs` (or a
   controller action) in the same folder.
3. That's it - no DI registration step. See [`VerticalSlice.md`](VerticalSlice.md) for the
   full file layout.
