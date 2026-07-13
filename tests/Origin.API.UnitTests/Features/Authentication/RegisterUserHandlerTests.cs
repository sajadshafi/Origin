using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using NSubstitute;
using Origin.API.Features.Authentication.RegisterUser;
using Origin.API.Features.Authentication.Shared;
using Origin.API.UnitTests.TestHelpers;
using Origin.Infrastructure.Identity;

namespace Origin.API.UnitTests.Features.Authentication;

public class RegisterUserHandlerTests
{
    [Fact]
    public async Task HandleAsync_WithNewEmail_CreatesUserAndReturnsResponse()
    {
        var userManager = IdentityTestHelpers.MockUserManager();
        userManager.FindByEmailAsync("new@example.com").Returns((ApplicationUser?)null);
        userManager.CreateAsync(Arg.Any<ApplicationUser>(), "Passw0rd!").Returns(IdentityResult.Success);

        var handler = new RegisterUserHandler(userManager, new RegisterUserValidator());
        var request = new RegisterUserRequest("new@example.com", "Passw0rd!", "Ada", "Lovelace");

        var result = await handler.HandleAsync(request, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Email.Should().Be("new@example.com");
        result.Value.FirstName.Should().Be("Ada");
        await userManager.Received(1).CreateAsync(
            Arg.Is<ApplicationUser>(u => u.Email == "new@example.com"), "Passw0rd!");
    }

    [Fact]
    public async Task HandleAsync_WithExistingEmail_ReturnsEmailAlreadyTakenWithoutCreating()
    {
        var userManager = IdentityTestHelpers.MockUserManager();
        userManager.FindByEmailAsync("taken@example.com").Returns(new ApplicationUser { Email = "taken@example.com" });

        var handler = new RegisterUserHandler(userManager, new RegisterUserValidator());
        var request = new RegisterUserRequest("taken@example.com", "Passw0rd!", "Ada", "Lovelace");

        var result = await handler.HandleAsync(request, CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(AuthErrors.EmailAlreadyTaken);
        await userManager.DidNotReceive().CreateAsync(Arg.Any<ApplicationUser>(), Arg.Any<string>());
    }

    [Fact]
    public async Task HandleAsync_WhenIdentityCreationFails_ReturnsMappedErrors()
    {
        var userManager = IdentityTestHelpers.MockUserManager();
        userManager.FindByEmailAsync(Arg.Any<string>()).Returns((ApplicationUser?)null);
        userManager.CreateAsync(Arg.Any<ApplicationUser>(), Arg.Any<string>())
            .Returns(IdentityResult.Failed(new IdentityError { Code = "PasswordTooShort", Description = "Too short." }));

        var handler = new RegisterUserHandler(userManager, new RegisterUserValidator());
        var request = new RegisterUserRequest("new@example.com", "abcdef", "Ada", "Lovelace");

        var result = await handler.HandleAsync(request, CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Errors.Should().ContainSingle(e => e.Code == "PasswordTooShort");
    }

    [Fact]
    public async Task HandleAsync_WithShortPassword_ReturnsValidationErrorWithoutCallingUserManager()
    {
        var userManager = IdentityTestHelpers.MockUserManager();

        var handler = new RegisterUserHandler(userManager, new RegisterUserValidator());
        var request = new RegisterUserRequest("new@example.com", "123", "Ada", "Lovelace");

        var result = await handler.HandleAsync(request, CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        await userManager.DidNotReceive().FindByEmailAsync(Arg.Any<string>());
    }
}
