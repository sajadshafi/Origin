using Mapster;
using Origin.Infrastructure.Identity;
using Origin.API.Features.Authentication.RegisterUser;
using Origin.API.Features.Authentication.GetCurrentUser;

namespace Origin.API.Features.Authentication.Shared;

public class AuthMappings : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<ApplicationUser, RegisterUserResponse>();
        config.NewConfig<ApplicationUser, GetCurrentUserResponse>();
    }
}
