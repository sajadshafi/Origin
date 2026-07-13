using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Origin.Infrastructure.Authentication;
using Origin.Infrastructure.Email;
using Origin.Infrastructure.Identity;
using Origin.Infrastructure.Persistence;
using Origin.Infrastructure.Persistence.Interceptors;
using Origin.SharedKernel.Abstractions;

namespace Origin.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // 1. Add Options
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.Configure<EmailSettings>(configuration.GetSection(EmailSettings.SectionName));

        // 2. Add DbContext with Interceptors
        services.AddSingleton<AuditingInterceptor>();
        services.AddScoped<DispatchDomainEventsInterceptor>();
        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();

        services.AddDbContext<ApplicationDbContext>((sp, options) =>
        {
            var auditingInterceptor = sp.GetRequiredService<AuditingInterceptor>();
            var domainEventsInterceptor = sp.GetRequiredService<DispatchDomainEventsInterceptor>();

            options.UseNpgsql(configuration.GetConnectionString("origindb"))
                   .UseSnakeCaseNamingConvention()
                   .AddInterceptors(auditingInterceptor, domainEventsInterceptor);
        });

        // 3. Add Identity
        services.AddIdentityCore<ApplicationUser>(options =>
        {
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequireUppercase = true;
            options.Password.RequiredLength = 8;
            options.User.RequireUniqueEmail = true;
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
        })
        .AddRoles<ApplicationRole>()
        .AddSignInManager()
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders();

        // 4. Add Authentication & JWT. JwtOptions is bound once here via the options
        // pipeline (with startup validation) and resolved from IOptions<JwtOptions> below -
        // there is deliberately no second manual Bind() call, which previously left the
        // JwtBearer signing key unable to pick up config reloads independently of AuthService.
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .Validate(o => Encoding.UTF8.GetByteCount(o.Secret ?? string.Empty) >= 32,
                "Jwt:Secret must be configured and be at least 32 bytes (256 bits) long.")
            .Validate(o => !string.IsNullOrWhiteSpace(o.Issuer), "Jwt:Issuer must be configured.")
            .Validate(o => !string.IsNullOrWhiteSpace(o.Audience), "Jwt:Audience must be configured.")
            .ValidateOnStart();

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer();

        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((bearerOptions, jwtOptions) =>
            {
                var jwt = jwtOptions.Value;
                bearerOptions.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwt.Issuer,
                    ValidAudience = jwt.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Secret)),
                    ClockSkew = TimeSpan.Zero
                };
            });

        services.AddAuthorizationBuilder()
            .AddPolicy(PolicyNames.RequireSuperAdmin, policy => policy.RequireRole(Roles.SuperAdmin))
            .AddPolicy(PolicyNames.RequireAdmin, policy => policy.RequireRole(Roles.SuperAdmin, Roles.Admin))
            .AddPolicy(PolicyNames.RequireManager, policy => policy.RequireRole(Roles.SuperAdmin, Roles.Admin, Roles.Manager))
            .AddPolicy(PolicyNames.RequireUser, policy => policy.RequireRole(Roles.SuperAdmin, Roles.Admin, Roles.Manager, Roles.User));

        // 5. Refresh tokens: protected AuthenticationTicket via Data Protection, tied
        // directly to Identity (no separate refresh-token table). BearerTokenOptions is
        // configured purely as a named options container to obtain its RefreshTokenProtector -
        // the built-in Identity.Bearer scheme itself is never enabled.
        services.AddDataProtection().SetApplicationName("Origin");

        services.Configure<BearerTokenOptions>(IdentityConstants.BearerScheme, options =>
        {
            var protector = DataProtectionProvider.Create("Origin").CreateProtector("RefreshToken");
            options.RefreshTokenProtector = new TicketDataFormat(protector);
        });

        services.AddScoped<IAuthService, AuthService>();

        // 6. Add Email Service
        services.AddSingleton<IEmailService, SmtpEmailService>();

        return services;
    }
}
