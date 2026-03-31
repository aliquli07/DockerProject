namespace FreelanceAze_Backend.Application.DTOs.Users;

public class UserListItemDto
{
    public string Id { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public string UserName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Role { get; set; } = null!;
    public string? Country { get; set; }
    public string? Phone { get; set; }
    public string? Bio { get; set; }
    public string? AvatarUrl { get; set; }
    public string Status { get; set; } = null!;
    public bool IsVerified { get; set; }
    public string VerificationStatus { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
}
