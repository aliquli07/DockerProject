using JwtWithIdentity_Application.DTOs.Media;
using JwtWithIdentity_Domain.Enums;

namespace JwtWithIdentity_Application.Interfaces.Services.Media;

public interface IAppMediaService
{
    Task<UploadMediaResponseDto> UploadAsync(string fileName, string contentType, byte[] data, MediaType mediaType);
    Task<MediaFileDto?> GetFileAsync(Guid id);
    Task<bool> ExistsAsync(Guid id);
}