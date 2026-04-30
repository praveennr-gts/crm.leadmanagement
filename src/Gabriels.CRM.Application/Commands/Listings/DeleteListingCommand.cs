using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Exceptions;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.Listings;

public sealed record DeleteListingCommand(int IdListing) : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"listing:{IdListing}", "listings"];
}

public sealed class DeleteListingCommandHandler(IListingRepository repository)
    : IRequestHandler<DeleteListingCommand, Result>
{
    public async Task<Result> Handle(DeleteListingCommand cmd, CancellationToken ct)
    {
        var existing = await repository.GetByIdAsync(cmd.IdListing, ct)
            ?? throw new NotFoundException(nameof(Domain.Entities.Listings.Listing), cmd.IdListing);

        await repository.DeleteAsync(existing.IdListing, ct);
        return Result.Success();
    }
}
