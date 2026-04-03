using System.Globalization;
using FreelanceAze_Backend.Application.Common.Workspace;
using FreelanceAze_Backend.Application.DTOs.Marketplace;
using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Domain.Enums;

namespace FreelanceAze_Backend.Application.Services.Marketplace;

public sealed class MarketplaceTaskDetailService
{
    private readonly IMarketplaceCatalogRepository _marketplaceCatalogRepository;
    private readonly IWorkspacePortalRepository _workspacePortalRepository;

    public MarketplaceTaskDetailService(
        IMarketplaceCatalogRepository marketplaceCatalogRepository,
        IWorkspacePortalRepository workspacePortalRepository)
    {
        _marketplaceCatalogRepository = marketplaceCatalogRepository;
        _workspacePortalRepository = workspacePortalRepository;
    }

    public async Task<TaskDetailDto> GetTaskDetailBySlugAsync(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
            throw new KeyNotFoundException("Task detail was not found.");

        var normalizedSlug = slug.Trim();
        var jobPost = await TryGetVisibleJobPostBySlugAsync(normalizedSlug);

        if (jobPost is not null)
        {
            var detailReviews = await GetTaskDetailReviewsAsync(jobPost.UserId, jobPost.Title);
            return MapJobTaskDetail(jobPost, detailReviews);
        }

        var profiles = await _marketplaceCatalogRepository.GetTalentProfilesAsync();
        var profile = profiles.FirstOrDefault(item => string.Equals(MarketplaceContentSupport.BuildProfileSlug(item), normalizedSlug, StringComparison.OrdinalIgnoreCase));

        if (profile is null)
            throw new KeyNotFoundException("Task detail was not found.");

        var profileReviews = await GetTaskDetailReviewsAsync(profile.UserId);
        return MapProfileTaskDetail(profile, profileReviews);
    }

    private async Task<List<WorkspaceReview>> GetTaskDetailReviewsAsync(string ownerUserId, string? projectTitle = null)
    {
        var reviews = await _workspacePortalRepository.GetWorkspaceReviewsByUserIdAsync(ownerUserId);

        var orderedReviews = reviews
            .OrderByDescending(review => review.Status.Equals("featured", StringComparison.OrdinalIgnoreCase))
            .ThenByDescending(review => review.CreatedAt)
            .ToList();

        if (string.IsNullOrWhiteSpace(projectTitle))
        {
            return orderedReviews;
        }

        var matchingReviews = orderedReviews
            .Where(review => review.Project.Equals(projectTitle.Trim(), StringComparison.OrdinalIgnoreCase))
            .ToList();

        return matchingReviews.Count > 0 ? matchingReviews : orderedReviews;
    }

    private async Task<JobPost?> TryGetVisibleJobPostBySlugAsync(string slug)
    {
        if (!MarketplaceContentSupport.TryExtractGuidFromSlug(slug, out var jobPostId))
        {
            return null;
        }

        var jobPost = await _marketplaceCatalogRepository.GetVisibleJobPostByIdAsync(jobPostId);
        if (jobPost is null)
        {
            return null;
        }

        return string.Equals(MarketplaceContentSupport.BuildJobSlug(jobPost), slug, StringComparison.OrdinalIgnoreCase)
            ? jobPost
            : null;
    }

