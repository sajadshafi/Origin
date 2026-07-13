using System.Reflection;

namespace Origin.SharedKernel.Reflection;

/// <summary>
/// Reusable, explicit-assembly reflection scanning. Only assemblies passed in are
/// scanned - the scanner never walks every loaded assembly.
/// </summary>
public static class AssemblyScanner
{
    public static IReadOnlyCollection<Type> GetConcreteTypesAssignableTo(
        Type target,
        params IReadOnlyCollection<Assembly> assemblies) =>
        [.. assemblies
            .SelectMany(a => a.GetTypes())
            .Where(t => t is { IsClass: true, IsAbstract: false } && target.IsAssignableFrom(t))];

    public static IReadOnlyCollection<(Type ConcreteType, Type InterfaceType)> GetConcreteTypesImplementingOpenGeneric(
        Type openGenericInterface,
        params IReadOnlyCollection<Assembly> assemblies) =>
        [.. assemblies
            .SelectMany(a => a.GetTypes())
            .Where(t => t is { IsClass: true, IsAbstract: false })
            .SelectMany(t => t.GetInterfaces()
                .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == openGenericInterface)
                .Select(i => (ConcreteType: t, InterfaceType: i)))];
}
