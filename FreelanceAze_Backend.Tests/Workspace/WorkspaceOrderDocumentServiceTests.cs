using FreelanceAze_Backend.Application.Common.Workspace;
using FreelanceAze_Backend.Application.Services.Workspace;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Tests.Support;

namespace FreelanceAze_Backend.Tests.Workspace;

public class WorkspaceOrderDocumentServiceTests
{
    [Fact]
    public async Task GenerateOrderDocumentAsync_ShouldQueueDocumentWork_AndPersistQueuedState()
    {
        var proposal = CreateProposal();
        var orderRepository = new InMemoryWorkspaceOrderRepository
        {
            ProposalById = proposal
        };
        var queue = new StubOrderDocumentQueue();
        var unitOfWork = new RecordingUnitOfWork();
        var service = new WorkspaceOrderDocumentService(orderRepository, new InMemoryAppMediaRepository(), new StubOrderPdfGenerator(), unitOfWork, queue);

        var result = await service.GenerateOrderDocumentAsync(proposal.Id, proposal.UserId);

        Assert.Equal("queued", result.Status);
        Assert.Single(queue.Calls);
        Assert.Equal(proposal.Id, queue.Calls[0].ProposalId);
        Assert.Equal(1, orderRepository.AddedDocumentsCount);
        Assert.NotNull(orderRepository.Document);
        Assert.Equal("queued", orderRepository.Document!.Status);
        Assert.False(string.IsNullOrWhiteSpace(orderRepository.Document.PayloadJson));
    }

    [Fact]
    public async Task DownloadOrderDocumentAsync_ShouldThrow_WhenDocumentIsNotReady()
    {
        var proposal = CreateProposal();
        proposal.Documents.Add(new WorkspaceProposalDocument
        {
            WorkspaceProposalId = proposal.Id,
            Status = "processing",
            FileName = "ord-1.pdf"
        });

        var orderRepository = new InMemoryWorkspaceOrderRepository
        {
            ProposalByIdForUser = proposal
        };
        var service = new WorkspaceOrderDocumentService(orderRepository, new InMemoryAppMediaRepository(), new StubOrderPdfGenerator(), new RecordingUnitOfWork(), new StubOrderDocumentQueue());

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.DownloadOrderDocumentAsync(proposal.UserId, proposal.Id));
    }

    [Fact]
    public async Task DownloadOrderDocumentAsync_ShouldReturnPdf_ForAuthorizedUser()
    {
        var media = new AppMedia
        {
            FileName = "ord-20260409.pdf",
            ContentType = "application/pdf",
            Data = [10, 20, 30]
        };
        var proposal = CreateProposal();
        proposal.Documents.Add(new WorkspaceProposalDocument
        {
            WorkspaceProposalId = proposal.Id,
            Status = "ready",
            FileName = media.FileName,
            AppMedia = media,
            AppMediaId = media.Id,
            GeneratedAt = DateTime.UtcNow
        });

        var orderRepository = new InMemoryWorkspaceOrderRepository
        {
            ProposalByIdForUser = proposal
        };
        var service = new WorkspaceOrderDocumentService(orderRepository, new InMemoryAppMediaRepository(), new StubOrderPdfGenerator(), new RecordingUnitOfWork(), new StubOrderDocumentQueue());

        var result = await service.DownloadOrderDocumentAsync(proposal.UserId, proposal.Id);

        Assert.Equal("application/pdf", result.ContentType);
        Assert.Equal(media.FileName, result.FileName);
        Assert.Equal(media.Data, result.Data);
    }

    private static WorkspaceProposal CreateProposal()
    {
        var client = new AppUser
        {
            Id = "client-1",
            UserName = "client",
            Email = "client@example.com",
            Name = "Client",
            Surname = "User",
            Country = "Azerbaijan"
        };
        var freelancerUser = new AppUser
        {
            Id = "freelancer-1",
            UserName = "freelancer",
            Email = "freelancer@example.com",
            Name = "Freelancer",
            Surname = "User",
            Country = "Turkey"
        };
        var profile = new TalentProfile
        {
            UserId = freelancerUser.Id,
            User = freelancerUser,
            Title = "Product Designer",
            MainSkill = "Design",
            Bio = "Structured delivery and clear milestone ownership."
        };

        return new WorkspaceProposal
        {
            UserId = client.Id,
            User = client,
            TalentProfileId = profile.Id,
            TalentProfile = profile,
            ConversationId = Guid.NewGuid(),
            Title = "Design sprint package",
            Amount = 250,
            Currency = "USD",
            Status = "accepted",
            OrderNumber = "ORD-20260409-TEST1234",
            TermsAccepted = true,
            TermsAcceptedAt = DateTime.UtcNow,
            TermsVersion = OrderTermsCatalog.CurrentVersion
        };
    }
}
