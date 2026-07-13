#if !USE_CONTROLLERS
namespace Origin.API.Features.Todos.GetTodos;

public class GetTodosEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/todos", async (
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            [FromServices] GetTodosHandler handler,
            CancellationToken cancellationToken) =>
        {
            var request = new GetTodosRequest(page ?? 1, pageSize ?? 10);
            var result = await handler.HandleAsync(request, cancellationToken);
            return result.IsSuccess
                ? TypedResults.Ok(result.Value)
                : result.ToProblem();
        })
        .WithName("GetTodos")
        .WithTags("Todos")
        .RequireAuthorization(PolicyNames.RequireUser);
    }
}
#endif
