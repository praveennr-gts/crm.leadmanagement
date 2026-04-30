using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.ServiceProviders;

public sealed record AddServiceProviderCommand(string Name, string? Category, string? Phone, string? Email, string? Website, string? Notes, int IdWebsite, int IdAppUser) : IRequest<Result<int>>;

internal sealed class AddServiceProviderHandler(IServiceProvidersRepository repo) : IRequestHandler<AddServiceProviderCommand, Result<int>>
{
    public async Task<Result<int>> Handle(AddServiceProviderCommand req, CancellationToken ct)
        => Result<int>.Success(await repo.AddAsync(req.Name, req.Category, req.Phone, req.Email, req.Website, req.Notes, req.IdWebsite, req.IdAppUser, ct));
}

public sealed record UpdateServiceProviderCommand(int IdProvider, string Name, string? Category, string? Phone, string? Email, string? Website, string? Notes) : IRequest<Result>;

internal sealed class UpdateServiceProviderHandler(IServiceProvidersRepository repo) : IRequestHandler<UpdateServiceProviderCommand, Result>
{
    public async Task<Result> Handle(UpdateServiceProviderCommand req, CancellationToken ct)
    {
        await repo.UpdateAsync(req.IdProvider, req.Name, req.Category, req.Phone, req.Email, req.Website, req.Notes, ct);
        return Result.Success();
    }
}

public sealed record DeleteServiceProviderCommand(int IdProvider) : IRequest<Result>;

internal sealed class DeleteServiceProviderHandler(IServiceProvidersRepository repo) : IRequestHandler<DeleteServiceProviderCommand, Result>
{
    public async Task<Result> Handle(DeleteServiceProviderCommand req, CancellationToken ct)
    {
        await repo.DeleteAsync(req.IdProvider, ct);
        return Result.Success();
    }
}

public sealed record ReviewServiceProviderCommand(int IdProvider, int Rating, string? Comment, int IdAppUser, int IdWebsite) : IRequest<Result<int>>;

internal sealed class ReviewServiceProviderHandler(IServiceProvidersRepository repo) : IRequestHandler<ReviewServiceProviderCommand, Result<int>>
{
    public async Task<Result<int>> Handle(ReviewServiceProviderCommand req, CancellationToken ct)
        => Result<int>.Success(await repo.AddReviewAsync(req.IdProvider, req.Rating, req.Comment, req.IdAppUser, req.IdWebsite, ct));
}
