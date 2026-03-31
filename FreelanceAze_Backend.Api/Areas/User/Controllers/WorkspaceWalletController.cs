using FreelanceAze_Backend.Application.Common.Responses;
using FreelanceAze_Backend.Application.DTOs.Workspace;
using FreelanceAze_Backend.Application.Interfaces.Services.Workspace;
using Microsoft.AspNetCore.Mvc;

namespace FreelanceAze_Backend.Api.Areas.User.Controllers;

[Route("api/workspace/wallet")]
public class WorkspaceWalletController : UserAreaControllerBase
{
    private readonly IWorkspacePortalService _workspacePortalService;

    public WorkspaceWalletController(IWorkspacePortalService workspacePortalService)
    {
        _workspacePortalService = workspacePortalService;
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
}
