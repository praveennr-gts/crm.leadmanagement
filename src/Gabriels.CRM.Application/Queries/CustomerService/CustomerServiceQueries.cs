using Gabriels.CRM.Domain.Entities.CustomerService;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.CustomerService;

public sealed record GetCustomerServiceReportUrlQuery(int IdWebsite) : IRequest<Result<string?>>;

internal sealed class GetCustomerServiceReportUrlHandler(ICustomerServiceRepository repo) : IRequestHandler<GetCustomerServiceReportUrlQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetCustomerServiceReportUrlQuery req, CancellationToken ct)
        => Result<string?>.Success(await repo.GetReportUrlAsync(req.IdWebsite, ct));
}

public sealed record GetAllTooltipsQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<Tooltip>>>;

internal sealed class GetAllTooltipsHandler(ICustomerServiceRepository repo) : IRequestHandler<GetAllTooltipsQuery, Result<IReadOnlyList<Tooltip>>>
{
    public async Task<Result<IReadOnlyList<Tooltip>>> Handle(GetAllTooltipsQuery req, CancellationToken ct)
        => Result<IReadOnlyList<Tooltip>>.Success(await repo.GetAllTooltipsAsync(req.IdWebsite, ct));
}

public sealed record GetTooltipQuery(string Key, int IdWebsite) : IRequest<Result<Tooltip?>>;

internal sealed class GetTooltipHandler(ICustomerServiceRepository repo) : IRequestHandler<GetTooltipQuery, Result<Tooltip?>>
{
    public async Task<Result<Tooltip?>> Handle(GetTooltipQuery req, CancellationToken ct)
        => Result<Tooltip?>.Success(await repo.GetTooltipAsync(req.Key, req.IdWebsite, ct));
}
