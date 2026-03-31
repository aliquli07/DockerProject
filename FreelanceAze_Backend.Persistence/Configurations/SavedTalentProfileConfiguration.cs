using FreelanceAze_Backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FreelanceAze_Backend.Persistence.Configurations;

public class SavedTalentProfileConfiguration : IEntityTypeConfiguration<SavedTalentProfile>
{
    public void Configure(EntityTypeBuilder<SavedTalentProfile> builder)
    {
        builder.ToTable("SavedTalentProfiles");

        builder.HasKey(entity => entity.Id);

        builder.Property(entity => entity.UserId)
            .IsRequired();

        builder.HasIndex(entity => new { entity.UserId, entity.TalentProfileId })
            .IsUnique();

        builder.HasOne(entity => entity.User)
            .WithMany()
            .HasForeignKey(entity => entity.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(entity => entity.TalentProfile)
            .WithMany()
            .HasForeignKey(entity => entity.TalentProfileId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
