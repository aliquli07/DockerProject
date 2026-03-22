using JwtWithIdentity_Application.Common.Responses;
using JwtWithIdentity_Application.DTOs.Users;
using JwtWithIdentity_Application.Interfaces.Services.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtWithIdentity_Api.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/admin/users")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _userService.GetAllAsync();
        return Ok(ApiResponse<List<UserListItemDto>>.Succeed(result));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var result = await _userService.GetByIdAsync(id);

        if (result is null)
            return NotFound(ApiResponse<string>.Fail("User not found."));

        return Ok(ApiResponse<UserListItemDto>.Succeed(result));
    }
}