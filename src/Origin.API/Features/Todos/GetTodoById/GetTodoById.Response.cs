namespace Origin.API.Features.Todos.GetTodoById;

public record GetTodoByIdResponse(Guid Id, string Title, bool IsCompleted);
