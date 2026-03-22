namespace JwtWithIdentity_Application.DTOs.Users;

public class UserListItemDto
{
    public string Id { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public string UserName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string? Country { get; set; }
    public string Status { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
}