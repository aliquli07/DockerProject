using FreelanceAze_Backend.Domain.Common;

namespace FreelanceAze_Backend.Domain.Entities;

public class WalletTopUpSession : BaseEntity
{
    public string UserId { get; set; } = null!;
    public AppUser User { get; set; } = null!;

    public Guid WalletTransactionId { get; set; }
    public WalletTransaction WalletTransaction { get; set; } = null!;

    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    public string Status { get; set; } = "pending";
    public string PaymentMethod { get; set; } = "card";
    public string Provider { get; set; } = "sandbox";
    public string TransactionReference { get; set; } = null!;
    public string? ProviderReference { get; set; }
    public string? ProviderTransactionId { get; set; }
    public string? ProviderMetadataJson { get; set; }
    public string? FailureReason { get; set; }
    public DateTime? ConfirmedAt { get; set; }
    public DateTime? FailedAt { get; set; }
    public DateTime? CanceledAt { get; set; }
    public DateTime? CreditedAt { get; set; }
}
