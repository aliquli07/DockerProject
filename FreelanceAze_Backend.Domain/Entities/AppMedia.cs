using FreelanceAze_Backend.Domain.Common;
using FreelanceAze_Backend.Domain.Enums;

namespace FreelanceAze_Backend.Domain.Entities;

public class AppMedia : BaseEntity
{
    public string FileName { get; set; } = null!;
    public string ContentType { get; set; } = null!;
    public byte[] Data { get; set; } = Array.Empty<byte>();
    public long Size { get; set; }
    public MediaType MediaType { get; set; } = MediaType.Image;

    public ICollection<Category> Categories { get; set; } = new List<Category>();
}