    private static TaskDetailDto MapProfileTaskDetail(TalentProfile profile, List<WorkspaceReview> reviews)
    {
        var card = MarketplaceContentSupport.MapFeaturedMember(profile, false);
        var rate = card.HourlyRate == 0 ? 35 : card.HourlyRate;
        var mainImage = !string.IsNullOrWhiteSpace(card.Avatar)
            ? card.Avatar
            : MarketplaceContentSupport.CreatePlaceholderImage($"{card.Name} profile", "#ff6b00", "#101828");
        var ownerTasks = MarketplaceContentSupport.BuildOwnerTasksForProfile(profile, card, mainImage, rate);
        var reviewCount = reviews.Count;
        var averageRating = reviewCount > 0
            ? Math.Round((decimal)reviews.Average(review => review.Rating), 1)
            : Math.Max(4.2m, card.Rating);
        var reviewThread = MarketplaceContentSupport.MapTaskReviewThread(reviews);

        return new TaskDetailDto
        {
            Id = profile.Id,
            OwnerUserId = profile.UserId,
            Slug = MarketplaceContentSupport.BuildProfileSlug(profile),
            DetailType = "member-service",
            Title = $"{card.Title} support for your next project",
            Category = profile.MainSkill,
            Rating = averageRating,
            Reviews = reviewCount,
            Sales = Math.Max(5, profile.User.JobPosts.Count),
            Views = Math.Max(48, profile.User.JobPosts.Count * 12),
            Summary = string.IsNullOrWhiteSpace(profile.Bio)
                ? $"{card.Name} verified member olaraq {profile.MainSkill} istiqamÉ™tindÉ™ Ã§evik vÉ™ tÉ™miz delivery tÉ™qdim edir."
                : profile.Bio!,
            Packages =
            [
                new TaskPackageDto
                {
                    Key = "starter",
                    Name = "Starter",
                    Price = Math.Round(rate * 2, 0),
                    Description = "QÄ±sa scope vÉ™ sÃ¼rÉ™tli kickoff Ã¼Ã§Ã¼n giriÅŸ paketi.",
                    Delivery = "3 days",
                    Revisions = "1 revision"
                },
                new TaskPackageDto
                {
                    Key = "growth",
                    Name = "Growth",
                    Price = Math.Round(rate * 5, 0),
                    Description = "Æsas delivery mÉ™rhÉ™lÉ™lÉ™ri vÉ™ daha detallÄ± É™mÉ™kdaÅŸlÄ±q axÄ±nÄ±.",
                    Delivery = "7 days",
                    Revisions = "3 revisions"
                },
                new TaskPackageDto
                {
                    Key = "scale",
                    Name = "Scale",
                    Price = Math.Round(rate * 9, 0),
                    Description = "Daha geniÅŸ scope vÉ™ Ã§ox addÄ±mlÄ± koordinasiya Ã¼Ã§Ã¼n premium paket.",
                    Delivery = "14 days",
                    Revisions = "Unlimited revisions"
                }
            ],
            Gallery =
            [
                mainImage,
                MarketplaceContentSupport.CreatePlaceholderImage($"{profile.MainSkill} preview", "#0f766e", "#f8fafc"),
                MarketplaceContentSupport.CreatePlaceholderImage($"{card.Name} workflow", "#1d4ed8", "#f8fafc")
            ],
            Highlights =
            [
                "Verified member workflow",
                "Clear communication checkpoints",
                "Structured delivery milestones",
                "Reusable collaboration templates"
            ],
            Overview =
            [
                $"{card.Name} Ã¼Ã§Ã¼n É™sas fokus daha tÉ™miz briefing, Ã§evik icra vÉ™ stabil kommunikasiya ritmidir.",
                "Bu xidmÉ™t scope-un formalaÅŸdÄ±rÄ±lmasÄ±, prioritetlÉ™rin yÄ±ÄŸÄ±lmasÄ± vÉ™ delivery gÃ¶zlÉ™ntilÉ™rinin aydÄ±nlaÅŸdÄ±rÄ±lmasÄ± Ã¼Ã§Ã¼n uyÄŸundur.",
                "Ä°ÅŸ axÄ±nÄ± sadÉ™ saxlanÄ±lÄ±r: kickoff, ara yoxlama vÉ™ final tÉ™hvil addÄ±mlarÄ± Ã¶ncÉ™dÉ™n planlaÅŸdÄ±rÄ±lÄ±r."
            ],
            Faqs =
            [
                new TaskFaqDto
                {
                    Question = "How does the collaboration start?",
                    Answer = "Scope vÉ™ É™sas gÃ¶zlÉ™ntilÉ™r tÉ™sdiqlÉ™ndikdÉ™n sonra mesajlaÅŸma vÉ™ delivery planÄ± ilÉ™ baÅŸlanÄ±r."
                },
                new TaskFaqDto
                {
                    Question = "Can the package be adjusted?",
                    Answer = "BÉ™li, paketlÉ™r kickoff mÉ™rhÉ™lÉ™sindÉ™ layihÉ™nin Ã¶lÃ§Ã¼sÃ¼nÉ™ uyÄŸun yÄ±ÄŸcam ÅŸÉ™kildÉ™ yenilÉ™nÉ™ bilÉ™r."
                },
                new TaskFaqDto
                {
                    Question = "What makes this flow different?",
                    Answer = "Verified profil, birlÉ™ÅŸmiÅŸ messages vÉ™ sadÉ™ order gÃ¶rÃ¼nÃ¼ÅŸÃ¼ É™mÉ™kdaÅŸlÄ±ÄŸÄ± daha ÅŸÉ™ffaf edir."
                }
            ],
            Tags =
            [
                profile.MainSkill,
                "Verified member",
                "Delivery",
                "Collaboration"
            ],
            Included =
            [
                "Kickoff alignment",
                "Milestone updates",
                "Final handoff notes",
                "Structured communication"
            ],
            OwnerTasks = ownerTasks,
            Avatar = mainImage,
            Review = MarketplaceContentSupport.BuildTaskReviewSnippet(
                reviews,
                "Platform member",
                averageRating == 0 ? 4.7m : averageRating,
                "Clear communication, predictable workflow and strong ownership throughout the delivery.",
                "recently"),
            ReviewThread = reviewThread,
            Name = card.Name,
            Role = card.Title,
            HourlyRate = rate.ToString("0", CultureInfo.InvariantCulture),
            Location = card.Location,
            Contact = new TaskContactDto
            {
                Email = profile.User.Email ?? "member@freelanceaze.az",
                Phone = profile.User.PhoneNumber ?? "+994 00 000 00 00"
            },
            Delivery = card.Duration,
            Tools = card.Tools,
            SellerStats = new TaskSellerStatsDto
            {
                Sales = Math.Max(5, profile.User.JobPosts.Count),
                RatingPercent = Math.Max(92, (int)Math.Round(Math.Min(5m, Math.Max(4.5m, averageRating == 0 ? 4.8m : averageRating)) / 5m * 100m)),
                DeliveryDays = card.Duration
            },
            TermsVersion = OrderTermsCatalog.CurrentVersion,
            TermsSummary = OrderTermsCatalog.Summary,
            ReviewSectionEyebrow = "Client reviews",
            ReviewSectionTitle = reviewCount > 0
                ? "Reviews from completed collaborations"
                : "No client reviews yet",
            ReviewCardTitle = "Latest review"
        };
    }

