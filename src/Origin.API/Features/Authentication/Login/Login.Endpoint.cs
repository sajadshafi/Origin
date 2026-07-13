using Microsoft.AspNetCore.Mvc;
using Origin.API.Abstractions;
using Origin.API.Extensions;

namespace Origin.API.Features.Authentication.Login;

public class LoginEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/auth/login", async (
            LoginRequest request,
            [FromServices] LoginHandler handler,
            CancellationToken cancellationToken) =>
        {
            var result = await handler.HandleAsync(request, cancellationToken);
            return result.IsSuccess
                ? TypedResults.Ok(result.Value)
                : result.ToProblem();
        })
        .WithName("Login")
        .WithTags("Auth");
    }
}
