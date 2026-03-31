using FreelanceAze_Backend.Application.DTOs.Workspace;
using FreelanceAze_Backend.Application.Common.Subscription;
using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Application.Interfaces.Services.Workspace;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Domain.Enums;

namespace FreelanceAze_Backend.Application.Services.Workspace;

public class WorkspaceTaskService : IWorkspaceTaskService
{
    private static readonly List<string> DefaultDurations =
    [
        "3 days",
        "1 week",
        "2 weeks",
        "1 month",
        "Flexible"
    ];

    private static readonly List<string> DefaultBudgetTypes =
    [
        "Fixed Price",
        "Hourly"
    ];

    private static readonly List<string> DefaultSkills =
    [
        "React",
        "Node.js",
        "Figma",
        "Tailwind",
        "REST API",
        "Animation"
    ];

    private readonly IUnitOfWork _unitOfWork;
    private readonly IWorkspaceTaskRepository _workspaceTaskRepository;

    public WorkspaceTaskService(IWorkspaceTaskRepository workspaceTaskRepository, IUnitOfWork unitOfWork)
    {
        _workspaceTaskRepository = workspaceTaskRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<WorkspaceTaskMetaDto> GetMetaAsync()
    {
        var categories = await _workspaceTaskRepository.GetActiveCategoriesAsync();

        return new WorkspaceTaskMetaDto
        {
            Categories = categories.Select(category => category.Name).ToList(),
            Durations = DefaultDurations,
            BudgetTypes = DefaultBudgetTypes,
            SuggestedSkills = DefaultSkills
        };
    }

    public async Task<WorkspaceTaskCreatedDto> CreateTaskAsync(string userId, CreateWorkspaceTaskRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            throw new InvalidOperationException("Task title is required.");

        if (string.IsNullOrWhiteSpace(request.Category))
            throw new InvalidOperationException("Task category is required.");

        if (string.IsNullOrWhiteSpace(request.Description))
            throw new InvalidOperationException("Task description is required.");

        var user = await _workspaceTaskRepository.GetUserByIdAsync(userId);
        if (user is null)
            throw new KeyNotFoundException("User not found.");

        if (user.VerificationStatus != UserVerificationStatus.Verified)
            throw new InvalidOperationException("You must be verified before posting a job.");

        var isDraft = string.Equals(request.Mode?.Trim(), "draft", StringComparison.OrdinalIgnoreCase);
        var policy = SubscriptionPolicyCatalog.GetPolicy(user.SubscriptionPlan);
        var nowUtc = DateTime.UtcNow;

        if (!isDraft && policy.MaxActivePublishedJobs.HasValue)
        {
            var activeVisibleJobs = await _workspaceTaskRepository.CountActiveVisibleJobsAsync(userId, nowUtc);

            if (activeVisibleJobs >= policy.MaxActivePublishedJobs.Value)
            {
                throw new InvalidOperationException(
                    $"{policy.Name} plan allows up to {policy.MaxActivePublishedJobs.Value} active job posts. Upgrade your plan to publish more.");
            }
        }

        var category = await _workspaceTaskRepository.GetActiveCategoryByNameAsync(request.Category);
        if (category is null)
            throw new InvalidOperationException("Selected category was not found.");

        var imageUrls = NormalizeImageUrls(request.ImageUrls);
        var jobPost = new JobPost
        {
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Budget = ParseBudget(request.Budget),
            BudgetType = ParseBudgetType(request.BudgetType),
            Status = ResolveJobStatus(request.Mode),
            Visibility = ResolveVisibility(request.Mode),
            ExpiresAt = ResolveExpiresAt(isDraft, policy, nowUtc),
            ProjectLength = Normalize(request.Duration),
            CoverImageUrl = imageUrls.FirstOrDefault(),
            UserId = userId,
            CategoryId = category.Id,
            MediaItems = imageUrls
                .Select((imageUrl, index) => new JobPostMedia
                {
                    FileUrl = imageUrl,
                    FileName = BuildFileName(imageUrl),
                    FileType = MediaType.Image,
                    IsPrimary = index == 0,
                    SortOrder = index + 1
                })
                .ToList()
        };

        await _workspaceTaskRepository.AddAsync(jobPost);
        await _unitOfWork.CommitAsync();

        return new WorkspaceTaskCreatedDto
        {
            Id = jobPost.Id,
            Title = jobPost.Title,
            Status = jobPost.Status.ToString(),
            Visibility = jobPost.Visibility.ToString(),
            CoverImageUrl = jobPost.CoverImageUrl ?? string.Empty,
            ImageCount = imageUrls.Count,
            CreatedAt = jobPost.CreatedAt.ToLocalTime().ToString("yyyy-MM-dd HH:mm")
        };
    }

    private static decimal ParseBudget(string rawBudget)
    {
        if (string.IsNullOrWhiteSpace(rawBudget))
            return 0;

        var digits = new string(rawBudget.Where(character => char.IsDigit(character) || character == '.').ToArray());

        return decimal.TryParse(digits, out var budget)
            ? budget
            : 0;
    }

    private static BudgetType ParseBudgetType(string rawBudgetType)
    {
        return string.Equals(rawBudgetType?.Trim(), "Hourly", StringComparison.OrdinalIgnoreCase)
            ? BudgetType.Hourly
            : BudgetType.Fixed;
    }

    private static JobStatus ResolveJobStatus(string? mode)
    {
        return string.Equals(mode?.Trim(), "draft", StringComparison.OrdinalIgnoreCase)
            ? JobStatus.Pending
            : JobStatus.Active;
    }

    private static JobVisibility ResolveVisibility(string? mode)
    {
        return string.Equals(mode?.Trim(), "draft", StringComparison.OrdinalIgnoreCase)
            ? JobVisibility.Hidden
            : JobVisibility.Visible;
    }

    private static string? Normalize(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private static DateTime? ResolveExpiresAt(bool isDraft, SubscriptionPolicy policy, DateTime nowUtc)
    {
        if (isDraft || !policy.JobDurationDays.HasValue)
        {
            return null;
        }

        return nowUtc.AddDays(policy.JobDurationDays.Value);
    }

    private static List<string> NormalizeImageUrls(IEnumerable<string>? values)
    {
        return values?
            .Select(Normalize)
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Select(value => value!)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(6)
            .ToList()
            ?? new List<string>();
    }

    private static string BuildFileName(string value)
    {
        if (Uri.TryCreate(value, UriKind.Absolute, out var absoluteUri))
        {
            var fileName = Path.GetFileName(absoluteUri.LocalPath);
            if (!string.IsNullOrWhiteSpace(fileName))
            {
                return fileName;
            }
        }

        var sanitized = value.Split('?', '#')[0];
        var fallback = Path.GetFileName(sanitized);

        return string.IsNullOrWhiteSpace(fallback) ? "task-image" : fallback;
    }
}
