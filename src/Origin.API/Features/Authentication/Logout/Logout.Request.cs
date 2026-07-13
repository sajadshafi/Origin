using System.Security.Claims;

namespace Origin.API.Features.Authentication.Logout;

public record LogoutRequest(ClaimsPrincipal Principal);
