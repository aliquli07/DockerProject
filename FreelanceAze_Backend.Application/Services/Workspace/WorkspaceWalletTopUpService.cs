using System.Text.Json;
using FreelanceAze_Backend.Application.DTOs.Payments;
using FreelanceAze_Backend.Application.DTOs.Workspace;
using FreelanceAze_Backend.Application.Interfaces.Infrastructure;
using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Application.Interfaces.Services.Workspace;
using FreelanceAze_Backend.Domain.Entities;

namespace FreelanceAze_Backend.Application.Services.Workspace;

public class WorkspaceWalletTopUpService : IWorkspaceWalletTopUpService
{
    private readonly IWalletRepository _walletRepository;
    private readonly IWorkspacePortalRepository _workspacePortalRepository;
    private readonly IWorkspaceNotificationRealtimeNotifier _workspaceNotificationRealtimeNotifier;
    private readonly IWalletTopUpPaymentGateway _walletTopUpPaymentGateway;
    private readonly IUnitOfWork _unitOfWork;

    public WorkspaceWalletTopUpService(
        IWalletRepository walletRepository,
        IWorkspacePortalRepository workspacePortalRepository,
        IWorkspaceNotificationRealtimeNotifier workspaceNotificationRealtimeNotifier,
        IWalletTopUpPaymentGateway walletTopUpPaymentGateway,
        IUnitOfWork unitOfWork)
    {
        _walletRepository = walletRepository;
        _workspacePortalRepository = workspacePortalRepository;
        _workspaceNotificationRealtimeNotifier = workspaceNotificationRealtimeNotifier;
        _walletTopUpPaymentGateway = walletTopUpPaymentGateway;
        _unitOfWork = unitOfWork;
    }

    public async Task<WalletTopUpSessionDto> CreateTopUpAsync(
        string userId,
        CreateWalletTopUpRequestDto request,
        CancellationToken cancellationToken = default)
    {
        _ = await _workspacePortalRepository.GetUserByIdAsync(userId)
            ?? throw new KeyNotFoundException("User not found.");

        var now = DateTime.UtcNow;
        var normalizedCurrency = NormalizeCurrency(request.Currency);
        var transactionReference = BuildTransactionReference();
        var transaction = new WalletTransaction
        {
            UserId = userId,
            Type = "topup",
            Title = "Wallet top-up via card",
            Amount = request.Amount,
            Currency = normalizedCurrency,
            Status = "processing",
            Method = BuildPaymentMethod(request),
            Reference = transactionReference,
            Provider = _walletTopUpPaymentGateway.ProviderName
        };

        var session = new WalletTopUpSession
        {
            UserId = userId,
            WalletTransactionId = transaction.Id,
            WalletTransaction = transaction,
            Amount = request.Amount,
            Currency = normalizedCurrency,
            Status = "processing",
            PaymentMethod = request.PaymentMethod,
            Provider = _walletTopUpPaymentGateway.ProviderName,
            TransactionReference = transactionReference
        };

        var gatewayRequest = new WalletTopUpGatewayRequestDto
        {
            SessionId = session.Id,
            Amount = request.Amount,
            Currency = normalizedCurrency,
            PaymentMethod = request.PaymentMethod,
            TransactionReference = transactionReference,
            CardholderName = request.CardholderName.Trim(),
            BillingEmail = request.BillingEmail.Trim(),
            CardLast4 = request.CardLast4.Trim(),
            CardBrand = request.CardBrand.Trim(),
            BillingCountry = request.BillingCountry.Trim(),
            Description = $"Wallet top-up for user {userId}"
        };

        var gatewayResult = await _walletTopUpPaymentGateway.CreateTopUpAsync(gatewayRequest, cancellationToken);
        ApplyGatewayResult(session, transaction, gatewayResult, now);

        await _walletRepository.AddWalletTransactionAsync(transaction);
        await _walletRepository.AddWalletTopUpSessionAsync(session);
        await AddWalletTopUpNotificationAsync(userId, session, transaction.Amount);
        await _unitOfWork.CommitAsync();
        await _workspaceNotificationRealtimeNotifier.NotifyNotificationsChangedAsync(userId);

        return MapSession(session);
    }

