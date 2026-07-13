using Origin.API.Features.Todos.Shared;

namespace Origin.API.Features.Todos.GetTodoById;

public class GetTodoByIdHandler(ApplicationDbContext dbContext) : IHandler
{
    public async Task<Result<GetTodoByIdResponse>> HandleAsync(
        GetTodoByIdRequest request,
        CancellationToken cancellationToken = default)
    {
        var todo = await dbContext.Todos
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);

        if (todo is null)
        {
            return Result.Failure<GetTodoByIdResponse>(TodoErrors.NotFound);
        }

        var response = todo.Adapt<GetTodoByIdResponse>();
        return Result.Success(response);
    }
}
