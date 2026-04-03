namespace FreelanceAze_Backend.Application.DTOs.Workspace;

public class CreateWalletTopUpRequestDto
{
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    public string PaymentMethod { get; set; } = "card";
    public string CardholderName { get; set; } = string.Empty;
    public string BillingEmail { get; set; } = string.Empty;
    public string CardLast4 { get; set; } = string.Empty;
    public string CardBrand { get; set; } = string.Empty;
    public string BillingCountry { get; set; } = string.Empty;
    public bool TermsAccepted { get; set; }
}

public class WalletTopUpSessionDto
{
    public Guid Id { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    public string PaymentMethod { get; set; } = "card";
    public string Provider { get; set; } = string.Empty;
    public string TransactionReference { get; set; } = string.Empty;
    public string ProviderReference { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string CreatedAt { get; set; } = string.Empty;
    public string? ConfirmedAt { get; set; }
}

public class WalletTopUpWebhookRequestDto
{
    public string ProviderReference { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? TransactionReference { get; set; }
    public string? ProviderTransactionId { get; set; }
    public string? EventId { get; set; }
    public string? Signature { get; set; }
    public Dictionary<string, string> Metadata { get; set; } = new();
}
