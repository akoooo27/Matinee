using Identity.Api.IdentityCore;
using Identity.Api.IdentityCore.Entities;

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

using Wolverine.EntityFrameworkCore;

namespace Identity.Api.Database;

internal sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options)
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.HasDefaultSchema(Schemas.IdentityCore);
        builder.MapIdentityTables();
        builder.MapWolverineEnvelopeStorage(Schemas.Wolverine);
    }
}
