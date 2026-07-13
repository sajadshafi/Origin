namespace Origin.API.Features.Todos.UpdateTodo;

public record UpdateTodoResponse(Guid Id, string Title, bool IsCompleted);
