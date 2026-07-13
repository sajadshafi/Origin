using FluentAssertions;
using Origin.SharedKernel.Results;

namespace Origin.Domain.UnitTests.SharedKernel;

public class ErrorTests
{
    [Theory]
    [InlineData(nameof(Error.Failure), ErrorType.Failure)]
    [InlineData(nameof(Error.Validation), ErrorType.Validation)]
    [InlineData(nameof(Error.NotFound), ErrorType.NotFound)]
    [InlineData(nameof(Error.Conflict), ErrorType.Conflict)]
    [InlineData(nameof(Error.Unauthorized), ErrorType.Unauthorized)]
    [InlineData(nameof(Error.Forbidden), ErrorType.Forbidden)]
    [InlineData(nameof(Error.Unexpected), ErrorType.Unexpected)]
    public void FactoryMethod_SetsExpectedErrorType(string factoryName, ErrorType expectedType)
    {
        Error error = factoryName switch
        {
            nameof(Error.Failure) => Error.Failure("code", "description"),
            nameof(Error.Validation) => Error.Validation("code", "description"),
            nameof(Error.NotFound) => Error.NotFound("code", "description"),
            nameof(Error.Conflict) => Error.Conflict("code", "description"),
            nameof(Error.Unauthorized) => Error.Unauthorized("code", "description"),
            nameof(Error.Forbidden) => Error.Forbidden("code", "description"),
            nameof(Error.Unexpected) => Error.Unexpected("code", "description"),
            _ => throw new ArgumentOutOfRangeException(nameof(factoryName))
        };

        error.Type.Should().Be(expectedType);
        error.Code.Should().Be("code");
        error.Description.Should().Be("description");
    }

    [Fact]
    public void Errors_WithSameValues_AreEqual()
    {
        var first = Error.NotFound("Todo.NotFound", "Not found.");
        var second = Error.NotFound("Todo.NotFound", "Not found.");

        first.Should().Be(second);
    }

    [Fact]
    public void None_HasEmptyCodeAndDescription()
    {
        Error.None.Code.Should().BeEmpty();
        Error.None.Description.Should().BeEmpty();
    }
}
