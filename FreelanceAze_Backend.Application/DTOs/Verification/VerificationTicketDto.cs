namespace FreelanceAze_Backend.Application.DTOs.Verification;

public class VerificationTicketDto
{
    public Guid Id { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? PortfolioUrl { get; set; }
    public string Status { get; set; } = string.Empty;
    public string CreatedAt { get; set; } = string.Empty;
    public string? ReviewedAt { get; set; }
    public string? AdminNote { get; set; }
}
