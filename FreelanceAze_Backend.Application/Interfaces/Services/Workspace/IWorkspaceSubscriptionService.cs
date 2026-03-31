using FreelanceAze_Backend.Application.DTOs.Workspace;

namespace FreelanceAze_Backend.Application.Interfaces.Services.Workspace;

public interface IWorkspaceSubscriptionService
{
    Task<WorkspaceSubscriptionOverviewDto> GetOverviewAsync(string userId);
    Task<WorkspaceSubscriptionCheckoutResponseDto> CheckoutAsync(string userId, WorkspaceSubscriptionCheckoutRequestDto request);
}
