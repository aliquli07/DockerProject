using JwtWithIdentity_Domain.Common;
using JwtWithIdentity_Domain.Enums;

namespace JwtWithIdentity_Domain.Entities;

public class AppMedia : BaseEntity
{
    public string FileName { get; set; } = null!;
    public string ContentType { get; set; } = null!;
    public byte[] Data { get; set; } = Array.Empty<byte>();
    public long Size { get; set; }
    public MediaType MediaType { get; set; } = MediaType.Image;

    public ICollection<Category> Categories { get; set; } = new List<Category>();
}