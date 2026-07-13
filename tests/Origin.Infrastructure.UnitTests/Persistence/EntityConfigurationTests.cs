using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Origin.Domain.Todos;
using Origin.Infrastructure.Identity;
using Origin.Infrastructure.Persistence;

namespace Origin.Infrastructure.UnitTests.Persistence;

/// <summary>
/// Verifies the EF Core model itself (table/index names) without ever opening a
/// database connection - UseNpgsql only needs a syntactically valid connection string
/// to build the model.
/// </summary>
public class EntityConfigurationTests
{
    private static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql("Host=localhost;Database=origindb_test")
            .UseSnakeCaseNamingConvention()
            .Options;

        return new ApplicationDbContext(options);
    }

    [Theory]
    [InlineData(typeof(Todo), "todos")]
    [InlineData(typeof(ApplicationUser), "users")]
    [InlineData(typeof(ApplicationRole), "roles")]
    public void Entity_MapsToExpectedSnakeCaseTableName(Type entityType, string expectedTableName)
    {
        using var context = CreateContext();

        var table = context.Model.FindEntityType(entityType)!.GetTableName();

        table.Should().Be(expectedTableName);
    }

    [Fact]
    public void Todo_ColumnNames_AreSnakeCase()
    {
        using var context = CreateContext();

        var entity = context.Model.FindEntityType(typeof(Todo))!;
        var columnNames = entity.GetProperties().Select(p => p.GetColumnName()).ToList();

        columnNames.Should().Contain(["id", "title", "is_completed", "created_on", "modified_on"]);
    }

    [Fact]
    public void ApplicationUser_UserNameIndex_IsSnakeCase()
    {
        using var context = CreateContext();

        var entity = context.Model.FindEntityType(typeof(ApplicationUser))!;
        var indexNames = entity.GetIndexes().Select(i => i.GetDatabaseName()).ToList();

        indexNames.Should().Contain("ix_users_normalized_user_name");
        indexNames.Should().Contain("ix_users_normalized_email");
        indexNames.Should().NotContain("UserNameIndex");
        indexNames.Should().NotContain("EmailIndex");
    }

    [Fact]
    public void Todo_TitleColumn_HasConfiguredMaxLength()
    {
        using var context = CreateContext();

        var entity = context.Model.FindEntityType(typeof(Todo))!;
        var titleProperty = entity.GetProperties().Single(p => p.Name == nameof(Todo.Title));

        titleProperty.GetMaxLength().Should().Be(TodoConstants.MaxTitleLength);
    }
}
