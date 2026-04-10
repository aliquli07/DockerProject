using System.Linq.Expressions;
using FreelanceAze_Backend.Application.DTOs.Payments;
using FreelanceAze_Backend.Application.DTOs.Workspace;
using FreelanceAze_Backend.Application.Interfaces.Infrastructure;
using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Domain.Common;
using FreelanceAze_Backend.Domain.Entities;

namespace FreelanceAze_Backend.Tests.Support;

internal sealed class RecordingUnitOfWork : IUnitOfWork
{
    public int CommitCalls { get; private set; }

    public Task<int> CommitAsync()
    {
        CommitCalls++;
        return Task.FromResult(1);
    }
}

internal sealed class RecordingNotificationRealtimeNotifier : IWorkspaceNotificationRealtimeNotifier
{
    public List<string> UserIds { get; } = [];

    public Task NotifyNotificationsChangedAsync(string userId, CancellationToken cancellationToken = default)
    {
        UserIds.Add(userId);
        return Task.CompletedTask;
    }
}

internal sealed class StubPaymentGateway : IWalletTopUpPaymentGateway
{
    public string ProviderName { get; set; } = "sandbox-card";
    public WalletTopUpGatewayResultDto CreateResult { get; set; } = new();
    public WalletTopUpGatewayResultDto ParseResult { get; set; } = new();
    public bool ValidateResult { get; set; } = true;

    public Task<WalletTopUpGatewayResultDto> CreateTopUpAsync(WalletTopUpGatewayRequestDto request, CancellationToken cancellationToken = default)
        => Task.FromResult(CreateResult);

    public Task<WalletTopUpGatewayResultDto> ParseWebhookAsync(WalletTopUpWebhookNotificationDto request, CancellationToken cancellationToken = default)
        => Task.FromResult(ParseResult);

    public Task<bool> ValidateWebhookAsync(WalletTopUpWebhookNotificationDto request, CancellationToken cancellationToken = default)
        => Task.FromResult(ValidateResult);
}

internal sealed class InMemoryWalletRepository : IWalletRepository
{
    public List<WalletTransaction> Transactions { get; } = [];
    public List<WalletTopUpSession> Sessions { get; } = [];
    public int UpdatedTransactionsCount { get; private set; }
    public int UpdatedSessionsCount { get; private set; }

    public Task<List<WalletTransaction>> GetWalletTransactionsByUserIdAsync(string userId)
        => Task.FromResult(Transactions.Where(item => item.UserId == userId).ToList());

    public Task<WalletTransaction?> GetWalletTransactionByIdAsync(Guid transactionId)
        => Task.FromResult(Transactions.FirstOrDefault(item => item.Id == transactionId));

    public Task AddWalletTransactionAsync(WalletTransaction transaction)
    {
        Transactions.Add(transaction);
        return Task.CompletedTask;
    }

    public void UpdateWalletTransaction(WalletTransaction transaction)
    {
        UpdatedTransactionsCount++;
    }

    public Task<WalletTopUpSession?> GetWalletTopUpSessionByIdAsync(Guid sessionId)
        => Task.FromResult(Sessions.FirstOrDefault(item => item.Id == sessionId));

    public Task<WalletTopUpSession?> GetWalletTopUpSessionByIdForUserAsync(Guid sessionId, string userId)
        => Task.FromResult(Sessions.FirstOrDefault(item => item.Id == sessionId && item.UserId == userId));

    public Task<WalletTopUpSession?> GetWalletTopUpSessionByProviderReferenceAsync(string providerReference)
        => Task.FromResult(Sessions.FirstOrDefault(item => string.Equals(item.ProviderReference, providerReference, StringComparison.Ordinal)));

    public Task AddWalletTopUpSessionAsync(WalletTopUpSession session)
    {
        Sessions.Add(session);
        return Task.CompletedTask;
    }

    public void UpdateWalletTopUpSession(WalletTopUpSession session)
    {
        UpdatedSessionsCount++;
    }
}

internal sealed class InMemoryWorkspacePortalRepository : IWorkspacePortalRepository
{
    private readonly Dictionary<string, AppUser> _users;

    public InMemoryWorkspacePortalRepository(params AppUser[] users)
    {
        _users = users.ToDictionary(item => item.Id, item => item, StringComparer.Ordinal);
    }

    public List<WorkspaceNotification> Notifications { get; } = [];

    public Task<AppUser?> GetUserByIdAsync(string userId)
        => Task.FromResult(_users.TryGetValue(userId, out var user) ? user : null);

    public Task AddWorkspaceNotificationAsync(WorkspaceNotification notification)
    {
        Notifications.Add(notification);
        return Task.CompletedTask;
    }

