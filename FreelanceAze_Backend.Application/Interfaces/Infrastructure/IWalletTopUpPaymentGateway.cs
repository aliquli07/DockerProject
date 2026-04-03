using FreelanceAze_Backend.Application.DTOs.Payments;

namespace FreelanceAze_Backend.Application.Interfaces.Infrastructure;

public interface IWalletTopUpPaymentGateway
{
    string ProviderName { get; }
    Task<WalletTopUpGatewayResultDto> CreateTopUpAsync(WalletTopUpGatewayRequestDto request, CancellationToken cancellationToken = default);
    Task<WalletTopUpGatewayResultDto> ParseWebhookAsync(WalletTopUpWebhookNotificationDto request, CancellationToken cancellationToken = default);
    Task<bool> ValidateWebhookAsync(WalletTopUpWebhookNotificationDto request, CancellationToken cancellationToken = default);
}
