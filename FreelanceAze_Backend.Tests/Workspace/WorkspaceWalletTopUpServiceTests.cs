using FreelanceAze_Backend.Application.DTOs.Payments;
using FreelanceAze_Backend.Application.DTOs.Workspace;
using FreelanceAze_Backend.Application.Services.Workspace;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Tests.Support;

namespace FreelanceAze_Backend.Tests.Workspace;

public class WorkspaceWalletTopUpServiceTests
{
    [Fact]
    public async Task CreateTopUpAsync_ShouldCreateCompletedSession_AndNotifyUser()
    {
        var walletRepository = new InMemoryWalletRepository();
        var portalRepository = new InMemoryWorkspacePortalRepository(CreateUser("user-1"));
        var notifier = new RecordingNotificationRealtimeNotifier();
        var gateway = new StubPaymentGateway
        {
            CreateResult = new WalletTopUpGatewayResultDto
            {
                Provider = "sandbox-card",
                Status = "completed",
                ProviderReference = "PAY-1",
                ProviderTransactionId = "TX-1",
                TransactionReference = "TOPUP-1"
            }
        };
        var unitOfWork = new RecordingUnitOfWork();
        var service = new WorkspaceWalletTopUpService(walletRepository, portalRepository, notifier, gateway, unitOfWork);

        var result = await service.CreateTopUpAsync("user-1", CreateRequest());

        Assert.Equal("completed", result.Status);
        Assert.Single(walletRepository.Transactions);
        Assert.Single(walletRepository.Sessions);
        Assert.Equal("completed", walletRepository.Transactions[0].Status);
        Assert.NotNull(walletRepository.Sessions[0].CreditedAt);
        Assert.Single(portalRepository.Notifications);
        Assert.Equal("Wallet top-up completed", portalRepository.Notifications[0].Title);
        Assert.Single(notifier.UserIds);
        Assert.Equal(1, unitOfWork.CommitCalls);
    }

    [Fact]
    public async Task HandleWebhookAsync_ShouldBeIdempotent_ForCompletedSession()
    {
        var transaction = new WalletTransaction
        {
            UserId = "user-1",
            Title = "Wallet top-up via card",
            Amount = 120,
            Currency = "USD",
            Status = "completed",
            Reference = "TOPUP-2",
            Provider = "sandbox-card",
            ProviderReference = "PAY-2"
        };
        var session = new WalletTopUpSession
        {
            UserId = "user-1",
            WalletTransactionId = transaction.Id,
            WalletTransaction = transaction,
            Amount = 120,
            Currency = "USD",
            Status = "completed",
            PaymentMethod = "card",
            Provider = "sandbox-card",
            TransactionReference = "TOPUP-2",
            ProviderReference = "PAY-2",
            ProviderTransactionId = "TX-2",
            ConfirmedAt = DateTime.UtcNow,
            CreditedAt = DateTime.UtcNow
        };

        var walletRepository = new InMemoryWalletRepository();
        walletRepository.Transactions.Add(transaction);
        walletRepository.Sessions.Add(session);

        var portalRepository = new InMemoryWorkspacePortalRepository(CreateUser("user-1"));
        var notifier = new RecordingNotificationRealtimeNotifier();
        var gateway = new StubPaymentGateway
        {
            ValidateResult = true,
            ParseResult = new WalletTopUpGatewayResultDto
            {
                Provider = "sandbox-card",
                Status = "completed",
                ProviderReference = "PAY-2",
                ProviderTransactionId = "TX-2",
                TransactionReference = "TOPUP-2"
            }
        };
        var unitOfWork = new RecordingUnitOfWork();
        var service = new WorkspaceWalletTopUpService(walletRepository, portalRepository, notifier, gateway, unitOfWork);

        var result = await service.HandleWebhookAsync(new WalletTopUpWebhookRequestDto
        {
            ProviderReference = "PAY-2",
            Status = "success",
            TransactionReference = "TOPUP-2",
            ProviderTransactionId = "TX-2",
            Signature = "valid"
        });

        Assert.Equal("completed", result.Status);
        Assert.Equal(0, walletRepository.UpdatedSessionsCount);
        Assert.Equal(0, walletRepository.UpdatedTransactionsCount);
        Assert.Empty(portalRepository.Notifications);
        Assert.Empty(notifier.UserIds);
        Assert.Equal(0, unitOfWork.CommitCalls);
    }

    private static CreateWalletTopUpRequestDto CreateRequest()
    {
        return new CreateWalletTopUpRequestDto
        {
            Amount = 75,
            Currency = "USD",
            PaymentMethod = "card",
            CardholderName = "Test User",
            BillingEmail = "user@example.com",
            CardLast4 = "4242",
            CardBrand = "Visa",
            BillingCountry = "Azerbaijan",
            TermsAccepted = true
        };
    }

    private static AppUser CreateUser(string userId)
    {
        return new AppUser
        {
            Id = userId,
            UserName = "tester",
            Email = "tester@example.com",
            Name = "Test",
            Surname = "User"
        };
    }
}
