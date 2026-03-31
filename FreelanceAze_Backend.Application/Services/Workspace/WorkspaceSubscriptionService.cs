using FreelanceAze_Backend.Application.Common.Subscription;
using FreelanceAze_Backend.Application.DTOs.Workspace;
using FreelanceAze_Backend.Application.Interfaces.Infrastructure;
using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Application.Interfaces.Services.Workspace;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Domain.Enums;

namespace FreelanceAze_Backend.Application.Services.Workspace;

public class WorkspaceSubscriptionService : IWorkspaceSubscriptionService
{
    private readonly IMarketplacePortalRepository _marketplacePortalRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IWorkspaceNotificationRealtimeNotifier _workspaceNotificationRealtimeNotifier;
    private readonly IWorkspaceTaskRepository _workspaceTaskRepository;

    public WorkspaceSubscriptionService(
        IWorkspaceTaskRepository workspaceTaskRepository,
        IMarketplacePortalRepository marketplacePortalRepository,
        IWorkspaceNotificationRealtimeNotifier workspaceNotificationRealtimeNotifier,
        IUnitOfWork unitOfWork)
    {
        _marketplacePortalRepository = marketplacePortalRepository;
        _workspaceNotificationRealtimeNotifier = workspaceNotificationRealtimeNotifier;
        _workspaceTaskRepository = workspaceTaskRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<WorkspaceSubscriptionOverviewDto> GetOverviewAsync(string userId)
    {
        var user = await _workspaceTaskRepository.GetUserByIdAsync(userId)
            ?? throw new KeyNotFoundException("User not found.");

        return await BuildOverviewAsync(userId, user.SubscriptionPlan, "monthly");
    }

    public async Task<WorkspaceSubscriptionCheckoutResponseDto> CheckoutAsync(string userId, WorkspaceSubscriptionCheckoutRequestDto request)
    {
        if (!SubscriptionPolicyCatalog.TryParsePlanKey(request.PlanKey, out var nextPlan))
        {
            throw new InvalidOperationException("Selected subscription plan is invalid.");
        }

        var billingPeriod = SubscriptionPolicyCatalog.NormalizeBillingPeriod(request.BillingPeriod);
        var user = await _workspaceTaskRepository.GetUserByIdForUpdateAsync(userId)
            ?? throw new KeyNotFoundException("User not found.");
        var activatedPolicy = SubscriptionPolicyCatalog.GetPolicy(nextPlan);
        var processedAtUtc = DateTime.UtcNow;
        var amountPaid = billingPeriod == "yearly" ? activatedPolicy.YearlyPrice : activatedPolicy.MonthlyPrice;
        var paymentMethod = BuildPaymentMethodLabel(request);
        var receiptNumber = BuildReceiptNumber();

        user.SubscriptionPlan = nextPlan;
        user.SubscriptionActivatedAt = processedAtUtc;
        user.UpdatedAt = processedAtUtc;

        _workspaceTaskRepository.UpdateUser(user);

        if (amountPaid > 0)
        {
            await _marketplacePortalRepository.AddWalletTransactionAsync(new WalletTransaction
            {
                UserId = userId,
                Type = "fee",
                Title = $"{activatedPolicy.Name} subscription ({billingPeriod})",
                Amount = amountPaid,
                Status = "completed",
                Method = paymentMethod
            });
        }

        await _marketplacePortalRepository.AddWorkspaceNotificationAsync(new WorkspaceNotification
        {
            UserId = userId,
            Type = amountPaid > 0 ? "payment" : "general",
            Title = amountPaid > 0 ? "Subscription payment completed" : "Subscription updated",
            Message = amountPaid > 0
                ? $"{activatedPolicy.Name} {billingPeriod} plan activated. Payment of {FormatMoney(amountPaid)} was confirmed."
                : $"{activatedPolicy.Name} plan is now active on your workspace.",
            ActionUrl = "/wallet",
            IsRead = false
        });

        await _unitOfWork.CommitAsync();
        await _workspaceNotificationRealtimeNotifier.NotifyNotificationsChangedAsync(userId);

        var overview = await BuildOverviewAsync(userId, nextPlan, billingPeriod);

        return new WorkspaceSubscriptionCheckoutResponseDto
        {
            Message = BuildCheckoutMessage(activatedPolicy, billingPeriod, amountPaid),
            ActivatedPlanKey = activatedPolicy.Key,
            ActivatedPlanName = activatedPolicy.Name,
            BillingPeriod = billingPeriod,
            AmountPaid = amountPaid,
            Currency = "USD",
            PaymentMethod = paymentMethod,
            ReceiptNumber = receiptNumber,
            ProcessedAtUtc = processedAtUtc,
            Overview = overview
        };
    }

    private async Task<WorkspaceSubscriptionOverviewDto> BuildOverviewAsync(string userId, UserSubscriptionPlan currentPlan, string billingPeriod)
    {
        var nowUtc = DateTime.UtcNow;
        var currentPolicy = SubscriptionPolicyCatalog.GetPolicy(currentPlan);
        var activePublishedJobs = await _workspaceTaskRepository.CountActiveVisibleJobsAsync(userId, nowUtc);
        var canPublishMore = !currentPolicy.MaxActivePublishedJobs.HasValue || activePublishedJobs < currentPolicy.MaxActivePublishedJobs.Value;
        var remainingJobs = currentPolicy.MaxActivePublishedJobs.HasValue
            ? Math.Max(0, currentPolicy.MaxActivePublishedJobs.Value - activePublishedJobs)
            : 0;

        return new WorkspaceSubscriptionOverviewDto
        {
            CurrentPlanKey = currentPolicy.Key,
            CurrentPlanName = currentPolicy.Name,
            CurrentBillingPeriod = billingPeriod,
            ActivePublishedJobs = activePublishedJobs,
            MaxActivePublishedJobs = currentPolicy.MaxActivePublishedJobs,
            RemainingPublishedJobs = remainingJobs,
            IsUnlimited = !currentPolicy.MaxActivePublishedJobs.HasValue,
            CanPublishMore = canPublishMore,
            Plans = SubscriptionPolicyCatalog.GetAll().Select(policy => new WorkspaceSubscriptionPlanDto
            {
                Key = policy.Key,
                Name = policy.Name,
                MonthlyPrice = policy.MonthlyPrice,
                YearlyPrice = policy.YearlyPrice,
                MaxActivePublishedJobs = policy.MaxActivePublishedJobs,
                JobDurationDays = policy.JobDurationDays,
                IsCurrent = policy.Plan == currentPlan
            }).ToList()
        };
    }

    private static string BuildCheckoutMessage(SubscriptionPolicy policy, string billingPeriod, decimal amountPaid)
    {
        if (policy.Plan == UserSubscriptionPlan.Free)
        {
            return "Free plan is active. You can publish 1 active job for 15 days.";
        }

        if (policy.Plan == UserSubscriptionPlan.Starter)
        {
            return $"Starter plan is active. {FormatMoney(amountPaid)} {billingPeriod} payment was received and you can keep up to 5 active jobs with 30-day renewal.";
        }

        return $"Growth plan is active. {FormatMoney(amountPaid)} {billingPeriod} payment was received and you now have unlimited active job publishing with no renewal deadline.";
    }

    private static string BuildPaymentMethodLabel(WorkspaceSubscriptionCheckoutRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.CardLast4))
        {
            return "No payment required";
        }

        var brand = string.IsNullOrWhiteSpace(request.CardBrand) ? "Card" : request.CardBrand.Trim();
        return $"{brand} **** {request.CardLast4.Trim()}";
    }

    private static string BuildReceiptNumber()
    {
        var token = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
        return $"FAZ-{DateTime.UtcNow:yyyyMMdd}-{token}";
    }

    private static string FormatMoney(decimal value)
    {
        return $"${value:0.##}";
    }
}
