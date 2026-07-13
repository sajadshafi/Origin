using FluentAssertions;
using Origin.API.Features.Todos.GetTodoById;
using Origin.API.UnitTests.TestHelpers;
using Origin.Domain.Todos;
using TodoErrors = Origin.API.Features.Todos.Shared.TodoErrors;

namespace Origin.API.UnitTests.Features.Todos;

public class GetTodoByIdHandlerTests
{
    [Fact]
    public async Task HandleAsync_WithExistingId_ReturnsTodo()
    {
        await using var dbContext = InMemoryDbContextFactory.Create();
        var todo = Todo.Create(new TodoDefinition("Buy milk")).Value;
        dbContext.Todos.Add(todo);
        await dbContext.SaveChangesAsync();

        var handler = new GetTodoByIdHandler(dbContext);
        var result = await handler.HandleAsync(new GetTodoByIdRequest(todo.Id), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Title.Should().Be("Buy milk");
    }

    [Fact]
    public async Task HandleAsync_WithUnknownId_ReturnsNotFound()
    {
        await using var dbContext = InMemoryDbContextFactory.Create();
        var handler = new GetTodoByIdHandler(dbContext);

        var result = await handler.HandleAsync(new GetTodoByIdRequest(Guid.NewGuid()), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(TodoErrors.NotFound);
    }
}
