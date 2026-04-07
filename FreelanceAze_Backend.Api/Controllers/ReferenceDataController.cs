using FreelanceAze_Backend.Application.Common.Responses;
using FreelanceAze_Backend.Application.DTOs.ReferenceData;
using FreelanceAze_Backend.Application.Interfaces.Services.ReferenceData;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreelanceAze_Backend.Api.Controllers;

[ApiController]
[Route("api/reference")]
public class ReferenceDataController : ControllerBase
{
    private readonly IReferenceDataService _referenceDataService;

    public ReferenceDataController(IReferenceDataService referenceDataService)
    {
        _referenceDataService = referenceDataService;
    }

    [HttpGet("countries")]
    [AllowAnonymous]
    public IActionResult GetCountries()
    {
        var result = _referenceDataService.GetCountries();
        return Ok(ApiResponse<IReadOnlyList<CountryReferenceItemDto>>.Succeed(result));
    }

    [HttpGet("languages")]
    [AllowAnonymous]
    public IActionResult GetLanguages()
    {
        var result = _referenceDataService.GetLanguages();
        return Ok(ApiResponse<IReadOnlyList<LanguageReferenceItemDto>>.Succeed(result));
    }
}
