using FreelanceAze_Backend.Application.Common.Workspace;
using FreelanceAze_Backend.Application.DTOs.Marketplace;
using FreelanceAze_Backend.Application.DTOs.Workspace;
using FreelanceAze_Backend.Application.Validators;

namespace FreelanceAze_Backend.Tests.Validation;

public class WorkspaceValidatorsTests
{
    [Fact]
    public void StartTaskConversationValidator_ShouldRequireTermsAcceptance_ForHire()
    {
        var validator = new StartTaskConversationRequestDtoValidator();
        var model = new StartTaskConversationRequestDto
        {
            Action = "hire",
            TermsAccepted = false,
            TermsVersion = OrderTermsCatalog.CurrentVersion
        };

        var result = validator.Validate(model);

        Assert.Contains(result.Errors, error => error.PropertyName == nameof(model.TermsAccepted));
    }

    [Fact]
    public void StartTaskConversationValidator_ShouldRequireCurrentTermsVersion_ForHire()
    {
        var validator = new StartTaskConversationRequestDtoValidator();
        var model = new StartTaskConversationRequestDto
        {
            Action = "hire",
            TermsAccepted = true,
            TermsVersion = "2025-01"
        };

        var result = validator.Validate(model);

        Assert.Contains(result.Errors, error => error.PropertyName == nameof(model.TermsVersion));
    }

    [Fact]
    public void CreateWalletTopUpValidator_ShouldRequireAcceptedTerms()
    {
        var validator = new CreateWalletTopUpRequestDtoValidator();
        var model = new CreateWalletTopUpRequestDto
        {
            Amount = 50,
            Currency = "USD",
            PaymentMethod = "card",
            CardholderName = "Test User",
            BillingEmail = "test@example.com",
            CardLast4 = "4242",
            CardBrand = "Visa",
            BillingCountry = "Azerbaijan",
            TermsAccepted = false
        };

        var result = validator.Validate(model);

        Assert.Contains(result.Errors, error => error.PropertyName == nameof(model.TermsAccepted));
    }
}
