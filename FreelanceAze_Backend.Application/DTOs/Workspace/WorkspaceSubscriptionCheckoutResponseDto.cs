namespace FreelanceAze_Backend.Application.DTOs.Workspace;

public class WorkspaceSubscriptionCheckoutResponseDto
{
    public string Message { get; set; } = string.Empty;
    public string ActivatedPlanKey { get; set; } = string.Empty;
    public string ActivatedPlanName { get; set; } = string.Empty;
    public string BillingPeriod { get; set; } = "monthly";
    public decimal AmountPaid { get; set; }
    public string Currency { get; set; } = "USD";
    public string PaymentMethod { get; set; } = string.Empty;
    public string ReceiptNumber { get; set; } = string.Empty;
    public DateTime ProcessedAtUtc { get; set; }
    public WorkspaceSubscriptionOverviewDto Overview { get; set; } = new();
}
