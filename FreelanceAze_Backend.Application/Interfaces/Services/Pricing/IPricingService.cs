using FreelanceAze_Backend.Application.Common.Responses;
using FreelanceAze_Backend.Application.DTOs.Pricing;

namespace FreelanceAze_Backend.Application.Interfaces.Services.Pricing;

public interface IPricingService
{
    Task<PagedResultDto<AdminPricingDto>> GetAllAsync(AdminPricingFilterDto request);
    Task<AdminPricingDto?> GetByIdAsync(Guid id);
    Task<AdminPricingDto> CreateAsync(CreateAdminPricingRequestDto request);
    Task<AdminPricingDto> UpdateAsync(Guid id, UpdateAdminPricingRequestDto request);
    Task DeleteAsync(Guid id);
}
