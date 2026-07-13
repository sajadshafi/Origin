using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NSubstitute;
using Origin.Infrastructure.Identity;

namespace Origin.API.UnitTests.TestHelpers;

/// <summary>
/// Builds substitutable <see cref="UserManager{TUser}"/> and <see cref="SignInManager{TUser}"/>
/// instances. Both have no interface, so every member handlers call on them must be virtual
/// (they are, by ASP.NET Core Identity's own design, specifically to support this kind of
/// substitution).
/// </summary>
internal static class IdentityTestHelpers
{
    public static UserManager<ApplicationUser> MockUserManager()
    {
        var store = Substitute.For<IUserStore<ApplicationUser>>();
        return Substitute.For<UserManager<ApplicationUser>>(
            store, null, null, null, null, null, null, null, null);
    }

    public static SignInManager<ApplicationUser> MockSignInManager(UserManager<ApplicationUser> userManager)
    {
        var contextAccessor = Substitute.For<IHttpContextAccessor>();
        var claimsFactory = Substitute.For<IUserClaimsPrincipalFactory<ApplicationUser>>();
        var options = Substitute.For<IOptions<IdentityOptions>>();
        options.Value.Returns(new IdentityOptions());
        var logger = Substitute.For<ILogger<SignInManager<ApplicationUser>>>();
        var schemes = Substitute.For<IAuthenticationSchemeProvider>();
        var confirmation = Substitute.For<IUserConfirmation<ApplicationUser>>();

        return Substitute.For<SignInManager<ApplicationUser>>(
            userManager, contextAccessor, claimsFactory, options, logger, schemes, confirmation);
    }
}
