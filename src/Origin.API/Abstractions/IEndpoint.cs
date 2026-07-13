using Microsoft.AspNetCore.Routing;

namespace Origin.API.Abstractions;

public interface IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app);
}
