using FreelanceAze_Backend.Application.Common.Responses;
using FreelanceAze_Backend.Application.DTOs.Users;
using FreelanceAze_Backend.Application.Interfaces.Services.Users;
using Microsoft.AspNetCore.Mvc;

namespace FreelanceAze_Backend.Api.Areas.Admin.Controllers;

[Route("api/admin/users")]
public class UsersController : AdminAreaControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    [AuditTrail("Admin / İstifadəçilər", "istifadəçi siyahısının açılması", "İstifadəçi siyahısı açıldı.", FailureMessage = "İstifadəçi siyahısını açmaq mümkün olmadı.", IncludeRequestData = false)]
    public async Task<IActionResult> GetAll([FromQuery] AdminUserFilterDto request)
    {
        var result = await _userService.GetAllAsync(request);
        return Ok(ApiResponse<PagedResultDto<UserListItemDto>>.Succeed(result));
    }

    [HttpGet("{id}")]
    [AuditTrail("Admin / İstifadəçilər", "istifadəçi detalının açılması", "İstifadəçi detalı açıldı.", FailureMessage = "İstifadəçi detalını açmaq mümkün olmadı.", IncludeRequestData = false)]
    public async Task<IActionResult> GetById(string id)
    {
        var result = await _userService.GetByIdAsync(id);

        if (result is null)
            return NotFound(ApiResponse<string>.Fail("User not found."));

        return Ok(ApiResponse<AdminUserDetailDto>.Succeed(result));
    }

    [HttpPut("{id}")]
    [AuditTrail("Admin / İstifadəçilər", "istifadəçi məlumatlarının yenilənməsi", "İstifadəçi məlumatları yeniləndi.", FailureMessage = "İstifadəçi məlumatlarını yeniləmək mümkün olmadı.")]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateAdminUserRequestDto request)
    {
        var result = await _userService.UpdateAsync(id, request);
        return Ok(ApiResponse<UserListItemDto>.Succeed(result));
    }

    [HttpPatch("{id}/status")]
    [AuditTrail("Admin / İstifadəçilər", "istifadəçi statusunun dəyişdirilməsi", "İstifadəçi statusu dəyişdirildi.", FailureMessage = "İstifadəçi statusunu dəyişdirmək mümkün olmadı.")]
    public async Task<IActionResult> ChangeStatus(string id, [FromBody] ChangeAdminUserStatusRequestDto request)
    {
        var result = await _userService.ChangeStatusAsync(id, request);
        return Ok(ApiResponse<UserListItemDto>.Succeed(result));
    }

    [HttpPatch("{id}/avatar")]
    [AuditTrail("Admin / İstifadəçilər", "istifadəçi avatarının yenilənməsi", "İstifadəçi avatarı yeniləndi.", FailureMessage = "İstifadəçi avatarını yeniləmək mümkün olmadı.")]
    public async Task<IActionResult> UpdateAvatar(string id, [FromBody] UpdateAdminUserAvatarRequestDto request)
    {
        var result = await _userService.UpdateAvatarAsync(id, request);
        return Ok(ApiResponse<UserListItemDto>.Succeed(result));
    }

    [HttpPatch("{id}/password")]
    [AuditTrail("Admin / Istifadeciler", "istifadeci sifresinin yenilenmesi", "Istifadeci sifresi yenilendi.", FailureMessage = "Istifadeci sifresini yenilemek mumkun olmadi.")]
    public async Task<IActionResult> UpdatePassword(string id, [FromBody] UpdateAdminUserPasswordRequestDto request)
    {
        await _userService.UpdatePasswordAsync(id, request);
        return Ok(ApiResponse<string>.Succeed("User password updated successfully."));
    }

    [HttpDelete("{id}")]
    [AuditTrail("Admin / İstifadəçilər", "istifadəçinin silinməsi", "İstifadəçi silindi.", FailureMessage = "İstifadəçini silmək mümkün olmadı.", IncludeRequestData = false)]
    public async Task<IActionResult> Delete(string id)
    {
        await _userService.DeleteAsync(id);
        return Ok(ApiResponse<string>.Succeed("User deleted successfully."));
    }
}
