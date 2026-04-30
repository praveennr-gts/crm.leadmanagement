using Gabriels.CRM.Domain.Entities.ServiceProviders;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.ServiceProviders;

public sealed record GetServiceProvidersQuery(int IdWebsite, string? Category) : IRequest<Result<IReadOnlyList<ServiceProvider>>>;

internal sealed class GetServiceProvidersHandler(IServiceProvidersRepository repo) : IRequestHandler<GetServiceProvidersQuery, Result<IReadOnlyList<ServiceProvider>>>
{
    public async Task<Result<IReadOnlyList<ServiceProvider>>> Handle(GetServiceProvidersQuery req, CancellationToken ct)
        => Result<IReadOnlyList<ServiceProvider>>.Success(await repo.GetAllAsync(req.IdWebsite, req.Category, ct));
}

public sealed record GetServiceProviderByIdQuery(int IdProvider, int IdWebsite) : IRequest<Result<ServiceProvider?>>;

internal sealed class GetServiceProviderByIdHandler(IServiceProvidersRepository repo) : IRequestHandler<GetServiceProviderByIdQuery, Result<ServiceProvider?>>
{
    public async Task<Result<ServiceProvider?>> Handle(GetServiceProviderByIdQuery req, CancellationToken ct)
        => Result<ServiceProvider?>.Success(await repo.GetByIdAsync(req.IdProvider, req.IdWebsite, ct));
}

public sealed record GetServiceProviderCategoriesQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<ServiceProviderCategory>>>;

internal sealed class GetServiceProviderCategoriesHandler(IServiceProvidersRepository repo) : IRequestHandler<GetServiceProviderCategoriesQuery, Result<IReadOnlyList<ServiceProviderCategory>>>
{
    public async Task<Result<IReadOnlyList<ServiceProviderCategory>>> Handle(GetServiceProviderCategoriesQuery req, CancellationToken ct)
        => Result<IReadOnlyList<ServiceProviderCategory>>.Success(await repo.GetCategoriesAsync(req.IdWebsite, ct));
}

public sealed record GetServiceProviderReviewsQuery(int IdWebsite, int? IdProvider) : IRequest<Result<IReadOnlyList<ServiceProviderReview>>>;

internal sealed class GetServiceProviderReviewsHandler(IServiceProvidersRepository repo) : IRequestHandler<GetServiceProviderReviewsQuery, Result<IReadOnlyList<ServiceProviderReview>>>
{
    public async Task<Result<IReadOnlyList<ServiceProviderReview>>> Handle(GetServiceProviderReviewsQuery req, CancellationToken ct)
        => Result<IReadOnlyList<ServiceProviderReview>>.Success(await repo.GetReviewsAsync(req.IdWebsite, req.IdProvider, ct));
}
