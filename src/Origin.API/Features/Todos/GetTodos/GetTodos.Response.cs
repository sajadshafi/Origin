namespace Origin.API.Features.Todos.GetTodos;

public record GetTodosResponse(Guid Id, string Title, bool IsCompleted);
