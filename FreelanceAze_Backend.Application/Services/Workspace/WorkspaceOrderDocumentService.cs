using System.Text.Json;
using FreelanceAze_Backend.Application.DTOs.Workspace;
using FreelanceAze_Backend.Application.Interfaces.Infrastructure;
using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Application.Interfaces.Services.Workspace;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Domain.Enums;

namespace FreelanceAze_Backend.Application.Services.Workspace;

public class WorkspaceOrderDocumentService : IWorkspaceOrderDocumentService, IWorkspaceOrderDocumentProcessingService, IWorkspaceOrderDocumentWorkerService
{
    private const string TemplateVersion = "order-v1";

    private readonly IAppMediaRepository _appMediaRepository;
    private readonly IOrderDocumentGenerationQueue _orderDocumentGenerationQueue;
    private readonly IOrderPdfGenerator _orderPdfGenerator;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IWorkspaceOrderRepository _workspaceOrderRepository;

    public WorkspaceOrderDocumentService(
        IWorkspaceOrderRepository workspaceOrderRepository,
        IAppMediaRepository appMediaRepository,
        IOrderPdfGenerator orderPdfGenerator,
        IUnitOfWork unitOfWork,
        IOrderDocumentGenerationQueue orderDocumentGenerationQueue)
    {
        _workspaceOrderRepository = workspaceOrderRepository;
        _appMediaRepository = appMediaRepository;
        _orderPdfGenerator = orderPdfGenerator;
        _unitOfWork = unitOfWork;
        _orderDocumentGenerationQueue = orderDocumentGenerationQueue;
    }

    public async Task<WorkspaceOrderDocumentDto> GenerateOrderDocumentAsync(
        Guid proposalId,
        string initiatedByUserId,
        CancellationToken cancellationToken = default)
    {
        var proposal = await _workspaceOrderRepository.GetProposalByIdAsync(proposalId)
            ?? throw new KeyNotFoundException("Order was not found.");

        var document = await _workspaceOrderRepository.GetProposalDocumentByProposalIdAsync(proposal.Id);
        await UpsertDocumentStateAsync(proposal, initiatedByUserId, document, "queued", generatedAt: null, errorMessage: null, cancellationToken);

        try
        {
            await _orderDocumentGenerationQueue.EnqueueAsync(proposal.Id, initiatedByUserId, cancellationToken);
        }
        catch (Exception ex)
        {
            document = await UpsertDocumentStateAsync(proposal, initiatedByUserId, document, "failed", generatedAt: null, ex.Message, cancellationToken);
            return MapDocument(document, proposal);
        }

        document = await _workspaceOrderRepository.GetProposalDocumentByProposalIdAsync(proposal.Id) ?? document!;
        return MapDocument(document, proposal);
    }

    public async Task<WorkspaceOrderDocumentDto> ProcessOrderDocumentAsync(
        Guid proposalId,
        string initiatedByUserId,
        CancellationToken cancellationToken = default)
    {
        var workItem = await PrepareWorkItemAsync(proposalId, initiatedByUserId, cancellationToken);

        if (string.Equals(workItem.Status, "ready", StringComparison.OrdinalIgnoreCase))
        {
            var proposal = await _workspaceOrderRepository.GetProposalByIdAsync(proposalId)
                ?? throw new KeyNotFoundException("Order was not found.");
            var document = await _workspaceOrderRepository.GetProposalDocumentByProposalIdAsync(proposalId)
                ?? throw new KeyNotFoundException("Order document was not found.");
            return MapDocument(document, proposal);
        }

        try
        {
            var pdfBytes = await _orderPdfGenerator.GenerateAsync(workItem.Payload, cancellationToken);
            return await CompleteWorkItemAsync(proposalId, new WorkspaceOrderDocumentCompletionRequestDto
            {
                InitiatedByUserId = initiatedByUserId,
                Status = "ready",
                FileName = workItem.FileName,
                ContentType = "application/pdf",
                PdfBase64 = Convert.ToBase64String(pdfBytes)
            }, cancellationToken);
        }
        catch (Exception ex)
        {
            return await CompleteWorkItemAsync(proposalId, new WorkspaceOrderDocumentCompletionRequestDto
            {
                InitiatedByUserId = initiatedByUserId,
                Status = "failed",
                FileName = workItem.FileName,
                ErrorMessage = ex.Message
            }, cancellationToken);
        }
    }

    public async Task<WorkspaceOrderDocumentWorkItemDto> PrepareWorkItemAsync(
        Guid proposalId,
        string initiatedByUserId,
        CancellationToken cancellationToken = default)
    {
        var proposal = await _workspaceOrderRepository.GetProposalByIdAsync(proposalId)
            ?? throw new KeyNotFoundException("Order was not found.");

        var document = await _workspaceOrderRepository.GetProposalDocumentByProposalIdAsync(proposal.Id);
        var payload = BuildPayload(proposal);
        var fileName = BuildFileName(proposal.OrderNumber);

        if (document?.AppMedia is not null && string.Equals(document.Status, "ready", StringComparison.OrdinalIgnoreCase))
        {
            return new WorkspaceOrderDocumentWorkItemDto
            {
                ProposalId = proposal.Id,
                InitiatedByUserId = initiatedByUserId,
                Status = "ready",
                FileName = fileName,
                Payload = payload
            };
        }

        await UpsertDocumentStateAsync(proposal, initiatedByUserId, document, "processing", generatedAt: null, errorMessage: null, cancellationToken);

        return new WorkspaceOrderDocumentWorkItemDto
        {
            ProposalId = proposal.Id,
            InitiatedByUserId = initiatedByUserId,
            Status = "processing",
            FileName = fileName,
            Payload = payload
        };
    }

