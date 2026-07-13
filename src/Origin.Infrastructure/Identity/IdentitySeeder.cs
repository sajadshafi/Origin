using Microsoft.AspNetCore.Identity;

namespace Origin.Infrastructure.Identity;

/// <summary>
/// Seeds the default roles used by role-based authorization. Idempotent - safe to
/// run on every application startup.
/// </summary>
public static class IdentitySeeder
{
    private const string _defaultSuperAdminEmail = "superadmin@origin.com";
    private const string _defaultSuperAdminPassword = "SuperAdmin@123";

    public static async Task SeedRolesAsync(RoleManager<ApplicationRole> roleManager)
    {
        foreach (var roleName in Roles.Default)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new ApplicationRole(roleName));
            }
        }
    }

    /// <summary>
    /// Seeds a default super admin user for local development. Idempotent - safe to
    /// run on every application startup. Only creates the user if it does not already exist.
    /// </summary>
    public static async Task SeedSuperAdminUserAsync(
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager)
    {
        // Ensure role exists
        if (!await roleManager.RoleExistsAsync(Roles.SuperAdmin))
        {
            await roleManager.CreateAsync(new ApplicationRole(Roles.SuperAdmin));
        }

        // Check if super admin user already exists
        var existingUser = await userManager.FindByEmailAsync(_defaultSuperAdminEmail);
        if (existingUser != null)
        {
            return;
        }

        // Create new super admin user
        var superAdminUser = new ApplicationUser
        {
            UserName = _defaultSuperAdminEmail,
            Email = _defaultSuperAdminEmail,
            EmailConfirmed = true,
            FirstName = "Super",
            LastName = "Admin"
        };

        var result = await userManager.CreateAsync(superAdminUser, _defaultSuperAdminPassword);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(superAdminUser, Roles.SuperAdmin);
        }
    }
}
