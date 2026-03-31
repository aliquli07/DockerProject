using FluentValidation;
using FreelanceAze_Backend.Application.Common.ReferenceData;
using FreelanceAze_Backend.Application.DTOs.Job;
using FreelanceAze_Backend.Application.DTOs.Pricing;
using FreelanceAze_Backend.Application.DTOs.Talent;
using FreelanceAze_Backend.Application.DTOs.Users;

namespace FreelanceAze_Backend.Application.Validators;

public class AdminUserFilterDtoValidator : AbstractValidator<AdminUserFilterDto>
{
    public AdminUserFilterDtoValidator()
    {
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);

        RuleFor(x => x.Role)
            .Must(value => ValidationRuleHelpers.IsNullOrAnyOf(value, "all", "client", "member", "admin"))
            .WithMessage("User role filter is invalid.");

        RuleFor(x => x.Status)
            .Must(value => ValidationRuleHelpers.IsNullOrAnyOf(value, "all", "active", "blocked", "pending"))
            .WithMessage("User status filter is invalid.");

        RuleFor(x => x.VerificationStatus)
            .Must(value => ValidationRuleHelpers.IsNullOrAnyOf(value, "all", "unverified", "pending", "verified", "rejected"))
            .WithMessage("Verification status filter is invalid.");
    }
}

public class UpdateAdminUserRequestDtoValidator : AbstractValidator<UpdateAdminUserRequestDto>
{
    public UpdateAdminUserRequestDtoValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.UserName).NotEmpty().MinimumLength(3).MaximumLength(50);
        RuleFor(x => x.Status)
            .Must(value => ValidationRuleHelpers.IsNullOrAnyOf(value, "active", "blocked", "pending"))
            .WithMessage("User status is invalid.");
        RuleFor(x => x.Country)
            .Must(CountryPhoneCatalog.IsSupportedCountry)
            .WithMessage("Selected country is invalid.")
            .When(x => !string.IsNullOrWhiteSpace(x.Country));

        RuleFor(x => x.Country)
            .NotEmpty()
            .WithMessage("Country is required when a phone number is provided.")
            .When(x => !string.IsNullOrWhiteSpace(x.Phone));

        RuleFor(x => x.Phone)
            .Must((request, phoneNumber) => CountryPhoneCatalog.IsPhoneNumberValidForCountry(request.Country, phoneNumber))
            .WithMessage("Phone number does not match the selected country.")
            .When(x => !string.IsNullOrWhiteSpace(x.Phone));

        RuleFor(x => x.Bio).MaximumLength(1500).When(x => !string.IsNullOrWhiteSpace(x.Bio));
        RuleFor(x => x.AvatarUrl).MaximumLength(500).When(x => !string.IsNullOrWhiteSpace(x.AvatarUrl));
    }
}

public class ChangeAdminUserStatusRequestDtoValidator : AbstractValidator<ChangeAdminUserStatusRequestDto>
{
    public ChangeAdminUserStatusRequestDtoValidator()
    {
        RuleFor(x => x.Status)
            .Must(value => ValidationRuleHelpers.IsNullOrAnyOf(value, "active", "blocked", "pending"))
            .WithMessage("User status is invalid.");
    }
}

public class UpdateAdminUserAvatarRequestDtoValidator : AbstractValidator<UpdateAdminUserAvatarRequestDto>
{
    public UpdateAdminUserAvatarRequestDtoValidator()
    {
        RuleFor(x => x.AvatarUrl).NotEmpty().MaximumLength(500);
    }
}

public class UpdateAdminUserPasswordRequestDtoValidator : AbstractValidator<UpdateAdminUserPasswordRequestDto>
{
    public UpdateAdminUserPasswordRequestDtoValidator()
    {
        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage("New password is required.")
            .MinimumLength(6).WithMessage("New password must be at least 6 characters.");

        RuleFor(x => x.ConfirmPassword)
            .Equal(x => x.NewPassword)
            .WithMessage("Password confirmation does not match.");
    }
}

public class AdminJobFilterDtoValidator : AbstractValidator<AdminJobFilterDto>
{
    public AdminJobFilterDtoValidator()
    {
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.Status)
            .Must(value => ValidationRuleHelpers.IsNullOrAnyOf(value, "all", "active", "pending", "closed"))
            .WithMessage("Job status filter is invalid.");
    }
}

