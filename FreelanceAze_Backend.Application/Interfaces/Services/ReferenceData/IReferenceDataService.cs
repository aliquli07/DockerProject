using FreelanceAze_Backend.Application.DTOs.ReferenceData;

namespace FreelanceAze_Backend.Application.Interfaces.Services.ReferenceData;

public interface IReferenceDataService
{
    IReadOnlyList<CountryReferenceItemDto> GetCountries();
    IReadOnlyList<LanguageReferenceItemDto> GetLanguages();
}
