namespace Origin.Infrastructure.Identity;

/// <summary>
/// Centralized role names. Never hardcode role strings elsewhere in the application.
/// </summary>
public static class Roles
{
    public const string SuperAdmin = "Super Admin";
    public const string Admin = nameof(Admin);
    public const string User = nameof(User);
    public const string Manager = nameof(Manager);

    public static readonly IReadOnlyCollection<string> Default = [SuperAdmin, Admin, User, Manager];
}
