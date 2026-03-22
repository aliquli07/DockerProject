using JwtWithIdentity_Application.Common.Responses;
using JwtWithIdentity_Application.DTOs.Media;
using JwtWithIdentity_Application.Interfaces.Services.Media;
using JwtWithIdentity_Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtWithIdentity_Api.Controllers;

[ApiController]
[Route("api/media")]
public class MediaController : ControllerBase
{
    private readonly IAppMediaService _appMediaService;

    public MediaController(IAppMediaService appMediaService)
    {
        _appMediaService = appMediaService;
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("upload-image")]
    public async Task<IActionResult> UploadImage([FromForm] IFormFile file)
    {
        if (file is null || file.Length == 0)
            return BadRequest(ApiResponse<string>.Fail("File is required."));

        await using var memoryStream = new MemoryStream();
        await file.CopyToAsync(memoryStream);

        var response = await _appMediaService.UploadAsync(
            file.FileName,
            file.ContentType,
            memoryStream.ToArray(),
            MediaType.Image);

        return Ok(ApiResponse<UploadMediaResponseDto>.Succeed(response, "Image uploaded successfully."));
    }

    [AllowAnonymous]
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var file = await _appMediaService.GetFileAsync(id);

        if (file is null)
            return NotFound(ApiResponse<string>.Fail("Media not found."));

        return File(file.Data, file.ContentType);
    }
}