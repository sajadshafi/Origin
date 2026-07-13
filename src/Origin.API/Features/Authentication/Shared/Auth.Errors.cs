using Origin.SharedKernel.Results;

namespace Origin.API.Features.Authentication.Shared;

public static class AuthErrors
{
    public static readonly Error EmailAlreadyTaken = Error.Conflict("Auth.EmailAlreadyTaken", "The email address is already in use.");
    public static readonly Error InvalidCredentials = Error.Unauthorized("Auth.InvalidCredentials", "The email or password provided is incorrect.");
    public static readonly Error AccountLockedOut = Error.Forbidden("Auth.AccountLockedOut", "This account is temporarily locked due to multiple failed sign-in attempts.");
    public static readonly Error InvalidToken = Error.Unauthorized("Auth.InvalidToken", "The authentication token is invalid or expired.");
    public static readonly Error PasswordChangeFailed = Error.Failure("Auth.PasswordChangeFailed", "Failed to change password.");
    public static readonly Error PasswordResetFailed = Error.Failure("Auth.PasswordResetFailed", "Failed to reset password.");
    public static readonly Error UserNotFound = Error.NotFound("Auth.UserNotFound", "The user was not found.");
}
