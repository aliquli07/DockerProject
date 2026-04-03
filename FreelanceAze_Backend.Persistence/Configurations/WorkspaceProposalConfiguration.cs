using FreelanceAze_Backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FreelanceAze_Backend.Persistence.Configurations;

public class WorkspaceProposalConfiguration : IEntityTypeConfiguration<WorkspaceProposal>
{
    public void Configure(EntityTypeBuilder<WorkspaceProposal> builder)
    {
        builder.ToTable("WorkspaceProposals");

        builder.HasKey(entity => entity.Id);

        builder.Property(entity => entity.UserId)
            .IsRequired();

        builder.Property(entity => entity.Title)
            .HasMaxLength(160)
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

        builder.Property(entity => entity.OrderNumber)
            .HasMaxLength(40)
            .IsRequired();

        builder.Property(entity => entity.TermsVersion)
            .HasMaxLength(32)
            .IsRequired();

        builder.HasIndex(entity => new { entity.UserId, entity.TalentProfileId })
            .IsUnique()
            .HasFilter("[TalentProfileId] IS NOT NULL");

        builder.HasIndex(entity => new { entity.UserId, entity.JobPostId })
            .IsUnique()
            .HasFilter("[JobPostId] IS NOT NULL");

        builder.HasIndex(entity => new { entity.UserId, entity.Status, entity.CreatedAt });
        builder.HasIndex(entity => entity.OrderNumber).IsUnique();

        builder.HasOne(entity => entity.User)
            .WithMany()
            .HasForeignKey(entity => entity.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(entity => entity.TalentProfile)
            .WithMany()
            .HasForeignKey(entity => entity.TalentProfileId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(entity => entity.JobPost)
            .WithMany()
            .HasForeignKey(entity => entity.JobPostId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(entity => entity.Conversation)
            .WithMany()
            .HasForeignKey(entity => entity.ConversationId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(entity => entity.Documents)
            .WithOne(entity => entity.WorkspaceProposal)
            .HasForeignKey(entity => entity.WorkspaceProposalId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
