using System.Security.Claims;
using Origin.API.Features.Authentication.Shared;
using Origin.SharedKernel.Abstractions;
using Origin.SharedKernel.Results;

namespace Origin.API.Features.Authentication.ValidateToken;

public class ValidateTokenHandler : IHandler
{
    public Task<Result<ValidateTokenResponse>> HandleAsync(
        ValidateTokenRequest request,
        CancellationToken cancellationToken = default)
    {
        var principal = request.Principal;
        if (principal.Identity is not { IsAuthenticated: true })
        {
            return Task.FromResult(Result.Failure<ValidateTokenResponse>(AuthErrors.InvalidToken));
        }

        var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier) ?? principal.FindFirst("sub");
        var emailClaim = principal.FindFirst(ClaimTypes.Email) ?? principal.FindFirst("email");

        if (userIdClaim is null || !Guid.TryParse(userIdClaim.Value, out var userId))
        {
            return Task.FromResult(Result.Failure<ValidateTokenResponse>(AuthErrors.InvalidToken));
        }

        var response = new ValidateTokenResponse(
            IsValid: true,
            UserId: userId,
            Email: emailClaim?.Value ?? string.Empty);

        return Task.FromResult(Result.Success(response));
    }
}
