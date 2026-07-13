using FluentAssertions;
using Origin.SharedKernel.Guards;

namespace Origin.Domain.UnitTests.SharedKernel;

public class GuardTests
{
    [Fact]
    public void NotNull_WithNonNullValue_ReturnsValue()
    {
        var value = new object();

        Guard.NotNull(value, "parameter").Should().BeSameAs(value);
    }

    [Fact]
    public void NotNull_WithNullValue_ThrowsArgumentNullException()
    {
        var act = () => Guard.NotNull<object>(null, "parameter");

        act.Should().Throw<ArgumentNullException>().WithParameterName("parameter");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void NotEmpty_WithNullOrWhiteSpace_ThrowsArgumentException(string? value)
    {
        var act = () => Guard.NotEmpty(value, "parameter");

        act.Should().Throw<ArgumentException>().WithParameterName("parameter");
    }

    [Fact]
    public void NotEmpty_WithValue_ReturnsValue()
    {
        Guard.NotEmpty("hello", "parameter").Should().Be("hello");
    }

    [Fact]
    public void NotEmptyGuid_WithEmptyGuid_ThrowsArgumentException()
    {
        var act = () => Guard.NotEmpty(Guid.Empty, "parameter");

        act.Should().Throw<ArgumentException>().WithParameterName("parameter");
    }

    [Fact]
    public void NotNegative_Decimal_WithNegativeValue_Throws()
    {
        var act = () => Guard.NotNegative(-1m, "parameter");

        act.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("parameter");
    }

    [Fact]
    public void NotNegative_Decimal_WithZeroOrPositive_ReturnsValue()
    {
        Guard.NotNegative(0m, "parameter").Should().Be(0m);
        Guard.NotNegative(5m, "parameter").Should().Be(5m);
    }

    [Fact]
    public void NotDefault_WithDefaultValue_Throws()
    {
        var act = () => Guard.NotDefault(0, "parameter");

        act.Should().Throw<ArgumentException>().WithParameterName("parameter");
    }

    [Fact]
    public void NotDefault_WithNonDefaultValue_ReturnsValue()
    {
        Guard.NotDefault(5, "parameter").Should().Be(5);
    }
}
