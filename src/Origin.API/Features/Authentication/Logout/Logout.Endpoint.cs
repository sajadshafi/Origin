using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Origin.API.Abstractions;
using Origin.API.Extensions;
using Origin.Infrastructure.Authentication;

namespace Origin.API.Features.Authentication.Logout;

public class LogoutEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/auth/logout", async (
            ClaimsPrincipal principal,
            [FromServices] LogoutHandler handler,
            CancellationToken cancellationToken) =>
        {
            var request = new LogoutRequest(principal);
            var result = await handler.HandleAsync(request, cancellationToken);
            return result.IsSuccess
                ? TypedResults.NoContent()
                : result.ToProblem();
        })
        .WithName("Logout")
        .WithTags("Auth")
        .RequireAuthorization(PolicyNames.RequireUser);
    }
}
