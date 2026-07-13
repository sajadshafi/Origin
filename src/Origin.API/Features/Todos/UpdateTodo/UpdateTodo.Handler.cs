using Origin.API.Features.Todos.Shared;

namespace Origin.API.Features.Todos.UpdateTodo;

public class UpdateTodoHandler(
    ApplicationDbContext dbContext,
    IValidator<UpdateTodoRequest> validator) : IHandler
{
    public async Task<Result<UpdateTodoResponse>> HandleAsync(
        UpdateTodoRequest request,
        CancellationToken cancellationToken = default)
    {
        // 1. Input Validation
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                .Select(e => Error.Validation(e.PropertyName, e.ErrorMessage));
            return Result.Failure<UpdateTodoResponse>(errors);
        }

        // 2. Load Entity
        var todo = await dbContext.Todos
            .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);
        if (todo is null)
        {
            return Result.Failure<UpdateTodoResponse>(TodoErrors.NotFound);
        }

        // 3. Business Invariant Logic
        var renameResult = todo.Rename(request.Title);
        if (renameResult.IsFailure)
        {
            return Result.Failure<UpdateTodoResponse>(renameResult.Errors);
        }

        if (request.IsCompleted)
        {
            todo.Complete();
        }
        else
        {
            todo.Reopen();
        }

        // 4. Persistence
        await dbContext.SaveChangesAsync(cancellationToken);

        // 5. Mapping
        var response = todo.Adapt<UpdateTodoResponse>();
        return Result.Success(response);
    }
}
