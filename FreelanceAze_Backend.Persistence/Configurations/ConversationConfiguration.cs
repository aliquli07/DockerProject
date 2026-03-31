using FreelanceAze_Backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FreelanceAze_Backend.Persistence.Configurations;

public class ConversationConfiguration : IEntityTypeConfiguration<Conversation>
{
    public void Configure(EntityTypeBuilder<Conversation> builder)
    {
        builder.ToTable("Conversations");

        builder.Property(conversation => conversation.Title)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(conversation => conversation.Status)
            .HasMaxLength(20)
            .IsRequired();

        builder.HasOne(conversation => conversation.UserOne)
            .WithMany()
            .HasForeignKey(conversation => conversation.UserOneId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(conversation => conversation.UserTwo)
            .WithMany()
            .HasForeignKey(conversation => conversation.UserTwoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(conversation => conversation.Messages)
            .WithOne(message => message.Conversation)
            .HasForeignKey(message => message.ConversationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(conversation => conversation.UserOneId);
        builder.HasIndex(conversation => conversation.UserTwoId);
    }
}
