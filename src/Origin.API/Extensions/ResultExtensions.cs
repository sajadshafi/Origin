using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Origin.SharedKernel.Results;

namespace Origin.API.Extensions;

public static class ResultExtensions
{
    public static IResult ToProblem(this Result result)
    {
        if (result.IsSuccess)
        {
            throw new InvalidOperationException("Cannot convert a successful result to a problem detail.");
        }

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
            var validationErrors = result.Errors
                .GroupBy(e => e.Code)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.Description).ToArray()
                );

            return TypedResults.ValidationProblem(
                errors: validationErrors,
                title: "Validation Error",
                detail: "One or more validation errors occurred.");
        }

        return TypedResults.Problem(
            statusCode: status,
            title: GetTitle(firstError.Type),
            detail: firstError.Description,
            extensions: new Dictionary<string, object?>
            {
                { "errorCode", firstError.Code }
            });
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
