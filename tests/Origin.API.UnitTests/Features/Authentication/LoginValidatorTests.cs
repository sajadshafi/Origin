using FluentValidation.TestHelper;
using Origin.API.Features.Authentication.Login;

namespace Origin.API.UnitTests.Features.Authentication;

public class LoginValidatorTests
{
    private readonly LoginValidator _validator = new();

    [Fact]
    public void Validate_WithEmptyEmail_HasValidationError()
    {
        var result = _validator.TestValidate(new LoginRequest(string.Empty, "Passw0rd!"));

        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void Validate_WithInvalidEmailFormat_HasValidationError()
    {
        var result = _validator.TestValidate(new LoginRequest("not-an-email", "Passw0rd!"));

        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void Validate_WithEmptyPassword_HasValidationError()
    {
        var result = _validator.TestValidate(new LoginRequest("user@example.com", string.Empty));

        result.ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Fact]
    public void Validate_WithValidRequest_HasNoValidationErrors()
    {
        var result = _validator.TestValidate(new LoginRequest("user@example.com", "Passw0rd!"));

        result.ShouldNotHaveAnyValidationErrors();
    }
}
