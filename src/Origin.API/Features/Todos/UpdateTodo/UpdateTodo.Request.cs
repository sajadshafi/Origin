namespace Origin.API.Features.Todos.UpdateTodo;

public record UpdateTodoRequest(Guid Id, string Title, bool IsCompleted);
