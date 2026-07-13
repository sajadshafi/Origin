using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Origin.Infrastructure.Identity;

namespace Origin.Infrastructure.Authentication;

public class AuthService : IAuthService
{
    private const string RefreshTokenIdPropertyKey = "trid";

    private readonly JwtOptions _jwtOptions;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ISecureDataFormat<AuthenticationTicket> _refreshTokenProtector;

    public AuthService(
        IOptions<JwtOptions> jwtOptions,
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IOptionsMonitor<BearerTokenOptions> bearerTokenOptions)
    {
        _jwtOptions = jwtOptions.Value;
        _userManager = userManager;
        _signInManager = signInManager;

        _refreshTokenProtector = bearerTokenOptions.Get(IdentityConstants.BearerScheme).RefreshTokenProtector
            ?? throw new InvalidOperationException("RefreshTokenProtector not configured.");
    }

    public async Task<string> GenerateAccessTokenAsync(ApplicationUser user)
    {
        ArgumentNullException.ThrowIfNull(user);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email ?? string.Empty)
        };

        var roles = await _userManager.GetRolesAsync(user);
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.Secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtOptions.Issuer,
            audience: _jwtOptions.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwtOptions.ExpiryMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public async Task<string> GenerateRefreshTokenAsync(ApplicationUser user)
    {
        var principal = await _signInManager.CreateUserPrincipalAsync(user);

        var tokenId = Guid.NewGuid();
        var properties = new AuthenticationProperties
        {
            IssuedUtc = DateTimeOffset.UtcNow,
            ExpiresUtc = DateTimeOffset.UtcNow.AddDays(_jwtOptions.RefreshTokenExpiryDays),
            IsPersistent = true
        };
        properties.Items[RefreshTokenIdPropertyKey] = tokenId.ToString();

        var ticket = new AuthenticationTicket(principal, properties, IdentityConstants.BearerScheme);

        // Rotation: only the most-recently-issued token id is valid for this user, so
        // presenting an earlier (already-rotated) refresh token fails ValidateRefreshTokenAsync.
        user.CurrentRefreshTokenId = tokenId;
        await _userManager.UpdateAsync(user);

        return _refreshTokenProtector.Protect(ticket);
    }

    public async Task<ApplicationUser?> ValidateRefreshTokenAsync(string refreshToken)
    {
        AuthenticationTicket? ticket;
        try
        {
            ticket = _refreshTokenProtector.Unprotect(refreshToken);
        }
        catch (CryptographicException)
        {
            return null;
        }

        if (ticket?.Properties?.ExpiresUtc is not { } expiresUtc || DateTimeOffset.UtcNow >= expiresUtc)
        {
            return null;
        }

        // Validates the embedded security stamp against the user's current one - rotates
        // automatically on password change and lets Logout revoke every outstanding
        // refresh token by calling UserManager.UpdateSecurityStampAsync.
        var user = await _signInManager.ValidateSecurityStampAsync(ticket.Principal);
        if (user is null)
        {
            return null;
        }

        if (!ticket.Properties.Items.TryGetValue(RefreshTokenIdPropertyKey, out var tokenIdValue) ||
            !Guid.TryParse(tokenIdValue, out var tokenId) ||
            user.CurrentRefreshTokenId != tokenId)
        {
            // Reuse of an already-rotated (or forged) refresh token: we cannot tell whether
            // the caller or a legitimate later holder is the attacker, so revoke every
            // outstanding token/session for this user as a precaution.
            await _userManager.UpdateSecurityStampAsync(user);
            user.CurrentRefreshTokenId = null;
            await _userManager.UpdateAsync(user);
            return null;
        }

        return user;
    }
}
