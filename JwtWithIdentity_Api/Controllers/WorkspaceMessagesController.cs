using System.Security.Claims;
using JwtWithIdentity_Application.Common.Responses;
using JwtWithIdentity_Application.DTOs.Workspace;
using JwtWithIdentity_Application.Interfaces.Services.Workspace;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtWithIdentity_Api.Controllers;

[ApiController]
[Authorize]
[Route("api/workspace/messages")]
public class WorkspaceMessagesController : ControllerBase
{
    private readonly IWorkspaceMessageService _workspaceMessageService;

    public WorkspaceMessagesController(IWorkspaceMessageService workspaceMessageService)
    {
        _workspaceMessageService = workspaceMessageService;
    }

    [HttpGet]
    public async Task<IActionResult> GetConversationIndex([FromQuery] string? search, [FromQuery] string? status)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized(ApiResponse<string>.Fail("Unauthorized"));

        var result = await _workspaceMessageService.GetConversationIndexAsync(userId, search, status);
        return Ok(ApiResponse<List<ConversationListItemDto>>.Succeed(result));
    }

    [HttpGet("{conversationId:guid}")]
    public async Task<IActionResult> GetConversationThread(Guid conversationId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized(ApiResponse<string>.Fail("Unauthorized"));

        var result = await _workspaceMessageService.GetConversationThreadAsync(conversationId, userId);
        return Ok(ApiResponse<List<ConversationMessageDto>>.Succeed(result));
    }

    [HttpPatch("{conversationId:guid}/read")]
    public async Task<IActionResult> MarkConversationRead(Guid conversationId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized(ApiResponse<string>.Fail("Unauthorized"));

        var result = await _workspaceMessageService.MarkConversationReadAsync(conversationId, userId);
        return Ok(ApiResponse<MarkConversationReadResponseDto>.Succeed(result));
    }

    [HttpPost("{conversationId:guid}")]
    public async Task<IActionResult> SendReply(Guid conversationId, [FromBody] SendConversationMessageRequestDto request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized(ApiResponse<string>.Fail("Unauthorized"));

        var result = await _workspaceMessageService.SendReplyAsync(conversationId, userId, request);
        return Ok(ApiResponse<ConversationMessageDto>.Succeed(result));
    }
}
