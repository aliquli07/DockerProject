using FreelanceAze_Backend.Application.Common.Constants;
using FreelanceAze_Backend.Application.Common.Responses;
using FreelanceAze_Backend.Domain.Enums;
using FreelanceAze_Backend.Persistence.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FreelanceAze_Backend.Api.Areas.Admin.Controllers;

[Route("api/admin/dashboard")]
public class DashboardController : AdminAreaControllerBase
{
    private readonly AppDbContext _context;

    public DashboardController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [HttpGet("overview")]
    [AuditTrail("Admin / Dashboard", "dashboard məlumatlarının açılması", "Admin dashboard məlumatlarını açdı.", FailureMessage = "Dashboard məlumatlarını açmaq mümkün olmadı.", IncludeRequestData = false)]
    public async Task<IActionResult> GetOverview()
    {
        var recentUsers = await _context.Users
            .AsNoTracking()
            .OrderByDescending(user => user.CreatedAt)
            .Take(5)
            .Select(user => new
            {
                user.Id,
                FullName = (user.Name + " " + user.Surname).Trim(),
                user.Email,
                user.AvatarUrl,
                Status = user.Status.ToString(),
                VerificationStatus = user.VerificationStatus.ToString(),
                RegisteredAt = user.CreatedAt
            })
            .ToListAsync();

        var recentUserIds = recentUsers.Select(user => user.Id).ToList();

        var rolePairs = await (from userRole in _context.UserRoles.AsNoTracking()
                               join role in _context.Roles.AsNoTracking() on userRole.RoleId equals role.Id
                               where recentUserIds.Contains(userRole.UserId)
                               select new
                               {
                                   userRole.UserId,
                                   RoleName = role.Name
                               })
            .ToListAsync();

        var rolesByUserId = rolePairs
            .GroupBy(item => item.UserId)
            .ToDictionary(
                group => group.Key,
                group => RoleConstants.NormalizePrimaryRole(group.Select(item => item.RoleName)));

        var recentJobs = await _context.JobPosts
            .AsNoTracking()
            .Include(job => job.Category)
            .Include(job => job.User)
            .OrderByDescending(job => job.CreatedAt)
            .Take(5)
            .Select(job => new
            {
                job.Id,
                job.Title,
                CategoryName = job.Category.Name,
                OwnerName = (job.User.Name + " " + job.User.Surname).Trim(),
                Status = job.Status.ToString(),
                job.CoverImageUrl,
                job.CreatedAt
            })
            .ToListAsync();

        var payload = new
        {
            Totals = new
            {
                Users = await _context.Users.CountAsync(),
                VerifiedUsers = await _context.Users.CountAsync(user => user.VerificationStatus == UserVerificationStatus.Verified),
                PendingVerification = await _context.Users.CountAsync(user => user.VerificationStatus == UserVerificationStatus.Pending),
                Jobs = await _context.JobPosts.CountAsync(job => !job.IsDeleted),
                ActiveCategories = await _context.Categories.CountAsync(category => !category.IsDeleted && category.Status == CategoryStatus.Active),
                FeaturedTalent = await _context.TalentProfiles.CountAsync(talent => !talent.IsDeleted && talent.Status == TalentStatus.Active && talent.IsFeatured),
                ActivePackages = await _context.PricingPackages.CountAsync(package => !package.IsDeleted && package.Status == PackageStatus.Active),
                MediaItems = await _context.JobPostMedias.CountAsync(media => !media.IsDeleted)
            },
            RecentJobs = recentJobs,
            RecentUsers = recentUsers.Select(user => new
            {
                user.Id,
                user.FullName,
                user.Email,
                user.AvatarUrl,
                Role = rolesByUserId.TryGetValue(user.Id, out var role) ? role : RoleConstants.Client,
                user.Status,
                user.VerificationStatus,
                user.RegisteredAt
            }).ToList()
        };

        return Ok(ApiResponse<object>.Succeed(payload));
    }
}
