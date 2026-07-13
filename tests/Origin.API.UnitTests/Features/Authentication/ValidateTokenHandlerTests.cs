using System.Security.Claims;
using FluentAssertions;
using Origin.API.Features.Authentication.Shared;
using Origin.API.Features.Authentication.ValidateToken;

namespace Origin.API.UnitTests.Features.Authentication;

public class ValidateTokenHandlerTests
{
    [Fact]
    public async Task HandleAsync_WithAuthenticatedPrincipal_ReturnsValidResponse()
    {
        var userId = Guid.NewGuid();
        var identity = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Email, "user@example.com")
        ], authenticationType: "TestAuth");
        var principal = new ClaimsPrincipal(identity);

        var handler = new ValidateTokenHandler();
        var result = await handler.HandleAsync(new ValidateTokenRequest(principal), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.IsValid.Should().BeTrue();
        result.Value.UserId.Should().Be(userId);
        result.Value.Email.Should().Be("user@example.com");
    }

    [Fact]
    public async Task HandleAsync_WithUnauthenticatedPrincipal_ReturnsInvalidToken()
    {
        var principal = new ClaimsPrincipal(new ClaimsIdentity()); // no authenticationType => not authenticated

        var handler = new ValidateTokenHandler();
        var result = await handler.HandleAsync(new ValidateTokenRequest(principal), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(AuthErrors.InvalidToken);
    }

    [Fact]
    public async Task HandleAsync_WithoutNameIdentifierClaim_ReturnsInvalidToken()
    {
        var identity = new ClaimsIdentity([new Claim(ClaimTypes.Email, "user@example.com")], authenticationType: "TestAuth");
        var principal = new ClaimsPrincipal(identity);

        var handler = new ValidateTokenHandler();
        var result = await handler.HandleAsync(new ValidateTokenRequest(principal), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(AuthErrors.InvalidToken);
    }
}
