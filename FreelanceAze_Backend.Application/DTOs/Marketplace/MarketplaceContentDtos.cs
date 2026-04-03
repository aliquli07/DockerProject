namespace FreelanceAze_Backend.Application.DTOs.Marketplace;

public class CategoryOverviewItemDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Emoji { get; set; } = string.Empty;
    public int ProjectCount { get; set; }
    public string AverageRate { get; set; } = "$0/hr";
    public List<string> Items { get; set; } = new();
}

public class MarketplaceTestimonialDto
{
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Metric { get; set; } = string.Empty;
    public string Quote { get; set; } = string.Empty;
    public string Quote2 { get; set; } = string.Empty;
}

public class FeaturedMemberDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Avatar { get; set; } = string.Empty;
    public string Banner { get; set; } = string.Empty;
    public decimal Rating { get; set; }
    public int Reviews { get; set; }
    public decimal HourlyRate { get; set; }
    public string Duration { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public List<string> Tools { get; set; } = new();
    public bool Featured { get; set; }
    public string Badge { get; set; } = string.Empty;
    public string Availability { get; set; } = string.Empty;
    public int CompletedProjects { get; set; }
    public bool IsSaved { get; set; }
}

public class FeaturedMembersResponseDto
{
    public List<FeaturedMemberDto> Items { get; set; } = new();
    public int Total { get; set; }
    public int Page { get; set; }
    public int Limit { get; set; }
}

public class ExploreMembersResponseDto
{
    public List<ExploreMemberRowDto> Items { get; set; } = new();
    public int TotalMembers { get; set; }
    public int TotalTasks { get; set; }
    public List<string> Categories { get; set; } = new();
    public List<string> Durations { get; set; } = new();
}

