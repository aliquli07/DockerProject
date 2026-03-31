using FreelanceAze_Backend.Application.DTOs.Media;
using FreelanceAze_Backend.Domain.Enums;

namespace FreelanceAze_Backend.Application.Interfaces.Services.Media;

public interface IAppMediaService
{
    Task<UploadMediaResponseDto> UploadAsync(string fileName, string contentType, byte[] data, MediaType mediaType);
    Task<MediaFileDto?> GetFileAsync(Guid id);
    Task<bool> ExistsAsync(Guid id);
}