using Microsoft.AspNetCore.Identity;

namespace Origin.Infrastructure.Identity;

public class ApplicationUser : IdentityUser<Guid>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Identifies the single refresh token currently valid for this user. Every
    /// GenerateRefreshTokenAsync call rotates this to a new value, so presenting any
    /// previously-issued (already-rotated) refresh token fails validation - see
    /// AuthService.ValidateRefreshTokenAsync.
    /// </summary>
    public Guid? CurrentRefreshTokenId { get; set; }
}
