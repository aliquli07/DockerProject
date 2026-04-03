using FreelanceAze_Backend.Application.DTOs.Workspace;

namespace FreelanceAze_Backend.Application.Interfaces.Services.Workspace;

public interface IWorkspaceWalletTopUpService
{
    Task<WalletTopUpSessionDto> CreateTopUpAsync(string userId, CreateWalletTopUpRequestDto request, CancellationToken cancellationToken = default);
    Task<WalletTopUpSessionDto> HandleWebhookAsync(WalletTopUpWebhookRequestDto request, CancellationToken cancellationToken = default);
}
