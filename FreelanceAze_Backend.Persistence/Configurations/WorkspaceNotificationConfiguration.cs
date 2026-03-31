using FreelanceAze_Backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FreelanceAze_Backend.Persistence.Configurations;

public class WorkspaceNotificationConfiguration : IEntityTypeConfiguration<WorkspaceNotification>
{
    public void Configure(EntityTypeBuilder<WorkspaceNotification> builder)
    {
        builder.ToTable("WorkspaceNotifications");

        builder.HasKey(entity => entity.Id);

        builder.Property(entity => entity.UserId)
            .IsRequired();

        builder.Property(entity => entity.Type)
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(entity => entity.Title)
            .HasMaxLength(160)
            .IsRequired();

        builder.Property(entity => entity.Message)
            .HasMaxLength(600)
            .IsRequired();

        builder.Property(entity => entity.ActionUrl)
            .HasMaxLength(256);

        builder.HasIndex(entity => new { entity.UserId, entity.IsRead, entity.CreatedAt });

        builder.HasOne(entity => entity.User)
            .WithMany()
            .HasForeignKey(entity => entity.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
