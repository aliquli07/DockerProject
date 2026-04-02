using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using FreelanceAze_Backend.Application.Common.Subscription;
using FreelanceAze_Backend.Application.DTOs.Marketplace;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Domain.Enums;

namespace FreelanceAze_Backend.Application.Services.Marketplace;

internal static class MarketplaceContentSupport
{
    private static readonly Regex NonAlphaNumericRegex = new("[^a-z0-9]+", RegexOptions.Compiled);

    internal static string BuildSubscriptionDescription(SubscriptionPolicy policy)
    {
        return policy.Plan switch
        {
            UserSubscriptionPlan.Free => "One active job post with a 15-day active duration.",
            UserSubscriptionPlan.Starter => "Up to five active job posts with a 30-day renewal cycle.",
            UserSubscriptionPlan.Growth => "Unlimited active job posts with no renewal deadline.",
            _ => "Marketplace subscription plan."
        };
    }

    internal static List<string> BuildSubscriptionFeatures(SubscriptionPolicy policy)
    {
        var features = policy.Plan switch
        {
            UserSubscriptionPlan.Free => new List<string>
            {
                "1 active job post",
                "15-day active duration"
            },
            UserSubscriptionPlan.Starter => new List<string>
            {
                "5 active job posts",
                "30-day renewal cycle"
            },
            _ => new List<string>
            {
                "Unlimited active job posts",
                "No renewal deadline"
            }
        };

        features.Add("Verified publishing flow");
        features.Add("Workspace messaging and notifications");

        return features;
    }

    internal static decimal CalculateAvailableWalletBalance(IEnumerable<WalletTransaction> transactions)
    {
        return transactions
            .Where(transaction => string.Equals(transaction.Status, "completed", StringComparison.OrdinalIgnoreCase))
            .Sum(transaction => transaction.Type switch
            {
                "withdrawal" => -transaction.Amount,
                "fee" => -transaction.Amount,
                _ => transaction.Amount
            });
    }

    internal static bool IsPurchasedProposalStatus(string? status)
    {
        var normalizedStatus = (status ?? string.Empty).Trim().ToLowerInvariant();

        return normalizedStatus is "accepted" or "active" or "in-progress" or "in_progress" or "completed";
    }

    internal static string NormalizeConversationAction(string? action)
    {
        var normalizedAction = (action ?? "hire").Trim().ToLowerInvariant();
        return normalizedAction == "chat" ? "chat" : "hire";
    }

    internal static TaskReviewSnippetDto BuildTaskReviewSnippet(
        List<WorkspaceReview> reviews,
        string fallbackAuthor,
        decimal fallbackScore,
        string fallbackText,
        string fallbackTimeAgo)
    {
        var latestReview = reviews.FirstOrDefault();
        if (latestReview is null)
        {
            return new TaskReviewSnippetDto
            {
                Author = fallbackAuthor,
                Score = fallbackScore,
                TimeAgo = fallbackTimeAgo,
                Text = fallbackText
            };
        }

        return new TaskReviewSnippetDto
        {
            Author = latestReview.Author,
            Score = latestReview.Rating,
            TimeAgo = FormatReviewTimestamp(latestReview.CreatedAt),
            Text = latestReview.Comment
        };
    }

    internal static List<TaskReviewItemDto> MapTaskReviewThread(IEnumerable<WorkspaceReview> reviews)
    {
        return reviews
            .OrderByDescending(review => review.Status.Equals("featured", StringComparison.OrdinalIgnoreCase))
            .ThenByDescending(review => review.CreatedAt)
            .Select(review => new TaskReviewItemDto
            {
                Id = review.Id,
                Author = review.Author,
                Project = review.Project,
                Role = review.Role,
                Rating = review.Rating,
                Status = review.Status,
                CreatedAt = FormatReviewTimestamp(review.CreatedAt),
                Comment = review.Comment,
                Replies = new List<TaskReviewItemDto>()
            })
            .ToList();
    }

    internal static List<TaskOwnerTaskDto> BuildOwnerTasksForProfile(
        TalentProfile profile,
        FeaturedMemberDto card,
        string mainImage,
        decimal rate)
    {
        var visibleJobs = GetVisibleOwnerJobs(profile.User);
        if (visibleJobs.Count == 0)
        {
            return
            [
                BuildProfileServiceTask(profile, card, mainImage, rate)
            ];
        }

        return visibleJobs
            .Select(job => MapOwnerTask(job, mainImage, false))
            .GroupBy(item => item.Slug, StringComparer.OrdinalIgnoreCase)
            .Select(group => group.First())
            .Take(6)
            .ToList();
    }

