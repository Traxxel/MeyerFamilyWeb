using XXXYYYZZZ.Domain.Entities;
using XXXYYYZZZ.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace XXXYYYZZZ.Infrastructure.Persistence.Configurations;

internal sealed class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.ToTable("Projects");

        builder.HasKey(project => project.Id);

        builder.Property(project => project.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(project => project.Description)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(project => project.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(project => project.IsArchived)
            .IsRequired();

        builder.Property(project => project.CreatedAtUtc)
            .IsRequired();

        builder.Property(project => project.ModifiedAtUtc);

        builder.HasOne(project => project.OwnerUser)
            .WithMany(user => user.OwnedProjects)
            .HasForeignKey(project => project.OwnerUserId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasData(new Project
        {
            Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
            Name = "Pilot XXXYYYZZZ",
            Description = "Erstes CRUD-Beispiel fuer das Fachmodul mit Status, Verantwortlichem und Frist.",
            Status = ProjectStatus.InProgress,
            DueDateUtc = new DateTime(2026, 6, 30, 0, 0, 0, DateTimeKind.Utc),
            OwnerUserId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
            IsArchived = false,
            CreatedAtUtc = new DateTime(2026, 3, 27, 0, 0, 0, DateTimeKind.Utc)
        });
    }
}
