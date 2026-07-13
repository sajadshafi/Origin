using System.Reflection;
using Origin.API.Abstractions;
using AssemblyScanner = Origin.SharedKernel.Reflection.AssemblyScanner;

namespace Origin.API.DependencyInjection;

public static class EndpointRegistration
{
    public static IServiceCollection AddOriginEndpoints(this IServiceCollection services, Assembly assembly)
    {
        var endpointTypes = AssemblyScanner.GetConcreteTypesAssignableTo(typeof(IEndpoint), assembly);

        foreach (var endpointType in endpointTypes)
        {
            services.AddTransient(typeof(IEndpoint), endpointType);
        }

        return services;
    }

    public static IEndpointRouteBuilder MapOriginEndpoints(this IEndpointRouteBuilder app)
    {
        var endpoints = app.ServiceProvider.GetRequiredService<IEnumerable<IEndpoint>>();
        foreach (var endpoint in endpoints)
        {
            endpoint.MapEndpoint(app);
        }

        return app;
    }
}
