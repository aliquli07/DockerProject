using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FreelanceAze_Backend.Domain.Entities;
    public class Notifications
    {
    public Guid Id { get; set; }
    public string Name { get; set; }

    public DateTime Created { get; set; }

    public bool IsRead { get; set; }

    public string Heading { get; set; }

    public string Description { get; set; }
}
