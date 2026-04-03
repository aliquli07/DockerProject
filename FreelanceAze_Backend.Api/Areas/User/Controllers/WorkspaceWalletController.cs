using FreelanceAze_Backend.Application.Common.Responses;
using FreelanceAze_Backend.Application.DTOs.Workspace;
using FreelanceAze_Backend.Application.Interfaces.Services.Workspace;
using Microsoft.AspNetCore.Mvc;

namespace FreelanceAze_Backend.Api.Areas.User.Controllers;

[Route("api/workspace/wallet")]
public class WorkspaceWalletController : UserAreaControllerBase
{
    private readonly IWorkspacePortalService _workspacePortalService;
    private readonly IWorkspaceWalletTopUpService _workspaceWalletTopUpService;

    public WorkspaceWalletController(
        IWorkspacePortalService workspacePortalService,
        IWorkspaceWalletTopUpService workspaceWalletTopUpService)
    {
        _workspacePortalService = workspacePortalService;
        _workspaceWalletTopUpService = workspaceWalletTopUpService;
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary()
    {
        if (!TryGetCurrentUserId(out var userId))
            return UnauthorizedResponse();

        var result = await _workspacePortalService.GetWalletSummaryAsync(userId);
        return Ok(ApiResponse<WalletSummaryDto>.Succeed(result));
    }

    [HttpGet("transactions")]
    public async Task<IActionResult> GetTransactions([FromQuery] string? type, [FromQuery] string? status)
    {
        if (!TryGetCurrentUserId(out var userId))
            return UnauthorizedResponse();

        var result = await _workspacePortalService.GetTransactionsAsync(userId, type, status);
        return Ok(ApiResponse<List<WalletTransactionDto>>.Succeed(result));
    }

    [HttpPost("withdrawals")]
    public async Task<IActionResult> CreateWithdrawal([FromBody] CreateWithdrawalRequestDto request)
    {
        if (!TryGetCurrentUserId(out var userId))
            return UnauthorizedResponse();

        var result = await _workspacePortalService.CreateWithdrawalAsync(userId, request.Amount);
        return Ok(ApiResponse<WalletTransactionDto>.Succeed(result));
    }

    [HttpPost("top-ups")]
    public async Task<IActionResult> CreateTopUp([FromBody] CreateWalletTopUpRequestDto request, CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var userId))
            return UnauthorizedResponse();

        var result = await _workspaceWalletTopUpService.CreateTopUpAsync(userId, request, cancellationToken);
        return Ok(ApiResponse<WalletTopUpSessionDto>.Succeed(result));
    }
}
