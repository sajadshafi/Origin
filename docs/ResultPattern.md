# Result Pattern

Every handler returns `Result` or `Result<T>` - never `bool`, `null`, or a raw HTTP type.
Expected failures (validation, not found, conflict, unauthorized, forbidden) are represented
as `Result.Failure(...)`; only genuinely unexpected failures throw, and those are caught by
`GlobalExceptionHandler` and converted to a `500` ProblemDetails response.

## Shape

```csharp
public class Result
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public Error Error { get; }
    public IReadOnlyCollection<Error> Errors { get; }

    public static Result Success();
    public static Result Failure(Error error);
    public static Result Failure(IEnumerable<Error> errors);
}

public class Result<TValue> : Result
{
    public TValue Value { get; }   // throws if IsFailure

    public static Result<TValue> Success(TValue value);
    public static Result<TValue> Failure<TValue>(Error error);
}
```

`Result`'s constructors enforce the invariant that a success can never carry an error and a
failure can never be error-less, so an invalid `Result` cannot be constructed.

## `Error` and `ErrorType`

```csharp
public record Error(string Code, string Description, ErrorType Type);

public enum ErrorType { Failure, Validation, NotFound, Conflict, Unauthorized, Forbidden, Unexpected }
```

Each Domain/Feature error is a `static readonly Error` (e.g.
`TodoErrors.TitleRequired = Error.Validation("Todo.TitleRequired", "Todo title is required.")`)
so error codes and messages live in one place and are reusable across handlers/tests.

## Result → HTTP mapping

`ErrorType` maps to an HTTP status consistently, in exactly two places, mirroring each other
for the two presentation styles:

| `ErrorType` | HTTP status |
|---|---|
| `Validation` | 400 Bad Request (or a `ValidationProblem`/`ValidationProblemDetails` if more than one error) |
| `Unauthorized` | 401 Unauthorized |
| `Forbidden` | 403 Forbidden |
| `NotFound` | 404 Not Found |
| `Conflict` | 409 Conflict |
| `Unexpected` / `Failure` | 500 Internal Server Error |

- **Minimal API**: `Origin.API.Extensions.ResultExtensions.ToProblem()` returns an `IResult`.
- **MVC**: `Origin.API.Extensions.MvcResultExtensions.ToActionResult()` /
  `ToActionResult<TValue>(createdLocation)` returns an `IActionResult`.

```csharp
// Minimal API
return result.IsSuccess ? TypedResults.Ok(result.Value) : result.ToProblem();

// MVC
return result.ToActionResult();
```

## Why not exceptions for expected failures

Exceptions are for the unexpected - a `NullReferenceException` or a database timeout should
never be part of a documented API contract. "Todo not found" or "title is required" are
*expected* outcomes of calling `Todo.Create(...)` with certain inputs, and `Result` makes
that outcome part of the method's return type, forcing the caller to handle both branches
instead of remembering to wrap a call in `try`/`catch`.

The one exception (pun intended): `Origin.SharedKernel.Guards.Guard`/`GuardExtensions`
*does* throw - but only for genuine programmer errors (a null argument from our own calling
code), never for values that ultimately originate from client input. See
`Todo.Create`'s null-`definition` check for the canonical example.
