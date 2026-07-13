using FluentAssertions;
using Origin.SharedKernel.Reflection;

namespace Origin.Domain.UnitTests.SharedKernel;

public class AssemblyScannerTests
{
    private interface IMarker;

    private abstract class AbstractMarker : IMarker;

    private sealed class ConcreteMarkerOne : IMarker;

    private sealed class ConcreteMarkerTwo : IMarker;

    private sealed class NotAMarker;

    private interface IGeneric<T>;

    private sealed class GenericImplementation : IGeneric<int>, IGeneric<string>;

    [Fact]
    public void GetConcreteTypesAssignableTo_ReturnsOnlyConcreteImplementations()
    {
        var types = AssemblyScanner.GetConcreteTypesAssignableTo(
            typeof(IMarker),
            typeof(AssemblyScannerTests).Assembly);

        types.Should().Contain([typeof(ConcreteMarkerOne), typeof(ConcreteMarkerTwo)]);
        types.Should().NotContain(typeof(AbstractMarker));
        types.Should().NotContain(typeof(NotAMarker));
    }

    [Fact]
    public void GetConcreteTypesImplementingOpenGeneric_ReturnsEveryClosedInterfaceImplemented()
    {
        var results = AssemblyScanner.GetConcreteTypesImplementingOpenGeneric(
            typeof(IGeneric<>),
            typeof(AssemblyScannerTests).Assembly);

        results.Should().Contain(r => r.ConcreteType == typeof(GenericImplementation) && r.InterfaceType == typeof(IGeneric<int>));
        results.Should().Contain(r => r.ConcreteType == typeof(GenericImplementation) && r.InterfaceType == typeof(IGeneric<string>));
    }

    [Fact]
    public void GetConcreteTypesAssignableTo_WithNoMatchingAssembly_ReturnsEmpty()
    {
        var types = AssemblyScanner.GetConcreteTypesAssignableTo(
            typeof(IMarker),
            typeof(string).Assembly);

        types.Should().BeEmpty();
    }
}
