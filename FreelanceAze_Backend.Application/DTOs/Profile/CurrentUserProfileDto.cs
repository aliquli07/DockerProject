namespace FreelanceAze_Backend.Application.DTOs.Profile;

public class CurrentUserProfileDto
{
    public string Id { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Profession { get; set; } = string.Empty;
    public string Headline { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string MemberSince { get; set; } = string.Empty;
    public string Badge { get; set; } = string.Empty;
    public string Bio { get; set; } = string.Empty;
    public string Availability { get; set; } = string.Empty;
    public string ActivityStatus { get; set; } = "active";
    public string HourlyRate { get; set; } = string.Empty;
    public string AvatarInitials { get; set; } = string.Empty;
    public string AvatarUrl { get; set; } = string.Empty;
    public string BannerUrl { get; set; } = string.Empty;
    public int CompletionRate { get; set; }
    public string ResponseTime { get; set; } = string.Empty;
    public bool IsVerified { get; set; }
    public bool CanPostJobs { get; set; }
    public string VerificationStatus { get; set; } = string.Empty;
    public string? VerificationNote { get; set; }
    public List<string> Skills { get; set; } = new();
}
