using XXXYYYZZZ.Domain.Entities;
using XXXYYYZZZ.Domain.Enums;
using XXXYYYZZZ.Infrastructure.Persistence.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace XXXYYYZZZ.Infrastructure.Persistence.Configurations;

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        builder.HasKey(user => user.Id);

        builder.Property(user => user.UserName)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(user => user.Email)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(user => user.PasswordHash)
            .HasMaxLength(512)
            .IsRequired();

        builder.Property(user => user.DisplayName)
            .HasMaxLength(256);

        builder.Property(user => user.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(user => user.IsActive)
            .IsRequired();

        builder.Property(user => user.CreatedAtUtc)
            .IsRequired();

        builder.Property(user => user.ModifiedAtUtc);

        builder.HasIndex(user => user.UserName)
            .IsUnique();

        builder.HasIndex(user => user.Email)
            .IsUnique();

        builder.HasData(new User
        {
            Id = IdentitySeedData.AdminUserId,
            UserName = "stefan@meyer-luenen.de",
            Email = "stefan@meyer-luenen.de",
            PasswordHash = IdentitySeedData.AdminPasswordHash,
            DisplayName = "Stefan Meyer",
            Status = UserStatus.Active,
            IsActive = true,
            CreatedAtUtc = IdentitySeedData.SeededAtUtc
        });
    }
}
