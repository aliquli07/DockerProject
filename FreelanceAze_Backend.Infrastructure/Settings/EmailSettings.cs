using System.ComponentModel.DataAnnotations;

namespace FreelanceAze_Backend.Infrastructure.Settings;

public class EmailSettings
{
    [Required]
    public string Host { get; set; } = null!;

    [Range(1, 65535)]
    public int Port { get; set; }

    [Required]
    public string UserName { get; set; } = null!;

    [Required]
    public string Password { get; set; } = null!;

    [Required]
    [EmailAddress]
    public string FromEmail { get; set; } = null!;

    [Required]
    public string FromName { get; set; } = null!;

    public bool EnableSsl { get; set; } = true;
}
