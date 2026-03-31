using FreelanceAze_Backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FreelanceAze_Backend.Persistence.Configurations;

public class JobPostConfiguration : IEntityTypeConfiguration<JobPost>
{
    public void Configure(EntityTypeBuilder<JobPost> builder)
    {
        builder.ToTable("JobPosts");

        builder.Property(job => job.Title)
            .HasMaxLength(160)
            .IsRequired();

        builder.Property(job => job.Description)
            .HasMaxLength(3000)
            .IsRequired();

        builder.Property(job => job.Budget)
            .HasPrecision(18, 2);

        builder.Property(job => job.ProjectLength)
            .HasMaxLength(80);

        builder.Property(job => job.CoverImageUrl)
            .HasMaxLength(500);

        builder.HasIndex(job => new { job.UserId, job.Status, job.Visibility, job.ExpiresAt });
        builder.HasIndex(job => job.CategoryId);
    }
}
