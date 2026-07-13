using Origin.API.Features.Todos.Shared;

namespace Origin.API.Features.Todos.DeleteTodo;

public class DeleteTodoHandler(ApplicationDbContext dbContext) : IHandler
{
    public async Task<Result> HandleAsync(
        DeleteTodoRequest request,
        CancellationToken cancellationToken = default)
    {
        var todo = await dbContext.Todos
            .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);

        if (todo is null)
        {
            return Result.Failure(TodoErrors.NotFound);
        }

        dbContext.Todos.Remove(todo);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
