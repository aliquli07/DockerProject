using FreelanceAze_Backend.Application.DTOs.Payments;
using FreelanceAze_Backend.Application.Interfaces.Infrastructure;
using FreelanceAze_Backend.Infrastructure.Settings;
using Microsoft.Extensions.Options;

namespace FreelanceAze_Backend.Infrastructure.Services.Payments;

public class SandboxWalletTopUpPaymentGateway : IWalletTopUpPaymentGateway
{
    private readonly PaymentGatewaySettings _settings;

    public SandboxWalletTopUpPaymentGateway(IOptions<PaymentGatewaySettings> settings)
    {
        _settings = settings.Value;
    }

    public string ProviderName => string.IsNullOrWhiteSpace(_settings.ProviderName)
        ? "sandbox-card"
        : _settings.ProviderName;

    public Task<WalletTopUpGatewayResultDto> CreateTopUpAsync(
        WalletTopUpGatewayRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var providerReference = $"PAY-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid():N}"[..25].ToUpperInvariant();
        var normalizedLast4 = request.CardLast4?.Trim() ?? string.Empty;
        var status = ResolveInitialStatus(normalizedLast4);

        var result = new WalletTopUpGatewayResultDto
        {
            Provider = ProviderName,
            Status = status,
            ProviderReference = providerReference,
            TransactionReference = request.TransactionReference,
            ProviderTransactionId = status == "failed" ? null : $"TX-{Guid.NewGuid():N}"[..20].ToUpperInvariant(),
            FailureReason = status == "failed" ? "Sandbox gateway declined the card authorization." : null,
            Metadata = new Dictionary<string, string>
            {
                ["cardBrand"] = request.CardBrand,
                ["cardLast4"] = normalizedLast4,
                ["billingEmail"] = request.BillingEmail,
                ["billingCountry"] = request.BillingCountry
            }
        };

        return Task.FromResult(result);
    }

    public Task<WalletTopUpGatewayResultDto> ParseWebhookAsync(
        WalletTopUpWebhookNotificationDto request,
        CancellationToken cancellationToken = default)
    {
        var normalizedStatus = NormalizeStatus(request.Status);

        return Task.FromResult(new WalletTopUpGatewayResultDto
        {
            Provider = ProviderName,
            Status = normalizedStatus,
            ProviderReference = request.ProviderReference.Trim(),
            TransactionReference = request.TransactionReference?.Trim() ?? string.Empty,
            ProviderTransactionId = request.ProviderTransactionId?.Trim(),
            FailureReason = normalizedStatus == "failed"
                ? request.Metadata.GetValueOrDefault("failureReason", "Provider reported a failed authorization.")
                : null,
            Metadata = request.Metadata
        });
    }

    public Task<bool> ValidateWebhookAsync(
        WalletTopUpWebhookNotificationDto request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_settings.WebhookSecret))
        {
            return Task.FromResult(true);
        }

        return Task.FromResult(string.Equals(
            _settings.WebhookSecret,
            request.Signature?.Trim(),
            StringComparison.Ordinal));
    }

    private string ResolveInitialStatus(string cardLast4)
    {
        if (string.Equals(cardLast4, _settings.FailureCardLast4, StringComparison.Ordinal))
        {
            return "failed";
        }

        if (!_settings.SandboxAutoApprove || string.Equals(cardLast4, _settings.PendingCardLast4, StringComparison.Ordinal))
        {
            return "pending";
        }

        return "completed";
    }

    private static string NormalizeStatus(string? value)
    {
        var normalized = string.IsNullOrWhiteSpace(value) ? "pending" : value.Trim().ToLowerInvariant();

        return normalized switch
        {
            "success" or "succeeded" or "approved" or "confirmed" => "completed",
            "cancelled" => "canceled",
            "processing" => "pending",
            _ => normalized
        };
    }
}
