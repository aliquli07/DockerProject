using FreelanceAze_Backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FreelanceAze_Backend.Persistence.Configurations;

public class TalentProfileConfiguration : IEntityTypeConfiguration<TalentProfile>
{
    public void Configure(EntityTypeBuilder<TalentProfile> builder)
    {
        builder.ToTable("TalentProfiles");

        builder.Property(talent => talent.Title)
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(talent => talent.MainSkill)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(talent => talent.Rating)
            .HasPrecision(4, 2);

        builder.Property(talent => talent.ImageUrl)
            .HasMaxLength(500);

        builder.Property(talent => talent.BannerUrl)
            .HasMaxLength(500);

        builder.Property(talent => talent.Bio)
            .HasMaxLength(1500);

        builder.HasIndex(talent => new { talent.Status, talent.IsFeatured });
    }
}
