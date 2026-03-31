namespace FreelanceAze_Backend.Application.DTOs.Auth;

public class ResetPasswordRequestDto
{
    public string Email { get; set; } = null!;
    public string Code { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string ConfirmPassword { get; set; } = null!;
}
