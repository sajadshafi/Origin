using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Origin.API.Features.Authentication.Shared;
using Origin.Infrastructure.Authentication;
using Origin.Infrastructure.Identity;
using Origin.SharedKernel.Abstractions;
using Origin.SharedKernel.Results;

namespace Origin.API.Features.Authentication.Login;

public class LoginHandler(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    IAuthService authService,
    IOptions<JwtOptions> jwtOptions,
    IValidator<LoginRequest> validator) : IHandler
{
    private readonly JwtOptions _jwtOptions = jwtOptions.Value;

    public async Task<Result<LoginResponse>> HandleAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        // 1. Input Validation
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                .Select(e => Error.Validation(e.PropertyName, e.ErrorMessage));
            return Result.Failure<LoginResponse>(errors);
        }

        // 2. Verify Credentials (routed through SignInManager, not UserManager, so failed
        // attempts increment AccessFailedCount and Identity's own lockout policy applies).
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is null)
        {
            return Result.Failure<LoginResponse>(AuthErrors.InvalidCredentials);
        }

        var signInResult = await signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);
        if (signInResult.IsLockedOut)
        {
            return Result.Failure<LoginResponse>(AuthErrors.AccountLockedOut);
        }

        if (!signInResult.Succeeded)
        {
            return Result.Failure<LoginResponse>(AuthErrors.InvalidCredentials);
        }

        // 3. Generate Access & Refresh Tokens
        var accessToken = await authService.GenerateAccessTokenAsync(user);
        var refreshToken = await authService.GenerateRefreshTokenAsync(user);

        var accessExpiry = DateTime.UtcNow.AddMinutes(_jwtOptions.ExpiryMinutes);
        var refreshExpiry = DateTime.UtcNow.AddDays(_jwtOptions.RefreshTokenExpiryDays);

        return Result.Success(new LoginResponse(
            accessToken,
            refreshToken,
            accessExpiry,
            refreshExpiry));
    }
}
