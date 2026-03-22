namespace JwtWithIdentity_Application.DTOs.Media;

public class MediaFileDto
{
    public byte[] Data { get; set; } = Array.Empty<byte>();
    public string ContentType { get; set; } = null!;
    public string FileName { get; set; } = null!;
}