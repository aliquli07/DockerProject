namespace FreelanceAze_Backend.Infrastructure.Messaging.RabbitMq.OrderDocuments;

internal sealed class OrderDocumentQueueMessage
{
    public Guid ProposalId { get; set; }
    public string InitiatedByUserId { get; set; } = string.Empty;
    public DateTime RequestedAtUtc { get; set; } = DateTime.UtcNow;
}