    internal static List<TaskOwnerTaskDto> BuildOwnerTasksForJob(JobPost currentJob, string fallbackImage)
    {
        var visibleJobs = GetVisibleOwnerJobs(currentJob.User);
        var ownerTasks = new List<TaskOwnerTaskDto>
        {
            MapOwnerTask(currentJob, fallbackImage, true)
        };

        ownerTasks.AddRange(visibleJobs
            .Where(job => job.Id != currentJob.Id)
            .Select(job => MapOwnerTask(job, fallbackImage, false)));

        return ownerTasks
            .GroupBy(item => item.Slug, StringComparer.OrdinalIgnoreCase)
            .Select(group => group.First())
            .Take(6)
            .ToList();
    }

    internal static TaskOwnerTaskDto BuildProfileServiceTask(
        TalentProfile profile,
        FeaturedMemberDto card,
        string mainImage,
        decimal rate)
    {
        return new TaskOwnerTaskDto
        {
            Id = profile.Id,
            Slug = BuildProfileSlug(profile),
            Title = $"{card.Title} support for your next project",
            Category = profile.MainSkill,
            BudgetLabel = $"From {FormatMoney(Math.Round(rate * 2, 0))}",
            Timeline = card.Duration,
            Summary = string.IsNullOrWhiteSpace(profile.Bio)
                ? $"{card.Name} is ready to align the brief, timeline and delivery flow around this service."
                : BuildJobSummary(profile.Bio),
            CoverImageUrl = mainImage,
            IsCurrent = true
        };
    }

    internal static TaskOwnerTaskDto MapOwnerTask(JobPost jobPost, string fallbackImage, bool isCurrent)
    {
        var gallery = BuildJobGallery(jobPost, fallbackImage);

        return new TaskOwnerTaskDto
        {
            Id = jobPost.Id,
            Slug = BuildJobSlug(jobPost),
            Title = jobPost.Title,
            Category = jobPost.Category?.Name ?? "General",
            BudgetLabel = jobPost.BudgetType == BudgetType.Hourly
                ? $"{FormatMoney(jobPost.Budget)}/hr"
                : FormatMoney(jobPost.Budget),
            Timeline = string.IsNullOrWhiteSpace(jobPost.ProjectLength) ? "Flexible timeline" : jobPost.ProjectLength!,
            Summary = BuildJobSummary(jobPost.Description),
            CoverImageUrl = gallery.FirstOrDefault() ?? fallbackImage,
            IsCurrent = isCurrent
        };
    }

    internal static List<JobPost> GetVisibleOwnerJobs(AppUser owner)
    {
        var nowUtc = DateTime.UtcNow;

        return owner.JobPosts
            .Where(job =>
                !job.IsDeleted &&
                job.Status == JobStatus.Active &&
                job.Visibility == JobVisibility.Visible &&
                (!job.ExpiresAt.HasValue || job.ExpiresAt > nowUtc))
            .OrderByDescending(job => job.UpdatedAt ?? job.CreatedAt)
            .ToList();
    }

    internal static List<FeaturedMemberDto> ApplyBudgetFilter(List<FeaturedMemberDto> items, string? budget)
    {
        var normalizedBudget = (budget ?? "all").Trim().ToLowerInvariant();

        return normalizedBudget switch
        {
            "under-50" => items.Where(item => item.HourlyRate < 50).ToList(),
            "50-80" => items.Where(item => item.HourlyRate >= 50 && item.HourlyRate <= 80).ToList(),
            "80-plus" => items.Where(item => item.HourlyRate > 80).ToList(),
            _ => items
        };
    }

