namespace Origin.API.Features.Authentication.ValidateToken;

public record ValidateTokenResponse(
    bool IsValid,
    Guid UserId,
    string Email);
