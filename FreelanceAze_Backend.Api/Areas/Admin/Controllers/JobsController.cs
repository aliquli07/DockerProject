using FreelanceAze_Backend.Application.Common.Responses;
using FreelanceAze_Backend.Application.DTOs.Job;
using FreelanceAze_Backend.Application.Interfaces.Services.Jobs;
using Microsoft.AspNetCore.Mvc;

namespace FreelanceAze_Backend.Api.Areas.Admin.Controllers;

[Route("api/admin/jobs")]
public class JobsController : AdminAreaControllerBase
{
    private readonly IJobService _jobService;

    public JobsController(IJobService jobService)
    {
        _jobService = jobService;
    }

    [HttpGet]
    [AuditTrail("Admin / İş elanları", "iş elanlarının siyahısının açılması", "İş elanları siyahısı açıldı.", FailureMessage = "İş elanları siyahısını açmaq mümkün olmadı.", IncludeRequestData = false)]
    public async Task<IActionResult> GetAll([FromQuery] AdminJobFilterDto request)
    {
        var result = await _jobService.GetAllAsync(request);
        return Ok(ApiResponse<PagedResultDto<AdminJobDto>>.Succeed(result));
    }

    [HttpGet("{id:guid}")]
    [AuditTrail("Admin / İş elanları", "iş elanının detalının açılması", "İş elanı detalı açıldı.", FailureMessage = "İş elanı detalını açmaq mümkün olmadı.", IncludeRequestData = false)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _jobService.GetByIdAsync(id);

        if (result is null)
            return NotFound(ApiResponse<string>.Fail("Job not found."));

        return Ok(ApiResponse<AdminJobDto>.Succeed(result));
    }

    [HttpPut("{id:guid}")]
    [AuditTrail("Admin / İş elanları", "iş elanının yenilənməsi", "İş elanı yeniləndi.", FailureMessage = "İş elanını yeniləmək mümkün olmadı.")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateAdminJobRequestDto request)
    {
        var result = await _jobService.UpdateAsync(id, request);
        return Ok(ApiResponse<AdminJobDto>.Succeed(result));
    }

    [HttpPatch("{id:guid}/status")]
    [AuditTrail("Admin / İş elanları", "iş elanının statusunun dəyişdirilməsi", "İş elanı statusu dəyişdirildi.", FailureMessage = "İş elanı statusunu dəyişdirmək mümkün olmadı.")]
    public async Task<IActionResult> ChangeStatus(Guid id, [FromBody] ChangeAdminJobStatusRequestDto request)
    {
        var result = await _jobService.ChangeStatusAsync(id, request);
        return Ok(ApiResponse<AdminJobDto>.Succeed(result));
    }

    [HttpPatch("{id:guid}/visibility")]
    [AuditTrail("Admin / İş elanları", "iş elanının görünürlüğünün dəyişdirilməsi", "İş elanı görünürlüğü dəyişdirildi.", FailureMessage = "İş elanı görünürlüğünü dəyişdirmək mümkün olmadı.")]
    public async Task<IActionResult> ChangeVisibility(Guid id, [FromBody] ChangeAdminJobVisibilityRequestDto request)
    {
        var result = await _jobService.ChangeVisibilityAsync(id, request);
        return Ok(ApiResponse<AdminJobDto>.Succeed(result));
    }

    [HttpPost("{id:guid}/media")]
    [AuditTrail("Admin / İş elanları", "iş elanına media əlavə edilməsi", "İş elanına media əlavə olundu.", FailureMessage = "İş elanına media əlavə etmək mümkün olmadı.")]
    public async Task<IActionResult> AddMedia(Guid id, [FromBody] AddAdminJobMediaRequestDto request)
    {
        var result = await _jobService.AddMediaAsync(id, request);
        return Ok(ApiResponse<AdminJobDto>.Succeed(result));
    }

    [HttpDelete("{id:guid}/media/{mediaId:guid}")]
    [AuditTrail("Admin / İş elanları", "iş elanından media silinməsi", "İş elanından media silindi.", FailureMessage = "İş elanından media silmək mümkün olmadı.", IncludeRequestData = false)]
    public async Task<IActionResult> DeleteMedia(Guid id, Guid mediaId)
    {
        await _jobService.DeleteMediaAsync(id, mediaId);
        return Ok(ApiResponse<string>.Succeed("Job media deleted successfully."));
    }

    [HttpPatch("{id:guid}/media/{mediaId:guid}/primary")]
    [AuditTrail("Admin / İş elanları", "iş elanının əsas mediasının seçilməsi", "İş elanının əsas mediası yeniləndi.", FailureMessage = "İş elanının əsas mediasını yeniləmək mümkün olmadı.")]
    public async Task<IActionResult> SetPrimaryMedia(Guid id, Guid mediaId)
    {
        var result = await _jobService.SetPrimaryMediaAsync(id, mediaId);
        return Ok(ApiResponse<AdminJobDto>.Succeed(result));
    }

    [HttpPatch("{id:guid}/media/reorder")]
    [AuditTrail("Admin / İş elanları", "iş elanının media sırasının dəyişdirilməsi", "İş elanının media sırası dəyişdirildi.", FailureMessage = "İş elanının media sırasını dəyişdirmək mümkün olmadı.")]
    public async Task<IActionResult> ReorderMedia(Guid id, [FromBody] ReorderAdminJobMediaRequestDto request)
    {
        var result = await _jobService.ReorderMediaAsync(id, request);
        return Ok(ApiResponse<AdminJobDto>.Succeed(result));
    }

    [HttpDelete("{id:guid}")]
    [AuditTrail("Admin / İş elanları", "iş elanının silinməsi", "İş elanı silindi.", FailureMessage = "İş elanını silmək mümkün olmadı.", IncludeRequestData = false)]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _jobService.DeleteAsync(id);
        return Ok(ApiResponse<string>.Succeed("Job deleted successfully."));
    }
}
