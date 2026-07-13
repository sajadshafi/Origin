using FluentValidation.TestHelper;
using Origin.API.Features.Authentication.RefreshToken;

namespace Origin.API.UnitTests.Features.Authentication;

public class RefreshTokenValidatorTests
{
    private readonly RefreshTokenValidator _validator = new();

    [Fact]
    public void Validate_WithEmptyToken_HasValidationError()
    {
        var result = _validator.TestValidate(new RefreshTokenRequest(string.Empty));

        result.ShouldHaveValidationErrorFor(x => x.RefreshToken);
    }

    [Fact]
    public void Validate_WithToken_HasNoValidationErrors()
    {
        var result = _validator.TestValidate(new RefreshTokenRequest("some-token"));

        result.ShouldNotHaveAnyValidationErrors();
    }
}
