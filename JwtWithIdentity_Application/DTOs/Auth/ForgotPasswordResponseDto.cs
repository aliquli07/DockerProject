namespace JwtWithIdentity_Application.DTOs.Auth;

public class ForgotPasswordResponseDto
{
    public string Email { get; set; } = null!;
    public string Message { get; set; } = null!;
}
