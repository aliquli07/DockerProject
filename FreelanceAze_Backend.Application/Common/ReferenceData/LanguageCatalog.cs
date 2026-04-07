using FreelanceAze_Backend.Application.DTOs.ReferenceData;

namespace FreelanceAze_Backend.Application.Common.ReferenceData;

public static class LanguageCatalog
{
    private static readonly IReadOnlyList<LanguageReferenceItemDto> Languages = new[]
    {
        new LanguageReferenceItemDto
        {
            Code = "az",
            Label = "AZ",
            NativeLabel = "Azərbaycan dili",
            Locale = "az-AZ"
        },
        new LanguageReferenceItemDto
        {
            Code = "ru",
            Label = "RU",
            NativeLabel = "Русский",
            Locale = "ru-RU"
        },
        new LanguageReferenceItemDto
        {
            Code = "en",
            Label = "EN",
            NativeLabel = "English",
            Locale = "en-US"
        }
    };

    public static IReadOnlyList<LanguageReferenceItemDto> GetLanguages()
    {
        return Languages;
    }
}