    public Task<int> CountActiveVisibleJobPostsByUserAsync(string userId, DateTime utcNow) => throw new NotImplementedException();
    public Task<List<JobPost>> GetJobPostsByUserIdAsync(string userId) => throw new NotImplementedException();
    public Task<JobPost?> GetJobPostByIdForUserAsync(Guid jobPostId, string userId) => throw new NotImplementedException();
    public Task<List<RefreshToken>> GetRefreshTokensByUserIdAsync(string userId) => throw new NotImplementedException();
    public Task<RefreshToken?> GetRefreshTokenByIdForUserAsync(Guid refreshTokenId, string userId) => throw new NotImplementedException();
    public Task<List<WorkspaceNotification>> GetWorkspaceNotificationsByUserIdAsync(string userId) => throw new NotImplementedException();
    public Task<WorkspaceNotification?> GetWorkspaceNotificationByIdAsync(Guid notificationId, string userId) => throw new NotImplementedException();
    public void UpdateWorkspaceNotification(WorkspaceNotification notification) => throw new NotImplementedException();
    public Task<List<WorkspaceProposal>> GetWorkspaceProposalsByUserIdAsync(string userId) => throw new NotImplementedException();
    public Task<WorkspaceProposal?> GetWorkspaceProposalByIdAsync(Guid proposalId, string userId) => throw new NotImplementedException();
    public Task<WorkspaceProposal?> GetWorkspaceProposalByUserAndTalentAsync(string userId, Guid talentProfileId) => throw new NotImplementedException();
    public Task<WorkspaceProposal?> GetWorkspaceProposalByUserAndJobPostAsync(string userId, Guid jobPostId) => throw new NotImplementedException();
    public Task AddWorkspaceProposalAsync(WorkspaceProposal proposal) => throw new NotImplementedException();
    public void UpdateWorkspaceProposal(WorkspaceProposal proposal) => throw new NotImplementedException();
    public Task<List<WalletTransaction>> GetWalletTransactionsByUserIdAsync(string userId) => throw new NotImplementedException();
    public Task AddWalletTransactionAsync(WalletTransaction transaction) => throw new NotImplementedException();
    public Task<List<WorkspaceReview>> GetWorkspaceReviewsByUserIdAsync(string userId) => throw new NotImplementedException();
    public Task<WorkspaceReview?> GetWorkspaceReviewByIdAsync(Guid reviewId, string userId) => throw new NotImplementedException();
    public Task AddWorkspaceReviewAsync(WorkspaceReview review) => throw new NotImplementedException();
    public void UpdateWorkspaceReview(WorkspaceReview review) => throw new NotImplementedException();
    public Task<UserSecurityPreference?> GetUserSecurityPreferenceByUserIdAsync(string userId) => throw new NotImplementedException();
    public Task<UserSecurityPreference?> GetUserSecurityPreferenceForUpdateAsync(string userId) => throw new NotImplementedException();
    public Task AddUserSecurityPreferenceAsync(UserSecurityPreference preference) => throw new NotImplementedException();
    public void UpdateUserSecurityPreference(UserSecurityPreference preference) => throw new NotImplementedException();
    public void UpdateRefreshToken(RefreshToken refreshToken) => throw new NotImplementedException();
    public void UpdateJobPost(JobPost jobPost) => throw new NotImplementedException();
}

internal sealed class StubOrderDocumentQueue : IOrderDocumentGenerationQueue
{
    public List<(Guid ProposalId, string UserId)> Calls { get; } = [];

    public Task EnqueueAsync(Guid proposalId, string initiatedByUserId, CancellationToken cancellationToken = default)
    {
        Calls.Add((proposalId, initiatedByUserId));
        return Task.CompletedTask;
    }
}

internal sealed class StubOrderPdfGenerator : IOrderPdfGenerator
{
    public byte[] Result { get; set; } = [1, 2, 3];

    public Task<byte[]> GenerateAsync(WorkspaceOrderDocumentPayloadDto payload, CancellationToken cancellationToken = default)
        => Task.FromResult(Result);
}

internal sealed class InMemoryWorkspaceOrderRepository : IWorkspaceOrderRepository
{
    public WorkspaceProposal? ProposalById { get; set; }
    public WorkspaceProposal? ProposalByIdForUser { get; set; }
    public WorkspaceProposalDocument? Document { get; set; }
    public int AddedDocumentsCount { get; private set; }
    public int UpdatedDocumentsCount { get; private set; }

    public Task<WorkspaceProposal?> GetProposalByIdAsync(Guid proposalId)
        => Task.FromResult(ProposalById?.Id == proposalId ? ProposalById : null);

    public Task<WorkspaceProposal?> GetProposalByIdForUserAsync(Guid proposalId, string userId)
        => Task.FromResult(ProposalByIdForUser?.Id == proposalId && ProposalByIdForUser.UserId == userId ? ProposalByIdForUser : null);

    public Task<WorkspaceProposalDocument?> GetProposalDocumentByProposalIdAsync(Guid proposalId)
        => Task.FromResult(Document?.WorkspaceProposalId == proposalId ? Document : null);

    public Task AddProposalDocumentAsync(WorkspaceProposalDocument document)
    {
        AddedDocumentsCount++;
        Document = document;
        return Task.CompletedTask;
    }

    public void UpdateProposalDocument(WorkspaceProposalDocument document)
    {
        UpdatedDocumentsCount++;
        Document = document;
    }
}

internal sealed class InMemoryAppMediaRepository : IAppMediaRepository
{
    public List<AppMedia> Items { get; } = [];

    public Task<List<AppMedia>> GetAllAsync(Expression<Func<AppMedia, bool>>? predicate = null)
    {
        var query = Items.AsQueryable();
        if (predicate is not null)
        {
            query = query.Where(predicate);
        }

        return Task.FromResult(query.ToList());
    }

    public Task<AppMedia?> GetByIdAsync(Guid id)
        => Task.FromResult(Items.FirstOrDefault(item => item.Id == id));

    public IQueryable<AppMedia> GetQueryable() => Items.AsQueryable();

    public Task AddAsync(AppMedia entity)
    {
        Items.Add(entity);
        return Task.CompletedTask;
    }

    public void Update(AppMedia entity)
    {
    }

    public void SoftDelete(AppMedia entity)
    {
        entity.IsDeleted = true;
    }

    public Task<bool> ExistsAsync(Guid id)
        => Task.FromResult(Items.Any(item => item.Id == id));
}
