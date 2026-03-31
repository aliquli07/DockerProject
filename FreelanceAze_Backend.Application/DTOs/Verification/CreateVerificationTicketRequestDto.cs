namespace FreelanceAze_Backend.Application.DTOs.Verification;

public class CreateVerificationTicketRequestDto
{
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? PortfolioUrl { get; set; }
}
