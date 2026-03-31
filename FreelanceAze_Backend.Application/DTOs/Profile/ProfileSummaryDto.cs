namespace FreelanceAze_Backend.Application.DTOs.Profile;

public class ProfileSummaryDto
{
    public string MonthlyEarnings { get; set; } = "$0";
    public int TasksCompleted { get; set; }
    public string ResponseRate { get; set; } = "0%";
    public string Rating { get; set; } = "0.0";
    public int ReviewsCount { get; set; }
    public string Earnings { get; set; } = "$0";
    public string AvailableBalance { get; set; } = "$0";
    public int ActiveTasks { get; set; }
    public int PendingRequests { get; set; }
    public int SavedItems { get; set; }
    public int UnreadMessages { get; set; }
    public string CompletionRate { get; set; } = "0%";
    public string ResponseTime { get; set; } = "N/A";
}
