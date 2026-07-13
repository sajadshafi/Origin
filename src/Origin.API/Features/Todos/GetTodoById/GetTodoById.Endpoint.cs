#if !USE_CONTROLLERS
namespace Origin.API.Features.Todos.GetTodoById;

public class GetTodoByIdEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/todos/{id:guid}", async (
            Guid id,
            [FromServices] GetTodoByIdHandler handler,
            CancellationToken cancellationToken) =>
        {
            var request = new GetTodoByIdRequest(id);
            var result = await handler.HandleAsync(request, cancellationToken);
            return result.IsSuccess
                ? TypedResults.Ok(result.Value)
                : result.ToProblem();
        })
        .WithName("GetTodoById")
        .WithTags("Todos")
        .RequireAuthorization(PolicyNames.RequireUser);
    }
}
#endif
