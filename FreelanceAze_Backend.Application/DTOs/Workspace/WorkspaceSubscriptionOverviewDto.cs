namespace FreelanceAze_Backend.Application.DTOs.Workspace;

public class WorkspaceSubscriptionOverviewDto
{
    public string CurrentPlanKey { get; set; } = "free";
    public string CurrentPlanName { get; set; } = "Free";
    public string CurrentBillingPeriod { get; set; } = "monthly";
    public int ActivePublishedJobs { get; set; }
    public int? MaxActivePublishedJobs { get; set; }
    public int RemainingPublishedJobs { get; set; }
    public bool IsUnlimited { get; set; }
    public bool CanPublishMore { get; set; }
    public List<WorkspaceSubscriptionPlanDto> Plans { get; set; } = new();
}

public class WorkspaceSubscriptionPlanDto
{
    public string Key { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal MonthlyPrice { get; set; }
    public decimal YearlyPrice { get; set; }
    public int? MaxActivePublishedJobs { get; set; }
    public int? JobDurationDays { get; set; }
    public bool IsCurrent { get; set; }
}
