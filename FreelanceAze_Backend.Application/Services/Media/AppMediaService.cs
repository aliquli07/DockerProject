using FreelanceAze_Backend.Application.DTOs.Media;
using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Application.Interfaces.Services.Media;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Domain.Enums;

namespace FreelanceAze_Backend.Application.Services.Media;

public class AppMediaService : IAppMediaService
{
    private readonly IAppMediaRepository _appMediaRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AppMediaService(IAppMediaRepository appMediaRepository, IUnitOfWork unitOfWork)
    {
        _appMediaRepository = appMediaRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<UploadMediaResponseDto> UploadAsync(string fileName, string contentType, byte[] data, MediaType mediaType)
    {
        if (data.Length == 0)
            throw new InvalidOperationException("File is empty.");

        var allowedContentTypes = new[]
        {
            "image/jpeg",
            "image/png",
            "image/webp"
        };

        if (!allowedContentTypes.Contains(contentType.ToLower()))
            throw new InvalidOperationException("Only jpeg, png and webp images are allowed.");

        if (data.Length > 2 * 1024 * 1024)
            throw new InvalidOperationException("Image size cannot exceed 2 MB.");

        var media = new AppMedia
        {
            FileName = fileName,
            ContentType = contentType,
            Data = data,
            Size = data.Length,
            MediaType = mediaType
        };

        await _appMediaRepository.AddAsync(media);
        await _unitOfWork.CommitAsync();

        return new UploadMediaResponseDto
        {
            Id = media.Id,
            FileName = media.FileName,
            ContentType = media.ContentType,
            Size = media.Size,
            Url = $"/api/media/{media.Id}"
        };
    }

    public async Task<MediaFileDto?> GetFileAsync(Guid id)
    {
        var media = await _appMediaRepository.GetByIdAsync(id);

        if (media is null)
            return null;

        return new MediaFileDto
        {
            Data = media.Data,
            ContentType = media.ContentType,
            FileName = media.FileName
        };
    }

    public Task<bool> ExistsAsync(Guid id)
    {
        return _appMediaRepository.ExistsAsync(id);
    }
}