    internal static List<ExploreMemberRowDto> ApplyExploreFilters(
        List<ExploreMemberRowDto> items,
        string? search,
        string? seller,
        string? category,
        string? duration,
        decimal? minBudget,
        decimal? maxBudget,
        string? sort)
    {
        var normalizedSearch = search?.Trim();
        var normalizedSeller = seller?.Trim();
        var normalizedCategory = category?.Trim();
        var normalizedDuration = duration?.Trim();

        var filtered = new List<ExploreMemberRowDto>();

        foreach (var item in items)
        {
            if (!string.IsNullOrWhiteSpace(normalizedSeller) &&
                !item.Name.Contains(normalizedSeller, StringComparison.OrdinalIgnoreCase) &&
                !item.Title.Contains(normalizedSeller, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var rowMatchesSearch = string.IsNullOrWhiteSpace(normalizedSearch) ||
                                   item.Name.Contains(normalizedSearch, StringComparison.OrdinalIgnoreCase) ||
                                   item.Title.Contains(normalizedSearch, StringComparison.OrdinalIgnoreCase) ||
                                   item.Country.Contains(normalizedSearch, StringComparison.OrdinalIgnoreCase) ||
                                   item.Skills.Any(skill => skill.Contains(normalizedSearch, StringComparison.OrdinalIgnoreCase));

            var tasks = item.Tasks
                .Where(task =>
                    (string.IsNullOrWhiteSpace(normalizedCategory) ||
                     string.Equals(normalizedCategory, "all", StringComparison.OrdinalIgnoreCase) ||
                     task.Category.Contains(normalizedCategory, StringComparison.OrdinalIgnoreCase)) &&
                    (string.IsNullOrWhiteSpace(normalizedDuration) ||
                     string.Equals(normalizedDuration, "all", StringComparison.OrdinalIgnoreCase) ||
                     task.Timeline.Contains(normalizedDuration, StringComparison.OrdinalIgnoreCase)) &&
                    (!minBudget.HasValue || task.BudgetAmount >= minBudget.Value) &&
                    (!maxBudget.HasValue || task.BudgetAmount <= maxBudget.Value) &&
                    (string.IsNullOrWhiteSpace(normalizedSearch) ||
                     rowMatchesSearch ||
                     task.Title.Contains(normalizedSearch, StringComparison.OrdinalIgnoreCase) ||
                     task.Summary.Contains(normalizedSearch, StringComparison.OrdinalIgnoreCase) ||
                     task.Category.Contains(normalizedSearch, StringComparison.OrdinalIgnoreCase)))
                .ToList();

            if (tasks.Count == 0)
            {
                continue;
            }

            filtered.Add(new ExploreMemberRowDto
            {
                UserId = item.UserId,
                TalentProfileId = item.TalentProfileId,
                ProfileSlug = item.ProfileSlug,
                ProfileActionLabel = item.ProfileActionLabel,
                Name = item.Name,
                Title = item.Title,
                AvatarUrl = item.AvatarUrl,
                BannerUrl = item.BannerUrl,
                Country = item.Country,
                Badge = item.Badge,
                Availability = item.Availability,
                Bio = item.Bio,
                Rating = item.Rating,
                Reviews = item.Reviews,
                CompletedProjects = item.CompletedProjects,
                TaskCount = tasks.Count,
                Skills = item.Skills,
                Tasks = tasks
            });
        }

        var normalizedSort = (sort ?? "recent").Trim().ToLowerInvariant();

        return normalizedSort switch
        {
            "rating" => filtered
                .OrderByDescending(item => item.Rating)
                .ThenByDescending(item => item.TaskCount)
                .ToList(),
            "budget-high" => filtered
                .OrderByDescending(item => item.Tasks.Max(task => task.BudgetAmount))
                .ThenByDescending(item => item.TaskCount)
                .ToList(),
            "budget-low" => filtered
                .OrderBy(item => item.Tasks.Min(task => task.BudgetAmount))
                .ThenByDescending(item => item.Rating)
                .ToList(),
            "tasks" => filtered
                .OrderByDescending(item => item.TaskCount)
                .ThenByDescending(item => item.Rating)
                .ToList(),
            "name" => filtered
                .OrderBy(item => item.Name)
                .ToList(),
            _ => filtered
        };
    }

    internal static List<FeaturedMemberDto> ApplySort(List<FeaturedMemberDto> items, string? sort)
    {
        var normalizedSort = (sort ?? "rating").Trim().ToLowerInvariant();

        return normalizedSort switch
        {
            "reviews" => items.OrderByDescending(item => item.Reviews).ToList(),
            "price-low" => items.OrderBy(item => item.HourlyRate).ToList(),
            "price-high" => items.OrderByDescending(item => item.HourlyRate).ToList(),
            _ => items.OrderByDescending(item => item.Rating).ThenByDescending(item => item.Reviews).ToList()
        };
    }

    internal static FeaturedMemberDto MapFeaturedMember(TalentProfile profile, bool isSaved)
    {
        var user = profile.User;
        var displayName = GetDisplayName(user);
        var relatedJobs = user.JobPosts.Where(job => !job.IsDeleted).ToList();
        var hourlyRate = EstimateHourlyRate(profile, user);

        return new FeaturedMemberDto
        {
            Id = profile.Id,
            Name = displayName,
            Title = string.IsNullOrWhiteSpace(profile.Title) ? "Verified Member" : profile.Title,
            Avatar = FirstNonEmpty(user.AvatarUrl, profile.ImageUrl, CreatePlaceholderImage(displayName, "#ff6b00", "#ffffff")),
            Banner = FirstNonEmpty(profile.BannerUrl, string.Empty),
            Rating = profile.Rating == 0 ? 4.6m : Math.Round(profile.Rating, 1),
            Reviews = Math.Max(2, relatedJobs.Count + 2),
            HourlyRate = hourlyRate,
            Duration = ResolveDuration(relatedJobs),
            Location = string.IsNullOrWhiteSpace(user.Country) ? "Remote" : user.Country!,
            Tools = BuildTools(profile),
            Featured = profile.IsFeatured,
            Badge = ResolveBadge(user),
            Availability = ResolveAvailability(profile, user),
            CompletedProjects = Math.Max(relatedJobs.Count, profile.IsFeatured ? 6 : 2),
            IsSaved = isSaved
        };
    }

    internal static ExploreMemberRowDto MapExploreMemberRow(AppUser user)
    {
        var profile = user.TalentProfile;
        var displayName = GetDisplayName(user);
        var nowUtc = DateTime.UtcNow;
        var visibleJobs = user.JobPosts
            .Where(job =>
                !job.IsDeleted &&
                job.Status == JobStatus.Active &&
                job.Visibility == JobVisibility.Visible &&
                (!job.ExpiresAt.HasValue || job.ExpiresAt > nowUtc))
            .OrderByDescending(job => job.UpdatedAt ?? job.CreatedAt)
            .ToList();
        var avatarUrl = FirstNonEmpty(
            user.AvatarUrl,
            profile?.ImageUrl,
            CreatePlaceholderImage(displayName, "#ff6b00", "#ffffff"));
        var bannerUrl = FirstNonEmpty(profile?.BannerUrl, string.Empty);
        var title = FirstNonEmpty(profile?.Title, user.Bio, "Verified marketplace member");
        var skills = new List<string>();

        if (!string.IsNullOrWhiteSpace(profile?.MainSkill))
        {
            skills.Add(profile.MainSkill);
        }

        skills.AddRange(visibleJobs
            .Select(job => job.Category?.Name)
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Cast<string>());

        return new ExploreMemberRowDto
        {
            UserId = user.Id,
            TalentProfileId = profile?.Id,
            ProfileSlug = profile is not null ? BuildProfileSlug(profile) : string.Empty,
            ProfileActionLabel = profile is not null ? "Open profile" : "Browse tasks",
            Name = displayName,
            Title = title,
            AvatarUrl = avatarUrl,
            BannerUrl = bannerUrl,
            Country = string.IsNullOrWhiteSpace(user.Country) ? "Remote" : user.Country!,
            Badge = ResolveBadge(user),
            Availability = ResolveAvailability(profile, user),
            Bio = FirstNonEmpty(profile?.Bio, user.Bio, "This member is actively publishing tasks and collaborating through FreelanceAze."),
            Rating = profile?.Rating is > 0 ? Math.Round(profile.Rating, 1) : (user.VerificationStatus == UserVerificationStatus.Verified ? 4.8m : 4.4m),
            Reviews = Math.Max(visibleJobs.Count * 2, user.VerificationStatus == UserVerificationStatus.Verified ? 4 : 1),
            CompletedProjects = Math.Max(visibleJobs.Count, profile?.IsFeatured == true ? 8 : 2),
            TaskCount = visibleJobs.Count,
            Skills = skills
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Take(4)
                .ToList(),
            Tasks = visibleJobs.Select(job => MapExploreTask(job, user, avatarUrl)).ToList()
        };
    }

    internal static ExploreMemberTaskCardDto MapExploreTask(JobPost jobPost, AppUser owner, string fallbackImage)
    {
        var gallery = BuildJobGallery(jobPost, fallbackImage);

        return new ExploreMemberTaskCardDto
        {
            Id = jobPost.Id,
            Slug = BuildJobSlug(jobPost),
            Title = jobPost.Title,
            Category = jobPost.Category?.Name ?? "General",
            BudgetAmount = jobPost.Budget,
            BudgetLabel = FormatMoney(jobPost.Budget),
            BudgetType = GetBudgetTypeLabel(jobPost.BudgetType),
            Timeline = string.IsNullOrWhiteSpace(jobPost.ProjectLength) ? "Flexible timeline" : jobPost.ProjectLength!,
            Summary = BuildJobSummary(jobPost.Description),
            CoverImageUrl = gallery.FirstOrDefault() ?? fallbackImage,
            PostedAt = FormatPostedAt(jobPost.UpdatedAt ?? jobPost.CreatedAt),
            IsVerifiedOwner = owner.VerificationStatus == UserVerificationStatus.Verified
        };
    }

    internal static decimal EstimateHourlyRate(TalentProfile profile, AppUser user)
    {
        var baseRate = profile.IsFeatured ? 65m : 35m;
        var ratingBonus = Math.Round((profile.Rating == 0 ? 4.5m : profile.Rating) * 4, 0);
        var verificationBonus = user.VerificationStatus == UserVerificationStatus.Verified ? 10m : 0m;

        return baseRate + ratingBonus + verificationBonus;
    }

    internal static List<string> BuildTools(TalentProfile profile)
    {
        var values = new List<string>();

        if (!string.IsNullOrWhiteSpace(profile.MainSkill))
        {
            values.Add(profile.MainSkill);
        }

        if (!string.IsNullOrWhiteSpace(profile.Title))
        {
            values.AddRange(profile.Title.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(2));
        }

        values.Add("Delivery");
        values.Add("Communication");

        return values
            .Select(value => value.Trim())
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(4)
            .ToList();
    }

    internal static string ResolveBadge(AppUser user)
    {
        return user.VerificationStatus == UserVerificationStatus.Verified
            ? "Verified Member"
            : "Active Member";
    }

    internal static string ResolveAvailability(TalentProfile? profile, AppUser user)
    {
        if (user.Status == UserStatus.Blocked)
            return "Unavailable";

        if (profile?.Status == TalentStatus.Inactive)
            return "Limited availability";

        if (user.VerificationStatus == UserVerificationStatus.Pending)
            return "Verification pending";

        return "Available now";
    }

    internal static string ResolveDuration(List<JobPost> relatedJobs)
    {
        return relatedJobs.Count switch
        {
            >= 8 => "3 Days",
            >= 4 => "5 Days",
            _ => "7 Days"
        };
    }

    internal static TaskPackageDto ResolveTaskPackage(decimal rate, string? packageKey)
    {
        var packages = new[]
        {
            new TaskPackageDto
            {
                Key = "starter",
                Name = "Starter",
                Price = Math.Round(rate * 2, 0),
                Description = "Quick kickoff package",
                Delivery = "3 days",
                Revisions = "1 revision"
            },
            new TaskPackageDto
            {
                Key = "growth",
                Name = "Growth",
                Price = Math.Round(rate * 5, 0),
                Description = "Balanced collaboration package",
                Delivery = "7 days",
                Revisions = "3 revisions"
            },
            new TaskPackageDto
            {
                Key = "scale",
                Name = "Scale",
                Price = Math.Round(rate * 9, 0),
                Description = "Expanded multi-step package",
                Delivery = "14 days",
                Revisions = "Unlimited revisions"
            }
        };

        if (string.IsNullOrWhiteSpace(packageKey))
            return packages[1];

        return packages.FirstOrDefault(item => item.Key.Equals(packageKey.Trim(), StringComparison.OrdinalIgnoreCase))
            ?? packages[1];
    }

    internal static string ResolveCategoryEmoji(string categoryName)
    {
        var normalized = categoryName.Trim().ToLowerInvariant();

        return normalized switch
        {
            var value when value.Contains("design") => "DS",
            var value when value.Contains("video") => "VD",
            var value when value.Contains("market") => "MK",
            var value when value.Contains("content") => "CT",
            var value when value.Contains("react") || value.Contains("develop") || value.Contains("code") => "DV",
            _ => "WR"
        };
    }

    internal static string GetDisplayName(AppUser user)
    {
        var fullName = $"{user.Name} {user.Surname}".Trim();
        return string.IsNullOrWhiteSpace(fullName) ? user.UserName ?? user.Email ?? "Member" : fullName;
    }

    internal static string BuildProfileSlug(TalentProfile profile)
    {
        var display = $"{GetDisplayName(profile.User)}-{profile.Title}";
        var normalized = RemoveDiacritics(display).ToLowerInvariant().Trim();
        normalized = normalized.Replace("&", " and ");
        normalized = NonAlphaNumericRegex.Replace(normalized, "-");
        return normalized.Trim('-');
    }

    internal static string RemoveDiacritics(string value)
    {
        var normalized = value.Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder();

        foreach (var character in normalized)
        {
            var category = CharUnicodeInfo.GetUnicodeCategory(character);
            if (category != UnicodeCategory.NonSpacingMark)
            {
                builder.Append(character);
            }
        }

        return builder.ToString().Normalize(NormalizationForm.FormC);
    }

    internal static string CreatePlaceholderImage(string label, string background, string foreground)
    {
        var safeLabel = string.IsNullOrWhiteSpace(label) ? "Profile" : label;
        var svg =
            $"<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 800 520'>" +
            $"<rect width='800' height='520' rx='36' fill='{background}' />" +
            $"<text x='50%' y='50%' dominant-baseline='middle' text-anchor='middle' fill='{foreground}' font-size='42' font-family='Arial'>{System.Security.SecurityElement.Escape(safeLabel)}</text>" +
            "</svg>";

        return $"data:image/svg+xml;charset=UTF-8,{Uri.EscapeDataString(svg)}";
    }

    internal static string FormatMoney(decimal value)
    {
        return $"${Math.Round(value, 0):0}";
    }

    internal static List<string> BuildJobHighlights(JobPost jobPost)
    {
        var highlights = new List<string>
        {
            $"Budget: {FormatMoney(jobPost.Budget)} {GetBudgetTypeLabel(jobPost.BudgetType)}",
            $"Timeline: {FirstNonEmpty(jobPost.ProjectLength, "Flexible delivery window")}",
            $"Category: {FirstNonEmpty(jobPost.Category?.Name, "General")}",
            jobPost.User.VerificationStatus == UserVerificationStatus.Verified
                ? "Verified job owner"
                : "Active job owner"
        };

        return highlights
            .Where(item => !string.IsNullOrWhiteSpace(item))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    internal static List<string> BuildJobOverview(JobPost jobPost)
    {
        var description = string.IsNullOrWhiteSpace(jobPost.Description)
            ? "The owner is ready to discuss deliverables, timing and the best way to approach the brief."
            : jobPost.Description.Trim();

        return
        [
            description,
            $"{GetDisplayName(jobPost.User)} is looking for a collaborator in {FirstNonEmpty(jobPost.Category?.Name, "this area")} with a {GetBudgetTypeLabel(jobPost.BudgetType)} budget of {FormatMoney(jobPost.Budget)}.",
            $"The initial timeline is {FirstNonEmpty(jobPost.ProjectLength, "flexible")}. Hire this task to lock the budget, then align milestones, scope and delivery details in chat."
        ];
    }

    internal static List<TaskFaqDto> BuildJobFaqs(JobPost jobPost)
    {
        return
        [
            new()
            {
                Question = "How do I express interest in this brief?",
                Answer = "Use the conversation action to reach the job owner directly and continue the discussion inside workspace messages."
            },
            new()
            {
                Question = "Can the scope or budget be refined?",
                Answer = $"Yes. The current budget is shared as a {GetBudgetTypeLabel(jobPost.BudgetType)} starting point and the final scope can be aligned in chat."
            },
            new()
            {
                Question = "What happens after the first message?",
                Answer = "A dedicated conversation opens for both sides, notifications are sent instantly and the brief stays linked to that discussion."
            }
        ];
    }

    internal static List<string> BuildJobTags(JobPost jobPost)
    {
        return new[]
            {
                jobPost.Category?.Name,
                GetBudgetTypeLabel(jobPost.BudgetType),
                FirstNonEmpty(jobPost.ProjectLength, "Flexible"),
                jobPost.User.VerificationStatus == UserVerificationStatus.Verified ? "Verified owner" : "Active owner"
            }
            .Where(item => !string.IsNullOrWhiteSpace(item))
            .Select(item => item!)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    internal static List<string> BuildJobTools(JobPost jobPost)
    {
        return new[]
            {
                jobPost.Category?.Name,
                GetBudgetTypeLabel(jobPost.BudgetType),
                "Job brief",
                "Direct chat"
            }
            .Where(item => !string.IsNullOrWhiteSpace(item))
            .Select(item => item!)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(4)
            .ToList();
    }

    internal static List<string> BuildJobGallery(JobPost jobPost, string fallbackImage)
    {
        var gallery = jobPost.MediaItems
            .Where(item =>
                !item.IsDeleted &&
                item.FileType == MediaType.Image &&
                !string.IsNullOrWhiteSpace(item.FileUrl))
            .OrderByDescending(item => item.IsPrimary)
            .ThenBy(item => item.SortOrder)
            .Select(item => item.FileUrl.Trim())
            .ToList();

        if (!string.IsNullOrWhiteSpace(jobPost.CoverImageUrl))
        {
            gallery.Insert(0, jobPost.CoverImageUrl.Trim());
        }

        if (gallery.Count == 0 && !string.IsNullOrWhiteSpace(fallbackImage))
        {
            gallery.Add(fallbackImage);
        }

        return gallery
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(6)
            .ToList();
    }

    internal static string BuildJobSlug(JobPost jobPost)
    {
        var normalizedTitle = RemoveDiacritics(jobPost.Title).ToLowerInvariant().Trim();
        normalizedTitle = normalizedTitle.Replace("&", " and ");
        normalizedTitle = NonAlphaNumericRegex.Replace(normalizedTitle, "-").Trim('-');

        if (string.IsNullOrWhiteSpace(normalizedTitle))
        {
            normalizedTitle = "job-brief";
        }

        return $"{normalizedTitle}-{jobPost.Id:N}";
    }

    internal static bool TryExtractGuidFromSlug(string slug, out Guid id)
    {
        id = Guid.Empty;

        if (string.IsNullOrWhiteSpace(slug))
        {
            return false;
        }

        var candidate = slug
            .Split('-', StringSplitOptions.RemoveEmptyEntries)
            .LastOrDefault();

        if (string.IsNullOrWhiteSpace(candidate))
        {
            return false;
        }

        return Guid.TryParseExact(candidate, "N", out id) || Guid.TryParse(candidate, out id);
    }

    internal static string GetBudgetTypeLabel(BudgetType budgetType)
    {
        return budgetType == BudgetType.Hourly ? "Hourly" : "Fixed Price";
    }

    internal static string BuildJobSummary(string? description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            return "Clear scope, budget and delivery checkpoints are ready for collaboration.";
        }

        var trimmed = description.Trim();
        return trimmed.Length > 150 ? $"{trimmed[..150]}..." : trimmed;
    }

    internal static string FormatReviewTimestamp(DateTime value)
    {
        var elapsed = DateTime.UtcNow - value;

        if (elapsed.TotalMinutes < 1)
        {
            return "just now";
        }

        if (elapsed.TotalHours < 1)
        {
            return $"{Math.Max(1, (int)elapsed.TotalMinutes)}m ago";
        }

        if (elapsed.TotalDays < 1)
        {
            return $"{Math.Max(1, (int)elapsed.TotalHours)}h ago";
        }

        if (elapsed.TotalDays < 7)
        {
            return $"{Math.Max(1, (int)elapsed.TotalDays)}d ago";
        }

        return value.ToLocalTime().ToString("dd MMM yyyy");
    }

    internal static string FormatPostedAt(DateTime value)
    {
        var elapsed = DateTime.UtcNow - value;

        if (elapsed.TotalHours < 1)
        {
            return "Posted moments ago";
        }

        if (elapsed.TotalDays < 1)
        {
            return $"Posted {Math.Max(1, (int)elapsed.TotalHours)}h ago";
        }

        if (elapsed.TotalDays < 7)
        {
            return $"Posted {Math.Max(1, (int)elapsed.TotalDays)}d ago";
        }

        return $"Posted {value.ToLocalTime():dd MMM}";
    }

    internal static string FirstNonEmpty(params string?[] values)
    {
        return values.FirstOrDefault(value => !string.IsNullOrWhiteSpace(value)) ?? string.Empty;
    }
}
