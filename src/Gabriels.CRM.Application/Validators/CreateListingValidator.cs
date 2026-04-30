using FluentValidation;
using Gabriels.CRM.Application.Commands.Listings;

namespace Gabriels.CRM.Application.Validators;

public sealed class CreateListingValidator : AbstractValidator<CreateListingCommand>
{
    public CreateListingValidator()
    {
        RuleFor(x => x.MlsNumber)
            .NotEmpty().WithMessage("MLS number is required.")
            .MaximumLength(50).WithMessage("MLS number cannot exceed 50 characters.");

        RuleFor(x => x.IdWebsite)
            .GreaterThan(0).WithMessage("A valid website is required.");

        RuleFor(x => x.ListPrice)
            .GreaterThan(0).WithMessage("List price must be greater than zero.")
            .When(x => x.ListPrice.HasValue);

        RuleFor(x => x.Bedrooms)
            .GreaterThanOrEqualTo(0).WithMessage("Bedrooms cannot be negative.")
            .When(x => x.Bedrooms.HasValue);

        RuleFor(x => x.Bathrooms)
            .GreaterThanOrEqualTo(0).WithMessage("Bathrooms cannot be negative.")
            .When(x => x.Bathrooms.HasValue);

        RuleFor(x => x.SqFt)
            .GreaterThan(0).WithMessage("Square footage must be greater than zero.")
            .When(x => x.SqFt.HasValue);

        RuleFor(x => x.ListDate)
            .LessThanOrEqualTo(DateTime.UtcNow.AddDays(365)).WithMessage("List date cannot be more than 1 year in the future.")
            .When(x => x.ListDate.HasValue);
    }
}
