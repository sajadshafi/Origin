using Origin.Domain.Todos;

namespace Origin.API.Features.Todos.CreateTodo;

public class CreateTodoHandler(
    ApplicationDbContext dbContext,
    IValidator<CreateTodoRequest> validator) : IHandler
{
    public async Task<Result<CreateTodoResponse>> HandleAsync(
        CreateTodoRequest request,
        CancellationToken cancellationToken = default)
    {
        // 1. Input Validation
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                .Select(e => Error.Validation(e.PropertyName, e.ErrorMessage));
            return Result.Failure<CreateTodoResponse>(errors);
        }

        // 2. Domain Entity Creation
        var todoResult = Todo.Create(new TodoDefinition(request.Title));
        if (todoResult.IsFailure)
        {
            return Result.Failure<CreateTodoResponse>(todoResult.Errors);
        }

        // 3. Persistence
        var todo = todoResult.Value;
        dbContext.Todos.Add(todo);
        await dbContext.SaveChangesAsync(cancellationToken);

        // 4. Mapping
        var response = todo.Adapt<CreateTodoResponse>();
        return Result.Success(response);
    }
}
