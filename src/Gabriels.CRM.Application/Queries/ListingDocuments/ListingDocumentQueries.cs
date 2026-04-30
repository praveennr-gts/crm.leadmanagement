using Gabriels.CRM.Domain.Entities.ListingDocuments;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.ListingDocuments;

public sealed record GetListingDocumentsQuery(int? IdListing, int IdWebsite) : IRequest<Result<IReadOnlyList<ListingDocument>>>;

internal sealed class GetListingDocumentsHandler(IListingDocumentsRepository repo) : IRequestHandler<GetListingDocumentsQuery, Result<IReadOnlyList<ListingDocument>>>
{
    public async Task<Result<IReadOnlyList<ListingDocument>>> Handle(GetListingDocumentsQuery req, CancellationToken ct)
        => Result<IReadOnlyList<ListingDocument>>.Success(await repo.GetDocumentsAsync(req.IdListing, req.IdWebsite, ct));
}

public sealed record GetListingDocumentTypesQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<ListingDocumentType>>>;

internal sealed class GetListingDocumentTypesHandler(IListingDocumentsRepository repo) : IRequestHandler<GetListingDocumentTypesQuery, Result<IReadOnlyList<ListingDocumentType>>>
{
    public async Task<Result<IReadOnlyList<ListingDocumentType>>> Handle(GetListingDocumentTypesQuery req, CancellationToken ct)
        => Result<IReadOnlyList<ListingDocumentType>>.Success(await repo.GetDocumentTypesAsync(req.IdWebsite, ct));
}
