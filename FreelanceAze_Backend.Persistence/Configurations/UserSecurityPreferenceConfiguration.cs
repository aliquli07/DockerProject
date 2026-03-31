using FreelanceAze_Backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FreelanceAze_Backend.Persistence.Configurations;

public class UserSecurityPreferenceConfiguration : IEntityTypeConfiguration<UserSecurityPreference>
{
    public void Configure(EntityTypeBuilder<UserSecurityPreference> builder)
    {
        builder.ToTable("UserSecurityPreferences");

        builder.HasKey(entity => entity.Id);

        builder.Property(entity => entity.UserId)
            .IsRequired();

        builder.HasIndex(entity => entity.UserId)
            .IsUnique();

        builder.HasOne(entity => entity.User)
            .WithOne()
            .HasForeignKey<UserSecurityPreference>(entity => entity.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
