using FluentAssertions;
using Origin.API.Features.Todos.GetTodos;
using Origin.API.UnitTests.TestHelpers;
using Origin.Domain.Todos;

namespace Origin.API.UnitTests.Features.Todos;

public class GetTodosHandlerTests
{
    private static async Task SeedAsync(Origin.Infrastructure.Persistence.ApplicationDbContext dbContext, int count)
    {
        for (var i = 0; i < count; i++)
        {
            dbContext.Todos.Add(Todo.Create(new TodoDefinition($"Todo {i:D2}")).Value);
        }

        await dbContext.SaveChangesAsync();
    }

    [Fact]
    public async Task HandleAsync_ReturnsRequestedPageSize()
    {
        await using var dbContext = InMemoryDbContextFactory.Create();
        await SeedAsync(dbContext, 15);

        var handler = new GetTodosHandler(dbContext);
        var result = await handler.HandleAsync(new GetTodosRequest(1, 10), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Items.Should().HaveCount(10);
        result.Value.TotalCount.Should().Be(15);
    }

    [Fact]
    public async Task HandleAsync_WithPageSizeAboveMax_ClampsToMaxPageSize()
    {
        await using var dbContext = InMemoryDbContextFactory.Create();
        await SeedAsync(dbContext, 3);

        var handler = new GetTodosHandler(dbContext);
        var result = await handler.HandleAsync(new GetTodosRequest(1, 10_000), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.PageSize.Should().Be(100);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task HandleAsync_WithNonPositivePage_NormalizesToFirstPage(int page)
    {
        await using var dbContext = InMemoryDbContextFactory.Create();
        await SeedAsync(dbContext, 3);

        var handler = new GetTodosHandler(dbContext);
        var result = await handler.HandleAsync(new GetTodosRequest(page, 10), CancellationToken.None);

        result.Value.Page.Should().Be(1);
        result.Value.Items.Should().HaveCount(3);
    }
}
