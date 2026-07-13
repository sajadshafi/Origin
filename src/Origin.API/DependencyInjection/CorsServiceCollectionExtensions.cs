namespace Origin.API.DependencyInjection;

/// <summary>
/// Restricts browser access to the API to Origin.UI's own origin(s) (configured via the
/// "Cors:AllowedOrigins" section - defaults to the Aspire-orchestrated Vite dev server at
/// http://localhost:3000). No other frontend can call the API from a browser context.
/// </summary>
public static class OriginCorsServiceCollectionExtensions
{
    public const string OriginUiPolicyName = "OriginUI";

    public static IServiceCollection AddOriginCors(this IServiceCollection services, IConfiguration configuration)
    {
        var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();
        if (allowedOrigins is null or { Length: 0 })
        {
            allowedOrigins = ["http://localhost:3000"];
        }

        services.AddCors(options =>
        {
            options.AddPolicy(OriginUiPolicyName, policy =>
                policy.WithOrigins(allowedOrigins)
                      .AllowAnyHeader()
                      .AllowAnyMethod());
        });

        return services;
    }
}