public class ExploreMemberRowDto
{
    public string UserId { get; set; } = string.Empty;
    public Guid? TalentProfileId { get; set; }
    public string ProfileSlug { get; set; } = string.Empty;
    public string ProfileActionLabel { get; set; } = "View profile";
    public string Name { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string AvatarUrl { get; set; } = string.Empty;
    public string BannerUrl { get; set; } = string.Empty;
    public string Country { get; set; } = "Remote";
    public string Badge { get; set; } = string.Empty;
    public string Availability { get; set; } = string.Empty;
    public string Bio { get; set; } = string.Empty;
    public decimal Rating { get; set; }
    public int Reviews { get; set; }
    public int CompletedProjects { get; set; }
    public int TaskCount { get; set; }
    public List<string> Skills { get; set; } = new();
    public List<ExploreMemberTaskCardDto> Tasks { get; set; } = new();
}

public class ExploreMemberTaskCardDto
{
    public Guid Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal BudgetAmount { get; set; }
    public string BudgetLabel { get; set; } = "$0";
    public string BudgetType { get; set; } = "Fixed Price";
    public string Timeline { get; set; } = "Flexible timeline";
    public string Summary { get; set; } = string.Empty;
    public string CoverImageUrl { get; set; } = string.Empty;
    public string PostedAt { get; set; } = string.Empty;
    public bool IsVerifiedOwner { get; set; }
}

public class SavedTalentResponseDto
{
    public Guid Id { get; set; }
    public bool IsSaved { get; set; }
}

public class PricingPlanDto
{
    public string Name { get; set; } = string.Empty;
    public decimal Monthly { get; set; }
    public decimal Yearly { get; set; }
    public string Description { get; set; } = string.Empty;
    public List<string> Features { get; set; } = new();
    public string? Badge { get; set; }
}

public class BlogSummaryDto
{
    public string Category { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public string ReadTime { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
}

public class LiveJobCardDto
{
    public Guid Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Budget { get; set; } = "$0";
    public string BudgetType { get; set; } = "Fixed Price";
    public string Timeline { get; set; } = "Flexible timeline";
    public string Summary { get; set; } = string.Empty;
    public string PostedAt { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public string OwnerLocation { get; set; } = string.Empty;
    public string OwnerAvatarUrl { get; set; } = string.Empty;
    public decimal OwnerRating { get; set; }
    public int OwnerReviewCount { get; set; }
    public string CoverImageUrl { get; set; } = string.Empty;
    public int ImageCount { get; set; }
    public bool OwnerVerified { get; set; }
}

public class TaskDetailDto
{
    public Guid Id { get; set; }
    public string OwnerUserId { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string DetailType { get; set; } = "member-service";
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Rating { get; set; }
    public int Reviews { get; set; }
    public int Sales { get; set; }
    public int Views { get; set; }
    public string Summary { get; set; } = string.Empty;
    public List<TaskPackageDto> Packages { get; set; } = new();
    public List<string> Gallery { get; set; } = new();
    public List<string> Highlights { get; set; } = new();
    public List<string> Overview { get; set; } = new();
    public List<TaskFaqDto> Faqs { get; set; } = new();
    public List<string> Tags { get; set; } = new();
    public List<string> Included { get; set; } = new();
    public List<TaskOwnerTaskDto> OwnerTasks { get; set; } = new();
    public string Avatar { get; set; } = string.Empty;
    public TaskReviewSnippetDto Review { get; set; } = new();
    public List<TaskReviewItemDto> ReviewThread { get; set; } = new();
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string HourlyRate { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public TaskContactDto Contact { get; set; } = new();
    public string Delivery { get; set; } = string.Empty;
    public List<string> Tools { get; set; } = new();
    public TaskSellerStatsDto SellerStats { get; set; } = new();
    public string PrimaryActionLabel { get; set; } = "Hire me for a task";
    public string SecondaryActionLabel { get; set; } = "Compare packages";
    public bool ShowComparePackages { get; set; } = true;
    public string ReviewSectionEyebrow { get; set; } = "Client reviews";
    public string ReviewSectionTitle { get; set; } = "Client reviews";
    public string ReviewCardTitle { get; set; } = "Highly recommend";
    public string OwnerCtaLabel { get; set; } = "View more profiles";
    public string TermsVersion { get; set; } = "v1";
    public string TermsSummary { get; set; } = "You must accept the current service terms before placing an order.";
}

public class TaskOwnerTaskDto
{
    public Guid Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string BudgetLabel { get; set; } = string.Empty;
    public string Timeline { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string CoverImageUrl { get; set; } = string.Empty;
    public bool IsCurrent { get; set; }
}

public class TaskPackageDto
{
    public string Key { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Delivery { get; set; } = string.Empty;
    public string Revisions { get; set; } = string.Empty;
}

public class TaskFaqDto
{
    public string Question { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
}

public class TaskReviewSnippetDto
{
    public string Author { get; set; } = string.Empty;
    public decimal Score { get; set; }
    public string TimeAgo { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
}

public class TaskReviewItemDto
{
    public Guid Id { get; set; }
    public string Author { get; set; } = string.Empty;
    public string Project { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string Status { get; set; } = string.Empty;
    public string CreatedAt { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;
    public List<TaskReviewItemDto> Replies { get; set; } = new();
}

public class TaskContactDto
{
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
}

public class TaskSellerStatsDto
{
    public int Sales { get; set; }
    public int RatingPercent { get; set; }
    public string DeliveryDays { get; set; } = string.Empty;
}

public class StartTaskConversationRequestDto
{
    public string PackageKey { get; set; } = string.Empty;
    public string Action { get; set; } = "hire";
    public bool TermsAccepted { get; set; }
    public string TermsVersion { get; set; } = string.Empty;
}

public class StartTaskConversationResponseDto
{
    public Guid ConversationId { get; set; }
    public Guid ProposalId { get; set; }
    public bool CreatedNewConversation { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string OrderNumber { get; set; } = string.Empty;
    public string DocumentStatus { get; set; } = string.Empty;
}
