using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Deals;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.Deals;

// ── Add deal ──────────────────────────────────────────────────────────────

public sealed record AddDealCommand(
    int? IdLead,
    int IdDealType,
    int IdDealStatus,
    int IdDealSide,
    decimal? Price,
    decimal? Commission,
    DateOnly? CloseDate,
    string? Notes,
    int IdAppUser)
    : IRequest<Result<int>>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"deals:{IdAppUser}"];
}

public sealed class AddDealCommandHandler(IDealsRepository repository)
    : IRequestHandler<AddDealCommand, Result<int>>
{
    public async Task<Result<int>> Handle(AddDealCommand cmd, CancellationToken ct)
    {
        var deal = new Deal
        {
            IdLead = cmd.IdLead,
            IdDealType = cmd.IdDealType,
            IdDealStatus = cmd.IdDealStatus,
            IdDealSide = cmd.IdDealSide,
            ContractPrice = (double)(cmd.Price ?? 0),
            CommissionBuy = (double)(cmd.Commission ?? 0),
            ClosingDate = cmd.CloseDate?.ToString("yyyy-MM-dd")
        };
        var id = await repository.AddDealAsync(deal, ct);
        return Result.Success(id);
    }
}

// ── Update deal ───────────────────────────────────────────────────────────

public sealed record UpdateDealCommand(
    int IdDeal,
    int? IdLead,
    int IdDealType,
    int IdDealStatus,
    int IdDealSide,
    decimal? Price,
    decimal? Commission,
    DateOnly? CloseDate,
    string? Notes,
    int IdAppUser)
    : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"deals:{IdAppUser}", $"deal:{IdDeal}"];
}

public sealed class UpdateDealCommandHandler(IDealsRepository repository)
    : IRequestHandler<UpdateDealCommand, Result>
{
    public async Task<Result> Handle(UpdateDealCommand cmd, CancellationToken ct)
    {
        var deal = new Deal
        {
            IdDeal = cmd.IdDeal,
            IdLead = cmd.IdLead,
            IdDealType = cmd.IdDealType,
            IdDealStatus = cmd.IdDealStatus,
            IdDealSide = cmd.IdDealSide,
            ContractPrice = (double)(cmd.Price ?? 0),
            CommissionBuy = (double)(cmd.Commission ?? 0),
            ClosingDate = cmd.CloseDate?.ToString("yyyy-MM-dd")
        };
        await repository.UpdateDealAsync(deal, ct);
        return Result.Success();
    }
}

// ── Delete deal ───────────────────────────────────────────────────────────

public sealed record DeleteDealCommand(int IdDeal, int IdAppUser)
    : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"deals:{IdAppUser}", $"deal:{IdDeal}"];
}

public sealed class DeleteDealCommandHandler(IDealsRepository repository)
    : IRequestHandler<DeleteDealCommand, Result>
{
    public async Task<Result> Handle(DeleteDealCommand cmd, CancellationToken ct)
    {
        await repository.DeleteDealAsync(cmd.IdDeal, ct);
        return Result.Success();
    }
}

// ── Testimonials ──────────────────────────────────────────────────────────

public sealed record RequestTestimonialCommand(int IdDeal)
    : IRequest<Result>;

public sealed class RequestTestimonialCommandHandler(IDealsRepository repository)
    : IRequestHandler<RequestTestimonialCommand, Result>
{
    public async Task<Result> Handle(RequestTestimonialCommand cmd, CancellationToken ct)
    {
        await repository.RequestTestimonialAsync(cmd.IdDeal, ct);
        return Result.Success();
    }
}

public sealed record ResendTestimonialCommand(int IdDeal)
    : IRequest<Result>;

public sealed class ResendTestimonialCommandHandler(IDealsRepository repository)
    : IRequestHandler<ResendTestimonialCommand, Result>
{
    public async Task<Result> Handle(ResendTestimonialCommand cmd, CancellationToken ct)
    {
        await repository.ResendTestimonialAsync(cmd.IdDeal, ct);
        return Result.Success();
    }
}
