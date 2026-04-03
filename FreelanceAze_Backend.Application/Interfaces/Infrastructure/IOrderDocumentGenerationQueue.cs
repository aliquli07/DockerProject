namespace FreelanceAze_Backend.Application.Interfaces.Infrastructure;

public interface IOrderDocumentGenerationQueue
{
    Task EnqueueAsync(Guid proposalId, string initiatedByUserId, CancellationToken cancellationToken = default);
}
