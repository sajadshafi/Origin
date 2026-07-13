using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Origin.API.Abstractions;
using Origin.API.Extensions;
using Origin.Infrastructure.Authentication;

namespace Origin.API.Features.Authentication.GetCurrentUser;

public class GetCurrentUserEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/auth/me", async (
            ClaimsPrincipal principal,
            [FromServices] GetCurrentUserHandler handler,
            CancellationToken cancellationToken) =>
        {
            var request = new GetCurrentUserRequest(principal);
            var result = await handler.HandleAsync(request, cancellationToken);
            return result.IsSuccess
                ? TypedResults.Ok(result.Value)
                : result.ToProblem();
        })
        .WithName("GetCurrentUser")
        .WithTags("Auth")
        .RequireAuthorization(PolicyNames.RequireUser);
    }
}
