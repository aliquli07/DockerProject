using FreelanceAze_Backend.Application.Common.Responses;
using FreelanceAze_Backend.Application.DTOs.Workspace;
using FreelanceAze_Backend.Application.Interfaces.Services.Workspace;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreelanceAze_Backend.Api.Controllers;

[ApiController]
[Route("api/payments")]
[AllowAnonymous]
public class PaymentWebhooksController : ControllerBase
{
    private readonly IWorkspaceWalletTopUpService _workspaceWalletTopUpService;

    public PaymentWebhooksController(IWorkspaceWalletTopUpService workspaceWalletTopUpService)
    {
        _workspaceWalletTopUpService = workspaceWalletTopUpService;
    }

    [HttpPost("wallet-topups/webhook")]
    public async Task<IActionResult> HandleWalletTopUpWebhook(
        [FromBody] WalletTopUpWebhookRequestDto request,
        [FromHeader(Name = "X-Payment-Webhook-Signature")] string? signature,
        CancellationToken cancellationToken)
    {
        request.Signature ??= signature;
        var result = await _workspaceWalletTopUpService.HandleWebhookAsync(request, cancellationToken);
        return Ok(ApiResponse<WalletTopUpSessionDto>.Succeed(result));
    }
}
