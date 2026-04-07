using FreelanceAze_Backend.Application.Common.ReferenceData;
using FreelanceAze_Backend.Application.DTOs.ReferenceData;
using FreelanceAze_Backend.Application.Interfaces.Services.ReferenceData;

namespace FreelanceAze_Backend.Application.Services.ReferenceData;

public class ReferenceDataService : IReferenceDataService
{
    public IReadOnlyList<CountryReferenceItemDto> GetCountries()
    {
        return CountryPhoneCatalog.GetCountries();
    }

    public IReadOnlyList<LanguageReferenceItemDto> GetLanguages()
    {
        return LanguageCatalog.GetLanguages();
    }
}
