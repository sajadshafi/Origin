using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Origin.SharedKernel.Results;

namespace Origin.API.Extensions;

/// <summary>
/// MVC-controller counterpart to <see cref="ResultExtensions.ToProblem"/> /
/// TypedResults - lets an MVC action return <c>result.ToActionResult()</c> exactly the
/// way a Minimal API endpoint returns <c>result.ToProblem()</c> / <c>TypedResults.Ok(...)</c>.
/// Centralizes success/failure -&gt; HTTP status mapping so controllers never construct
/// Ok()/Created()/BadRequest()/NotFound() themselves.
/// </summary>
public static class MvcResultExtensions
{
    public static IActionResult ToActionResult(this Result result) =>
        result.IsSuccess ? new NoContentResult() : BuildProblemResult(result);

    public static IActionResult ToActionResult<TValue>(this Result<TValue> result, string? createdLocation = null) =>
        result.IsSuccess
            ? createdLocation is null
                ? new OkObjectResult(result.Value)
                : new CreatedResult(createdLocation, result.Value)
            : BuildProblemResult(result);

    private static ObjectResult BuildProblemResult(Result result)
    {
        var firstError = result.Error;
        var status = firstError.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.Unexpected => StatusCodes.Status500InternalServerError,
            _ => StatusCodes.Status500InternalServerError
        };

        if (firstError.Type == ErrorType.Validation && result.Errors.Count > 1)
        {
            var modelState = new ModelStateDictionary();
            foreach (var error in result.Errors)
            {
                modelState.AddModelError(error.Code, error.Description);
            }

            return new BadRequestObjectResult(new ValidationProblemDetails(modelState)
            {
                Title = "Validation Error",
                Detail = "One or more validation errors occurred.",
                Status = StatusCodes.Status400BadRequest
            });
        }

        var problemDetails = new ProblemDetails
        {
            Status = status,
            Title = GetTitle(firstError.Type),
            Detail = firstError.Description,
            Extensions = { ["errorCode"] = firstError.Code }
        };

        return new ObjectResult(problemDetails) { StatusCode = status };
    }

    private static string GetTitle(ErrorType errorType) => errorType switch
    {
        ErrorType.Validation => "Bad Request",
        ErrorType.Unauthorized => "Unauthorized",
        ErrorType.Forbidden => "Forbidden",
        ErrorType.NotFound => "Not Found",
        ErrorType.Conflict => "Conflict",
        ErrorType.Unexpected => "Internal Server Error",
        _ => "Error"
    };
}