    public async Task<WorkspaceOrderDocumentDto> CompleteWorkItemAsync(
        Guid proposalId,
        WorkspaceOrderDocumentCompletionRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var proposal = await _workspaceOrderRepository.GetProposalByIdAsync(proposalId)
            ?? throw new KeyNotFoundException("Order was not found.");

        var document = await _workspaceOrderRepository.GetProposalDocumentByProposalIdAsync(proposal.Id)
            ?? await UpsertDocumentStateAsync(proposal, request.InitiatedByUserId, null, "processing", generatedAt: null, errorMessage: null, cancellationToken);

        if (string.Equals(request.Status, "failed", StringComparison.OrdinalIgnoreCase))
        {
            document.Status = "failed";
            document.ErrorMessage = string.IsNullOrWhiteSpace(request.ErrorMessage) ? "PDF generation failed." : request.ErrorMessage;
            document.GeneratedAt = null;
            _workspaceOrderRepository.UpdateProposalDocument(document);
            await _unitOfWork.CommitAsync();
            return MapDocument(document, proposal);
        }

        if (string.IsNullOrWhiteSpace(request.PdfBase64))
        {
            throw new InvalidOperationException("Order PDF payload is missing.");
        }

        var pdfBytes = Convert.FromBase64String(request.PdfBase64);
        var fileName = string.IsNullOrWhiteSpace(request.FileName) ? BuildFileName(proposal.OrderNumber) : request.FileName;
        var contentType = string.IsNullOrWhiteSpace(request.ContentType) ? "application/pdf" : request.ContentType;
        var appMedia = document.AppMediaId.HasValue
            ? await _appMediaRepository.GetByIdAsync(document.AppMediaId.Value)
            : null;

        if (appMedia is null)
        {
            appMedia = new AppMedia
            {
                FileName = fileName,
                ContentType = contentType,
                Data = pdfBytes,
                Size = pdfBytes.LongLength,
                MediaType = MediaType.Document
            };

            await _appMediaRepository.AddAsync(appMedia);
        }
        else
        {
            appMedia.FileName = fileName;
            appMedia.ContentType = contentType;
            appMedia.Data = pdfBytes;
            appMedia.Size = pdfBytes.LongLength;
            appMedia.MediaType = MediaType.Document;
            _appMediaRepository.Update(appMedia);
        }

        document.AppMediaId = appMedia.Id;
        document.AppMedia = appMedia;
        document.Status = "ready";
        document.GeneratedAt = DateTime.UtcNow;
        document.ErrorMessage = null;

        _workspaceOrderRepository.UpdateProposalDocument(document);
        await _unitOfWork.CommitAsync();

        return MapDocument(document, proposal);
    }

