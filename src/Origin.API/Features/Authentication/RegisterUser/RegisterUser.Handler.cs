using FluentValidation;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Origin.API.Features.Authentication.Shared;
using Origin.Infrastructure.Identity;
using Origin.SharedKernel.Abstractions;
using Origin.SharedKernel.Results;

namespace Origin.API.Features.Authentication.RegisterUser;

public class RegisterUserHandler(
    UserManager<ApplicationUser> userManager,
    IValidator<RegisterUserRequest> validator) : IHandler
{
    // Every self-registered account gets the baseline "User" role, so the RequireUser
    // authorization policy (and any endpoint gated by it) works out of the box.
    public async Task<Result<RegisterUserResponse>> HandleAsync(
        RegisterUserRequest request,
        CancellationToken cancellationToken = default)
    {
        // 1. Input Validation
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                .Select(e => Error.Validation(e.PropertyName, e.ErrorMessage));
            return Result.Failure<RegisterUserResponse>(errors);
        }

        // 2. Check if email is already taken
        var existingUser = await userManager.FindByEmailAsync(request.Email);
        if (existingUser is not null)
        {
            return Result.Failure<RegisterUserResponse>(AuthErrors.EmailAlreadyTaken);
        }

        // 3. Create User
        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim()
        };

        var identityResult = await userManager.CreateAsync(user, request.Password);
        if (!identityResult.Succeeded)
        {
            var errors = identityResult.Errors
                .Select(e => Error.Failure(e.Code, e.Description));
            return Result.Failure<RegisterUserResponse>(errors);
        }

        await userManager.AddToRoleAsync(user, Roles.User);

        // 4. Map & Return
        var response = user.Adapt<RegisterUserResponse>();
        return Result.Success(response);
    }
}
