using FluentValidation;
using FreelanceAze_Backend.Application.Common.ReferenceData;
using FreelanceAze_Backend.Application.DTOs.Profile;

namespace FreelanceAze_Backend.Application.Validators;

public class UpdateCurrentUserProfileRequestDtoValidator : AbstractValidator<UpdateCurrentUserProfileRequestDto>
{
    public UpdateCurrentUserProfileRequestDtoValidator()
    {
        RuleFor(x => x.FullName).MaximumLength(120).When(x => !string.IsNullOrWhiteSpace(x.FullName));
        RuleFor(x => x.Profession).MaximumLength(120).When(x => !string.IsNullOrWhiteSpace(x.Profession));
        RuleFor(x => x.Headline).MaximumLength(120).When(x => !string.IsNullOrWhiteSpace(x.Headline));
        RuleFor(x => x.Country)
            .Must(CountryPhoneCatalog.IsSupportedCountry)
            .WithMessage("Selected country is invalid.")
            .When(x => !string.IsNullOrWhiteSpace(x.Country));

        RuleFor(x => x.Location)
            .Must(CountryPhoneCatalog.IsSupportedCountry)
            .WithMessage("Selected country is invalid.")
            .When(x => !string.IsNullOrWhiteSpace(x.Location));

        RuleFor(x => x.PhoneNumber)
            .Must((request, phoneNumber) => CountryPhoneCatalog.IsPhoneNumberValidForCountry(
                request.Country ?? request.Location,
                phoneNumber))
            .WithMessage("Phone number does not match the selected country.")
            .When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber));

        RuleFor(x => x.HourlyRate).MaximumLength(40).When(x => !string.IsNullOrWhiteSpace(x.HourlyRate));
        RuleFor(x => x.Availability).MaximumLength(80).When(x => !string.IsNullOrWhiteSpace(x.Availability));
        RuleFor(x => x.ActivityStatus)
            .Must(value => string.IsNullOrWhiteSpace(value) ||
                           value.Equals("active", StringComparison.OrdinalIgnoreCase) ||
                           value.Equals("inactive", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Activity status is invalid.");
        RuleFor(x => x.Bio).MaximumLength(1500).When(x => !string.IsNullOrWhiteSpace(x.Bio));
        RuleFor(x => x.AvatarUrl).MaximumLength(500).When(x => !string.IsNullOrWhiteSpace(x.AvatarUrl));
        RuleFor(x => x.BannerUrl).MaximumLength(500).When(x => !string.IsNullOrWhiteSpace(x.BannerUrl));

        RuleFor(x => x.Skills)
            .Must(skills => skills is null || skills.Count <= 20)
            .WithMessage("You can add up to 20 skills.");

        RuleForEach(x => x.Skills!)
            .NotEmpty()
            .MaximumLength(50)
            .When(x => x.Skills is { Count: > 0 });
    }
}

public class UpdateProfileListingStatusRequestDtoValidator : AbstractValidator<UpdateProfileListingStatusRequestDto>
{
    public UpdateProfileListingStatusRequestDtoValidator()
    {
        RuleFor(x => x.Status)
            .NotEmpty()
            .Must(value => value.Equals("active", StringComparison.OrdinalIgnoreCase)
                           || value.Equals("paused", StringComparison.OrdinalIgnoreCase)
                           || value.Equals("draft", StringComparison.OrdinalIgnoreCase)
                           || value.Equals("completed", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Listing status is invalid.");
    }
}

public class UpdateProfileProposalStatusRequestDtoValidator : AbstractValidator<UpdateProfileProposalStatusRequestDto>
{
    public UpdateProfileProposalStatusRequestDtoValidator()
    {
        RuleFor(x => x.Status)
            .NotEmpty()
            .Must(value => value.Equals("pending", StringComparison.OrdinalIgnoreCase)
                           || value.Equals("shortlisted", StringComparison.OrdinalIgnoreCase)
                           || value.Equals("accepted", StringComparison.OrdinalIgnoreCase)
                           || value.Equals("rejected", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Proposal status is invalid.");
    }
}

public class MarkProfileNotificationReadRequestDtoValidator : AbstractValidator<MarkProfileNotificationReadRequestDto>
{
    public MarkProfileNotificationReadRequestDtoValidator()
    {
        RuleFor(x => x.IsRead)
            .Must(value => !value.HasValue || value.Value)
            .WithMessage("Notifications can only be marked as read.");
    }
}

public class MarkProfileMessageReadRequestDtoValidator : AbstractValidator<MarkProfileMessageReadRequestDto>
{
    public MarkProfileMessageReadRequestDtoValidator()
    {
        RuleFor(x => x.IsRead)
            .Must(value => !value.HasValue || value.Value)
            .WithMessage("Messages can only be marked as read.");
    }
}
