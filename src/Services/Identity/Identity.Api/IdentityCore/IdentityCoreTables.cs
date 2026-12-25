using Identity.Api.IdentityCore.Entities;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Identity.Api.IdentityCore;

internal static class IdentityCoreTables
{
    public static void MapIdentityTables(this ModelBuilder builder)
    {
        builder.Entity<ApplicationUser>(user =>
        {
            user.ToTable("users");

            user
                .HasIndex(u => u.NormalizedUserName)
                .HasDatabaseName("ix_users_normalized_user_name");

            user
                .HasIndex(u => u.NormalizedEmail)
                .HasDatabaseName("ix_users_normalized_email");
        });

        builder.Entity<IdentityRole<Guid>>(role =>
        {
            role.ToTable("roles");

            role
                .HasIndex(r => r.NormalizedName)
                .HasDatabaseName("ix_roles_normalized_name");
        });

        builder
            .Entity<IdentityUserRole<Guid>>()
            .ToTable("user_roles");

        builder
            .Entity<IdentityUserClaim<Guid>>()
            .ToTable("user_claims");

        builder
            .Entity<IdentityUserLogin<Guid>>()
            .ToTable("user_logins");

        builder
            .Entity<IdentityUserToken<Guid>>()
            .ToTable("user_tokens");

        builder
            .Entity<IdentityRoleClaim<Guid>>()
            .ToTable("role_claims");

        builder
            .Entity<IdentityUserPasskey<Guid>>()
            .ToTable("user_passkeys");
    }
}
