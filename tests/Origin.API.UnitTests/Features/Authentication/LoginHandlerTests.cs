using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using NSubstitute;
using Origin.API.Features.Authentication.Login;
using Origin.API.Features.Authentication.Shared;
using Origin.API.UnitTests.TestHelpers;
using Origin.Infrastructure.Authentication;
using Origin.Infrastructure.Identity;

namespace Origin.API.UnitTests.Features.Authentication;

public class LoginHandlerTests
{
    private static IOptions<JwtOptions> JwtOptions() =>
        Options.Create(new JwtOptions { ExpiryMinutes = 15, RefreshTokenExpiryDays = 7 });

    [Fact]
    public async Task HandleAsync_WithValidCredentials_ReturnsTokens()
    {
        var user = new ApplicationUser { Email = "user@example.com" };
        var userManager = IdentityTestHelpers.MockUserManager();
        userManager.FindByEmailAsync("user@example.com").Returns(user);

        var signInManager = IdentityTestHelpers.MockSignInManager(userManager);
        signInManager.CheckPasswordSignInAsync(user, "Passw0rd!", true).Returns(SignInResult.Success);

        var authService = Substitute.For<IAuthService>();
        authService.GenerateAccessTokenAsync(user).Returns("access-token");
        authService.GenerateRefreshTokenAsync(user).Returns("refresh-token");

        var handler = new LoginHandler(userManager, signInManager, authService, JwtOptions(), new LoginValidator());
        var result = await handler.HandleAsync(new LoginRequest("user@example.com", "Passw0rd!"), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.AccessToken.Should().Be("access-token");
        result.Value.RefreshToken.Should().Be("refresh-token");
    }

    [Fact]
    public async Task HandleAsync_WithUnknownEmail_ReturnsInvalidCredentialsWithoutGeneratingTokens()
    {
        var userManager = IdentityTestHelpers.MockUserManager();
        userManager.FindByEmailAsync(Arg.Any<string>()).Returns((ApplicationUser?)null);
        var signInManager = IdentityTestHelpers.MockSignInManager(userManager);
        var authService = Substitute.For<IAuthService>();

        var handler = new LoginHandler(userManager, signInManager, authService, JwtOptions(), new LoginValidator());
        var result = await handler.HandleAsync(new LoginRequest("missing@example.com", "Passw0rd!"), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(AuthErrors.InvalidCredentials);
        await authService.DidNotReceive().GenerateAccessTokenAsync(Arg.Any<ApplicationUser>());
    }

    [Fact]
    public async Task HandleAsync_WithWrongPassword_ReturnsInvalidCredentials()
    {
        var user = new ApplicationUser { Email = "user@example.com" };
        var userManager = IdentityTestHelpers.MockUserManager();
        userManager.FindByEmailAsync("user@example.com").Returns(user);

        var signInManager = IdentityTestHelpers.MockSignInManager(userManager);
        signInManager.CheckPasswordSignInAsync(user, "wrong", true).Returns(SignInResult.Failed);

        var authService = Substitute.For<IAuthService>();

        var handler = new LoginHandler(userManager, signInManager, authService, JwtOptions(), new LoginValidator());
        var result = await handler.HandleAsync(new LoginRequest("user@example.com", "wrong"), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(AuthErrors.InvalidCredentials);
    }

    [Fact]
    public async Task HandleAsync_WithLockedOutAccount_ReturnsAccountLockedOut()
    {
        var user = new ApplicationUser { Email = "user@example.com" };
        var userManager = IdentityTestHelpers.MockUserManager();
        userManager.FindByEmailAsync("user@example.com").Returns(user);

        var signInManager = IdentityTestHelpers.MockSignInManager(userManager);
        signInManager.CheckPasswordSignInAsync(user, "Passw0rd!", true).Returns(SignInResult.LockedOut);

        var authService = Substitute.For<IAuthService>();

        var handler = new LoginHandler(userManager, signInManager, authService, JwtOptions(), new LoginValidator());
        var result = await handler.HandleAsync(new LoginRequest("user@example.com", "Passw0rd!"), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(AuthErrors.AccountLockedOut);
        await authService.DidNotReceive().GenerateAccessTokenAsync(Arg.Any<ApplicationUser>());
    }

    [Fact]
    public async Task HandleAsync_WithInvalidEmailFormat_ReturnsValidationErrorWithoutCallingUserManager()
    {
        var userManager = IdentityTestHelpers.MockUserManager();
        var signInManager = IdentityTestHelpers.MockSignInManager(userManager);
        var authService = Substitute.For<IAuthService>();

        var handler = new LoginHandler(userManager, signInManager, authService, JwtOptions(), new LoginValidator());
        var result = await handler.HandleAsync(new LoginRequest("not-an-email", "Passw0rd!"), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        await userManager.DidNotReceive().FindByEmailAsync(Arg.Any<string>());
    }
}
