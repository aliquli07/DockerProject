namespace JwtWithIdentity.Models.Entities.Concretes;

namespace JwtWithIdentity_Domain.Entities;

public class ToDoItem
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Category { get; set; }
    public string Description { get; set; }
    public string BudgetType{ get; set; }
    public string imgpath { get; set; }
    public DateTime CreatedAt { get; set; }
    public TimeSpan ProjectLength { get; set; }
}
