using Origin.Infrastructure.Identity;

namespace Origin.Infrastructure.Authentication;

/// <summary>
/// Issues and validates access and refresh tokens for ASP.NET Core Identity users.
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// Generates a signed JWT access token for the user, including their current roles.
    /// </summary>
    Task<string> GenerateAccessTokenAsync(ApplicationUser user);

    /// <summary>
    /// Generates a refresh token by protecting an <see cref="Microsoft.AspNetCore.Authentication.AuthenticationTicket"/>
    /// via ASP.NET Core Data Protection. The token is opaque to clients but directly tied to Identity -
    /// no separate refresh-token table is required.
    /// </summary>
    Task<string> GenerateRefreshTokenAsync(ApplicationUser user);

    /// <summary>
    /// Unprotects and validates a refresh token, returning the associated user if it is
    /// well-formed, unexpired, and the user's security stamp still matches - or null otherwise.
    /// </summary>
    Task<ApplicationUser?> ValidateRefreshTokenAsync(string refreshToken);
}
