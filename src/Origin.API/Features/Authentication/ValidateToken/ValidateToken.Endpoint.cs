using System.Security.Claims;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Origin.API.Abstractions;
using Origin.API.Extensions;
using Origin.Infrastructure.Authentication;

namespace Origin.API.Features.Authentication.ValidateToken;

public class ValidateTokenEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/auth/validate", async (
            ClaimsPrincipal principal,
            [FromServices] ValidateTokenHandler handler,
            CancellationToken cancellationToken) =>
        {
            var request = new ValidateTokenRequest(principal);
            var result = await handler.HandleAsync(request, cancellationToken);
            return result.IsSuccess
                ? TypedResults.Ok(result.Value)
                : result.ToProblem();
        })
        .WithName("ValidateToken")
        .WithTags("Auth")
        .RequireAuthorization(PolicyNames.RequireUser);
    }
}
