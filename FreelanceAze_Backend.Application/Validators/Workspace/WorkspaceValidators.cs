using FluentValidation;
using FreelanceAze_Backend.Application.Common.Workspace;
using FreelanceAze_Backend.Application.Common.Subscription;
using FreelanceAze_Backend.Application.DTOs.Marketplace;
using FreelanceAze_Backend.Application.DTOs.Workspace;

namespace FreelanceAze_Backend.Application.Validators;

public class CreateWorkspaceTaskRequestDtoValidator : AbstractValidator<CreateWorkspaceTaskRequestDto>
{
    public CreateWorkspaceTaskRequestDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Task title is required.")
            .MaximumLength(160);

        RuleFor(x => x.Category)
            .NotEmpty().WithMessage("Task category is required.")
            .MaximumLength(100);

        RuleFor(x => x.BudgetType)
            .NotEmpty().WithMessage("Budget type is required.")
            .Must(value => value.Equals("Fixed Price", StringComparison.OrdinalIgnoreCase) ||
                           value.Equals("Hourly", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Budget type is invalid.");

        RuleFor(x => x.Budget)
            .NotEmpty().WithMessage("Budget is required.")
            .MaximumLength(40);

        RuleFor(x => x.Duration)
            .NotEmpty().WithMessage("Duration is required.")
            .MaximumLength(60);

        RuleFor(x => x.Skills)
            .MaximumLength(500)
            .When(x => !string.IsNullOrWhiteSpace(x.Skills));

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required.")
            .MaximumLength(3000);

        RuleFor(x => x.ImageUrls)
            .Must(items => items is null || items.Count <= 6)
            .WithMessage("You can upload up to 6 task images.");

        RuleForEach(x => x.ImageUrls)
            .NotEmpty().WithMessage("Task image URL is required.")
            .MaximumLength(500).WithMessage("Task image URL is too long.");

        RuleFor(x => x.Mode)
            .Must(value => string.IsNullOrWhiteSpace(value) ||
                           value.Equals("publish", StringComparison.OrdinalIgnoreCase) ||
                           value.Equals("draft", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Task mode is invalid.");
    }
}

public class SendConversationMessageRequestDtoValidator : AbstractValidator<SendConversationMessageRequestDto>
{
    public SendConversationMessageRequestDtoValidator()
    {
        RuleFor(x => x.Text)
            .NotEmpty().WithMessage("Message text is required.")
            .MaximumLength(2000);
    }
}

public class UpdateSecuritySettingsRequestDtoValidator : AbstractValidator<UpdateSecuritySettingsRequestDto>
{
    public UpdateSecuritySettingsRequestDtoValidator()
    {
        RuleFor(x => x)
            .Must(value => value.TwoFactorEnabled.HasValue || value.LoginAlerts.HasValue || value.SessionLock.HasValue)
            .WithMessage("At least one security setting must be provided.");
    }
}

public class UpdateWorkspacePasswordRequestDtoValidator : AbstractValidator<UpdateWorkspacePasswordRequestDto>
{
    public UpdateWorkspacePasswordRequestDtoValidator()
    {
        RuleFor(x => x.CurrentPassword)
            .NotEmpty().WithMessage("Current password is required.");

        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage("New password is required.")
            .MinimumLength(6).WithMessage("New password must be at least 6 characters.");

        RuleFor(x => x.ConfirmPassword)
            .Equal(x => x.NewPassword).WithMessage("Password confirmation does not match.");
    }
}

public class CreateWithdrawalRequestDtoValidator : AbstractValidator<CreateWithdrawalRequestDto>
{
    public CreateWithdrawalRequestDtoValidator()
    {
        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Withdrawal amount must be greater than zero.");
    }
}

public class StartTaskConversationRequestDtoValidator : AbstractValidator<StartTaskConversationRequestDto>
{
    public StartTaskConversationRequestDtoValidator()
    {
        RuleFor(x => x.PackageKey)
            .MaximumLength(50)
            .When(x => !string.IsNullOrWhiteSpace(x.PackageKey));

        RuleFor(x => x.Action)
            .Must(value =>
                string.IsNullOrWhiteSpace(value) ||
                value.Equals("chat", StringComparison.OrdinalIgnoreCase) ||
                value.Equals("hire", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Conversation action is invalid.");

        RuleFor(x => x.TermsAccepted)
            .Equal(true)
            .When(x => string.Equals(x.Action, "hire", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Terms acceptance is required before placing an order.");

        RuleFor(x => x.TermsVersion)
            .Equal(OrderTermsCatalog.CurrentVersion)
            .When(x => string.Equals(x.Action, "hire", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Terms version is not current.");
    }
}

public class CreateWalletTopUpRequestDtoValidator : AbstractValidator<CreateWalletTopUpRequestDto>
{
    public CreateWalletTopUpRequestDtoValidator()
    {
        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Top-up amount must be greater than zero.")
            .LessThanOrEqualTo(10000).WithMessage("Top-up amount exceeds the allowed limit.");

        RuleFor(x => x.Currency)
            .NotEmpty().WithMessage("Currency is required.")
            .MaximumLength(8);

        RuleFor(x => x.PaymentMethod)
            .NotEmpty().WithMessage("Payment method is required.")
            .MaximumLength(32);

        RuleFor(x => x.CardholderName)
            .NotEmpty().WithMessage("Cardholder name is required.")
            .MinimumLength(3).WithMessage("Cardholder name is too short.")
            .MaximumLength(120);

        RuleFor(x => x.BillingEmail)
            .NotEmpty().WithMessage("Billing email is required.")
            .EmailAddress().WithMessage("Billing email is invalid.")
            .MaximumLength(160);

        RuleFor(x => x.CardLast4)
            .NotEmpty().WithMessage("Card details are required.")
            .Matches("^[0-9]{4}$").WithMessage("Card details are invalid.");

        RuleFor(x => x.CardBrand)
            .NotEmpty().WithMessage("Card brand is required.")
            .MaximumLength(40);

        RuleFor(x => x.BillingCountry)
            .NotEmpty().WithMessage("Billing country is required.")
            .MaximumLength(120);

        RuleFor(x => x.TermsAccepted)
            .Equal(true)
            .WithMessage("Wallet top-up terms must be accepted.");
    }
}

public class WalletTopUpWebhookRequestDtoValidator : AbstractValidator<WalletTopUpWebhookRequestDto>
{
    public WalletTopUpWebhookRequestDtoValidator()
    {
        RuleFor(x => x.ProviderReference)
            .NotEmpty().WithMessage("Provider reference is required.")
            .MaximumLength(120);

        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("Payment status is required.")
            .MaximumLength(32);

        RuleFor(x => x.EventId)
            .MaximumLength(120)
            .When(x => !string.IsNullOrWhiteSpace(x.EventId));

        RuleFor(x => x.ProviderTransactionId)
            .MaximumLength(120)
            .When(x => !string.IsNullOrWhiteSpace(x.ProviderTransactionId));
    }
}

public class WorkspaceSubscriptionCheckoutRequestDtoValidator : AbstractValidator<WorkspaceSubscriptionCheckoutRequestDto>
{
    public WorkspaceSubscriptionCheckoutRequestDtoValidator()
    {
        RuleFor(x => x.PlanKey)
            .NotEmpty().WithMessage("Plan key is required.")
            .Must(value => SubscriptionPolicyCatalog.TryParsePlanKey(value, out _))
            .WithMessage("Selected subscription plan is invalid.");

        RuleFor(x => x.BillingPeriod)
            .Must(value =>
                string.IsNullOrWhiteSpace(value) ||
                value.Equals("monthly", StringComparison.OrdinalIgnoreCase) ||
                value.Equals("yearly", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Billing period is invalid.");

        RuleFor(x => x.PaymentMethod)
            .MaximumLength(40)
            .When(x => !string.IsNullOrWhiteSpace(x.PaymentMethod));

        RuleFor(x => x.CardholderName)
            .NotEmpty().WithMessage("Cardholder name is required.")
            .MinimumLength(3).WithMessage("Cardholder name is too short.")
            .MaximumLength(120)
            .When(RequiresPayment);

        RuleFor(x => x.BillingEmail)
            .NotEmpty().WithMessage("Billing email is required.")
            .EmailAddress().WithMessage("Billing email is invalid.")
            .MaximumLength(160)
            .When(RequiresPayment);

        RuleFor(x => x.CardLast4)
            .NotEmpty().WithMessage("Card details are required.")
            .Matches("^[0-9]{4}$").WithMessage("Card details are invalid.")
            .When(RequiresPayment);

        RuleFor(x => x.CardBrand)
            .NotEmpty().WithMessage("Card brand is required.")
            .MaximumLength(40)
            .When(RequiresPayment);

        RuleFor(x => x.BillingCountry)
            .NotEmpty().WithMessage("Billing country is required.")
            .MaximumLength(120)
            .When(RequiresPayment);
    }

    private static bool RequiresPayment(WorkspaceSubscriptionCheckoutRequestDto request)
    {
        if (!SubscriptionPolicyCatalog.TryParsePlanKey(request.PlanKey, out var plan))
        {
            return false;
        }

        var policy = SubscriptionPolicyCatalog.GetPolicy(plan);
        var billingPeriod = SubscriptionPolicyCatalog.NormalizeBillingPeriod(request.BillingPeriod);
        var amount = billingPeriod == "yearly" ? policy.YearlyPrice : policy.MonthlyPrice;

        return amount > 0;
    }
}
