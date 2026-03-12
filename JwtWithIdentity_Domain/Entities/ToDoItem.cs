namespace JwtWithIdentity.Models.Entities.Concretes;

public class ToDoItem
{
    public int Id { get; set; }
    public string Title { get; set; } = default!;
    public string Description { get; set; } = default!;
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public string UserId { get; set; } = default!;
    public User User { get; set; } = default!;
}