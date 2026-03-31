namespace FreelanceAze_Backend.Application.DTOs.Verification;

public class VerificationOverviewDto
{
    public bool IsVerified { get; set; }
    public string VerificationStatus { get; set; } = string.Empty;
    public bool CanSubmitTicket { get; set; }
    public string? VerificationNote { get; set; }
    public VerificationTicketDto? LatestTicket { get; set; }
}
