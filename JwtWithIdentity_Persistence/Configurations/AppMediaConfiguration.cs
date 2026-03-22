using JwtWithIdentity_Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JwtWithIdentity_Persistence.Configurations;

public class AppMediaConfiguration : IEntityTypeConfiguration<AppMedia>
{
    public void Configure(EntityTypeBuilder<AppMedia> builder)
    {
        builder.Property(x => x.FileName)
            .IsRequired()
            .HasMaxLength(260);

        builder.Property(x => x.ContentType)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Data)
            .IsRequired()
            .HasColumnType("varbinary(max)");

        builder.Property(x => x.Size)
            .IsRequired();

        builder.HasMany(x => x.Categories)
            .WithOne(x => x.IconMedia)
            .HasForeignKey(x => x.IconMediaId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}