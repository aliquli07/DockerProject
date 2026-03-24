namespace JwtWithIdentity_Application.DTOs.Verification;

public class ReviewVerificationTicketRequestDto
{
    public string Status { get; set; } = string.Empty;
    public string? AdminNote { get; set; }
}
