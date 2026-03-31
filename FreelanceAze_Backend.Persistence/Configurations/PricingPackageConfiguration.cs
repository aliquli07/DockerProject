using FreelanceAze_Backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FreelanceAze_Backend.Persistence.Configurations;

public class PricingPackageConfiguration : IEntityTypeConfiguration<PricingPackage>
{
    public void Configure(EntityTypeBuilder<PricingPackage> builder)
    {
        builder.ToTable("PricingPackages");

        builder.Property(packageItem => packageItem.Name)
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(packageItem => packageItem.Price)
            .HasPrecision(18, 2);

        builder.Property(packageItem => packageItem.Badge)
            .HasMaxLength(60);

        builder.HasMany(packageItem => packageItem.Features)
            .WithOne(feature => feature.PricingPackage)
            .HasForeignKey(feature => feature.PricingPackageId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
