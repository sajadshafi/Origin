using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Origin.Domain.Todos;

namespace Origin.IntegrationTests;

/// <summary>
/// Verifies the EF Core model behaves correctly against a real Postgres instance -
/// migrations apply and the snake_case-mapped schema round-trips a real entity.
/// </summary>
[Collection(PostgresCollection.Name)]
public class TodoPersistenceTests(PostgresAppFixture fixture)
{
    [Fact]
    public async Task MigrateAsync_AppliesCleanlyAgainstRealPostgres()
    {
        await using var dbContext = fixture.CreateDbContext();

        var act = async () => await dbContext.Database.MigrateAsync();

        await act.Should().NotThrowAsync();
    }

    [Fact]
    public async Task AddTodo_PersistsAndRoundTripsThroughRealDatabase()
    {
        await using var dbContext = fixture.CreateDbContext();
        await dbContext.Database.MigrateAsync();

        var todo = Todo.Create(new TodoDefinition($"Integration todo {Guid.NewGuid():N}")).Value;
        dbContext.Todos.Add(todo);
        await dbContext.SaveChangesAsync();

        await using var readContext = fixture.CreateDbContext();
        var fetched = await readContext.Todos.AsNoTracking().FirstAsync(t => t.Id == todo.Id);

        fetched.Title.Should().Be(todo.Title);
        fetched.CreatedOn.Should().NotBe(default);
    }
}
