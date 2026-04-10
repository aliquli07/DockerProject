using System.ComponentModel.DataAnnotations;

namespace FreelanceAze_Backend.Infrastructure.Settings;

public class AppUrlSettings
{
    [Required]
    public string FrontendBaseUrl { get; set; } = null!;
}
