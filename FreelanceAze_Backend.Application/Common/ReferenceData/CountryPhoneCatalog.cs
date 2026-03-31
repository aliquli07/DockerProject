using System.Globalization;
using FreelanceAze_Backend.Application.DTOs.ReferenceData;

namespace FreelanceAze_Backend.Application.Common.ReferenceData;

public static class CountryPhoneCatalog
{
    private static readonly (string Iso2, string DialCode)[] CountryDialCodes =
    {
        ("AF", "+93"), ("AL", "+355"), ("DZ", "+213"), ("AD", "+376"), ("AO", "+244"),
        ("AG", "+1268"), ("AR", "+54"), ("AM", "+374"), ("AU", "+61"), ("AT", "+43"),
        ("AZ", "+994"), ("BS", "+1242"), ("BH", "+973"), ("BD", "+880"), ("BB", "+1246"),
        ("BY", "+375"), ("BE", "+32"), ("BZ", "+501"), ("BJ", "+229"), ("BT", "+975"),
        ("BO", "+591"), ("BA", "+387"), ("BW", "+267"), ("BR", "+55"), ("BN", "+673"),
        ("BG", "+359"), ("BF", "+226"), ("BI", "+257"), ("CV", "+238"), ("KH", "+855"),
        ("CM", "+237"), ("CA", "+1"), ("CF", "+236"), ("TD", "+235"), ("CL", "+56"),
        ("CN", "+86"), ("CO", "+57"), ("KM", "+269"), ("CG", "+242"), ("CD", "+243"), ("CI", "+225"),
        ("CR", "+506"), ("HR", "+385"), ("CU", "+53"), ("CY", "+357"), ("CZ", "+420"),
        ("DK", "+45"), ("DJ", "+253"), ("DM", "+1767"), ("DO", "+1809"), ("EC", "+593"),
        ("EG", "+20"), ("SV", "+503"), ("GQ", "+240"), ("ER", "+291"), ("EE", "+372"),
        ("SZ", "+268"), ("ET", "+251"), ("FJ", "+679"), ("FI", "+358"), ("FR", "+33"),
        ("GA", "+241"), ("GM", "+220"), ("GE", "+995"), ("DE", "+49"), ("GH", "+233"),
        ("GR", "+30"), ("GD", "+1473"), ("GT", "+502"), ("GN", "+224"), ("GW", "+245"),
        ("GY", "+592"), ("HT", "+509"), ("HN", "+504"), ("HU", "+36"), ("IS", "+354"),
        ("IN", "+91"), ("ID", "+62"), ("IR", "+98"), ("IQ", "+964"), ("IE", "+353"),
        ("IL", "+972"), ("IT", "+39"), ("JM", "+1876"), ("JP", "+81"), ("JO", "+962"),
        ("KZ", "+7"), ("KE", "+254"), ("KI", "+686"), ("KP", "+850"), ("KR", "+82"),
        ("KW", "+965"), ("KG", "+996"), ("LA", "+856"), ("LV", "+371"), ("LB", "+961"),
        ("LS", "+266"), ("LR", "+231"), ("LY", "+218"), ("LI", "+423"), ("LT", "+370"),
        ("LU", "+352"), ("MG", "+261"), ("MW", "+265"), ("MY", "+60"), ("MV", "+960"),
        ("ML", "+223"), ("MT", "+356"), ("MH", "+692"), ("MR", "+222"), ("MU", "+230"),
        ("MX", "+52"), ("FM", "+691"), ("MD", "+373"), ("MC", "+377"), ("MN", "+976"),
        ("ME", "+382"), ("MA", "+212"), ("MZ", "+258"), ("MM", "+95"), ("NA", "+264"),
        ("NR", "+674"), ("NP", "+977"), ("NL", "+31"), ("NZ", "+64"), ("NI", "+505"),
        ("NE", "+227"), ("NG", "+234"), ("MK", "+389"), ("NO", "+47"), ("OM", "+968"),
        ("PK", "+92"), ("PW", "+680"), ("PS", "+970"), ("PA", "+507"), ("PG", "+675"),
        ("PY", "+595"), ("PE", "+51"), ("PH", "+63"), ("PL", "+48"), ("PT", "+351"),
        ("QA", "+974"), ("RO", "+40"), ("RU", "+7"), ("RW", "+250"), ("KN", "+1869"),
        ("LC", "+1758"), ("VC", "+1784"), ("WS", "+685"), ("SM", "+378"), ("ST", "+239"),
        ("SA", "+966"), ("SN", "+221"), ("RS", "+381"), ("SC", "+248"), ("SL", "+232"),
        ("SG", "+65"), ("SK", "+421"), ("SI", "+386"), ("SB", "+677"), ("SO", "+252"),
        ("ZA", "+27"), ("SS", "+211"), ("ES", "+34"), ("LK", "+94"), ("SD", "+249"),
        ("SR", "+597"), ("SE", "+46"), ("CH", "+41"), ("SY", "+963"), ("TW", "+886"),
        ("TJ", "+992"), ("TZ", "+255"), ("TH", "+66"), ("TL", "+670"), ("TG", "+228"),
        ("TO", "+676"), ("TT", "+1868"), ("TN", "+216"), ("TR", "+90"), ("TM", "+993"),
        ("TV", "+688"), ("UG", "+256"), ("UA", "+380"), ("AE", "+971"), ("GB", "+44"),
        ("US", "+1"), ("UY", "+598"), ("UZ", "+998"), ("VU", "+678"), ("VA", "+379"),
        ("VE", "+58"), ("VN", "+84"), ("YE", "+967"), ("ZM", "+260"), ("ZW", "+263"),
        ("XK", "+383")
    };

