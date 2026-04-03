using FreelanceAze_Backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FreelanceAze_Backend.Persistence.Configurations;

public class WalletTopUpSessionConfiguration : IEntityTypeConfiguration<WalletTopUpSession>
{
    public void Configure(EntityTypeBuilder<WalletTopUpSession> builder)
    {
        builder.ToTable("WalletTopUpSessions");

        builder.HasKey(entity => entity.Id);

        builder.Property(entity => entity.UserId)
            .IsRequired();

        builder.Property(entity => entity.Amount)
            .HasColumnType("decimal(18,2)");

        builder.Property(entity => entity.Currency)
            .HasMaxLength(8)
            .HasDefaultValue("USD")
            .IsRequired();

        builder.Property(entity => entity.Status)
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(entity => entity.PaymentMethod)
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(entity => entity.Provider)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(entity => entity.TransactionReference)
            .HasMaxLength(80)
            .IsRequired();

        builder.Property(entity => entity.ProviderReference)
            .HasMaxLength(120);

        builder.Property(entity => entity.ProviderTransactionId)
            .HasMaxLength(120);

        builder.Property(entity => entity.ProviderMetadataJson)
            .HasColumnType("nvarchar(max)");

        builder.Property(entity => entity.FailureReason)
            .HasMaxLength(400);

        builder.HasIndex(entity => entity.TransactionReference).IsUnique();
        builder.HasIndex(entity => entity.ProviderReference)
            .IsUnique()
            .HasFilter("[ProviderReference] IS NOT NULL");
        builder.HasIndex(entity => new { entity.UserId, entity.Status, entity.CreatedAt });

        builder.HasOne(entity => entity.User)
            .WithMany()
            .HasForeignKey(entity => entity.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(entity => entity.WalletTransaction)
            .WithMany()
            .HasForeignKey(entity => entity.WalletTransactionId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
