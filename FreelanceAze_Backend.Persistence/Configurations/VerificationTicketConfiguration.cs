using FreelanceAze_Backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FreelanceAze_Backend.Persistence.Configurations;

public class VerificationTicketConfiguration : IEntityTypeConfiguration<VerificationTicket>
{
    public void Configure(EntityTypeBuilder<VerificationTicket> builder)
    {
        builder.Property(ticket => ticket.Subject)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(ticket => ticket.Message)
            .HasMaxLength(4000)
            .IsRequired();

        builder.Property(ticket => ticket.PortfolioUrl)
            .HasMaxLength(500);

        builder.Property(ticket => ticket.AdminNote)
            .HasMaxLength(2000);

        builder.HasOne(ticket => ticket.User)
            .WithMany(user => user.VerificationTickets)
            .HasForeignKey(ticket => ticket.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
