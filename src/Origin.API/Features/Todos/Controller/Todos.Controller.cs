#if USE_CONTROLLERS
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Origin.API.Extensions;
using Origin.API.Features.Todos.CreateTodo;
using Origin.API.Features.Todos.DeleteTodo;
using Origin.API.Features.Todos.GetTodoById;
using Origin.API.Features.Todos.GetTodos;
using Origin.API.Features.Todos.UpdateTodo;
using Origin.Infrastructure.Authentication;

namespace Origin.API.Features.Todos.Controller;

/// <summary>
/// Route-only update body - the id lives exactly once, in the route, not duplicated into
/// the request payload.
/// </summary>
public record UpdateTodoBody(string Title, bool IsCompleted);

/// <summary>
/// MVC-controller presentation for the sample Todo feature (selected via
/// `dotnet new origin --api-style controller` - see .template.config/template.json). Sits
/// on the identical Domain/Handler/Result/validation pipeline as the Minimal API
/// (`Features/Todos/{Operation}/{Operation}.Endpoint.cs`) version this template also ships -
/// only one of the two is present in any given generated project.
/// </summary>
[ApiController]
[Authorize(Policy = PolicyNames.RequireUser)]
[Route("api/v1/[controller]")]
public class TodosController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateAsync(
        [FromBody] CreateTodoRequest request,
        [FromServices] CreateTodoHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(request, cancellationToken);
        return result.ToActionResult(result.IsSuccess ? $"/api/v1/todos/{result.Value.Id}" : null);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateAsync(
        Guid id,
        [FromBody] UpdateTodoBody body,
        [FromServices] UpdateTodoHandler handler,
        CancellationToken cancellationToken)
    {
        var request = new UpdateTodoRequest(id, body.Title, body.IsCompleted);
        var result = await handler.HandleAsync(request, cancellationToken);
        return result.ToActionResult();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteAsync(
        Guid id,
        [FromServices] DeleteTodoHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new DeleteTodoRequest(id), cancellationToken);
        return result.ToActionResult();
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetByIdAsync(
        Guid id,
        [FromServices] GetTodoByIdHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new GetTodoByIdRequest(id), cancellationToken);
        return result.ToActionResult();
    }

    [HttpGet]
    public async Task<IActionResult> GetListAsync(
        [FromQuery] int page,
        [FromQuery] int pageSize,
        [FromServices] GetTodosHandler handler,
        CancellationToken cancellationToken)
    {
        var request = new GetTodosRequest(page, pageSize);
        var result = await handler.HandleAsync(request, cancellationToken);
        return result.ToActionResult();
    }
}
#endif
