namespace FreelanceAze_Backend.Domain.Entities;

public class AuditLog
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string? UserId { get; set; }
    public string ActorType { get; set; } = "Anonim";
    public string? ActorName { get; set; }
    public string? ActorEmail { get; set; }
    public string? ActorRoles { get; set; }
    public string Category { get; set; } = null!;
    public string ActionName { get; set; } = null!;
    public string MessageAz { get; set; } = null!;
    public string? DetailsJson { get; set; }
    public string? HttpMethod { get; set; }
    public string? Path { get; set; }
    public string? QueryString { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public string? TraceId { get; set; }
    public string? Source { get; set; }
    public int StatusCode { get; set; }
    public bool IsSuccessful { get; set; }
    public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
}
