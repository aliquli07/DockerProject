namespace FreelanceAze_Backend.Api.Attributes;

[AttributeUsage(AttributeTargets.Method)]
public sealed class AuditTrailAttribute : Attribute
{
    public AuditTrailAttribute(string category, string actionName, string successMessage)
    {
        Category = category;
        ActionName = actionName;
        SuccessMessage = successMessage;
    }

    public string Category { get; }
    public string ActionName { get; }
    public string SuccessMessage { get; }
    public string? FailureMessage { get; init; }
    public bool IncludeRequestData { get; init; } = true;
}
