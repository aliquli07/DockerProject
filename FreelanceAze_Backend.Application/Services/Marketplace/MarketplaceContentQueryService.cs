using FreelanceAze_Backend.Application.Common.Subscription;
using FreelanceAze_Backend.Application.DTOs.Marketplace;
using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Domain.Enums;

namespace FreelanceAze_Backend.Application.Services.Marketplace;

public sealed class MarketplaceContentQueryService
{
    private readonly IMarketplaceCatalogRepository _marketplaceCatalogRepository;
    private readonly ISavedTalentRepository _savedTalentRepository;

    public MarketplaceContentQueryService(
        IMarketplaceCatalogRepository marketplaceCatalogRepository,
        ISavedTalentRepository savedTalentRepository)
    {
        _marketplaceCatalogRepository = marketplaceCatalogRepository;
        _savedTalentRepository = savedTalentRepository;
    }

    public async Task<List<string>> GetPopularCategoriesAsync()
    {
        var categories = await _marketplaceCatalogRepository.GetActiveCategoriesAsync();
        var profiles = await _marketplaceCatalogRepository.GetTalentProfilesAsync();

        var topCategoryNames = categories
            .Select(category => new
            {
                category.Name,
                Score = category.JobPosts.Count(job => job.Visibility == JobVisibility.Visible) +
                        profiles.Count(profile => string.Equals(profile.MainSkill, category.Name, StringComparison.OrdinalIgnoreCase))
            })
            .OrderByDescending(item => item.Score)
            .ThenBy(item => item.Name)
            .Take(6)
            .Select(item => item.Name)
            .ToList();

        if (topCategoryNames.Count == 0)
        {
            return
            [
                "Design",
                "Development",
                "Marketing",
                "Content",
                "Video",
                "Support"
            ];
        }

        return topCategoryNames;
    }

