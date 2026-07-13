using FluentValidation.TestHelper;
using Origin.API.Features.Authentication.RegisterUser;

namespace Origin.API.UnitTests.Features.Authentication;

public class RegisterUserValidatorTests
{
    private readonly RegisterUserValidator _validator = new();

    private static RegisterUserRequest ValidRequest() =>
        new("user@example.com", "Passw0rd!", "Ada", "Lovelace");

    [Fact]
    public void Validate_WithValidRequest_HasNoValidationErrors()
    {
        var result = _validator.TestValidate(ValidRequest());

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_WithInvalidEmail_HasValidationErrorForEmail()
    {
        var result = _validator.TestValidate(ValidRequest() with { Email = "not-an-email" });

        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void Validate_WithShortPassword_HasValidationErrorForPassword()
    {
        var result = _validator.TestValidate(ValidRequest() with { Password = "123" });

        result.ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Fact]
    public void Validate_WithEmptyFirstName_HasValidationErrorForFirstName()
    {
        var result = _validator.TestValidate(ValidRequest() with { FirstName = string.Empty });

        result.ShouldHaveValidationErrorFor(x => x.FirstName);
    }

    [Fact]
    public void Validate_WithEmptyLastName_HasValidationErrorForLastName()
    {
        var result = _validator.TestValidate(ValidRequest() with { LastName = string.Empty });

        result.ShouldHaveValidationErrorFor(x => x.LastName);
    }
}
