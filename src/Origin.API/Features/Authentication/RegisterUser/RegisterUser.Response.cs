namespace Origin.API.Features.Authentication.RegisterUser;

public record RegisterUserResponse(
    Guid Id,
    string Email,
    string FirstName,
    string LastName);
