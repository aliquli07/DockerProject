using System.ComponentModel.DataAnnotations;

namespace FreelanceAze_Backend.Infrastructure.Settings;

public class JwtSettings
{
    [Required]
    public string Issuer { get; set; } = null!;

    [Required]
    public string Audience { get; set; } = null!;

    [Required]
    [MinLength(32)]
    public string SecretKey { get; set; } = null!;

    [Range(1, 1440)]
    public int AccessTokenExpirationMinutes { get; set; }

    [Range(1, 365)]
    public int RefreshTokenExpirationDays { get; set; }

    [Range(1, 365)]
    public int RefreshTokenExpirationDaysRememberMe { get; set; }
}
