using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Origin.Infrastructure.Identity;

namespace Origin.Infrastructure.Persistence.EntityConfigurations.Identity;

/// <summary>
/// Table-name overrides for every ASP.NET Core Identity table. IdentityDbContext's own
/// OnModelCreating already calls ToTable("AspNetUsers") etc. explicitly, and an explicit
/// table name is not affected by the snake_case naming convention plugin - so every
/// Identity table must be re-mapped here to keep the schema consistently snake_case.
/// Column and key names are still handled automatically by the naming convention.
/// </summary>
public class IdentityEntitiesConfiguration :
    IEntityConfiguration<ApplicationUser>,
    IEntityConfiguration<ApplicationRole>,
    IEntityConfiguration<IdentityUserRole<Guid>>,
    IEntityConfiguration<IdentityUserClaim<Guid>>,
    IEntityConfiguration<IdentityUserLogin<Guid>>,
    IEntityConfiguration<IdentityRoleClaim<Guid>>,
    IEntityConfiguration<IdentityUserToken<Guid>>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.ToTable("users");

        // IdentityDbContext names these indexes explicitly (UserNameIndex/EmailIndex),
        // which - like table names - bypasses the naming convention plugin.
        builder.HasIndex(u => u.NormalizedUserName).HasDatabaseName("ix_users_normalized_user_name");
        builder.HasIndex(u => u.NormalizedEmail).HasDatabaseName("ix_users_normalized_email");
    }

    public void Configure(EntityTypeBuilder<ApplicationRole> builder)
    {
        builder.ToTable("roles");

        builder.HasIndex(r => r.NormalizedName).HasDatabaseName("ix_roles_normalized_name");
    }

    public void Configure(EntityTypeBuilder<IdentityUserRole<Guid>> builder) => builder.ToTable("user_roles");

    public void Configure(EntityTypeBuilder<IdentityUserClaim<Guid>> builder) => builder.ToTable("user_claims");

    public void Configure(EntityTypeBuilder<IdentityUserLogin<Guid>> builder) => builder.ToTable("user_logins");

    public void Configure(EntityTypeBuilder<IdentityRoleClaim<Guid>> builder) => builder.ToTable("role_claims");

    public void Configure(EntityTypeBuilder<IdentityUserToken<Guid>> builder) => builder.ToTable("user_tokens");
}
