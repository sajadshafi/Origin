namespace Origin.API.Features.Todos.CreateTodo;

public record CreateTodoResponse(Guid Id, string Title, bool IsCompleted);
