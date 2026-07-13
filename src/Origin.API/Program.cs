using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Origin.API.DependencyInjection;
using Origin.API.Middlewares;
using Origin.API.OpenApi;
using Origin.Infrastructure;
using Origin.Infrastructure.Identity;
using Origin.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services
    .AddOrigin()
    .AddInfrastructure(builder.Configuration)
    .AddOriginOpenApi()
    .AddOriginCors(builder.Configuration);

// MVC controllers - only present when the sample Todo feature was generated in
// "controller" style (USE_CONTROLLERS). Discovered by ASP.NET Core's own controller
// discovery - separate from AddOrigin()'s IEndpoint/IHandler/validator reflection scan.
// Harmless no-op when no controllers exist (Minimal API style).
builder.Services.AddControllers();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    app.UseOriginOpenApi();

    // Development convenience only: apply pending migrations.
    using var migrationScope = app.Services.CreateScope();
    var dbContext = migrationScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await dbContext.Database.MigrateAsync();
}

// Role seeding runs in every environment (not just Development) - the RequireAdmin/
// RequireManager/RequireUser authorization policies depend on these roles existing,
// and it is idempotent/cheap enough to run on every startup.
using (var roleSeedScope = app.Services.CreateScope())
{
    var roleManager = roleSeedScope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
    await IdentitySeeder.SeedRolesAsync(roleManager);
    await IdentitySeeder.SeedSuperAdminUserAsync(
        roleSeedScope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>(),
        roleManager
    );
}

app.UseExceptionHandler();

if (app.Environment.IsProduction())
{
    app.UseHttpsRedirection();
}

app.UseCors(OriginCorsServiceCollectionExtensions.OriginUiPolicyName);

app.UseAuthentication();
app.UseAuthorization();

app.MapOriginEndpoints();
app.MapControllers();

app.Run();

public partial class Program;
