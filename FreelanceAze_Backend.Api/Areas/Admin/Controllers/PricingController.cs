using FreelanceAze_Backend.Application.Common.Responses;
using FreelanceAze_Backend.Application.DTOs.Pricing;
using FreelanceAze_Backend.Application.Interfaces.Services.Pricing;
using Microsoft.AspNetCore.Mvc;

namespace FreelanceAze_Backend.Api.Areas.Admin.Controllers;

[Route("api/admin/pricing")]
public class PricingController : AdminAreaControllerBase
{
    private readonly IPricingService _pricingService;

    public PricingController(IPricingService pricingService)
    {
        _pricingService = pricingService;
    }

    [HttpGet]
    [AuditTrail("Admin / Pricing", "pricing paketlərinin siyahısının açılması", "Pricing paketləri siyahısı açıldı.", FailureMessage = "Pricing paketləri siyahısını açmaq mümkün olmadı.", IncludeRequestData = false)]
    public async Task<IActionResult> GetAll([FromQuery] AdminPricingFilterDto request)
    {
        var result = await _pricingService.GetAllAsync(request);
        return Ok(ApiResponse<PagedResultDto<AdminPricingDto>>.Succeed(result));
    }

    [HttpGet("{id:guid}")]
    [AuditTrail("Admin / Pricing", "pricing paketinin detalının açılması", "Pricing paketinin detalı açıldı.", FailureMessage = "Pricing paketinin detalını açmaq mümkün olmadı.", IncludeRequestData = false)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _pricingService.GetByIdAsync(id);

        if (result is null)
            return NotFound(ApiResponse<string>.Fail("Pricing package not found."));

        return Ok(ApiResponse<AdminPricingDto>.Succeed(result));
    }

    [HttpPost]
    [AuditTrail("Admin / Pricing", "pricing paketinin yaradılması", "Yeni pricing paketi yaradıldı.", FailureMessage = "Pricing paketi yaratmaq mümkün olmadı.")]
    public async Task<IActionResult> Create([FromBody] CreateAdminPricingRequestDto request)
    {
        var result = await _pricingService.CreateAsync(request);
        return Ok(ApiResponse<AdminPricingDto>.Succeed(result));
    }

    [HttpPut("{id:guid}")]
    [AuditTrail("Admin / Pricing", "pricing paketinin yenilənməsi", "Pricing paketi yeniləndi.", FailureMessage = "Pricing paketini yeniləmək mümkün olmadı.")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateAdminPricingRequestDto request)
    {
        var result = await _pricingService.UpdateAsync(id, request);
        return Ok(ApiResponse<AdminPricingDto>.Succeed(result));
    }

    [HttpDelete("{id:guid}")]
    [AuditTrail("Admin / Pricing", "pricing paketinin silinməsi", "Pricing paketi silindi.", FailureMessage = "Pricing paketini silmək mümkün olmadı.", IncludeRequestData = false)]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _pricingService.DeleteAsync(id);
        return Ok(ApiResponse<string>.Succeed("Pricing package deleted successfully."));
    }
}