    public async Task<WalletTopUpSessionDto> HandleWebhookAsync(
        WalletTopUpWebhookRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var notification = new WalletTopUpWebhookNotificationDto
        {
            ProviderReference = request.ProviderReference?.Trim() ?? string.Empty,
            Status = request.Status?.Trim() ?? string.Empty,
            TransactionReference = request.TransactionReference?.Trim(),
            ProviderTransactionId = request.ProviderTransactionId?.Trim(),
            EventId = request.EventId?.Trim(),
            Signature = request.Signature?.Trim(),
            Metadata = request.Metadata ?? new Dictionary<string, string>()
        };

        if (!await _walletTopUpPaymentGateway.ValidateWebhookAsync(notification, cancellationToken))
        {
            throw new UnauthorizedAccessException("Webhook signature is invalid.");
        }

        var gatewayResult = await _walletTopUpPaymentGateway.ParseWebhookAsync(notification, cancellationToken);
        var session = await _walletRepository.GetWalletTopUpSessionByProviderReferenceAsync(gatewayResult.ProviderReference)
            ?? throw new KeyNotFoundException("Wallet top-up session was not found.");

        if (session.CreditedAt.HasValue && string.Equals(session.Status, "completed", StringComparison.OrdinalIgnoreCase))
        {
            return MapSession(session);
        }

        var transaction = session.WalletTransaction;
        var previousStatus = NormalizeStatus(session.Status);
        ApplyGatewayResult(session, transaction, gatewayResult, DateTime.UtcNow);

        _walletRepository.UpdateWalletTopUpSession(session);
        _walletRepository.UpdateWalletTransaction(transaction);
        await AddWalletTopUpNotificationAsync(session.UserId, session, transaction.Amount, previousStatus);
        await _unitOfWork.CommitAsync();
        await _workspaceNotificationRealtimeNotifier.NotifyNotificationsChangedAsync(session.UserId);

        return MapSession(session);
    }

    private async Task AddWalletTopUpNotificationAsync(
        string userId,
        WalletTopUpSession session,
        decimal amount,
        string? previousStatus = null)
    {
        var normalizedStatus = NormalizeStatus(session.Status);
        if (normalizedStatus == previousStatus)
        {
            return;
        }

        var notification = normalizedStatus switch
        {
            "completed" => new WorkspaceNotification
            {
                UserId = userId,
                Type = "payment",
                Title = "Wallet top-up completed",
                Message = $"Your wallet was credited with {FormatMoney(amount, session.Currency)}."
            },
            "pending" => new WorkspaceNotification
            {
                UserId = userId,
                Type = "payment",
                Title = "Wallet top-up pending",
                Message = $"Your {FormatMoney(amount, session.Currency)} card payment is awaiting confirmation."
            },
            "failed" => new WorkspaceNotification
            {
                UserId = userId,
                Type = "payment",
                Title = "Wallet top-up failed",
                Message = string.IsNullOrWhiteSpace(session.FailureReason)
                    ? "Your wallet top-up could not be confirmed."
                    : session.FailureReason!
            },
            "canceled" => new WorkspaceNotification
            {
                UserId = userId,
                Type = "payment",
                Title = "Wallet top-up canceled",
                Message = "Your wallet top-up was canceled before confirmation."
            },
            _ => null
        };

        if (notification is not null)
        {
            await _workspacePortalRepository.AddWorkspaceNotificationAsync(notification);
        }
    }

