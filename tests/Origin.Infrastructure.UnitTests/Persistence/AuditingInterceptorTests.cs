using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Origin.Domain.Todos;
using Origin.Infrastructure.Persistence;
using Origin.Infrastructure.Persistence.Interceptors;

namespace Origin.Infrastructure.UnitTests.Persistence;

/// <summary>
/// Verifies AuditingInterceptor stamps CreatedOn/ModifiedOn on both the async
/// (SaveChangesAsync) and sync (SaveChanges) entry points - the sync override was
/// previously missing, silently skipping audit stamps for any synchronous SaveChanges() call.
/// </summary>
public class AuditingInterceptorTests
{
    private static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .AddInterceptors(new AuditingInterceptor())
            .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task SaveChangesAsync_OnNewEntity_StampsCreatedOn()
    {
        await using var dbContext = CreateContext();
        var todo = Todo.Create(new TodoDefinition("Buy milk")).Value;
        dbContext.Todos.Add(todo);

        await dbContext.SaveChangesAsync();

        todo.CreatedOn.Should().NotBe(default);
        todo.ModifiedOn.Should().BeNull();
    }

    [Fact]
    public void SaveChanges_OnNewEntity_StampsCreatedOn()
    {
        using var dbContext = CreateContext();
        var todo = Todo.Create(new TodoDefinition("Buy milk")).Value;
        dbContext.Todos.Add(todo);

        dbContext.SaveChanges();

        todo.CreatedOn.Should().NotBe(default);
    }

    [Fact]
    public void SaveChanges_OnModifiedEntity_StampsModifiedOn()
    {
        using var dbContext = CreateContext();
        var todo = Todo.Create(new TodoDefinition("Buy milk")).Value;
        dbContext.Todos.Add(todo);
        dbContext.SaveChanges();

        todo.Rename("Buy oat milk");
        dbContext.SaveChanges();

        todo.ModifiedOn.Should().NotBeNull();
    }

    [Fact]
    public async Task SaveChangesAsync_OnModifiedEntity_StampsModifiedOn()
    {
        await using var dbContext = CreateContext();
        var todo = Todo.Create(new TodoDefinition("Buy milk")).Value;
        dbContext.Todos.Add(todo);
        await dbContext.SaveChangesAsync();

        todo.Rename("Buy oat milk");
        await dbContext.SaveChangesAsync();

        todo.ModifiedOn.Should().NotBeNull();
    }
}
