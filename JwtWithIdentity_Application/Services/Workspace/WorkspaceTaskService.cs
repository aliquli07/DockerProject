using JwtWithIdentity_Application.DTOs.Workspace;
using JwtWithIdentity_Application.Interfaces.Repositories;
using JwtWithIdentity_Application.Interfaces.Services.Workspace;
using JwtWithIdentity_Domain.Entities;
using JwtWithIdentity_Domain.Enums;

namespace JwtWithIdentity_Application.Services.Workspace;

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

        var category = await _workspaceTaskRepository.GetActiveCategoryByNameAsync(request.Category);
        if (category is null)
            throw new InvalidOperationException("Selected category was not found.");

        var jobPost = new JobPost
        {
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Budget = ParseBudget(request.Budget),
            BudgetType = ParseBudgetType(request.BudgetType),
            Status = ResolveJobStatus(request.Mode),
            Visibility = ResolveVisibility(request.Mode),
            ProjectLength = Normalize(request.Duration),
            UserId = userId,
            CategoryId = category.Id
        };

        await _workspaceTaskRepository.AddAsync(jobPost);
        await _unitOfWork.CommitAsync();

        return new WorkspaceTaskCreatedDto
        {
            Id = jobPost.Id,
            Title = jobPost.Title,
            Status = jobPost.Status.ToString(),
            Visibility = jobPost.Visibility.ToString(),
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
}
