using Microsoft.EntityFrameworkCore;
using Origin.Infrastructure.Persistence;

namespace Origin.API.UnitTests.TestHelpers;

/// <summary>
/// Creates an isolated in-memory <see cref="ApplicationDbContext"/> per test. Handler
/// unit tests exercise LINQ/EF Core query shape and persistence orchestration only -
/// provider-specific behavior (Postgres naming, constraints) is covered by
/// Origin.Infrastructure.Tests and the functional test suite instead.
/// </summary>
internal static class InMemoryDbContextFactory
{
    public static ApplicationDbContext Create()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }
}
