using System.ComponentModel.DataAnnotations;

namespace FreelanceAze_Backend.Infrastructure.Settings;

public class PaymentGatewaySettings
{
    [Required]
    public string ProviderName { get; set; } = "sandbox-card";
    public bool SandboxAutoApprove { get; set; } = true;
    public string PendingCardLast4 { get; set; } = "1111";
    public string FailureCardLast4 { get; set; } = "0000";
    public string WebhookSecret { get; set; } = "local-topup-webhook-secret";
}