    public async Task<List<CategoryOverviewItemDto>> GetCategoryOverviewAsync()
    {
        var categories = await _marketplaceCatalogRepository.GetActiveCategoriesAsync();
        var profiles = await _marketplaceCatalogRepository.GetTalentProfilesAsync();

        return categories
            .Take(6)
            .Select(category =>
            {
                var relatedProfiles = profiles
                    .Where(profile =>
                        string.Equals(profile.MainSkill, category.Name, StringComparison.OrdinalIgnoreCase) ||
                        profile.Title.Contains(category.Name, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                var averageRate = relatedProfiles.Any()
                    ? relatedProfiles.Average(profile => MarketplaceContentSupport.EstimateHourlyRate(profile, profile.User))
                    : 35m;

                return new CategoryOverviewItemDto
                {
                    Title = category.Name,
                    Description = $"{category.Name} istiqamÉ™tindÉ™ verified member-lÉ™r, delivery vÉ™ É™mÉ™kdaÅŸlÄ±q axÄ±nÄ± bir yerdÉ™dir.",
                    Emoji = MarketplaceContentSupport.ResolveCategoryEmoji(category.Name),
                    ProjectCount = category.JobPosts.Count(job => job.Visibility == JobVisibility.Visible) + relatedProfiles.Count,
                    AverageRate = MarketplaceContentSupport.FormatMoney(averageRate) + "/hr",
                    Items =
                    [
                        $"{category.Name} strategy",
                        $"{category.Name} delivery",
                        "Verified collaboration",
                        "Fast onboarding"
                    ]
                };
            })
            .ToList();
    }

    public Task<List<MarketplaceTestimonialDto>> GetFeaturedTestimonialsAsync()
    {
        List<MarketplaceTestimonialDto> testimonials =
        [
            new()
            {
                Name = "Aylin Mammadova",
                Role = "Startup founder",
                Metric = "92% faster shortlisting",
                Quote = "Verified members and clear profiles made the project kickoff much smoother than our older process.",
                Quote2 = "We moved from request to active collaboration in a single day."
            },
            new()
            {
                Name = "Murad Karimov",
                Role = "Product lead",
                Metric = "3 delivery teams aligned",
                Quote = "The platform helped us keep scope, messaging and delivery updates in one cleaner workflow.",
                Quote2 = "Notifications and profile trust signals reduced a lot of back-and-forth."
            },
            new()
            {
                Name = "Nigar Aliyeva",
                Role = "Operations manager",
                Metric = "Consistent project visibility",
                Quote = "We now keep ongoing orders, chats and verification checks inside the same member journey.",
                Quote2 = "It feels more reliable for both internal teams and external collaborators."
            }
        ];

        return Task.FromResult(testimonials);
    }

    public async Task<List<string>> GetFeaturedMemberCategoriesAsync()
    {
        var categories = await _marketplaceCatalogRepository.GetActiveCategoriesAsync();
        var profiles = await _marketplaceCatalogRepository.GetTalentProfilesAsync();

        var result = new List<string> { "All" };

        result.AddRange(categories.Select(category => category.Name));
        result.AddRange(profiles.Select(profile => profile.MainSkill));

        return result
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(value => value.Equals("All", StringComparison.OrdinalIgnoreCase) ? string.Empty : value)
            .ToList();
    }

    public async Task<FeaturedMembersResponseDto> GetFeaturedMembersAsync(
        string? currentUserId,
        string? category,
        string? search,
        string? budget,
        string? sort,
        int page,
        int limit)
    {
        var profiles = await _marketplaceCatalogRepository.GetTalentProfilesAsync();
        var savedIds = string.IsNullOrWhiteSpace(currentUserId)
            ? new HashSet<Guid>()
            : (await _savedTalentRepository.GetSavedTalentProfilesByUserIdAsync(currentUserId))
                .Select(item => item.TalentProfileId)
                .ToHashSet();

        var items = profiles
            .Select(profile => MarketplaceContentSupport.MapFeaturedMember(profile, savedIds.Contains(profile.Id)))
            .ToList();

        if (!string.IsNullOrWhiteSpace(category) && !string.Equals(category, "all", StringComparison.OrdinalIgnoreCase))
        {
            items = items
                .Where(item =>
                    item.Title.Contains(category, StringComparison.OrdinalIgnoreCase) ||
                    item.Tools.Any(tool => tool.Contains(category, StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var normalizedSearch = search.Trim();
            items = items
                .Where(item =>
                    item.Name.Contains(normalizedSearch, StringComparison.OrdinalIgnoreCase) ||
                    item.Title.Contains(normalizedSearch, StringComparison.OrdinalIgnoreCase) ||
                    item.Location.Contains(normalizedSearch, StringComparison.OrdinalIgnoreCase) ||
                    item.Tools.Any(tool => tool.Contains(normalizedSearch, StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }

        items = MarketplaceContentSupport.ApplyBudgetFilter(items, budget);
        items = MarketplaceContentSupport.ApplySort(items, sort);

        var safeLimit = Math.Max(1, limit);
        var safePage = Math.Max(1, page);
        var pagedItems = items
            .Skip((safePage - 1) * safeLimit)
            .Take(safeLimit)
            .ToList();

        return new FeaturedMembersResponseDto
        {
            Items = pagedItems,
            Total = items.Count,
            Page = safePage,
            Limit = safeLimit
        };
    }

    public async Task<ExploreMembersResponseDto> GetExploreMembersAsync(
        string? search,
        string? seller,
        string? category,
        string? duration,
        decimal? minBudget,
        decimal? maxBudget,
        string? sort)
    {
        var users = await _marketplaceCatalogRepository.GetActiveUsersAsync();

        var allRows = users
            .Select(MarketplaceContentSupport.MapExploreMemberRow)
            .Where(item => item.Tasks.Count > 0)
            .ToList();

        var categories = allRows
            .SelectMany(item => item.Tasks)
            .Select(item => item.Category)
            .Where(item => !string.IsNullOrWhiteSpace(item))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(item => item)
            .ToList();

        var durations = allRows
            .SelectMany(item => item.Tasks)
            .Select(item => item.Timeline)
            .Where(item => !string.IsNullOrWhiteSpace(item))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(item => item)
            .ToList();

        var filteredRows = MarketplaceContentSupport.ApplyExploreFilters(
            allRows,
            search,
            seller,
            category,
            duration,
            minBudget,
            maxBudget,
            sort);

        return new ExploreMembersResponseDto
        {
            Items = filteredRows,
            TotalMembers = filteredRows.Count,
            TotalTasks = filteredRows.Sum(item => item.Tasks.Count),
            Categories = categories,
            Durations = durations
        };
    }

    public Task<List<PricingPlanDto>> GetPricingPlansAsync(string? billingPeriod)
    {
        _ = SubscriptionPolicyCatalog.NormalizeBillingPeriod(billingPeriod);

        var items = SubscriptionPolicyCatalog.GetAll()
            .Select(policy => new PricingPlanDto
            {
                Name = policy.Name,
                Monthly = policy.MonthlyPrice,
                Yearly = policy.YearlyPrice,
                Description = MarketplaceContentSupport.BuildSubscriptionDescription(policy),
                Features = MarketplaceContentSupport.BuildSubscriptionFeatures(policy),
                Badge = policy.Plan == UserSubscriptionPlan.Starter ? "Popular" : null
            })
            .ToList();

        return Task.FromResult(items);
    }

    public Task<List<BlogSummaryDto>> GetLatestBlogsAsync(int limit)
    {
        var blogs = new List<BlogSummaryDto>
        {
            new()
            {
                Category = "Workflow",
                Date = DateTime.UtcNow.AddDays(-2).ToString("yyyy-MM-dd"),
                ReadTime = "5 min read",
                Title = "How verified onboarding reduces project risk",
                Summary = "Trust signals, profile clarity and structured conversations create a cleaner start for both sides.",
                Icon = "WF"
            },
            new()
            {
                Category = "Hiring",
                Date = DateTime.UtcNow.AddDays(-5).ToString("yyyy-MM-dd"),
                ReadTime = "4 min read",
                Title = "What to include in a stronger project brief",
                Summary = "Scope, delivery rhythm and decision ownership are the three details that remove most confusion.",
                Icon = "HR"
            },
            new()
            {
                Category = "Operations",
                Date = DateTime.UtcNow.AddDays(-8).ToString("yyyy-MM-dd"),
                ReadTime = "6 min read",
                Title = "Keeping orders, messages and reviews connected",
                Summary = "A single member journey is easier to track when operational signals stay in one shared space.",
                Icon = "OP"
            }
        };

        return Task.FromResult(blogs.Take(Math.Max(1, limit)).ToList());
    }

    public async Task<List<LiveJobCardDto>> GetLiveJobsAsync(int limit)
    {
        var jobs = await _marketplaceCatalogRepository.GetVisibleJobPostsAsync(limit);

        return jobs.Select(job =>
        {
            var ownerName = MarketplaceContentSupport.GetDisplayName(job.User);
            var ownerRating = job.User.TalentProfile?.Rating ?? 0m;
            var ownerAvatar = MarketplaceContentSupport.FirstNonEmpty(
                job.User.AvatarUrl,
                job.User.TalentProfile?.ImageUrl,
                MarketplaceContentSupport.CreatePlaceholderImage(ownerName, "#ff6b00", "#ffffff"));
            var gallery = MarketplaceContentSupport.BuildJobGallery(
                job,
                MarketplaceContentSupport.FirstNonEmpty(
                    job.CoverImageUrl,
                    ownerAvatar,
                    MarketplaceContentSupport.CreatePlaceholderImage(job.Title, "#0f172a", "#f8fafc")));

            return new LiveJobCardDto
            {
                Id = job.Id,
                Slug = MarketplaceContentSupport.BuildJobSlug(job),
                Title = job.Title,
                Category = job.Category?.Name ?? "General",
                Budget = MarketplaceContentSupport.FormatMoney(job.Budget),
                BudgetType = job.BudgetType == BudgetType.Hourly ? "Hourly" : "Fixed Price",
                Timeline = string.IsNullOrWhiteSpace(job.ProjectLength) ? "Flexible timeline" : job.ProjectLength!,
                Summary = MarketplaceContentSupport.BuildJobSummary(job.Description),
                PostedAt = MarketplaceContentSupport.FormatPostedAt(job.UpdatedAt ?? job.CreatedAt),
                OwnerName = ownerName,
                OwnerLocation = string.IsNullOrWhiteSpace(job.User.Country) ? "Remote" : job.User.Country!,
                OwnerAvatarUrl = ownerAvatar,
                OwnerRating = ownerRating,
                OwnerReviewCount = 0,
                CoverImageUrl = gallery.FirstOrDefault() ?? ownerAvatar,
                ImageCount = gallery.Count,
                OwnerVerified = job.User.VerificationStatus == UserVerificationStatus.Verified
            };
        }).ToList();
    }
}
