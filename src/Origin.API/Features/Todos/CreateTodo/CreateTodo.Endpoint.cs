#if !USE_CONTROLLERS
namespace Origin.API.Features.Todos.CreateTodo;

public class CreateTodoEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/todos", async (
            CreateTodoRequest request,
            [FromServices] CreateTodoHandler handler,
            CancellationToken cancellationToken) =>
        {
            var result = await handler.HandleAsync(request, cancellationToken);
            return result.IsSuccess
                ? TypedResults.Created($"/api/v1/todos/{result.Value.Id}", result.Value)
                : result.ToProblem();
        })
        .WithName("CreateTodo")
        .WithTags("Todos")
        .RequireAuthorization(PolicyNames.RequireUser);
    }
}
#endif
