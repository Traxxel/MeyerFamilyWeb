using XXXYYYZZZ.Domain.Entities;
using XXXYYYZZZ.Infrastructure.Persistence.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace XXXYYYZZZ.Infrastructure.Persistence.Configurations;

internal sealed class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
{
    public void Configure(EntityTypeBuilder<UserRole> builder)
    {
        builder.ToTable("UserRoles");

        builder.HasKey(userRole => userRole.Id);

        builder.Property(userRole => userRole.CreatedAtUtc)
            .IsRequired();

        builder.Property(userRole => userRole.ModifiedAtUtc);

        builder.HasIndex(userRole => new { userRole.UserId, userRole.RoleId })
            .IsUnique();

        builder.HasOne(userRole => userRole.User)
            .WithMany(user => user.UserRoles)
            .HasForeignKey(userRole => userRole.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(userRole => userRole.Role)
            .WithMany(role => role.UserRoles)
            .HasForeignKey(userRole => userRole.RoleId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasData(new UserRole
        {
            Id = IdentitySeedData.AdminUserRoleId,
            UserId = IdentitySeedData.AdminUserId,
            RoleId = IdentitySeedData.AdminRoleId,
            CreatedAtUtc = IdentitySeedData.SeededAtUtc
        });
    }
}
