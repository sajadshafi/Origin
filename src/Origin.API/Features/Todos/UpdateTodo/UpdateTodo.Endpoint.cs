#if !USE_CONTROLLERS
namespace Origin.API.Features.Todos.UpdateTodo;

public record UpdateTodoBody(string Title, bool IsCompleted);

public class UpdateTodoEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/v1/todos/{id:guid}", async (
            Guid id,
            UpdateTodoBody body,
            [FromServices] UpdateTodoHandler handler,
            CancellationToken cancellationToken) =>
        {
            var request = new UpdateTodoRequest(id, body.Title, body.IsCompleted);
            var result = await handler.HandleAsync(request, cancellationToken);
            return result.IsSuccess
                ? TypedResults.Ok(result.Value)
                : result.ToProblem();
        })
        .WithName("UpdateTodo")
        .WithTags("Todos")
        .RequireAuthorization(PolicyNames.RequireUser);
    }
}
#endif
