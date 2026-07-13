using Origin.API.Features.Todos.CreateTodo;
using Origin.API.Features.Todos.GetTodoById;
using Origin.API.Features.Todos.GetTodos;
using Origin.API.Features.Todos.UpdateTodo;
using Origin.Domain.Todos;

namespace Origin.API.Features.Todos.Shared;

public class TodoMappings : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Todo, CreateTodoResponse>();
        config.NewConfig<Todo, UpdateTodoResponse>();
        config.NewConfig<Todo, GetTodoByIdResponse>();
        config.NewConfig<Todo, GetTodosResponse>();
    }
}
