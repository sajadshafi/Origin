using FluentAssertions;
using Origin.SharedKernel.Results;

namespace Origin.Domain.UnitTests.SharedKernel;

public class ResultTests
{
    private static readonly Error SampleError = Error.Validation("Sample.Code", "Sample description.");

    [Fact]
    public void Success_ReturnsResultWithNoError()
    {
        var result = Result.Success();

        result.IsSuccess.Should().BeTrue();
        result.IsFailure.Should().BeFalse();
        result.Error.Should().Be(Error.None);
        result.Errors.Should().BeEmpty();
    }

    [Fact]
    public void Failure_WithSingleError_ExposesItAsErrorAndInErrors()
    {
        var result = Result.Failure(SampleError);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(SampleError);
        result.Errors.Should().ContainSingle().Which.Should().Be(SampleError);
    }

    [Fact]
    public void Failure_WithMultipleErrors_ExposesFirstAsErrorAndAllInErrors()
    {
        var second = Error.Validation("Second.Code", "Second description.");

        var result = Result.Failure([SampleError, second]);

        result.Error.Should().Be(SampleError);
        result.Errors.Should().Equal(SampleError, second);
    }

    [Fact]
    public void GenericSuccess_ExposesValue()
    {
        var result = Result.Success(42);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(42);
    }

    [Fact]
    public void GenericFailure_AccessingValue_Throws()
    {
        var result = Result.Failure<int>(SampleError);

        var act = () => result.Value;

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Create_WithNonNullValue_ReturnsSuccess()
    {
        var result = Result.Create("hello");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be("hello");
    }

    [Fact]
    public void Create_WithNullValue_ReturnsFailureWithNullValueError()
    {
        var result = Result.Create<string>(null);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Error.NullValue);
    }

    [Fact]
    public void ImplicitConversion_FromValue_CreatesResult()
    {
        Result<int> result = 5;

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(5);
    }

    [Fact]
    public void Success_WithErrorArgument_ThrowsInvalidOperationException()
    {
        var act = () => Result.Failure(Error.None);

        act.Should().Throw<InvalidOperationException>();
    }
}
