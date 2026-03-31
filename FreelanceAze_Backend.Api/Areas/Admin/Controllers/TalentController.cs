using FreelanceAze_Backend.Application.Common.Responses;
using FreelanceAze_Backend.Application.DTOs.Talent;
using FreelanceAze_Backend.Application.Interfaces.Services.Talent;
using Microsoft.AspNetCore.Mvc;

namespace FreelanceAze_Backend.Api.Areas.Admin.Controllers;

[Route("api/admin/talent")]
public class TalentController : AdminAreaControllerBase
{
    private readonly ITalentService _talentService;

    public TalentController(ITalentService talentService)
    {
        _talentService = talentService;
    }

    [HttpGet]
    [AuditTrail("Admin / Talent", "talent siyahısının açılması", "Talent siyahısı açıldı.", FailureMessage = "Talent siyahısını açmaq mümkün olmadı.", IncludeRequestData = false)]
    public async Task<IActionResult> GetAll([FromQuery] AdminTalentFilterDto request)
    {
        var result = await _talentService.GetAllAsync(request);
        return Ok(ApiResponse<PagedResultDto<AdminTalentDto>>.Succeed(result));
    }

    [HttpGet("{id:guid}")]
    [AuditTrail("Admin / Talent", "talent detalının açılması", "Talent detalı açıldı.", FailureMessage = "Talent detalını açmaq mümkün olmadı.", IncludeRequestData = false)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _talentService.GetByIdAsync(id);

        if (result is null)
            return NotFound(ApiResponse<string>.Fail("Talent profile not found."));

        return Ok(ApiResponse<AdminTalentDto>.Succeed(result));
    }

    [HttpPost]
    [AuditTrail("Admin / Talent", "talent profilinin yaradılması", "Yeni talent profili yaradıldı.", FailureMessage = "Talent profili yaratmaq mümkün olmadı.")]
    public async Task<IActionResult> Create([FromBody] CreateAdminTalentRequestDto request)
    {
        var result = await _talentService.CreateAsync(request);
        return Ok(ApiResponse<AdminTalentDto>.Succeed(result));
    }

    [HttpPut("{id:guid}")]
    [AuditTrail("Admin / Talent", "talent profilinin yenilənməsi", "Talent profili yeniləndi.", FailureMessage = "Talent profilini yeniləmək mümkün olmadı.")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateAdminTalentRequestDto request)
    {
        var result = await _talentService.UpdateAsync(id, request);
        return Ok(ApiResponse<AdminTalentDto>.Succeed(result));
    }

    [HttpPatch("{id:guid}/status")]
    [AuditTrail("Admin / Talent", "talent statusunun dəyişdirilməsi", "Talent statusu dəyişdirildi.", FailureMessage = "Talent statusunu dəyişdirmək mümkün olmadı.")]
    public async Task<IActionResult> ChangeStatus(Guid id, [FromBody] ChangeAdminTalentStatusRequestDto request)
    {
        var result = await _talentService.ChangeStatusAsync(id, request);
        return Ok(ApiResponse<AdminTalentDto>.Succeed(result));
    }

    [HttpPatch("{id:guid}/featured")]
    [AuditTrail("Admin / Talent", "talent featured statusunun dəyişdirilməsi", "Talent featured statusu dəyişdirildi.", FailureMessage = "Talent featured statusunu dəyişdirmək mümkün olmadı.")]
    public async Task<IActionResult> ChangeFeatured(Guid id, [FromBody] ChangeAdminTalentFeaturedRequestDto request)
    {
        var result = await _talentService.ChangeFeaturedAsync(id, request);
        return Ok(ApiResponse<AdminTalentDto>.Succeed(result));
    }

    [HttpPatch("{id:guid}/avatar")]
    [AuditTrail("Admin / Talent", "talent avatarının yenilənməsi", "Talent avatarı yeniləndi.", FailureMessage = "Talent avatarını yeniləmək mümkün olmadı.")]
    public async Task<IActionResult> UpdateAvatar(Guid id, [FromBody] UpdateAdminTalentAvatarRequestDto request)
    {
        var result = await _talentService.UpdateAvatarAsync(id, request);
        return Ok(ApiResponse<AdminTalentDto>.Succeed(result));
    }

    [HttpDelete("{id:guid}")]
    [AuditTrail("Admin / Talent", "talent profilinin silinməsi", "Talent profili silindi.", FailureMessage = "Talent profilini silmək mümkün olmadı.", IncludeRequestData = false)]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _talentService.DeleteAsync(id);
        return Ok(ApiResponse<string>.Succeed("Talent deleted successfully."));
    }
}
