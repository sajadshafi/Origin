using Microsoft.Extensions.DependencyInjection;

namespace Origin.SharedKernel.Abstractions;

/// <summary>
/// Future-ready contract for composing the application from discrete modules
/// (e.g. a modular monolith). Not used by the reflection pipeline today.
/// </summary>
public interface IModule
{
    public IServiceCollection RegisterModule(IServiceCollection services);
}
