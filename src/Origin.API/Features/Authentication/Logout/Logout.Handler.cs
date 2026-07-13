using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Origin.Infrastructure.Identity;
using Origin.SharedKernel.Abstractions;
using Origin.SharedKernel.Results;

namespace Origin.API.Features.Authentication.Logout;

/// <summary>
/// Rotates the user's security stamp, which immediately invalidates every outstanding
/// refresh token (refresh tokens are validated against the security stamp - see
/// IAuthService.ValidateRefreshTokenAsync). Access tokens remain valid until they expire
/// naturally (stateless JWTs) - blacklisting can be introduced later without changing
/// this contract.
/// </summary>
public class LogoutHandler(UserManager<ApplicationUser> userManager) : IHandler
{
    public async Task<Result> HandleAsync(LogoutRequest request, CancellationToken cancellationToken = default)
    {
        var userId = request.Principal.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null)
        {
            return Result.Success();
        }

        var user = await userManager.FindByIdAsync(userId);
        if (user is not null)
        {
            await userManager.UpdateSecurityStampAsync(user);
            user.CurrentRefreshTokenId = null;
            await userManager.UpdateAsync(user);
        }

        return Result.Success();
    }
}
