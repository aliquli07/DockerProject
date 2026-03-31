using FluentValidation;
using FreelanceAze_Backend.Application.DTOs.Categories;
using FreelanceAze_Backend.Domain.Enums;

namespace FreelanceAze_Backend.Application.Validators;

public class CategoryFilterDtoValidator : AbstractValidator<CategoryFilterDto>
{
    public CategoryFilterDtoValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100);

        RuleFor(x => x.Status)
            .Must(value => string.IsNullOrWhiteSpace(value) ||
                           value.Equals("all", StringComparison.OrdinalIgnoreCase) ||
                           Enum.TryParse<CategoryStatus>(value, true, out _))
            .WithMessage("Category status filter is invalid.");
    }
}

public class CreateCategoryDtoValidator : AbstractValidator<CreateCategoryDto>
{
    public CreateCategoryDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Category name is required.")
            .MaximumLength(80);

        RuleFor(x => x.Slug)
            .MaximumLength(120)
            .When(x => !string.IsNullOrWhiteSpace(x.Slug));

        RuleFor(x => x.IconUrl)
            .MaximumLength(500)
            .When(x => !string.IsNullOrWhiteSpace(x.IconUrl));

        RuleFor(x => x.Status)
            .Must(value => string.IsNullOrWhiteSpace(value) || Enum.TryParse<CategoryStatus>(value, true, out _))
            .WithMessage("Category status is invalid.");
    }
}

public class UpdateCategoryDtoValidator : AbstractValidator<UpdateCategoryDto>
{
    public UpdateCategoryDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Category name is required.")
            .MaximumLength(80);

        RuleFor(x => x.Slug)
            .MaximumLength(120)
            .When(x => !string.IsNullOrWhiteSpace(x.Slug));

        RuleFor(x => x.IconUrl)
            .MaximumLength(500)
            .When(x => !string.IsNullOrWhiteSpace(x.IconUrl));

        RuleFor(x => x.Status)
            .IsInEnum();
    }
}

public class ChangeCategoryStatusDtoValidator : AbstractValidator<ChangeCategoryStatusDto>
{
    public ChangeCategoryStatusDtoValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum();
    }
}
