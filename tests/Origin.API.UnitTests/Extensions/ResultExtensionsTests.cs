using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Origin.API.Extensions;
using Origin.SharedKernel.Results;

namespace Origin.API.UnitTests.Extensions;

public class ResultExtensionsTests
{
    private static readonly IServiceProvider RequestServices = new ServiceCollection()
        .AddLogging()
        .AddProblemDetails()
        .BuildServiceProvider();

    private static async Task<int> ExecuteAndGetStatusCodeAsync(IResult result)
    {
        var context = new DefaultHttpContext
        {
            RequestServices = RequestServices,
            Response = { Body = new MemoryStream() }
        };

        await result.ExecuteAsync(context);
        return context.Response.StatusCode;
    }

    [Theory]
    [InlineData(ErrorType.Validation, StatusCodes.Status400BadRequest)]
    [InlineData(ErrorType.Unauthorized, StatusCodes.Status401Unauthorized)]
    [InlineData(ErrorType.Forbidden, StatusCodes.Status403Forbidden)]
    [InlineData(ErrorType.NotFound, StatusCodes.Status404NotFound)]
    [InlineData(ErrorType.Conflict, StatusCodes.Status409Conflict)]
    [InlineData(ErrorType.Unexpected, StatusCodes.Status500InternalServerError)]
    [InlineData(ErrorType.Failure, StatusCodes.Status500InternalServerError)]
    public async Task ToProblem_MapsErrorTypeToExpectedStatusCode(ErrorType errorType, int expectedStatusCode)
    {
        var error = new Error("Test.Code", "Test description.", errorType);
        var result = Result.Failure(error);

        var statusCode = await ExecuteAndGetStatusCodeAsync(result.ToProblem());

        statusCode.Should().Be(expectedStatusCode);
    }

    [Fact]
    public async Task ToProblem_WithMultipleValidationErrors_ReturnsValidationProblem()
    {
        var result = Result.Failure(
        [
            Error.Validation("Name", "Name is required."),
            Error.Validation("Sku", "Sku is required.")
        ]);

        var statusCode = await ExecuteAndGetStatusCodeAsync(result.ToProblem());

        statusCode.Should().Be(StatusCodes.Status400BadRequest);
    }

    [Fact]
    public void ToProblem_OnSuccessfulResult_Throws()
    {
        var result = Result.Success();

        var act = () => result.ToProblem();

        act.Should().Throw<InvalidOperationException>();
    }
}