    public async Task<WorkspaceOrderDocumentDownloadDto> DownloadOrderDocumentAsync(
        string userId,
        Guid proposalId,
        CancellationToken cancellationToken = default)
    {
        var proposal = await _workspaceOrderRepository.GetProposalByIdForUserAsync(proposalId, userId)
            ?? throw new KeyNotFoundException("Order document was not found.");

        var document = proposal.Documents
            .Where(item => !item.IsDeleted)
            .OrderByDescending(item => item.GeneratedAt ?? item.CreatedAt)
            .FirstOrDefault();

        if (document?.AppMedia is null || !string.Equals(document.Status, "ready", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Order PDF is not ready yet.");
        }

        await Task.CompletedTask;

        return new WorkspaceOrderDocumentDownloadDto
        {
            FileName = string.IsNullOrWhiteSpace(document.FileName)
                ? BuildFileName(proposal.OrderNumber)
                : document.FileName,
            ContentType = document.AppMedia.ContentType,
            Data = document.AppMedia.Data
        };
    }

    private static WorkspaceOrderDocumentPayloadDto BuildPayload(WorkspaceProposal proposal)
    {
        var client = proposal.User;
        var freelancer = proposal.TalentProfile?.User ?? proposal.JobPost?.User;
        var highlights = new List<string>
        {
            "Direct workspace conversation access",
            "Budget reserved from wallet balance",
            "Order scope and timeline recorded",
            $"Terms version {proposal.TermsVersion}"
        };

        if (proposal.JobPost is not null)
        {
            highlights.Insert(0, proposal.JobPost.BudgetType == BudgetType.Hourly ? "Hourly job brief" : "Fixed-price job brief");
        }
        else if (proposal.TalentProfile is not null)
        {
            highlights.Insert(0, "Talent profile service package");
        }

        return new WorkspaceOrderDocumentPayloadDto
        {
            TemplateVersion = TemplateVersion,
            OrderNumber = proposal.OrderNumber,
            OrderId = proposal.Id.ToString(),
            CreatedAt = FormatDate(proposal.CreatedAt),
            Currency = string.IsNullOrWhiteSpace(proposal.Currency) ? "USD" : proposal.Currency,
            Amount = proposal.Amount,
            ServiceTitle = proposal.Title,
            ScopeSummary = BuildScopeSummary(proposal),
            TermsVersion = proposal.TermsVersion,
            TermsAcceptedAt = proposal.TermsAcceptedAt.HasValue ? FormatDate(proposal.TermsAcceptedAt.Value) : "Pending",
            Client = MapParty(client, "Client"),
            Freelancer = MapParty(freelancer, proposal.JobPost is not null ? "Job owner" : "Freelancer"),
            Highlights = highlights
        };
    }

    private static WorkspaceOrderPartyDto MapParty(AppUser? user, string role)
    {
        if (user is null)
        {
            return new WorkspaceOrderPartyDto
            {
                Role = role,
                Name = "Unavailable",
                Email = "Not available",
                Country = "Remote"
            };
        }

        var fullName = $"{user.Name} {user.Surname}".Trim();

        return new WorkspaceOrderPartyDto
        {
            UserId = user.Id,
            Role = role,
            Name = string.IsNullOrWhiteSpace(fullName) ? user.UserName ?? user.Email ?? "Member" : fullName,
            Email = user.Email ?? "Not shared",
            Country = string.IsNullOrWhiteSpace(user.Country) ? "Remote" : user.Country!
        };
    }

    private static string BuildScopeSummary(WorkspaceProposal proposal)
    {
        if (proposal.JobPost is not null)
        {
            var summary = string.IsNullOrWhiteSpace(proposal.JobPost.Description)
                ? "Job scope will be finalized inside the workspace conversation."
                : proposal.JobPost.Description.Trim();

            return summary.Length > 600 ? summary[..600] + "..." : summary;
        }

        if (proposal.TalentProfile is not null)
        {
            var bio = string.IsNullOrWhiteSpace(proposal.TalentProfile.Bio)
                ? "Freelancer service package aligned through the marketplace workflow."
                : proposal.TalentProfile.Bio.Trim();

            return bio.Length > 600 ? bio[..600] + "..." : bio;
        }

        return "Marketplace order summary.";
    }

    private static WorkspaceOrderDocumentDto MapDocument(WorkspaceProposalDocument document, WorkspaceProposal proposal)
    {
        return new WorkspaceOrderDocumentDto
        {
            ProposalId = proposal.Id,
            OrderNumber = proposal.OrderNumber,
            Status = document.Status,
            TemplateVersion = document.TemplateVersion,
            FileName = document.FileName,
            DownloadUrl = $"/api/workspace/orders/{proposal.Id}/document",
            GeneratedAt = document.GeneratedAt.HasValue ? FormatDate(document.GeneratedAt.Value) : null,
            TermsVersion = proposal.TermsVersion
        };
    }

    private static string BuildFileName(string orderNumber)
    {
        var safeOrderNumber = string.IsNullOrWhiteSpace(orderNumber) ? "order" : orderNumber.ToLowerInvariant();
        return $"{safeOrderNumber}.pdf";
    }

    private static string FormatDate(DateTime value)
    {
        return value.ToString("yyyy-MM-dd HH:mm");
    }

    private async Task<WorkspaceProposalDocument> UpsertDocumentStateAsync(
        WorkspaceProposal proposal,
        string initiatedByUserId,
        WorkspaceProposalDocument? existingDocument,
        string status,
        DateTime? generatedAt,
        string? errorMessage,
        CancellationToken cancellationToken)
    {
        var payload = BuildPayload(proposal);
        var payloadJson = JsonSerializer.Serialize(payload, new JsonSerializerOptions { WriteIndented = true });
        var fileName = BuildFileName(proposal.OrderNumber);
        var document = existingDocument;
        var isNewDocument = document is null;

        document ??= new WorkspaceProposalDocument
        {
            WorkspaceProposalId = proposal.Id,
            FileName = fileName,
            TemplateVersion = TemplateVersion,
            GeneratedByUserId = initiatedByUserId
        };

        document.Status = status;
        document.FileName = fileName;
        document.TemplateVersion = TemplateVersion;
        document.PayloadJson = payloadJson;
        document.GeneratedByUserId = initiatedByUserId;
        document.ErrorMessage = errorMessage;
        document.GeneratedAt = generatedAt;

        if (document.Id == Guid.Empty)
        {
            document.Id = Guid.NewGuid();
        }

        if (document.CreatedAt == default)
        {
            document.CreatedAt = DateTime.UtcNow;
        }

        if (isNewDocument)
        {
            await _workspaceOrderRepository.AddProposalDocumentAsync(document);
        }
        else
        {
            _workspaceOrderRepository.UpdateProposalDocument(document);
        }

        await _unitOfWork.CommitAsync();

        return document;
    }
}
