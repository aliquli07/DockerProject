using FreelanceAze_Backend.Domain.Common;
using FreelanceAze_Backend.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FreelanceAze_Backend.Persistence.Context;

public class AppDbContext : IdentityDbContext<AppUser, IdentityRole, string>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<AppMedia> AppMedias { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Conversation> Conversations { get; set; }
    public DbSet<ConversationMessage> ConversationMessages { get; set; }
    public DbSet<JobPost> JobPosts { get; set; }
    public DbSet<JobPostMedia> JobPostMedias { get; set; }
    public DbSet<PasswordResetCode> PasswordResetCodes { get; set; }
    public DbSet<PricingPackage> PricingPackages { get; set; }
    public DbSet<PricingPackageFeature> PricingPackageFeatures { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<SavedTalentProfile> SavedTalentProfiles { get; set; }
    public DbSet<TalentProfile> TalentProfiles { get; set; }
    public DbSet<UserSecurityPreference> UserSecurityPreferences { get; set; }
    public DbSet<VerificationTicket> VerificationTickets { get; set; }
    public DbSet<WalletTransaction> WalletTransactions { get; set; }
    public DbSet<WalletTopUpSession> WalletTopUpSessions { get; set; }
    public DbSet<WorkspaceNotification> WorkspaceNotifications { get; set; }
    public DbSet<WorkspaceProposal> WorkspaceProposals { get; set; }
    public DbSet<WorkspaceProposalDocument> WorkspaceProposalDocuments { get; set; }
    public DbSet<WorkspaceReview> WorkspaceReviews { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var entries = ChangeTracker.Entries<BaseEntity>()
            .Where(entry => entry.State == EntityState.Added || entry.State == EntityState.Modified);

        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = DateTime.UtcNow;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = DateTime.UtcNow;
                Entry(entry.Entity).Property(entity => entity.CreatedAt).IsModified = false;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
