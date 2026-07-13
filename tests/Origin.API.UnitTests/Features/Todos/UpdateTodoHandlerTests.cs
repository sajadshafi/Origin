using FluentAssertions;
using Origin.API.Features.Todos.UpdateTodo;
using Origin.API.UnitTests.TestHelpers;
using Origin.Domain.Todos;
using TodoErrors = Origin.API.Features.Todos.Shared.TodoErrors;

namespace Origin.API.UnitTests.Features.Todos;

public class UpdateTodoHandlerTests
{
    private static UpdateTodoHandler CreateHandler(Origin.Infrastructure.Persistence.ApplicationDbContext dbContext) =>
        new(dbContext, new UpdateTodoValidator());

    [Fact]
    public async Task HandleAsync_WithValidRequest_RenamesAndCompletesTodo()
    {
        await using var dbContext = InMemoryDbContextFactory.Create();
        var todo = Todo.Create(new TodoDefinition("Buy milk")).Value;
        dbContext.Todos.Add(todo);
        await dbContext.SaveChangesAsync();

        var handler = CreateHandler(dbContext);
        var request = new UpdateTodoRequest(todo.Id, "Buy oat milk", true);

        var result = await handler.HandleAsync(request, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Title.Should().Be("Buy oat milk");
        result.Value.IsCompleted.Should().BeTrue();
    }

    [Fact]
    public async Task HandleAsync_WithUnknownId_ReturnsNotFound()
    {
        await using var dbContext = InMemoryDbContextFactory.Create();
        var handler = CreateHandler(dbContext);
        var request = new UpdateTodoRequest(Guid.NewGuid(), "Buy milk", false);

        var result = await handler.HandleAsync(request, CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(TodoErrors.NotFound);
    }

    [Fact]
    public async Task HandleAsync_SetIsCompletedFalse_ReopensTodo()
    {
        await using var dbContext = InMemoryDbContextFactory.Create();
        var todo = Todo.Create(new TodoDefinition("Buy milk")).Value;
        todo.Complete();
        dbContext.Todos.Add(todo);
        await dbContext.SaveChangesAsync();

        var handler = CreateHandler(dbContext);
        var request = new UpdateTodoRequest(todo.Id, "Buy milk", false);

        var result = await handler.HandleAsync(request, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.IsCompleted.Should().BeFalse();
    }

    [Fact]
    public async Task HandleAsync_WithEmptyTitle_ReturnsValidationErrorWithoutChangingState()
    {
        await using var dbContext = InMemoryDbContextFactory.Create();
        var todo = Todo.Create(new TodoDefinition("Buy milk")).Value;
        dbContext.Todos.Add(todo);
        await dbContext.SaveChangesAsync();

        var handler = CreateHandler(dbContext);
        var request = new UpdateTodoRequest(todo.Id, "", true);

        var result = await handler.HandleAsync(request, CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        (await dbContext.Todos.FindAsync(todo.Id))!.Title.Should().Be("Buy milk");
    }
}
