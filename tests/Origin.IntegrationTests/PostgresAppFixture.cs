using Aspire.Hosting;
using Aspire.Hosting.Testing;
using Microsoft.EntityFrameworkCore;
using Origin.Infrastructure.Persistence;

namespace Origin.IntegrationTests;

/// <summary>
/// Boots only the real Postgres resource from the actual Origin.AppHost (via
/// Aspire.Hosting.Testing) - not the API process itself - so these tests exercise the real
/// EF Core model, migrations, and Npgsql-specific behavior (unique constraints, snake_case
/// naming) against a real database. This sits between Origin.*.UnitTests (no database at
/// all, or EF Core's InMemory provider) and Origin.FunctionalTests (the full API process
/// over real HTTP). Requires Docker.
/// </summary>
public sealed class PostgresAppFixture : IAsyncLifetime
{
    private DistributedApplication? _app;
    private string _connectionString = string.Empty;

    public async Task InitializeAsync()
    {
        var appHost = await DistributedApplicationTestingBuilder.CreateAsync<Projects.Origin_AppHost>();
        _app = await appHost.BuildAsync();
        await _app.StartAsync();

        await _app.ResourceNotifications.WaitForResourceHealthyAsync(
            "postgres",
            cancellationToken: new CancellationTokenSource(TimeSpan.FromMinutes(2)).Token);

        _connectionString = await _app.GetConnectionStringAsync("origindb")
            ?? throw new InvalidOperationException("origindb connection string was not available.");
    }

    public ApplicationDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql(_connectionString)
            .UseSnakeCaseNamingConvention()
            .Options;

        return new ApplicationDbContext(options);
    }

    public async Task DisposeAsync()
    {
        if (_app is not null)
        {
            await _app.DisposeAsync();
        }
    }
}

[CollectionDefinition(Name)]
public sealed class PostgresCollection : ICollectionFixture<PostgresAppFixture>
{
    public const string Name = "Postgres";
}
