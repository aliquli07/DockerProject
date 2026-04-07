namespace FreelanceAze_Backend.Application.DTOs.Workspace;

public class WorkspaceOrderDocumentDto
{
    public Guid ProposalId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string TemplateVersion { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string DownloadUrl { get; set; } = string.Empty;
    public string? GeneratedAt { get; set; }
    public string TermsVersion { get; set; } = string.Empty;
}

public class WorkspaceOrderDocumentDownloadDto
{
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = "application/pdf";
    public byte[] Data { get; set; } = Array.Empty<byte>();
}

public class WorkspaceOrderDocumentPayloadDto
{
    public string TemplateVersion { get; set; } = "order-v1";
    public string OrderNumber { get; set; } = string.Empty;
    public string OrderId { get; set; } = string.Empty;
    public string CreatedAt { get; set; } = string.Empty;
    public string Currency { get; set; } = "USD";
    public decimal Amount { get; set; }
    public string ServiceTitle { get; set; } = string.Empty;
    public string ScopeSummary { get; set; } = string.Empty;
    public string TermsVersion { get; set; } = string.Empty;
    public string TermsAcceptedAt { get; set; } = string.Empty;
    public WorkspaceOrderPartyDto Client { get; set; } = new();
    public WorkspaceOrderPartyDto Freelancer { get; set; } = new();
    public List<string> Highlights { get; set; } = new();
}

public class WorkspaceOrderDocumentWorkItemDto
{
    public Guid ProposalId { get; set; }
    public string InitiatedByUserId { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public WorkspaceOrderDocumentPayloadDto Payload { get; set; } = new();
}

public class WorkspaceOrderDocumentCompletionRequestDto
{
    public string InitiatedByUserId { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = "application/pdf";
    public string? PdfBase64 { get; set; }
    public string? ErrorMessage { get; set; }
}

public class WorkspaceOrderPartyDto
{
    public string UserId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}
