namespace Origin.Infrastructure.Authentication;

/// <summary>
/// Centralized authorization policy names, registered in
/// <see cref="DependencyInjection.AddInfrastructure"/>. Never hardcode a policy or role
/// string directly on an endpoint/controller action - reference these instead.
/// </summary>
public static class PolicyNames
{
    /// <summary>Super Admin only.</summary>
    public const string RequireSuperAdmin = "RequireSuperAdmin";

    /// <summary>Super Admin or Admin.</summary>
    public const string RequireAdmin = "RequireAdmin";

    /// <summary>Super Admin, Admin, or Manager.</summary>
    public const string RequireManager = "RequireManager";

    /// <summary>Any authenticated user in one of Origin's known roles.</summary>
    public const string RequireUser = "RequireUser";
}
