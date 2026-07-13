namespace Origin.API.Features.Todos.Shared;

public static class TodoErrors
{
    public static readonly Error NotFound = Error.NotFound("Todo.NotFound", "The todo was not found.");
}
