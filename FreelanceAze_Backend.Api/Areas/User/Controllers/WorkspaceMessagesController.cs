using FreelanceAze_Backend.Application.Common.Responses;
using FreelanceAze_Backend.Application.DTOs.Workspace;
using FreelanceAze_Backend.Application.Interfaces.Services.Workspace;
using Microsoft.AspNetCore.Mvc;

namespace FreelanceAze_Backend.Api.Areas.User.Controllers;

[Route("api/workspace/messages")]
public class WorkspaceMessagesController : UserAreaControllerBase
{
    private readonly IWorkspaceMessageService _workspaceMessageService;

    public WorkspaceMessagesController(IWorkspaceMessageService workspaceMessageService)
    {
        _workspaceMessageService = workspaceMessageService;
    }

    [HttpGet]
    [AuditTrail("Workspace", "mesaj siyahısının açılması", "Mesajlaşma siyahısı açıldı.", FailureMessage = "Mesajlaşma siyahısını açmaq mümkün olmadı.")]
    public async Task<IActionResult> GetConversationIndex([FromQuery] string? search, [FromQuery] string? status)
    {
        if (!TryGetCurrentUserId(out var userId))
            return UnauthorizedResponse();

        var result = await _workspaceMessageService.GetConversationIndexAsync(userId, search, status);
        return Ok(ApiResponse<List<ConversationListItemDto>>.Succeed(result));
    }

    [HttpGet("{conversationId:guid}")]
    [AuditTrail("Workspace", "söhbət axınının açılması", "Söhbət axını açıldı.", FailureMessage = "Söhbət axınını açmaq mümkün olmadı.", IncludeRequestData = false)]
    public async Task<IActionResult> GetConversationThread(Guid conversationId)
    {
        if (!TryGetCurrentUserId(out var userId))
            return UnauthorizedResponse();

        var result = await _workspaceMessageService.GetConversationThreadAsync(conversationId, userId);
        return Ok(ApiResponse<List<ConversationMessageDto>>.Succeed(result));
    }

    [HttpPatch("{conversationId:guid}/read")]
    [AuditTrail("Workspace", "söhbətin oxunmuş kimi işarələnməsi", "Söhbət oxunmuş kimi işarələndi.", FailureMessage = "Söhbəti oxunmuş kimi işarələmək mümkün olmadı.", IncludeRequestData = false)]
    public async Task<IActionResult> MarkConversationRead(Guid conversationId)
    {
        if (!TryGetCurrentUserId(out var userId))
            return UnauthorizedResponse();

        var result = await _workspaceMessageService.MarkConversationReadAsync(conversationId, userId);
        return Ok(ApiResponse<MarkConversationReadResponseDto>.Succeed(result));
    }

    [HttpPost("{conversationId:guid}")]
    [AuditTrail("Workspace", "mesaj göndərilməsi", "Yeni mesaj göndərildi.", FailureMessage = "Mesajı göndərmək mümkün olmadı.")]
    public async Task<IActionResult> SendReply(Guid conversationId, [FromBody] SendConversationMessageRequestDto request)
    {
        if (!TryGetCurrentUserId(out var userId))
            return UnauthorizedResponse();

        var result = await _workspaceMessageService.SendReplyAsync(conversationId, userId, request);
        return Ok(ApiResponse<ConversationMessageDto>.Succeed(result));
    }
}
