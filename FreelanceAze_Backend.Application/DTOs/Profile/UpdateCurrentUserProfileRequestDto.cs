namespace FreelanceAze_Backend.Application.DTOs.Profile;

public class UpdateCurrentUserProfileRequestDto
{
    public string? FullName { get; set; }
    public string? Profession { get; set; }
    public string? Headline { get; set; }
    public string? Country { get; set; }
    public string? Location { get; set; }
    public string? PhoneNumber { get; set; }
    public string? HourlyRate { get; set; }
    public string? Availability { get; set; }
    public string? ActivityStatus { get; set; }
    public string? Bio { get; set; }
    public List<string>? Skills { get; set; }
    public string? AvatarUrl { get; set; }
    public string? BannerUrl { get; set; }
}
