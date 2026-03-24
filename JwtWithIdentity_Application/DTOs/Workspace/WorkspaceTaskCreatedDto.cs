namespace JwtWithIdentity_Application.DTOs.Workspace;

public class WorkspaceTaskCreatedDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Visibility { get; set; } = string.Empty;
    public string CreatedAt { get; set; } = string.Empty;
}
