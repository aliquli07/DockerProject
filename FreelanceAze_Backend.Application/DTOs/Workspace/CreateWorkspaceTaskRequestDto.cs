namespace FreelanceAze_Backend.Application.DTOs.Workspace;

public class CreateWorkspaceTaskRequestDto
{
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string BudgetType { get; set; } = string.Empty;
    public string Budget { get; set; } = string.Empty;
    public string Duration { get; set; } = string.Empty;
    public string Skills { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<string> ImageUrls { get; set; } = new();
    public string Mode { get; set; } = "publish";
}
