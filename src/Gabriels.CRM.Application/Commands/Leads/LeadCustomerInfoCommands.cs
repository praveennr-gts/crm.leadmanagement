using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Leads;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.Leads;

public sealed record UpdateLeadCustomerInfoCommand(Customer Customer)
    : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"lead:{Customer.IdLead}:customer", $"lead:{Customer.IdLead}"];
}

public sealed class UpdateLeadCustomerInfoCommandHandler(ILeadRepository repository)
    : IRequestHandler<UpdateLeadCustomerInfoCommand, Result>
{
    public async Task<Result> Handle(UpdateLeadCustomerInfoCommand cmd, CancellationToken ct)
    {
        await repository.UpdateCustomerInfoAsync(cmd.Customer, ct);
        return Result.Success();
    }
}
