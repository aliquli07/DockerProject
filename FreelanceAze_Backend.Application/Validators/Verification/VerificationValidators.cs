using FluentValidation;
using FreelanceAze_Backend.Application.DTOs.Verification;

namespace FreelanceAze_Backend.Application.Validators;

public class CreateVerificationTicketRequestDtoValidator : AbstractValidator<CreateVerificationTicketRequestDto>
{
    public CreateVerificationTicketRequestDtoValidator()
    {
        RuleFor(x => x.Subject)
            .NotEmpty().WithMessage("Subject is required.")
            .MaximumLength(160);

        RuleFor(x => x.Message)
            .NotEmpty().WithMessage("Message is required.")
            .MaximumLength(2000);

        RuleFor(x => x.PortfolioUrl)
            .Must(BeValidUrl)
            .When(x => !string.IsNullOrWhiteSpace(x.PortfolioUrl))
            .WithMessage("Portfolio URL is invalid.");
    }

    private static bool BeValidUrl(string? value)
    {
        return Uri.TryCreate(value, UriKind.Absolute, out var uri)
               && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    }
}

public class ReviewVerificationTicketRequestDtoValidator : AbstractValidator<ReviewVerificationTicketRequestDto>
{
    public ReviewVerificationTicketRequestDtoValidator()
    {
        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("Review status is required.")
            .Must(value =>
                value.Equals("approved", StringComparison.OrdinalIgnoreCase) ||
                value.Equals("rejected", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Review status must be either approved or rejected.");

        RuleFor(x => x.AdminNote)
            .MaximumLength(1000)
            .When(x => !string.IsNullOrWhiteSpace(x.AdminNote));
    }
}
