using FluentValidation;
using Microsoft.Extensions.Options;
using Origin.API.Features.Authentication.Shared;
using Origin.Infrastructure.Authentication;
using Origin.SharedKernel.Abstractions;
using Origin.SharedKernel.Results;

namespace Origin.API.Features.Authentication.RefreshToken;

public class RefreshTokenHandler(
    IAuthService authService,
    IOptions<JwtOptions> jwtOptions,
    IValidator<RefreshTokenRequest> validator) : IHandler
{
    private readonly JwtOptions _jwtOptions = jwtOptions.Value;

    public async Task<Result<RefreshTokenResponse>> HandleAsync(
        RefreshTokenRequest request,
        CancellationToken cancellationToken = default)
    {
        // 1. Input Validation
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                .Select(e => Error.Validation(e.PropertyName, e.ErrorMessage));
            return Result.Failure<RefreshTokenResponse>(errors);
        }

        // 2. Validate the presented refresh token (unprotects the ticket, checks expiry
        // and the user's current security stamp).
        var user = await authService.ValidateRefreshTokenAsync(request.RefreshToken);
        if (user is null)
        {
            return Result.Failure<RefreshTokenResponse>(AuthErrors.InvalidToken);
        }

        // 3. Rotate: issue a brand new access token and refresh token.
        var newAccessToken = await authService.GenerateAccessTokenAsync(user);
        var newRefreshToken = await authService.GenerateRefreshTokenAsync(user);

        var accessExpiry = DateTime.UtcNow.AddMinutes(_jwtOptions.ExpiryMinutes);
        var refreshExpiry = DateTime.UtcNow.AddDays(_jwtOptions.RefreshTokenExpiryDays);

        return Result.Success(new RefreshTokenResponse(
            newAccessToken,
            newRefreshToken,
            accessExpiry,
            refreshExpiry));
    }
}
