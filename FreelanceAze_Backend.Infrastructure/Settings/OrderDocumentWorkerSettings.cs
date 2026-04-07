namespace FreelanceAze_Backend.Infrastructure.Settings;

public class OrderDocumentWorkerSettings
{
    public const string HeaderName = "X-Internal-Service-Token";

    public string ApiBaseUrl { get; set; } = "http://host.docker.internal:5270";
    public string InternalToken { get; set; } = "local-pdf-worker-token";
    public int HttpTimeoutSeconds { get; set; } = 60;
}
