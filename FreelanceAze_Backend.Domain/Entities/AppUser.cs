using FreelanceAze_Backend.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace FreelanceAze_Backend.Domain.Entities;

public class AppUser : IdentityUser
{
    public string Name { get; set; } = null!;
    public string Surname { get; set; } = null!;
    public DateTime? BirthDate { get; set; }
    public string? AvatarUrl { get; set; }
    public string? Bio { get; set; }
    public string? Country { get; set; }
    public UserStatus Status { get; set; } = UserStatus.Active;
    public UserVerificationStatus VerificationStatus { get; set; } = UserVerificationStatus.Unverified;
    public UserSubscriptionPlan SubscriptionPlan { get; set; } = UserSubscriptionPlan.Free;
    public DateTime? SubscriptionActivatedAt { get; set; }
    public DateTime? VerificationRequestedAt { get; set; }
    public DateTime? VerificationReviewedAt { get; set; }
    public string? VerificationNote { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<JobPost> JobPosts { get; set; } = new List<JobPost>();
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    public ICollection<VerificationTicket> VerificationTickets { get; set; } = new List<VerificationTicket>();
    public TalentProfile? TalentProfile { get; set; }
}
