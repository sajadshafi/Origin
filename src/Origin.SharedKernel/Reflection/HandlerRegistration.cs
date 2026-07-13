using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Origin.SharedKernel.Abstractions;

namespace Origin.SharedKernel.Reflection;

public static class HandlerRegistration
{
    /// <summary>
    /// Registers every concrete <see cref="IHandler"/> implementation by its own type, so it
    /// can be resolved and invoked directly (e.g. <c>[FromServices] CreateTodoHandler handler</c>).
    /// There is no interface-based indirection or decoration - handler dispatch stays explicit.
    /// </summary>
    public static IServiceCollection AddOriginHandlers(this IServiceCollection services, Assembly assembly)
    {
        var handlerTypes = AssemblyScanner.GetConcreteTypesAssignableTo(typeof(IHandler), assembly);

        foreach (var handlerType in handlerTypes)
        {
            services.AddScoped(handlerType);
        }

        return services;
    }
}
