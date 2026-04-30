using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Contacts;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Contacts;

// ── Get all tags ───────────────────────────────────────────────────────────

public sealed record GetContactTagsQuery(
    bool IncludePredefined = true,
    bool IncludeCompany = true,
    bool IncludeCompanySendOnly = false,
    bool IncludeCreatedByInfo = false)
    : IRequest<Result<IReadOnlyList<ContactTag>>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(30);
    public TimeSpan? LocalCacheDuration => TimeSpan.FromMinutes(5);
    public IReadOnlyList<string> Tags => ["contact-tags"];
}

public sealed class GetContactTagsQueryHandler(IContactRepository repository)
    : IRequestHandler<GetContactTagsQuery, Result<IReadOnlyList<ContactTag>>>
{
    public async Task<Result<IReadOnlyList<ContactTag>>> Handle(GetContactTagsQuery query, CancellationToken ct)
    {
        var tags = await repository.GetTagsAsync(
            query.IncludePredefined,
            query.IncludeCompany,
            query.IncludeCompanySendOnly,
            query.IncludeCreatedByInfo,
            ct);
        return Result.Success(tags);
    }
}

// ── Get tags for drip ──────────────────────────────────────────────────────

public sealed record GetContactTagsForDripQuery(int[]? IdAgents = null)
    : IRequest<Result<IReadOnlyList<ContactTag>>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(30);
    public TimeSpan? LocalCacheDuration => TimeSpan.FromMinutes(5);
    public IReadOnlyList<string> Tags => ["contact-tags-drip"];
}

public sealed class GetContactTagsForDripQueryHandler(IContactRepository repository)
    : IRequestHandler<GetContactTagsForDripQuery, Result<IReadOnlyList<ContactTag>>>
{
    public async Task<Result<IReadOnlyList<ContactTag>>> Handle(GetContactTagsForDripQuery query, CancellationToken ct)
    {
        var tags = await repository.GetTagsForDripAsync(query.IdAgents, ct);
        return Result.Success(tags);
    }
}

// ── Get company send-only tags ─────────────────────────────────────────────

public sealed record GetCompanySendOnlyTagsQuery
    : IRequest<Result<IReadOnlyList<ContactTag>>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(30);
    public TimeSpan? LocalCacheDuration => TimeSpan.FromMinutes(5);
    public IReadOnlyList<string> Tags => ["contact-tags-send-only"];
}

public sealed class GetCompanySendOnlyTagsQueryHandler(IContactRepository repository)
    : IRequestHandler<GetCompanySendOnlyTagsQuery, Result<IReadOnlyList<ContactTag>>>
{
    public async Task<Result<IReadOnlyList<ContactTag>>> Handle(GetCompanySendOnlyTagsQuery query, CancellationToken ct)
    {
        var tags = await repository.GetCompanySendOnlyTagsAsync(ct);
        return Result.Success(tags);
    }
}