    private static TaskDetailDto MapJobTaskDetail(JobPost jobPost, List<WorkspaceReview> reviews)
    {
        var owner = jobPost.User;
        var ownerName = MarketplaceContentSupport.GetDisplayName(owner);
        var ownerTitle = MarketplaceContentSupport.FirstNonEmpty(owner.TalentProfile?.Title, "Project owner");
        var ownerRating = owner.TalentProfile is { Rating: > 0 } talentProfile ? talentProfile.Rating : 4.6m;
        var ownerAvatar = MarketplaceContentSupport.FirstNonEmpty(owner.AvatarUrl, owner.TalentProfile?.ImageUrl, MarketplaceContentSupport.CreatePlaceholderImage(ownerName, "#ff6b00", "#ffffff"));
        var ownerTasks = MarketplaceContentSupport.BuildOwnerTasksForJob(jobPost, ownerAvatar);
        var ownerActiveBriefs = Math.Max(1, ownerTasks.Count);
        var ownerTotalBriefs = ownerActiveBriefs;
        var gallery = MarketplaceContentSupport.BuildJobGallery(
            jobPost,
            MarketplaceContentSupport.FirstNonEmpty(jobPost.CoverImageUrl, ownerAvatar, MarketplaceContentSupport.CreatePlaceholderImage(jobPost.Title, "#0f172a", "#f8fafc")));
        var delivery = string.IsNullOrWhiteSpace(jobPost.ProjectLength) ? "Flexible timeline" : jobPost.ProjectLength!;
        var reviewCount = reviews.Count;
        var averageRating = reviewCount > 0
            ? Math.Round((decimal)reviews.Average(review => review.Rating), 1)
            : Math.Max(4.2m, ownerRating);
        var reviewThread = MarketplaceContentSupport.MapTaskReviewThread(reviews);

        return new TaskDetailDto
        {
            Id = jobPost.Id,
            OwnerUserId = jobPost.UserId,
            Slug = MarketplaceContentSupport.BuildJobSlug(jobPost),
            DetailType = "job-brief",
            Title = jobPost.Title,
            Category = jobPost.Category?.Name ?? "General",
            Rating = averageRating,
            Reviews = reviewCount,
            Sales = Math.Max(1, ownerActiveBriefs),
            Views = Math.Max(24, ownerTotalBriefs * 11),
            Summary = string.IsNullOrWhiteSpace(jobPost.Description)
                ? "This member shared a live brief and is ready to discuss scope, budget and delivery expectations."
                : jobPost.Description.Trim(),
            Packages =
            [
                new TaskPackageDto
                {
                    Key = "job-brief",
                    Name = jobPost.BudgetType == BudgetType.Hourly ? "Hourly budget" : "Project budget",
                    Price = Math.Round(jobPost.Budget, 0),
                    Description = "Hire this task directly, lock the budget and start the delivery flow with one clean order.",
                    Delivery = delivery,
                    Revisions = "Scope can be refined in chat"
                }
            ],
            Gallery = gallery,
            Highlights = MarketplaceContentSupport.BuildJobHighlights(jobPost),
            Overview = MarketplaceContentSupport.BuildJobOverview(jobPost),
            Faqs = MarketplaceContentSupport.BuildJobFaqs(jobPost),
            Tags = MarketplaceContentSupport.BuildJobTags(jobPost),
            Included =
            [
                "Direct access to the job owner",
                "Budget and scope alignment",
                "Timeline clarification",
                "Order-ready brief"
            ],
            OwnerTasks = ownerTasks,
            Avatar = ownerAvatar,
            Review = MarketplaceContentSupport.BuildTaskReviewSnippet(
                reviews,
                ownerName,
                averageRating == 0 ? Math.Max(4.3m, ownerRating) : averageRating,
                MarketplaceContentSupport.BuildJobSummary(jobPost.Description),
                MarketplaceContentSupport.FormatPostedAt(jobPost.UpdatedAt ?? jobPost.CreatedAt)),
            ReviewThread = reviewThread,
            Name = ownerName,
            Role = ownerTitle,
            HourlyRate = $"{MarketplaceContentSupport.FormatMoney(jobPost.Budget)} {jobPost.BudgetType switch
            {
                BudgetType.Hourly => "hourly",
                _ => "fixed"
            }}",
            Location = string.IsNullOrWhiteSpace(owner.Country) ? "Remote" : owner.Country!,
            Contact = new TaskContactDto
            {
                Email = "Shared after chat starts",
                Phone = "Protected"
            },
            Delivery = delivery,
            Tools = MarketplaceContentSupport.BuildJobTools(jobPost),
            SellerStats = new TaskSellerStatsDto
            {
                Sales = Math.Max(1, ownerActiveBriefs),
                RatingPercent = Math.Max(88, (int)Math.Round(Math.Min(5m, Math.Max(4.2m, averageRating)) / 5m * 100m)),
                DeliveryDays = delivery
            },
            PrimaryActionLabel = "Hire me for this task",
            SecondaryActionLabel = "Browse more jobs",
            ShowComparePackages = false,
            TermsVersion = OrderTermsCatalog.CurrentVersion,
            TermsSummary = OrderTermsCatalog.Summary,
            ReviewSectionEyebrow = "Task reviews",
            ReviewSectionTitle = reviewCount > 0
                ? "Reviews shared after similar task deliveries"
                : "No task reviews yet",
            ReviewCardTitle = "Latest review",
            OwnerCtaLabel = "Browse more jobs"
        };
    }
}
