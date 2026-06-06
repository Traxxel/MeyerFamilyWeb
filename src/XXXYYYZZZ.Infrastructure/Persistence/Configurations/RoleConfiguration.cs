using XXXYYYZZZ.Domain.Entities;
using XXXYYYZZZ.Infrastructure.Persistence.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace XXXYYYZZZ.Infrastructure.Persistence.Configurations;

internal sealed class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Roles");

        builder.HasKey(role => role.Id);

        builder.Property(role => role.Name)
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(role => role.Description)
            .HasMaxLength(512)
            .IsRequired();

        builder.Property(role => role.CreatedAtUtc)
            .IsRequired();

        builder.Property(role => role.ModifiedAtUtc);

        builder.HasIndex(role => role.Name)
            .IsUnique();

        builder.HasData(
            new Role
            {
                Id = IdentitySeedData.AdminRoleId,
                Name = "Admin",
                Description = "Kann Benutzer verwalten, Rollen vergeben und Systemeinstellungen pflegen.",
                CreatedAtUtc = IdentitySeedData.SeededAtUtc
            },
            new Role
            {
                Id = IdentitySeedData.ManagerRoleId,
                Name = "Manager",
                Description = "Kann fachliche Daten verwalten und Berichte einsehen.",
                CreatedAtUtc = IdentitySeedData.SeededAtUtc
            },
            new Role
            {
                Id = IdentitySeedData.UserRoleId,
                Name = "User",
                Description = "Kann eigene Daten sehen und normale Fachfunktionen verwenden.",
                CreatedAtUtc = IdentitySeedData.SeededAtUtc
            });
    }
}
