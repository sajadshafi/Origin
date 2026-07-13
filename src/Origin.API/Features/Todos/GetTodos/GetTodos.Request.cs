namespace Origin.API.Features.Todos.GetTodos;

public record GetTodosRequest(int Page = 1, int PageSize = 10);
