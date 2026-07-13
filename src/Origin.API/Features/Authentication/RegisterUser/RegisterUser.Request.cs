namespace Origin.API.Features.Authentication.RegisterUser;

public record RegisterUserRequest(
    string Email,
    string Password,
    string FirstName,
    string LastName);
