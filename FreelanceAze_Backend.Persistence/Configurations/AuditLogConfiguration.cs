using FreelanceAze_Backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FreelanceAze_Backend.Persistence.Configurations;

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("AuditLogs");

        builder.HasKey(log => log.Id);

        builder.Property(log => log.ActorType)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(log => log.ActorName)
            .HasMaxLength(200);

        builder.Property(log => log.ActorEmail)
            .HasMaxLength(256);

        builder.Property(log => log.ActorRoles)
            .HasMaxLength(200);

        builder.Property(log => log.Category)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(log => log.ActionName)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(log => log.MessageAz)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(log => log.HttpMethod)
            .HasMaxLength(16);

        builder.Property(log => log.Path)
            .HasMaxLength(500);

        builder.Property(log => log.QueryString)
            .HasMaxLength(1000);

        builder.Property(log => log.IpAddress)
            .HasMaxLength(64);

        builder.Property(log => log.UserAgent)
            .HasMaxLength(1000);

        builder.Property(log => log.TraceId)
            .HasMaxLength(100);

        builder.Property(log => log.Source)
            .HasMaxLength(50);

        builder.HasIndex(log => log.OccurredAt);
        builder.HasIndex(log => log.UserId);
        builder.HasIndex(log => new { log.Category, log.IsSuccessful });
    }
}