    private static void ApplyGatewayResult(
        WalletTopUpSession session,
        WalletTransaction transaction,
        WalletTopUpGatewayResultDto result,
        DateTime now)
    {
        var normalizedStatus = NormalizeStatus(result.Status);

        session.Provider = result.Provider;
        session.Status = normalizedStatus;
        session.ProviderReference = result.ProviderReference;
        session.ProviderTransactionId = result.ProviderTransactionId;
        session.TransactionReference = string.IsNullOrWhiteSpace(result.TransactionReference)
            ? session.TransactionReference
            : result.TransactionReference;
        session.ProviderMetadataJson = result.Metadata.Count == 0
            ? session.ProviderMetadataJson
            : JsonSerializer.Serialize(result.Metadata);
        session.FailureReason = result.FailureReason;

        transaction.Status = normalizedStatus;
        transaction.Reference = session.TransactionReference;
        transaction.Provider = result.Provider;
        transaction.ProviderReference = result.ProviderReference;
        transaction.MetadataJson = result.Metadata.Count == 0
            ? transaction.MetadataJson
            : JsonSerializer.Serialize(result.Metadata);

        if (normalizedStatus == "completed")
        {
            session.ConfirmedAt ??= now;
            session.CreditedAt ??= now;
        }
        else if (normalizedStatus == "failed")
        {
            session.FailedAt ??= now;
        }
        else if (normalizedStatus == "canceled")
        {
            session.CanceledAt ??= now;
        }
    }

    private static WalletTopUpSessionDto MapSession(WalletTopUpSession session)
    {
        return new WalletTopUpSessionDto
        {
            Id = session.Id,
            Status = NormalizeStatus(session.Status),
            Amount = session.Amount,
            Currency = session.Currency,
            PaymentMethod = session.PaymentMethod,
            Provider = session.Provider,
            TransactionReference = session.TransactionReference,
            ProviderReference = session.ProviderReference ?? string.Empty,
            Message = BuildStatusMessage(session),
            CreatedAt = FormatDate(session.CreatedAt),
            ConfirmedAt = session.ConfirmedAt.HasValue ? FormatDate(session.ConfirmedAt.Value) : null
        };
    }

    private static string BuildStatusMessage(WalletTopUpSession session)
    {
        return NormalizeStatus(session.Status) switch
        {
            "completed" => "Wallet balance was successfully credited.",
            "pending" => "Card payment is pending provider confirmation.",
            "failed" => string.IsNullOrWhiteSpace(session.FailureReason)
                ? "Card payment could not be completed."
                : session.FailureReason!,
            "canceled" => "Card payment was canceled.",
            _ => "Wallet top-up session created."
        };
    }

    private static string BuildTransactionReference()
    {
        var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
        var uniqueSuffix = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
        return $"TOPUP-{timestamp}-{uniqueSuffix}";
    }

    private static string BuildPaymentMethod(CreateWalletTopUpRequestDto request)
    {
        var brand = string.IsNullOrWhiteSpace(request.CardBrand) ? "Card" : request.CardBrand.Trim();
        var last4 = string.IsNullOrWhiteSpace(request.CardLast4) ? "0000" : request.CardLast4.Trim();
        return $"{brand} **** {last4}";
    }

    private static string NormalizeCurrency(string? value)
    {
        var normalized = string.IsNullOrWhiteSpace(value) ? "USD" : value.Trim().ToUpperInvariant();
        return normalized.Length > 8 ? normalized[..8] : normalized;
    }

    private static string NormalizeStatus(string? value)
    {
        var normalized = string.IsNullOrWhiteSpace(value) ? "pending" : value.Trim().ToLowerInvariant();

        return normalized switch
        {
            "approved" or "succeeded" or "success" or "confirmed" => "completed",
            "processing" => "pending",
            "cancelled" => "canceled",
            _ => normalized
        };
    }

    private static string FormatDate(DateTime dateTime)
    {
        return dateTime.ToString("yyyy-MM-dd HH:mm");
    }

    private static string FormatMoney(decimal amount, string currency)
    {
        var symbol = string.Equals(currency, "USD", StringComparison.OrdinalIgnoreCase) ? "$" : $"{currency} ";
        return $"{symbol}{Math.Round(amount, 2):0.##}";
    }
}
