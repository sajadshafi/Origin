using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Origin.SharedKernel.Reflection;

public static class ValidatorRegistration
{
    public static IServiceCollection AddOriginValidators(this IServiceCollection services, Assembly assembly) =>
        services.AddValidatorsFromAssembly(assembly, ServiceLifetime.Scoped);
}
