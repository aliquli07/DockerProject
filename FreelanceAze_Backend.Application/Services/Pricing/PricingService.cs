using FreelanceAze_Backend.Application.Common.Responses;
using FreelanceAze_Backend.Application.DTOs.Pricing;
using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Application.Interfaces.Services.Pricing;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Domain.Enums;

namespace FreelanceAze_Backend.Application.Services.Pricing;

public class PricingService : IPricingService
{
    private readonly IPricingRepository _pricingRepository;
    private readonly IUnitOfWork _unitOfWork;

    public PricingService(IPricingRepository pricingRepository, IUnitOfWork unitOfWork)
    {
        _pricingRepository = pricingRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResultDto<AdminPricingDto>> GetAllAsync(AdminPricingFilterDto request)
    {
        var items = await _pricingRepository.GetAllAsync(request.Search, request.Status);
        var mappedItems = items.Select(Map).ToList();
        var page = request.Page <= 0 ? 1 : request.Page;
        var pageSize = request.PageSize <= 0 ? 10 : request.PageSize;

        return PagedResultDto<AdminPricingDto>.Create(
            mappedItems.Skip((page - 1) * pageSize).Take(pageSize),
            page,
            pageSize,
            mappedItems.Count);
    }

    public async Task<AdminPricingDto?> GetByIdAsync(Guid id)
    {
        var packageItem = await _pricingRepository.GetByIdAsync(id);
        return packageItem is null ? null : Map(packageItem);
    }

    public async Task<AdminPricingDto> CreateAsync(CreateAdminPricingRequestDto request)
    {
        var packageItem = new PricingPackage
        {
            Name = request.Name.Trim(),
            Price = request.Price,
            Badge = Normalize(request.Badge),
            Status = ParseStatus(request.Status)
        };

        ApplyFeatures(packageItem, request.Features);

        await _pricingRepository.AddAsync(packageItem);
        await _unitOfWork.CommitAsync();

        return Map(packageItem);
    }

    public async Task<AdminPricingDto> UpdateAsync(Guid id, UpdateAdminPricingRequestDto request)
    {
        var packageItem = await _pricingRepository.GetByIdForUpdateAsync(id)
            ?? throw new KeyNotFoundException("Pricing package not found.");

        packageItem.Name = request.Name.Trim();
        packageItem.Price = request.Price;
        packageItem.Badge = Normalize(request.Badge);
        packageItem.Status = ParseStatus(request.Status);

        ApplyFeatures(packageItem, request.Features);

        _pricingRepository.Update(packageItem);
        await _unitOfWork.CommitAsync();

        return Map(packageItem);
    }

    public async Task DeleteAsync(Guid id)
    {
        var packageItem = await _pricingRepository.GetByIdForUpdateAsync(id)
            ?? throw new KeyNotFoundException("Pricing package not found.");

        _pricingRepository.SoftDelete(packageItem);
        await _unitOfWork.CommitAsync();
    }

    private static AdminPricingDto Map(PricingPackage packageItem)
    {
        return new AdminPricingDto
        {
            Id = packageItem.Id,
            Name = packageItem.Name,
            Price = packageItem.Price,
            Badge = packageItem.Badge,
            Status = packageItem.Status.ToString(),
            Features = packageItem.Features
                .Where(feature => !feature.IsDeleted)
                .OrderBy(feature => feature.SortOrder)
                .Select(feature => feature.Text)
                .ToList()
        };
    }

    private static void ApplyFeatures(PricingPackage packageItem, IEnumerable<string> features)
    {
        packageItem.Features.Clear();

        var sortOrder = 1;
        foreach (var feature in features.Where(feature => !string.IsNullOrWhiteSpace(feature)).Select(feature => feature.Trim()))
        {
            packageItem.Features.Add(new PricingPackageFeature
            {
                PricingPackageId = packageItem.Id,
                Text = feature,
                SortOrder = sortOrder++
            });
        }
    }

    private static PackageStatus ParseStatus(string? rawStatus)
    {
        if (Enum.TryParse<PackageStatus>(rawStatus, true, out var status))
            return status;

        throw new InvalidOperationException("Pricing status is invalid.");
    }

    private static string? Normalize(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
