using Microsoft.EntityFrameworkCore;

using Wolverine.EntityFrameworkCore;

namespace Notifications.Api.Database;

internal sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema(Schemas.Notifications);
        modelBuilder.MapWolverineEnvelopeStorage(Schemas.Wolverine);
    }
}
