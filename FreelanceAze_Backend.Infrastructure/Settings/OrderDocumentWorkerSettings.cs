using System.ComponentModel.DataAnnotations;

namespace FreelanceAze_Backend.Infrastructure.Settings;

public class OrderDocumentWorkerSettings
{
    public const string HeaderName = "X-Internal-Service-Token";

    public string ApiBaseUrl { get; set; } = "http://host.docker.internal:5270";

    [Required]
    [MinLength(12)]
    public string InternalToken { get; set; } = "local-pdf-worker-token";

    [Range(5, 300)]
    public int HttpTimeoutSeconds { get; set; } = 60;
}
