using System.Security.Claims;
using FluentAssertions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NSubstitute;
using Origin.Infrastructure.Authentication;
using Origin.Infrastructure.Identity;

namespace Origin.Infrastructure.UnitTests.Authentication;

/// <summary>
/// Exercises the refresh-token rotation/reuse-detection logic added to AuthService:
/// every GenerateRefreshTokenAsync call rotates ApplicationUser.CurrentRefreshTokenId,
/// so a previously-issued (already-rotated) token fails ValidateRefreshTokenAsync.
/// </summary>
public class AuthServiceTests
{
    private static UserManager<ApplicationUser> MockUserManager()
    {
        var store = Substitute.For<IUserStore<ApplicationUser>>();
        return Substitute.For<UserManager<ApplicationUser>>(store, null, null, null, null, null, null, null, null);
    }

    private static SignInManager<ApplicationUser> MockSignInManager(UserManager<ApplicationUser> userManager)
    {
        var contextAccessor = Substitute.For<IHttpContextAccessor>();
        var claimsFactory = Substitute.For<IUserClaimsPrincipalFactory<ApplicationUser>>();
        var options = Substitute.For<IOptions<IdentityOptions>>();
        options.Value.Returns(new IdentityOptions());
        var logger = Substitute.For<ILogger<SignInManager<ApplicationUser>>>();
        var schemes = Substitute.For<Microsoft.AspNetCore.Authentication.IAuthenticationSchemeProvider>();
        var confirmation = Substitute.For<IUserConfirmation<ApplicationUser>>();

        return Substitute.For<SignInManager<ApplicationUser>>(
            userManager, contextAccessor, claimsFactory, options, logger, schemes, confirmation);
    }

    private static AuthService CreateService(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
    {
        var jwtOptions = Options.Create(new JwtOptions
        {
            Secret = new string('s', 32),
            Issuer = "Origin.Tests",
            Audience = "Origin.Tests",
            ExpiryMinutes = 15,
            RefreshTokenExpiryDays = 7
        });

        var protector = DataProtectionProvider.Create("Origin.Tests").CreateProtector("RefreshToken");
        var ticketFormat = new TicketDataFormat(protector);

        var bearerOptionsMonitor = Substitute.For<IOptionsMonitor<BearerTokenOptions>>();
        bearerOptionsMonitor.Get(IdentityConstants.BearerScheme)
            .Returns(new BearerTokenOptions { RefreshTokenProtector = ticketFormat });

        return new AuthService(jwtOptions, userManager, signInManager, bearerOptionsMonitor);
    }

    private static ApplicationUser CreateUser() => new() { Id = Guid.NewGuid(), Email = "user@example.com" };

    private static ClaimsPrincipal MakePrincipal(ApplicationUser user) =>
        new(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())], "Test"));

    [Fact]
    public async Task GenerateRefreshTokenAsync_SetsCurrentRefreshTokenIdAndPersistsUser()
    {
        var user = CreateUser();
        var userManager = MockUserManager();
        var signInManager = MockSignInManager(userManager);
        signInManager.CreateUserPrincipalAsync(user).Returns(MakePrincipal(user));

        var service = CreateService(userManager, signInManager);

        var token = await service.GenerateRefreshTokenAsync(user);

        token.Should().NotBeNullOrWhiteSpace();
        user.CurrentRefreshTokenId.Should().NotBeNull();
        await userManager.Received(1).UpdateAsync(user);
    }

    [Fact]
    public async Task GenerateRefreshTokenAsync_CalledTwice_RotatesToADifferentTokenId()
    {
        var user = CreateUser();
        var userManager = MockUserManager();
        var signInManager = MockSignInManager(userManager);
        signInManager.CreateUserPrincipalAsync(user).Returns(MakePrincipal(user));

        var service = CreateService(userManager, signInManager);

        await service.GenerateRefreshTokenAsync(user);
        var firstTokenId = user.CurrentRefreshTokenId;

        await service.GenerateRefreshTokenAsync(user);
        var secondTokenId = user.CurrentRefreshTokenId;

        firstTokenId.Should().NotBeNull();
        secondTokenId.Should().NotBeNull();
        secondTokenId!.Value.Should().NotBe(firstTokenId!.Value);
    }

    [Fact]
    public async Task ValidateRefreshTokenAsync_WithCurrentlyValidToken_ReturnsUser()
    {
        var user = CreateUser();
        var userManager = MockUserManager();
        var signInManager = MockSignInManager(userManager);
        signInManager.CreateUserPrincipalAsync(user).Returns(MakePrincipal(user));
        signInManager.ValidateSecurityStampAsync(Arg.Any<ClaimsPrincipal>()).Returns(user);

        var service = CreateService(userManager, signInManager);
        var token = await service.GenerateRefreshTokenAsync(user);

        var result = await service.ValidateRefreshTokenAsync(token);

        result.Should().Be(user);
    }

    [Fact]
    public async Task ValidateRefreshTokenAsync_WithRotatedOutToken_ReturnsNullAndRevokesEverything()
    {
        var user = CreateUser();
        var userManager = MockUserManager();
        var signInManager = MockSignInManager(userManager);
        signInManager.CreateUserPrincipalAsync(user).Returns(MakePrincipal(user));
        signInManager.ValidateSecurityStampAsync(Arg.Any<ClaimsPrincipal>()).Returns(user);

        var service = CreateService(userManager, signInManager);
        var staleToken = await service.GenerateRefreshTokenAsync(user);

        // Rotate again - staleToken's embedded id no longer matches user.CurrentRefreshTokenId.
        await service.GenerateRefreshTokenAsync(user);

        var result = await service.ValidateRefreshTokenAsync(staleToken);

        result.Should().BeNull();
        await userManager.Received(1).UpdateSecurityStampAsync(user);
        user.CurrentRefreshTokenId.Should().BeNull();
    }

    [Fact]
    public async Task ValidateRefreshTokenAsync_WithMalformedToken_ReturnsNull()
    {
        var userManager = MockUserManager();
        var signInManager = MockSignInManager(userManager);
        var service = CreateService(userManager, signInManager);

        var result = await service.ValidateRefreshTokenAsync("not-a-real-protected-token");

        result.Should().BeNull();
    }

    [Fact]
    public async Task ValidateRefreshTokenAsync_WhenSecurityStampNoLongerMatches_ReturnsNull()
    {
        var user = CreateUser();
        var userManager = MockUserManager();
        var signInManager = MockSignInManager(userManager);
        signInManager.CreateUserPrincipalAsync(user).Returns(MakePrincipal(user));
        signInManager.ValidateSecurityStampAsync(Arg.Any<ClaimsPrincipal>()).Returns((ApplicationUser?)null);

        var service = CreateService(userManager, signInManager);
        var token = await service.GenerateRefreshTokenAsync(user);

        var result = await service.ValidateRefreshTokenAsync(token);

        result.Should().BeNull();
    }
}
