namespace FreelanceAze_Backend.Application.DTOs.Payments;

public class WalletTopUpGatewayRequestDto
{
    public Guid SessionId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    public string PaymentMethod { get; set; } = "card";
    public string TransactionReference { get; set; } = string.Empty;
    public string CardholderName { get; set; } = string.Empty;
    public string BillingEmail { get; set; } = string.Empty;
    public string CardLast4 { get; set; } = string.Empty;
    public string CardBrand { get; set; } = string.Empty;
    public string BillingCountry { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class WalletTopUpGatewayResultDto
{
    public string Provider { get; set; } = "sandbox";
    public string Status { get; set; } = "pending";
    public string ProviderReference { get; set; } = string.Empty;
    public string TransactionReference { get; set; } = string.Empty;
    public string? ProviderTransactionId { get; set; }
    public string? FailureReason { get; set; }
    public Dictionary<string, string> Metadata { get; set; } = new();
}

public class WalletTopUpWebhookNotificationDto
{
    public string ProviderReference { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? TransactionReference { get; set; }
    public string? ProviderTransactionId { get; set; }
    public string? EventId { get; set; }
    public string? Signature { get; set; }
    public Dictionary<string, string> Metadata { get; set; } = new();
}
