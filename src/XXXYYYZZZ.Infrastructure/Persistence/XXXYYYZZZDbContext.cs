using XXXYYYZZZ.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace XXXYYYZZZ.Infrastructure.Persistence;

public sealed class XXXYYYZZZDbContext(DbContextOptions<XXXYYYZZZDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<Project> Projects => Set<Project>();

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditInformation();
        return base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(XXXYYYZZZDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }

    private void ApplyAuditInformation()
    {
        var changedEntries = ChangeTracker.Entries()
            .Where(entry => entry.Entity is Domain.Common.AuditableEntity &&
                            (entry.State == EntityState.Added || entry.State == EntityState.Modified));

        foreach (var entry in changedEntries)
        {
            var entity = (Domain.Common.AuditableEntity)entry.Entity;

            if (entry.State == EntityState.Added)
            {
                entity.CreatedAtUtc = DateTime.UtcNow;
            }
            else
            {
                entity.ModifiedAtUtc = DateTime.UtcNow;
            }
        }
    }
}
