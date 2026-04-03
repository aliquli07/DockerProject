using FreelanceAze_Backend.Application.DTOs.Workspace;

namespace FreelanceAze_Backend.Application.Interfaces.Infrastructure;

public interface IOrderPdfGenerator
{
    Task<byte[]> GenerateAsync(WorkspaceOrderDocumentPayloadDto payload, CancellationToken cancellationToken = default);
}
