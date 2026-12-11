using Identity.Api.Users;

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Identity.Api.Database;

internal sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options)
{
    public const string ConnectionName = "users-db";

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.HasDefaultSchema(DatabaseSchemas.Users);

        builder.Entity<ApplicationUser>().ToTable("Users");

        builder.Entity<IdentityRole<Guid>>().ToTable("Roles");

        builder.Entity<IdentityUserRole<Guid>>().ToTable("UserRoles");

        builder.Entity<IdentityUserClaim<Guid>>().ToTable("UserClaims");

        builder.Entity<IdentityUserLogin<Guid>>().ToTable("UserLogins");

        builder.Entity<IdentityUserToken<Guid>>().ToTable("UserTokens");

        builder.Entity<IdentityRoleClaim<Guid>>().ToTable("RoleClaims");

        builder.Entity<IdentityUserPasskey<Guid>>().ToTable("UserPasskeys");
    }
}
