using System.Security.Claims;
using FluentAssertions;
using NSubstitute;
using Origin.API.Features.Authentication.Logout;
using Origin.API.UnitTests.TestHelpers;
using Origin.Infrastructure.Identity;

namespace Origin.API.UnitTests.Features.Authentication;

public class LogoutHandlerTests
{
    private static ClaimsPrincipal PrincipalFor(Guid userId)
    {
        var identity = new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, userId.ToString())]);
        return new ClaimsPrincipal(identity);
    }

    [Fact]
    public async Task HandleAsync_WithAuthenticatedUser_RotatesSecurityStamp()
    {
        var userId = Guid.NewGuid();
        var user = new ApplicationUser { Id = userId };
        var userManager = IdentityTestHelpers.MockUserManager();
        userManager.FindByIdAsync(userId.ToString()).Returns(user);

        var handler = new LogoutHandler(userManager);
        var result = await handler.HandleAsync(new LogoutRequest(PrincipalFor(userId)), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        await userManager.Received(1).UpdateSecurityStampAsync(user);
    }

    [Fact]
    public async Task HandleAsync_WithoutNameIdentifierClaim_SucceedsWithoutTouchingUserManager()
    {
        var userManager = IdentityTestHelpers.MockUserManager();
        var anonymousPrincipal = new ClaimsPrincipal(new ClaimsIdentity());

        var handler = new LogoutHandler(userManager);
        var result = await handler.HandleAsync(new LogoutRequest(anonymousPrincipal), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        await userManager.DidNotReceive().UpdateSecurityStampAsync(Arg.Any<ApplicationUser>());
    }
}
