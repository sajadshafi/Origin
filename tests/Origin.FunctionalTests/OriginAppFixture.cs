using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using Aspire.Hosting.Testing;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Origin.Infrastructure.Identity;
using Origin.Infrastructure.Persistence;

namespace Origin.FunctionalTests;

/// <summary>
/// Spins up the real Origin.AppHost (Postgres container + Origin.API) once per test run
/// via Aspire.Hosting.Testing, so functional tests exercise the actual application over
/// real HTTP against a real database - not an in-memory substitute. Requires Docker.
/// </summary>
public sealed class OriginAppFixture : IAsyncLifetime
{
    private DistributedApplication? _app;

    public HttpClient HttpClient { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        var appHost = await DistributedApplicationTestingBuilder.CreateAsync<Projects.Origin_AppHost>();

        appHost.Services.ConfigureHttpClientDefaults(clientBuilder =>
        {
            clientBuilder.AddStandardResilienceHandler();
        });

        _app = await appHost.BuildAsync();
        await _app.StartAsync();

        await _app.ResourceNotifications.WaitForResourceHealthyAsync(
            "origin-api",
            cancellationToken: new CancellationTokenSource(TimeSpan.FromMinutes(2)).Token);

        HttpClient = _app.CreateHttpClient("origin-api");
    }

    /// <summary>
    /// Assigns the Admin role directly against the real database backing this run - the
    /// only way for a functional test to obtain an Admin-authorized token, since
    /// registration only ever grants the baseline "User" role and there is deliberately
    /// no self-service role-elevation endpoint.
    /// </summary>
    public async Task PromoteToAdminAsync(string email)
    {
        var connectionString = await _app!.GetConnectionStringAsync("origindb");
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql(connectionString)
            .UseSnakeCaseNamingConvention()
            .Options;

        await using var dbContext = new ApplicationDbContext(options);
        var user = await dbContext.Users.SingleAsync(u => u.Email == email);
        var role = await dbContext.Roles.SingleAsync(r => r.Name == Roles.Admin);

        dbContext.Set<IdentityUserRole<Guid>>().Add(new IdentityUserRole<Guid> { UserId = user.Id, RoleId = role.Id });
        await dbContext.SaveChangesAsync();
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
public sealed class OriginAppCollection : ICollectionFixture<OriginAppFixture>
{
    public const string Name = "Origin App";
}
