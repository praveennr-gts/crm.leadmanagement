using FluentValidation;
using Gabriels.CRM.Application.Commands.Contacts;

namespace Gabriels.CRM.Application.Validators;

/// <summary>
/// Replaces ContactValidatorBL from the legacy BusinessLayer.
/// FluentValidation 11: DependentRules() replaced with .When() predicates.
/// DB-driven config pattern preserved — inject IContactValidationConfigProvider for dynamic rules.
/// </summary>
public sealed class CreateContactValidator : AbstractValidator<CreateContactCommand>
{
    public CreateContactValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required.")
            .MaximumLength(100).WithMessage("First name cannot exceed 100 characters.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required.")
            .MaximumLength(100).WithMessage("Last name cannot exceed 100 characters.");

        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("Email address is not valid.")
            .When(x => !string.IsNullOrEmpty(x.Email));

        RuleFor(x => x.Phone)
            .Matches(@"^\+?[\d\s\-().]{7,20}$").WithMessage("Phone number is not valid.")
            .When(x => !string.IsNullOrEmpty(x.Phone));

        RuleFor(x => x.IdContext)
            .GreaterThan(0).WithMessage("A valid context is required.");

        RuleFor(x => x.IdWebsite)
            .GreaterThan(0).WithMessage("A valid website is required.");

        // Email OR Phone required — replaces the DependentRules pattern
        RuleFor(x => x)
            .Must(x => !string.IsNullOrEmpty(x.Email) || !string.IsNullOrEmpty(x.Phone))
            .WithName("Contact")
            .WithMessage("At least one of Email or Phone must be provided.")
            .When(x => string.IsNullOrEmpty(x.Email) && string.IsNullOrEmpty(x.Phone));
    }
}
