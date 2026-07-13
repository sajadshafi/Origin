using FluentAssertions;
using Microsoft.Extensions.Options;
using NSubstitute;
using Origin.API.Features.Authentication.RefreshToken;
using Origin.API.Features.Authentication.Shared;
using Origin.Infrastructure.Authentication;
using Origin.Infrastructure.Identity;

namespace Origin.API.UnitTests.Features.Authentication;

public class RefreshTokenHandlerTests
{
    private static IOptions<JwtOptions> JwtOptions() =>
        Options.Create(new JwtOptions { ExpiryMinutes = 15, RefreshTokenExpiryDays = 7 });

    [Fact]
    public async Task HandleAsync_WithValidToken_RotatesAndReturnsNewTokens()
    {
        var user = new ApplicationUser { Email = "user@example.com" };
        var authService = Substitute.For<IAuthService>();
        authService.ValidateRefreshTokenAsync("valid-token").Returns(user);
        authService.GenerateAccessTokenAsync(user).Returns("new-access-token");
        authService.GenerateRefreshTokenAsync(user).Returns("new-refresh-token");

        var handler = new RefreshTokenHandler(authService, JwtOptions(), new RefreshTokenValidator());
        var result = await handler.HandleAsync(new RefreshTokenRequest("valid-token"), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.AccessToken.Should().Be("new-access-token");
        result.Value.RefreshToken.Should().Be("new-refresh-token");
    }

    [Fact]
    public async Task HandleAsync_WithInvalidToken_ReturnsInvalidTokenError()
    {
        var authService = Substitute.For<IAuthService>();
        authService.ValidateRefreshTokenAsync(Arg.Any<string>()).Returns((ApplicationUser?)null);

        var handler = new RefreshTokenHandler(authService, JwtOptions(), new RefreshTokenValidator());
        var result = await handler.HandleAsync(new RefreshTokenRequest("bad-token"), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(AuthErrors.InvalidToken);
        await authService.DidNotReceive().GenerateAccessTokenAsync(Arg.Any<ApplicationUser>());
    }

    [Fact]
    public async Task HandleAsync_WithEmptyToken_ReturnsValidationErrorWithoutCallingAuthService()
    {
        var authService = Substitute.For<IAuthService>();

        var handler = new RefreshTokenHandler(authService, JwtOptions(), new RefreshTokenValidator());
        var result = await handler.HandleAsync(new RefreshTokenRequest(string.Empty), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        await authService.DidNotReceive().ValidateRefreshTokenAsync(Arg.Any<string>());
    }
}
