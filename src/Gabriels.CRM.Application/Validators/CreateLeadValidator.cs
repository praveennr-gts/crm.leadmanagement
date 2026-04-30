using FluentValidation;
using Gabriels.CRM.Application.Commands.Leads;

namespace Gabriels.CRM.Application.Validators;

public sealed class CreateLeadValidator : AbstractValidator<CreateLeadCommand>
{
    public CreateLeadValidator()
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

        RuleFor(x => x.Budget)
            .GreaterThan(0).WithMessage("Budget must be greater than zero.")
            .When(x => x.Budget.HasValue);
    }
}
