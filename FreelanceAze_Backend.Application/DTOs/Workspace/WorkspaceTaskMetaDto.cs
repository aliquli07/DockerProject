namespace FreelanceAze_Backend.Application.DTOs.Workspace;

public class WorkspaceTaskMetaDto
{
    public List<string> Categories { get; set; } = new();
    public List<string> Durations { get; set; } = new();
    public List<string> BudgetTypes { get; set; } = new();
    public List<string> SuggestedSkills { get; set; } = new();
}
