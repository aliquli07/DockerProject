using FreelanceAze_Backend.Application.Common.Responses;
using FreelanceAze_Backend.Application.DTOs.Media;
using FreelanceAze_Backend.Application.Interfaces.Services.Media;
using FreelanceAze_Backend.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreelanceAze_Backend.Api.Controllers;

[ApiController]
[Route("api/media")]
public class MediaController : ControllerBase
{
    private readonly IAppMediaService _appMediaService;

    public MediaController(IAppMediaService appMediaService)
    {
        _appMediaService = appMediaService;
    }

    [Authorize]
    [HttpPost("upload-image")]
    [AuditTrail("Media", "s?kil yükl?nm?si", "Istifad?çi yeni s?kil yükl?di.", FailureMessage = "S?kli yükl?m?k mümkün olmadi.")]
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
    [AuditTrail("Media", "media faylinin açilmasi", "Media fayli açildi.", FailureMessage = "Media faylini açmaq mümkün olmadi.", IncludeRequestData = false)]
    public async Task<IActionResult> Get(Guid id)
    {
        var file = await _appMediaService.GetFileAsync(id);

        if (file is null)
            return NotFound(ApiResponse<string>.Fail("Media not found."));

        return File(file.Data, file.ContentType);
    }
}
