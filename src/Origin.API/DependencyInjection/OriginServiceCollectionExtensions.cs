using System.Reflection;
using Mapster;
using Origin.SharedKernel.Reflection;

namespace Origin.API.DependencyInjection;

/// <summary>
/// Composes the Origin conventions (endpoints, handlers, validators) via reflection over
/// the Origin.API assembly. This is the only place reflection-based registration happens -
/// it runs once at startup.
/// </summary>
public static class OriginServiceCollectionExtensions
{
    public static IServiceCollection AddOrigin(this IServiceCollection services)
    {
        var apiAssembly = Assembly.GetExecutingAssembly();

        services
            .AddOriginEndpoints(apiAssembly)
            .AddOriginHandlers(apiAssembly)
            .AddOriginValidators(apiAssembly);

        TypeAdapterConfig.GlobalSettings.Scan(apiAssembly);

        return services;
    }
}
