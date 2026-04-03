using FreelanceAze_Backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FreelanceAze_Backend.Persistence.Configurations;

public class WorkspaceProposalDocumentConfiguration : IEntityTypeConfiguration<WorkspaceProposalDocument>
{
    public void Configure(EntityTypeBuilder<WorkspaceProposalDocument> builder)
    {
        builder.ToTable("WorkspaceProposalDocuments");

        builder.HasKey(entity => entity.Id);

        builder.Property(entity => entity.TemplateVersion)
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(entity => entity.Status)
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(entity => entity.FileName)
            .HasMaxLength(260)
            .IsRequired();

        builder.Property(entity => entity.PayloadJson)
            .HasColumnType("nvarchar(max)");

        builder.Property(entity => entity.ErrorMessage)
            .HasMaxLength(600);

        builder.Property(entity => entity.GeneratedByUserId)
            .HasMaxLength(450);

        builder.HasIndex(entity => new { entity.WorkspaceProposalId, entity.Status, entity.CreatedAt });

        builder.HasOne(entity => entity.AppMedia)
            .WithMany()
            .HasForeignKey(entity => entity.AppMediaId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
