namespace FreelanceAze_Backend.Application.DTOs.Workspace;

public class WorkspaceSubscriptionCheckoutRequestDto
{
    public string PlanKey { get; set; } = string.Empty;
    public string BillingPeriod { get; set; } = "monthly";
    public string PaymentMethod { get; set; } = "card";
    public string CardholderName { get; set; } = string.Empty;
    public string BillingEmail { get; set; } = string.Empty;
    public string CardLast4 { get; set; } = string.Empty;
    public string CardBrand { get; set; } = string.Empty;
    public string BillingCountry { get; set; } = string.Empty;
}
