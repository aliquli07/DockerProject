using FreelanceAze_Backend.Application.Common.Responses;
using FreelanceAze_Backend.Application.DTOs.Job;
using FreelanceAze_Backend.Application.Interfaces.Repositories;
using FreelanceAze_Backend.Application.Interfaces.Services.Jobs;
using FreelanceAze_Backend.Domain.Entities;
using FreelanceAze_Backend.Domain.Enums;

namespace FreelanceAze_Backend.Application.Services.Jobs;

public class JobService : IJobService
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IJobRepository _jobRepository;
    private readonly IUnitOfWork _unitOfWork;

    public JobService(IJobRepository jobRepository, ICategoryRepository categoryRepository, IUnitOfWork unitOfWork)
    {
        _jobRepository = jobRepository;
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResultDto<AdminJobDto>> GetAllAsync(AdminJobFilterDto request)
    {
        var jobs = await _jobRepository.GetAllAsync(request.Search, request.CategoryId, request.Status);
        var mappedItems = jobs.Select(Map).ToList();
        var page = request.Page <= 0 ? 1 : request.Page;
        var pageSize = request.PageSize <= 0 ? 10 : request.PageSize;

        return PagedResultDto<AdminJobDto>.Create(
            mappedItems.Skip((page - 1) * pageSize).Take(pageSize),
            page,
            pageSize,
            mappedItems.Count);
    }

    public async Task<AdminJobDto?> GetByIdAsync(Guid id)
    {
        var job = await _jobRepository.GetByIdAsync(id);
        return job is null ? null : Map(job);
    }

    public async Task<AdminJobDto> UpdateAsync(Guid id, UpdateAdminJobRequestDto request)
    {
        var job = await _jobRepository.GetByIdForUpdateAsync(id)
            ?? throw new KeyNotFoundException("Job not found.");

        var category = await _categoryRepository.GetByIdAsync(request.CategoryId)
            ?? throw new KeyNotFoundException("Category not found.");

        job.Title = request.Title.Trim();
        job.Description = request.Description.Trim();
        job.Budget = request.Budget;
        job.CategoryId = category.Id;
        job.CoverImageUrl = Normalize(request.CoverImageUrl);
        job.Status = ParseJobStatus(request.Status);
        job.Visibility = ParseJobVisibility(request.Visibility);

        SyncMedia(job, request.Media);

        _jobRepository.Update(job);
        await _unitOfWork.CommitAsync();

        var updated = await _jobRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Job not found.");

        return Map(updated);
    }

    public async Task<AdminJobDto> ChangeStatusAsync(Guid id, ChangeAdminJobStatusRequestDto request)
    {
        var job = await _jobRepository.GetByIdForUpdateAsync(id)
            ?? throw new KeyNotFoundException("Job not found.");

        job.Status = ParseJobStatus(request.Status);

        _jobRepository.Update(job);
        await _unitOfWork.CommitAsync();

        return Map(job);
    }

    public async Task<AdminJobDto> ChangeVisibilityAsync(Guid id, ChangeAdminJobVisibilityRequestDto request)
    {
        var job = await _jobRepository.GetByIdForUpdateAsync(id)
            ?? throw new KeyNotFoundException("Job not found.");

        job.Visibility = ParseJobVisibility(request.Visibility);

        _jobRepository.Update(job);
        await _unitOfWork.CommitAsync();

        return Map(job);
    }

    public async Task<AdminJobDto> AddMediaAsync(Guid id, AddAdminJobMediaRequestDto request)
    {
        var job = await _jobRepository.GetByIdForUpdateAsync(id)
            ?? throw new KeyNotFoundException("Job not found.");

        if (request.IsPrimary)
        {
            foreach (var mediaItem in job.MediaItems.Where(item => !item.IsDeleted))
            {
                mediaItem.IsPrimary = false;
            }
        }

        var nextSortOrder = job.MediaItems
            .Where(item => !item.IsDeleted)
            .Select(item => item.SortOrder)
            .DefaultIfEmpty(0)
            .Max() + 1;

        job.MediaItems.Add(new JobPostMedia
        {
            JobPostId = job.Id,
            FileName = BuildFileName(request.Url),
            FileUrl = request.Url.Trim(),
            FileType = ParseMediaType(request.Type),
            IsPrimary = request.IsPrimary || !job.MediaItems.Any(item => !item.IsDeleted),
            SortOrder = nextSortOrder
        });

        _jobRepository.Update(job);
        await _unitOfWork.CommitAsync();

        return Map(job);
    }

    public async Task<AdminJobDto> SetPrimaryMediaAsync(Guid id, Guid mediaId)
    {
        var job = await _jobRepository.GetByIdForUpdateAsync(id)
            ?? throw new KeyNotFoundException("Job not found.");

        var media = job.MediaItems.FirstOrDefault(item => !item.IsDeleted && item.Id == mediaId)
            ?? throw new KeyNotFoundException("Media not found.");

        foreach (var mediaItem in job.MediaItems.Where(item => !item.IsDeleted))
        {
            mediaItem.IsPrimary = mediaItem.Id == media.Id;
        }

        job.CoverImageUrl = media.FileUrl;

        _jobRepository.Update(job);
        await _unitOfWork.CommitAsync();

        return Map(job);
    }

    public async Task<AdminJobDto> ReorderMediaAsync(Guid id, ReorderAdminJobMediaRequestDto request)
    {
        var job = await _jobRepository.GetByIdForUpdateAsync(id)
            ?? throw new KeyNotFoundException("Job not found.");

        var orderLookup = request.MediaIds
            .Select((mediaId, index) => new { mediaId, SortOrder = index + 1 })
            .ToDictionary(item => item.mediaId, item => item.SortOrder);

        foreach (var mediaItem in job.MediaItems.Where(item => !item.IsDeleted))
        {
            if (orderLookup.TryGetValue(mediaItem.Id, out var sortOrder))
                mediaItem.SortOrder = sortOrder;
        }

        _jobRepository.Update(job);
        await _unitOfWork.CommitAsync();

        return Map(job);
    }

    public async Task DeleteMediaAsync(Guid id, Guid mediaId)
    {
        var job = await _jobRepository.GetByIdForUpdateAsync(id)
            ?? throw new KeyNotFoundException("Job not found.");

        var media = job.MediaItems.FirstOrDefault(item => !item.IsDeleted && item.Id == mediaId)
            ?? throw new KeyNotFoundException("Media not found.");

        media.IsDeleted = true;
        media.IsPrimary = false;

        var firstActiveMedia = job.MediaItems
            .Where(item => !item.IsDeleted)
            .OrderBy(item => item.SortOrder)
            .FirstOrDefault();

        if (firstActiveMedia is not null)
        {
            firstActiveMedia.IsPrimary = true;
            job.CoverImageUrl = firstActiveMedia.FileUrl;
        }
        else
        {
            job.CoverImageUrl = null;
        }

        _jobRepository.Update(job);
        await _unitOfWork.CommitAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var job = await _jobRepository.GetByIdForUpdateAsync(id)
            ?? throw new KeyNotFoundException("Job not found.");

        _jobRepository.SoftDelete(job);
        await _unitOfWork.CommitAsync();
    }

    private static AdminJobDto Map(JobPost job)
    {
        var ownerName = $"{job.User?.Name} {job.User?.Surname}".Trim();

        var mediaItems = job.MediaItems
            .Where(item => !item.IsDeleted)
            .OrderBy(item => item.SortOrder)
            .Select(item => new AdminJobMediaDto
            {
                Id = item.Id,
                Url = item.FileUrl,
                Type = item.FileType.ToString().ToLowerInvariant(),
                IsPrimary = item.IsPrimary,
                SortOrder = item.SortOrder
            })
            .ToList();

        return new AdminJobDto
        {
            Id = job.Id,
            Title = job.Title,
            CategoryId = job.CategoryId,
            CategoryName = job.Category?.Name ?? "General",
            Budget = job.Budget,
            OwnerId = job.UserId,
            OwnerName = string.IsNullOrWhiteSpace(ownerName) ? job.User?.UserName ?? "Client" : ownerName,
            Status = job.Status.ToString(),
            Visibility = job.Visibility.ToString(),
            Description = job.Description,
            CoverImageUrl = mediaItems.FirstOrDefault(item => item.IsPrimary)?.Url ?? job.CoverImageUrl,
            Media = mediaItems,
            Tags = new List<string>(),
            CreatedAt = job.CreatedAt
        };
    }

    private static void SyncMedia(JobPost job, IEnumerable<UpdateAdminJobMediaItemDto> items)
    {
        var incomingItems = items?.ToList() ?? new List<UpdateAdminJobMediaItemDto>();
        var incomingIds = incomingItems
            .Select(item => TryParseGuid(item.Id))
            .Where(item => item.HasValue)
            .Select(item => item!.Value)
            .ToHashSet();

        foreach (var existingMedia in job.MediaItems.Where(item => !item.IsDeleted))
        {
            if (!incomingIds.Contains(existingMedia.Id))
            {
                existingMedia.IsDeleted = true;
                existingMedia.IsPrimary = false;
            }
        }

        foreach (var item in incomingItems.OrderBy(item => item.SortOrder))
        {
            var parsedId = TryParseGuid(item.Id);
            var existingMedia = parsedId.HasValue
                ? job.MediaItems.FirstOrDefault(media => !media.IsDeleted && media.Id == parsedId.Value)
                : null;

            if (existingMedia is null)
            {
                job.MediaItems.Add(new JobPostMedia
                {
                    JobPostId = job.Id,
                    FileName = BuildFileName(item.Url),
                    FileUrl = item.Url.Trim(),
                    FileType = ParseMediaType(item.Type),
                    IsPrimary = item.IsPrimary,
                    SortOrder = item.SortOrder
                });
                continue;
            }

            existingMedia.FileName = BuildFileName(item.Url);
            existingMedia.FileUrl = item.Url.Trim();
            existingMedia.FileType = ParseMediaType(item.Type);
            existingMedia.IsPrimary = item.IsPrimary;
            existingMedia.SortOrder = item.SortOrder;
        }

        var activeMedia = job.MediaItems
            .Where(item => !item.IsDeleted)
            .OrderBy(item => item.SortOrder)
            .ToList();

        if (activeMedia.Count > 0 && !activeMedia.Any(item => item.IsPrimary))
            activeMedia[0].IsPrimary = true;

        job.CoverImageUrl = activeMedia.FirstOrDefault(item => item.IsPrimary)?.FileUrl ?? job.CoverImageUrl;
    }

    private static string BuildFileName(string url)
    {
        if (Uri.TryCreate(url, UriKind.Absolute, out var absoluteUri))
            return Path.GetFileName(absoluteUri.LocalPath);

        return Path.GetFileName(url);
    }

    private static Guid? TryParseGuid(string? value)
    {
        return Guid.TryParse(value, out var parsedId) ? parsedId : null;
    }

    private static MediaType ParseMediaType(string? rawType)
    {
        return Enum.TryParse<MediaType>(rawType, true, out var mediaType)
            ? mediaType
            : MediaType.Image;
    }

    private static JobStatus ParseJobStatus(string? rawStatus)
    {
        if (Enum.TryParse<JobStatus>(rawStatus, true, out var status))
            return status;

        throw new InvalidOperationException("Job status is invalid.");
    }

    private static JobVisibility ParseJobVisibility(string? rawVisibility)
    {
        if (Enum.TryParse<JobVisibility>(rawVisibility, true, out var visibility))
            return visibility;

        throw new InvalidOperationException("Job visibility is invalid.");
    }

    private static string? Normalize(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
