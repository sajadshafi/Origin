using FluentAssertions;
using Origin.API.Features.Todos.DeleteTodo;
using Origin.API.UnitTests.TestHelpers;
using Origin.Domain.Todos;
using TodoErrors = Origin.API.Features.Todos.Shared.TodoErrors;

namespace Origin.API.UnitTests.Features.Todos;

public class DeleteTodoHandlerTests
{
    [Fact]
    public async Task HandleAsync_WithExistingId_RemovesTodo()
    {
        await using var dbContext = InMemoryDbContextFactory.Create();
        var todo = Todo.Create(new TodoDefinition("Buy milk")).Value;
        dbContext.Todos.Add(todo);
        await dbContext.SaveChangesAsync();

        var handler = new DeleteTodoHandler(dbContext);
        var result = await handler.HandleAsync(new DeleteTodoRequest(todo.Id), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        dbContext.Todos.Should().BeEmpty();
    }

    [Fact]
    public async Task HandleAsync_WithUnknownId_ReturnsNotFound()
    {
        await using var dbContext = InMemoryDbContextFactory.Create();
        var handler = new DeleteTodoHandler(dbContext);

        var result = await handler.HandleAsync(new DeleteTodoRequest(Guid.NewGuid()), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(TodoErrors.NotFound);
    }
}
