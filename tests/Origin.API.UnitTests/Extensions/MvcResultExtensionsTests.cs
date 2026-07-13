using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Origin.API.Extensions;
using Origin.SharedKernel.Results;

namespace Origin.API.UnitTests.Extensions;

public class MvcResultExtensionsTests
{
    [Fact]
    public void ToActionResult_OnSuccessfulNonGenericResult_ReturnsNoContent()
    {
        var result = Result.Success();

        var actionResult = result.ToActionResult();

        actionResult.Should().BeOfType<NoContentResult>();
    }

    [Fact]
    public void ToActionResult_OnSuccessfulGenericResult_ReturnsOkWithValue()
    {
        var result = Result.Success(new { Name = "Acme" });

        var actionResult = result.ToActionResult();

        var ok = actionResult.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(new { Name = "Acme" });
    }

    [Theory]
    [InlineData(ErrorType.Validation, StatusCodes.Status400BadRequest)]
    [InlineData(ErrorType.Unauthorized, StatusCodes.Status401Unauthorized)]
    [InlineData(ErrorType.Forbidden, StatusCodes.Status403Forbidden)]
    [InlineData(ErrorType.NotFound, StatusCodes.Status404NotFound)]
    [InlineData(ErrorType.Conflict, StatusCodes.Status409Conflict)]
    [InlineData(ErrorType.Unexpected, StatusCodes.Status500InternalServerError)]
    public void ToActionResult_OnFailure_MapsErrorTypeToExpectedStatusCode(ErrorType errorType, int expectedStatusCode)
    {
        var result = Result.Failure(new Error("Test.Code", "Test description.", errorType));

        var actionResult = result.ToActionResult();

        var objectResult = actionResult.Should().BeOfType<ObjectResult>().Subject;
        objectResult.StatusCode.Should().Be(expectedStatusCode);
    }

    [Fact]
    public void ToActionResult_WithMultipleValidationErrors_ReturnsBadRequestWithValidationProblemDetails()
    {
        var result = Result.Failure(
        [
            Error.Validation("Name", "Name is required."),
            Error.Validation("Email", "Email is required.")
        ]);

        var actionResult = result.ToActionResult();

        var badRequest = actionResult.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequest.Value.Should().BeOfType<ValidationProblemDetails>();
    }
}
