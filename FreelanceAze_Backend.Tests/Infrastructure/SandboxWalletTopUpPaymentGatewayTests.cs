using FreelanceAze_Backend.Application.DTOs.Payments;
using FreelanceAze_Backend.Infrastructure.Services.Payments;
using FreelanceAze_Backend.Infrastructure.Settings;
using Microsoft.Extensions.Options;

namespace FreelanceAze_Backend.Tests.Infrastructure;

public class SandboxWalletTopUpPaymentGatewayTests
{
    [Fact]
    public async Task CreateTopUpAsync_ShouldReturnPending_WhenPendingCardConfigured()
    {
        var gateway = CreateGateway();

        var result = await gateway.CreateTopUpAsync(new WalletTopUpGatewayRequestDto
        {
            CardLast4 = "1111",
            CardBrand = "Visa",
            BillingEmail = "client@example.com",
            BillingCountry = "Azerbaijan",
            TransactionReference = "TOPUP-1"
        });

        Assert.Equal("pending", result.Status);
    }

    [Fact]
    public async Task CreateTopUpAsync_ShouldReturnFailed_WhenFailureCardConfigured()
    {
        var gateway = CreateGateway();

        var result = await gateway.CreateTopUpAsync(new WalletTopUpGatewayRequestDto
        {
            CardLast4 = "0000",
            CardBrand = "Visa",
            BillingEmail = "client@example.com",
            BillingCountry = "Azerbaijan",
            TransactionReference = "TOPUP-2"
        });

        Assert.Equal("failed", result.Status);
        Assert.NotNull(result.FailureReason);
    }

    [Fact]
    public async Task ValidateWebhookAsync_ShouldRequireMatchingSignature()
    {
        var gateway = CreateGateway();

        var isValid = await gateway.ValidateWebhookAsync(new WalletTopUpWebhookNotificationDto
        {
            Signature = "wrong-secret"
        });

        Assert.False(isValid);
    }

    private static SandboxWalletTopUpPaymentGateway CreateGateway()
    {
        var settings = Options.Create(new PaymentGatewaySettings
        {
            ProviderName = "sandbox-card",
            SandboxAutoApprove = true,
            PendingCardLast4 = "1111",
            FailureCardLast4 = "0000",
            WebhookSecret = "expected-secret"
        });

        return new SandboxWalletTopUpPaymentGateway(settings);
    }
}