public class UpdateAdminJobRequestDtoValidator : AbstractValidator<UpdateAdminJobRequestDto>
{
    public UpdateAdminJobRequestDtoValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(160);
        RuleFor(x => x.CategoryId).NotEmpty();
        RuleFor(x => x.Budget).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Status)
            .Must(value => ValidationRuleHelpers.IsNullOrAnyOf(value, "active", "pending", "closed"))
            .WithMessage("Job status is invalid.");
        RuleFor(x => x.Visibility)
            .Must(value => ValidationRuleHelpers.IsNullOrAnyOf(value, "visible", "hidden"))
            .WithMessage("Job visibility is invalid.");
        RuleFor(x => x.Description).NotEmpty().MaximumLength(3000);
        RuleFor(x => x.CoverImageUrl).MaximumLength(500).When(x => !string.IsNullOrWhiteSpace(x.CoverImageUrl));
        RuleForEach(x => x.Media).SetValidator(new UpdateAdminJobMediaItemDtoValidator());
    }
}

public class UpdateAdminJobMediaItemDtoValidator : AbstractValidator<UpdateAdminJobMediaItemDto>
{
    public UpdateAdminJobMediaItemDtoValidator()
    {
        RuleFor(x => x.Url).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Type)
            .Must(value => ValidationRuleHelpers.IsNullOrAnyOf(value, "image", "video", "document"))
            .WithMessage("Media type is invalid.");
        RuleFor(x => x.SortOrder).GreaterThanOrEqualTo(0);
    }
}

public class ChangeAdminJobStatusRequestDtoValidator : AbstractValidator<ChangeAdminJobStatusRequestDto>
{
    public ChangeAdminJobStatusRequestDtoValidator()
    {
        RuleFor(x => x.Status)
            .Must(value => ValidationRuleHelpers.IsNullOrAnyOf(value, "active", "pending", "closed"))
            .WithMessage("Job status is invalid.");
    }
}

public class ChangeAdminJobVisibilityRequestDtoValidator : AbstractValidator<ChangeAdminJobVisibilityRequestDto>
{
    public ChangeAdminJobVisibilityRequestDtoValidator()
    {
        RuleFor(x => x.Visibility)
            .Must(value => ValidationRuleHelpers.IsNullOrAnyOf(value, "visible", "hidden"))
            .WithMessage("Job visibility is invalid.");
    }
}

public class AddAdminJobMediaRequestDtoValidator : AbstractValidator<AddAdminJobMediaRequestDto>
{
    public AddAdminJobMediaRequestDtoValidator()
    {
        RuleFor(x => x.Url).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Type)
            .Must(value => ValidationRuleHelpers.IsNullOrAnyOf(value, "image", "video", "document"))
            .WithMessage("Media type is invalid.");
    }
}

public class ReorderAdminJobMediaRequestDtoValidator : AbstractValidator<ReorderAdminJobMediaRequestDto>
{
    public ReorderAdminJobMediaRequestDtoValidator()
    {
        RuleFor(x => x.MediaIds)
            .NotNull()
            .Must(ids => ids.Count > 0)
            .WithMessage("At least one media id is required.");
    }
}

public class AdminTalentFilterDtoValidator : AbstractValidator<AdminTalentFilterDto>
{
    public AdminTalentFilterDtoValidator()
    {
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.Status)
            .Must(value => ValidationRuleHelpers.IsNullOrAnyOf(value, "all", "active", "inactive"))
            .WithMessage("Talent status filter is invalid.");
        RuleFor(x => x.Featured)
            .Must(value => ValidationRuleHelpers.IsNullOrAnyOf(value, "all", "featured", "regular"))
            .WithMessage("Talent featured filter is invalid.");
    }
}

public class CreateAdminTalentRequestDtoValidator : AbstractValidator<CreateAdminTalentRequestDto>
{
    public CreateAdminTalentRequestDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(120);
        RuleFor(x => x.Title).NotEmpty().MaximumLength(120);
        RuleFor(x => x)
            .Must(x => !string.IsNullOrWhiteSpace(x.Skill) || !string.IsNullOrWhiteSpace(x.CategoryName))
            .WithMessage("Either a main skill or a category name must be provided.");
        RuleFor(x => x.Skill).MaximumLength(100).When(x => !string.IsNullOrWhiteSpace(x.Skill));
        RuleFor(x => x.CategoryName).MaximumLength(100).When(x => !string.IsNullOrWhiteSpace(x.CategoryName));
        RuleFor(x => x.Rating).InclusiveBetween(0, 5);
        RuleFor(x => x.Status)
            .Must(value => ValidationRuleHelpers.IsNullOrAnyOf(value, "active", "inactive"))
            .WithMessage("Talent status is invalid.");
        RuleFor(x => x.ImageUrl).MaximumLength(500).When(x => !string.IsNullOrWhiteSpace(x.ImageUrl));
        RuleFor(x => x.Bio).MaximumLength(1500).When(x => !string.IsNullOrWhiteSpace(x.Bio));
    }
}

