using FreelanceAze_Backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FreelanceAze_Backend.Persistence.Configurations;

public class WalletTransactionConfiguration : IEntityTypeConfiguration<WalletTransaction>
{
    public void Configure(EntityTypeBuilder<WalletTransaction> builder)
    {
        builder.ToTable("WalletTransactions");

        builder.HasKey(entity => entity.Id);

        builder.Property(entity => entity.UserId)
            .IsRequired();

        builder.Property(entity => entity.Type)
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(entity => entity.Title)
            .HasMaxLength(160)
            .IsRequired();

        builder.Property(entity => entity.Amount)
            .HasColumnType("decimal(18,2)");

        builder.Property(entity => entity.Status)
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(entity => entity.Method)
            .HasMaxLength(120);

        builder.HasIndex(entity => new { entity.UserId, entity.Type, entity.Status, entity.CreatedAt });

        builder.HasOne(entity => entity.User)
            .WithMany()
            .HasForeignKey(entity => entity.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
