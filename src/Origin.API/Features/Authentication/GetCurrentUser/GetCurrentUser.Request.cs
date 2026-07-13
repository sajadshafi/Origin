using System.Security.Claims;

namespace Origin.API.Features.Authentication.GetCurrentUser;

public record GetCurrentUserRequest(ClaimsPrincipal Principal);
