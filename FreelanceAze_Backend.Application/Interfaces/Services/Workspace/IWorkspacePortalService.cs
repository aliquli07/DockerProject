using FreelanceAze_Backend.Application.DTOs.Workspace;

namespace FreelanceAze_Backend.Application.Interfaces.Services.Workspace;

public interface IWorkspacePortalService
{
    Task<WorkspaceOrdersResponseDto> GetOrdersAsync(string userId, string? search, string? status, string? role, string? sort);
    Task<WorkspaceNotificationsResponseDto> GetNotificationsAsync(string userId, string? search, string? type, string? state);
    Task<WorkspaceNotificationDto> MarkNotificationReadAsync(string userId, Guid notificationId);
    Task MarkAllNotificationsReadAsync(string userId);
    Task<WalletSummaryDto> GetWalletSummaryAsync(string userId);
    Task<List<WalletTransactionDto>> GetTransactionsAsync(string userId, string? type, string? status);
    Task<WalletTransactionDto> CreateWithdrawalAsync(string userId, decimal amount);
    Task<WorkspaceReviewsResponseDto> GetReviewsAsync(string userId, string? role, string? rating);
    Task<WorkspaceReviewDto> ToggleFeaturedAsync(string userId, Guid reviewId);
    Task<SecuritySettingsDto> GetSecuritySettingsAsync(string userId);
    Task<SecuritySettingsDto> UpdateSecuritySettingsAsync(string userId, UpdateSecuritySettingsRequestDto request);
    Task<List<SecuritySessionDto>> GetSecuritySessionsAsync(string userId);
    Task RevokeSessionAsync(string userId, Guid sessionId);
    Task UpdatePasswordAsync(string userId, UpdateWorkspacePasswordRequestDto request);
}
