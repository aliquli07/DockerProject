namespace FreelanceAze_Backend.Infrastructure.Services.Messaging;

internal sealed class RabbitMqOrderDocumentMessage
{
    public Guid ProposalId { get; set; }
    public string InitiatedByUserId { get; set; } = string.Empty;
    public DateTime RequestedAtUtc { get; set; } = DateTime.UtcNow;
}
