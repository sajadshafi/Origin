using Microsoft.AspNetCore.Mvc;
using Origin.API.Abstractions;
using Origin.API.Extensions;

namespace Origin.API.Features.Authentication.RefreshToken;

public class RefreshTokenEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/auth/refresh", async (
            RefreshTokenRequest request,
            [FromServices] RefreshTokenHandler handler,
            CancellationToken cancellationToken) =>
        {
            var result = await handler.HandleAsync(request, cancellationToken);
            return result.IsSuccess
                ? TypedResults.Ok(result.Value)
                : result.ToProblem();
        })
        .WithName("RefreshToken")
        .WithTags("Auth");
    }
}
