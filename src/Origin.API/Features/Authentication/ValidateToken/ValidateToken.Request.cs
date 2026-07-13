using System.Security.Claims;

namespace Origin.API.Features.Authentication.ValidateToken;

public record ValidateTokenRequest(ClaimsPrincipal Principal);