    private static readonly IReadOnlyDictionary<string, string> NameOverrides =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["BN"] = "Brunei",
            ["BO"] = "Bolivia",
            ["CD"] = "Democratic Republic of the Congo",
            ["CG"] = "Republic of the Congo",
            ["CI"] = "Cote d'Ivoire",
            ["CV"] = "Cabo Verde",
            ["CZ"] = "Czechia",
            ["FM"] = "Micronesia",
            ["GB"] = "United Kingdom",
            ["IR"] = "Iran",
            ["KP"] = "North Korea",
            ["KR"] = "South Korea",
            ["LA"] = "Laos",
            ["MD"] = "Moldova",
            ["MK"] = "North Macedonia",
            ["MM"] = "Myanmar",
            ["PS"] = "Palestine",
            ["RU"] = "Russia",
            ["ST"] = "Sao Tome and Principe",
            ["SY"] = "Syria",
            ["SZ"] = "Eswatini",
            ["TL"] = "Timor-Leste",
            ["TW"] = "Taiwan",
            ["TZ"] = "Tanzania",
            ["US"] = "United States",
            ["VA"] = "Vatican City",
            ["VE"] = "Venezuela",
            ["VN"] = "Vietnam",
            ["XK"] = "Kosovo"
        };

    private static readonly Lazy<IReadOnlyList<CountryReferenceItemDto>> Countries =
        new(CreateCountries);

    private static readonly Lazy<IReadOnlyDictionary<string, CountryReferenceItemDto>> CountriesByName =
        new(() => Countries.Value.ToDictionary(country => country.Name, StringComparer.OrdinalIgnoreCase));

    public static IReadOnlyList<CountryReferenceItemDto> GetCountries() => Countries.Value;

    public static string DefaultCountryName => "Azerbaijan";

    public static bool IsSupportedCountry(string? countryName)
    {
        return TryGetByName(countryName, out _);
    }

    public static bool TryGetByName(string? countryName, out CountryReferenceItemDto? country)
    {
        country = null;

        if (string.IsNullOrWhiteSpace(countryName))
        {
            return false;
        }

        var normalizedCountryName = countryName.Trim();

        if (CountriesByName.Value.TryGetValue(normalizedCountryName, out var byName))
        {
            country = byName;
            return true;
        }

        country = Countries.Value.FirstOrDefault(item =>
            item.Iso2.Equals(normalizedCountryName, StringComparison.OrdinalIgnoreCase));

        return country is not null;
    }

    public static bool IsPhoneNumberValidForCountry(string? countryName, string? phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
        {
            return true;
        }

        if (!TryGetByName(countryName, out var country))
        {
            return false;
        }

        var digits = DigitsOnly(phoneNumber);
        var dialCodeDigits = DigitsOnly(country!.DialCode);

        return digits.Length is >= 7 and <= 15 &&
               digits.StartsWith(dialCodeDigits, StringComparison.Ordinal) &&
               digits.Length > dialCodeDigits.Length;
    }

    public static string? NormalizePhoneNumber(string? countryName, string? phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
        {
            return null;
        }

        var digits = DigitsOnly(phoneNumber);

        if (digits.Length == 0)
        {
            return null;
        }

        if (!TryGetByName(countryName, out var country))
        {
            return $"+{digits}";
        }

        var dialCodeDigits = DigitsOnly(country!.DialCode);
        var localDigits = digits.StartsWith(dialCodeDigits, StringComparison.Ordinal)
            ? digits[dialCodeDigits.Length..]
            : digits.TrimStart('0');

        if (string.IsNullOrWhiteSpace(localDigits))
        {
            localDigits = digits.StartsWith(dialCodeDigits, StringComparison.Ordinal)
                ? digits[dialCodeDigits.Length..]
                : digits;
        }

        return $"+{dialCodeDigits}{localDigits}";
    }

    private static IReadOnlyList<CountryReferenceItemDto> CreateCountries()
    {
        return CountryDialCodes
            .Select(item => new CountryReferenceItemDto
            {
                Iso2 = item.Iso2,
                Name = ResolveCountryName(item.Iso2),
                DialCode = item.DialCode
            })
            .OrderBy(item => item.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static string ResolveCountryName(string iso2)
    {
        if (NameOverrides.TryGetValue(iso2, out var overriddenName))
        {
            return overriddenName;
        }

        try
        {
            return new RegionInfo(iso2).EnglishName;
        }
        catch
        {
            return iso2;
        }
    }

    private static string DigitsOnly(string value)
    {
        return new string(value.Where(char.IsDigit).ToArray());
    }
}
