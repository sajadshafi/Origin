namespace Origin.API.Features.Authentication.GetCurrentUser;

public record GetCurrentUserResponse(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    IReadOnlyCollection<string> Roles);