public class UpdateAdminTalentRequestDtoValidator : AbstractValidator<UpdateAdminTalentRequestDto>
{
    public UpdateAdminTalentRequestDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(120);
        RuleFor(x => x.Title).NotEmpty().MaximumLength(120);
        RuleFor(x => x)
            .Must(x => !string.IsNullOrWhiteSpace(x.Skill) || !string.IsNullOrWhiteSpace(x.CategoryName))
            .WithMessage("Either a main skill or a category name must be provided.");
        RuleFor(x => x.Skill).MaximumLength(100).When(x => !string.IsNullOrWhiteSpace(x.Skill));
        RuleFor(x => x.CategoryName).MaximumLength(100).When(x => !string.IsNullOrWhiteSpace(x.CategoryName));
        RuleFor(x => x.Rating).InclusiveBetween(0, 5);
        RuleFor(x => x.Status)
            .Must(value => ValidationRuleHelpers.IsNullOrAnyOf(value, "active", "inactive"))
            .WithMessage("Talent status is invalid.");
        RuleFor(x => x.ImageUrl).MaximumLength(500).When(x => !string.IsNullOrWhiteSpace(x.ImageUrl));
        RuleFor(x => x.Bio).MaximumLength(1500).When(x => !string.IsNullOrWhiteSpace(x.Bio));
    }
}

public class ChangeAdminTalentStatusRequestDtoValidator : AbstractValidator<ChangeAdminTalentStatusRequestDto>
{
    public ChangeAdminTalentStatusRequestDtoValidator()
    {
        RuleFor(x => x.Status)
            .Must(value => ValidationRuleHelpers.IsNullOrAnyOf(value, "active", "inactive"))
            .WithMessage("Talent status is invalid.");
    }
}

public class UpdateAdminTalentAvatarRequestDtoValidator : AbstractValidator<UpdateAdminTalentAvatarRequestDto>
{
    public UpdateAdminTalentAvatarRequestDtoValidator()
    {
        RuleFor(x => x.ImageUrl).NotEmpty().MaximumLength(500);
    }
}

public class AdminPricingFilterDtoValidator : AbstractValidator<AdminPricingFilterDto>
{
    public AdminPricingFilterDtoValidator()
    {
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.Status)
            .Must(value => ValidationRuleHelpers.IsNullOrAnyOf(value, "all", "active", "inactive"))
            .WithMessage("Pricing status filter is invalid.");
    }
}

public class CreateAdminPricingRequestDtoValidator : AbstractValidator<CreateAdminPricingRequestDto>
{
    public CreateAdminPricingRequestDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(120);
        RuleFor(x => x.Price).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Badge).MaximumLength(60).When(x => !string.IsNullOrWhiteSpace(x.Badge));
        RuleFor(x => x.Status)
            .Must(value => ValidationRuleHelpers.IsNullOrAnyOf(value, "active", "inactive"))
            .WithMessage("Pricing status is invalid.");
        RuleFor(x => x.Features)
            .Must(features => features is not null && features.Count > 0)
            .WithMessage("At least one pricing feature is required.");
        RuleForEach(x => x.Features)
            .NotEmpty()
            .MaximumLength(160);
    }
}

public class UpdateAdminPricingRequestDtoValidator : AbstractValidator<UpdateAdminPricingRequestDto>
{
    public UpdateAdminPricingRequestDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(120);
        RuleFor(x => x.Price).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Badge).MaximumLength(60).When(x => !string.IsNullOrWhiteSpace(x.Badge));
        RuleFor(x => x.Status)
            .Must(value => ValidationRuleHelpers.IsNullOrAnyOf(value, "active", "inactive"))
            .WithMessage("Pricing status is invalid.");
        RuleFor(x => x.Features)
            .Must(features => features is not null && features.Count > 0)
            .WithMessage("At least one pricing feature is required.");
        RuleForEach(x => x.Features)
            .NotEmpty()
            .MaximumLength(160);
    }
}

internal static class ValidationRuleHelpers
{
    public static bool IsNullOrAnyOf(string? value, params string[] allowedValues)
    {
        return string.IsNullOrWhiteSpace(value) ||
               allowedValues.Any(allowedValue => allowedValue.Equals(value, StringComparison.OrdinalIgnoreCase));
    }
}
