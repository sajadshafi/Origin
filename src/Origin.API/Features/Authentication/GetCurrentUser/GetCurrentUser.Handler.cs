using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Origin.API.Features.Authentication.Shared;
using Origin.Infrastructure.Identity;
using Origin.SharedKernel.Abstractions;
using Origin.SharedKernel.Results;

namespace Origin.API.Features.Authentication.GetCurrentUser;

public class GetCurrentUserHandler(UserManager<ApplicationUser> userManager) : IHandler
{
    public async Task<Result<GetCurrentUserResponse>> HandleAsync(
        GetCurrentUserRequest request,
        CancellationToken cancellationToken = default)
    {
        var userIdClaim = request.Principal.FindFirst(ClaimTypes.NameIdentifier)
            ?? request.Principal.FindFirst("sub");

        if (userIdClaim is null || !Guid.TryParse(userIdClaim.Value, out var userId))
        {
            return Result.Failure<GetCurrentUserResponse>(AuthErrors.InvalidToken);
        }

        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null)
        {
            return Result.Failure<GetCurrentUserResponse>(AuthErrors.UserNotFound);
        }

        var roles = await userManager.GetRolesAsync(user);

        var response = new GetCurrentUserResponse(
            user.Id,
            user.Email ?? string.Empty,
            user.FirstName,
            user.LastName,
            [.. roles]);

        return Result.Success(response);
    }
}
