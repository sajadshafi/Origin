using System.Security.Claims;
using FluentAssertions;
using NSubstitute;
using Origin.API.Features.Authentication.GetCurrentUser;
using Origin.API.Features.Authentication.Shared;
using Origin.API.UnitTests.TestHelpers;
using Origin.Infrastructure.Identity;

namespace Origin.API.UnitTests.Features.Authentication;

public class GetCurrentUserHandlerTests
{
    private static ClaimsPrincipal PrincipalFor(Guid userId)
    {
        var identity = new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, userId.ToString())]);
        return new ClaimsPrincipal(identity);
    }

    [Fact]
    public async Task HandleAsync_WithKnownUser_ReturnsProfileAndRoles()
    {
        var userId = Guid.NewGuid();
        var user = new ApplicationUser { Id = userId, Email = "user@example.com", FirstName = "Ada", LastName = "Lovelace" };
        var userManager = IdentityTestHelpers.MockUserManager();
        userManager.FindByIdAsync(userId.ToString()).Returns(user);
        userManager.GetRolesAsync(user).Returns(["Admin"]);

        var handler = new GetCurrentUserHandler(userManager);
        var result = await handler.HandleAsync(new GetCurrentUserRequest(PrincipalFor(userId)), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Email.Should().Be("user@example.com");
        result.Value.Roles.Should().Contain("Admin");
    }

    [Fact]
    public async Task HandleAsync_WithoutIdentifierClaim_ReturnsInvalidToken()
    {
        var userManager = IdentityTestHelpers.MockUserManager();
        var anonymousPrincipal = new ClaimsPrincipal(new ClaimsIdentity());

        var handler = new GetCurrentUserHandler(userManager);
        var result = await handler.HandleAsync(new GetCurrentUserRequest(anonymousPrincipal), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(AuthErrors.InvalidToken);
    }

    [Fact]
    public async Task HandleAsync_WhenUserNoLongerExists_ReturnsUserNotFound()
    {
        var userId = Guid.NewGuid();
        var userManager = IdentityTestHelpers.MockUserManager();
        userManager.FindByIdAsync(userId.ToString()).Returns((ApplicationUser?)null);

        var handler = new GetCurrentUserHandler(userManager);
        var result = await handler.HandleAsync(new GetCurrentUserRequest(PrincipalFor(userId)), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(AuthErrors.UserNotFound);
    }
}
