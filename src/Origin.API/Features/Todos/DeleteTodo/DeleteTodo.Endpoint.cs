#if !USE_CONTROLLERS
namespace Origin.API.Features.Todos.DeleteTodo;

public class DeleteTodoEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/v1/todos/{id:guid}", async (
            Guid id,
            [FromServices] DeleteTodoHandler handler,
            CancellationToken cancellationToken) =>
        {
            var request = new DeleteTodoRequest(id);
            var result = await handler.HandleAsync(request, cancellationToken);
            return result.IsSuccess
                ? TypedResults.NoContent()
                : result.ToProblem();
        })
        .WithName("DeleteTodo")
        .WithTags("Todos")
        .RequireAuthorization(PolicyNames.RequireUser);
    }
}
#endif
