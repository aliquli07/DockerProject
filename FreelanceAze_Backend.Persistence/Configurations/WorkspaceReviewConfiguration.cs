using FreelanceAze_Backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FreelanceAze_Backend.Persistence.Configurations;

public class WorkspaceReviewConfiguration : IEntityTypeConfiguration<WorkspaceReview>
{
    public void Configure(EntityTypeBuilder<WorkspaceReview> builder)
    {
        builder.ToTable("WorkspaceReviews");

        builder.HasKey(entity => entity.Id);

        builder.Property(entity => entity.UserId)
            .IsRequired();

        builder.Property(entity => entity.Author)
            .HasMaxLength(160)
            .IsRequired();

        builder.Property(entity => entity.Project)
            .HasMaxLength(160)
            .IsRequired();

        builder.Property(entity => entity.Role)
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(entity => entity.Status)
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(entity => entity.Comment)
            .HasMaxLength(1200)
            .IsRequired();

        builder.HasIndex(entity => new { entity.UserId, entity.Status, entity.CreatedAt });

        builder.HasOne(entity => entity.User)
            .WithMany()
            .HasForeignKey(entity => entity.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
