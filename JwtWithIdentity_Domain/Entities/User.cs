using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNetCore.Identity;

namespace JwtWithIdentity.Models.Entities.Concretes;

public class User : IdentityUser
{
    public string Name { get; set; } = default!;
    public string Surname { get; set; } = default!;
    public DateTime BirthDate { get; set; }

    public ICollection<ToDoItem> ToDoItems { get; set; } = new List<ToDoItem>();
}