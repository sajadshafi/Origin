using FluentAssertions;
using Origin.API.Features.Todos.CreateTodo;
using Origin.API.UnitTests.TestHelpers;

namespace Origin.API.UnitTests.Features.Todos;

public class CreateTodoHandlerTests
{
    private static CreateTodoHandler CreateHandler(Origin.Infrastructure.Persistence.ApplicationDbContext dbContext) =>
        new(dbContext, new CreateTodoValidator());

    [Fact]
    public async Task HandleAsync_WithValidTitle_CreatesTodoAndPersistsIt()
    {
        await using var dbContext = InMemoryDbContextFactory.Create();
        var handler = CreateHandler(dbContext);

        var result = await handler.HandleAsync(new CreateTodoRequest("Buy milk"), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Title.Should().Be("Buy milk");
        result.Value.IsCompleted.Should().BeFalse();
        dbContext.Todos.Should().ContainSingle(t => t.Title == "Buy milk");
    }

    [Fact]
    public async Task HandleAsync_WithEmptyTitle_ReturnsValidationErrorWithoutPersisting()
    {
        await using var dbContext = InMemoryDbContextFactory.Create();
        var handler = CreateHandler(dbContext);

        var result = await handler.HandleAsync(new CreateTodoRequest(""), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        dbContext.Todos.Should().BeEmpty();
    }
}
