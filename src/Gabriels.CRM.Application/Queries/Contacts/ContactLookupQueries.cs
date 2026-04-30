using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Contacts;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Contacts;

// ── Contact types ──────────────────────────────────────────────────────────

public sealed record GetContactTypesQuery(int? IdWebsite = null)
    : IRequest<Result<IReadOnlyList<ContactType>>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromHours(24);
    public TimeSpan? LocalCacheDuration => TimeSpan.FromHours(1);
    public IReadOnlyList<string> Tags => ["contact-types"];
}

public sealed class GetContactTypesQueryHandler(IContactRepository repository)
    : IRequestHandler<GetContactTypesQuery, Result<IReadOnlyList<ContactType>>>
{
    public async Task<Result<IReadOnlyList<ContactType>>> Handle(GetContactTypesQuery query, CancellationToken ct)
    {
        var types = await repository.GetTypesAsync(query.IdWebsite, ct);
        return Result.Success(types);
    }
}

// ── Contact types by contact ───────────────────────────────────────────────

public sealed record GetContactTypesByContactQuery(int IdContact)
    : IRequest<Result<IReadOnlyList<ContactType>>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(5);
    public TimeSpan? LocalCacheDuration => null;
    public IReadOnlyList<string> Tags => [$"contact:{IdContact}"];
}

public sealed class GetContactTypesByContactQueryHandler(IContactRepository repository)
    : IRequestHandler<GetContactTypesByContactQuery, Result<IReadOnlyList<ContactType>>>
{
    public async Task<Result<IReadOnlyList<ContactType>>> Handle(GetContactTypesByContactQuery query, CancellationToken ct)
    {
        var types = await repository.GetTypesByContactAsync(query.IdContact, ct);
        return Result.Success(types);
    }
}

// ── Phone types ────────────────────────────────────────────────────────────

public sealed record GetContactPhoneTypesQuery
    : IRequest<Result<IReadOnlyList<ContactPhoneType>>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromHours(24);
    public TimeSpan? LocalCacheDuration => TimeSpan.FromHours(1);
    public IReadOnlyList<string> Tags => ["contact-phone-types"];
}

public sealed class GetContactPhoneTypesQueryHandler(IContactRepository repository)
    : IRequestHandler<GetContactPhoneTypesQuery, Result<IReadOnlyList<ContactPhoneType>>>
{
    public async Task<Result<IReadOnlyList<ContactPhoneType>>> Handle(GetContactPhoneTypesQuery query, CancellationToken ct)
    {
        var types = await repository.GetPhoneTypesAsync(ct);
        return Result.Success(types);
    }
}

// ── Relationship types ─────────────────────────────────────────────────────

public sealed record GetContactRelationshipTypesQuery
    : IRequest<Result<IReadOnlyList<ContactRelationshipType>>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromHours(24);
    public TimeSpan? LocalCacheDuration => TimeSpan.FromHours(1);
    public IReadOnlyList<string> Tags => ["contact-relationship-types"];
}

public sealed class GetContactRelationshipTypesQueryHandler(IContactRepository repository)
    : IRequestHandler<GetContactRelationshipTypesQuery, Result<IReadOnlyList<ContactRelationshipType>>>
{
    public async Task<Result<IReadOnlyList<ContactRelationshipType>>> Handle(GetContactRelationshipTypesQuery query, CancellationToken ct)
    {
        var types = await repository.GetRelationshipTypesAsync(ct);
        return Result.Success(types);
    }
}

// ── Companies by search term ───────────────────────────────────────────────

public sealed record GetContactCompaniesBySearchTermQuery(string Term, int Count = 10)
    : IRequest<Result<IReadOnlyList<ContactCompany>>>;

public sealed class GetContactCompaniesBySearchTermQueryHandler(IContactRepository repository)
    : IRequestHandler<GetContactCompaniesBySearchTermQuery, Result<IReadOnlyList<ContactCompany>>>
{
    public async Task<Result<IReadOnlyList<ContactCompany>>> Handle(GetContactCompaniesBySearchTermQuery query, CancellationToken ct)
    {
        var companies = await repository.GetCompaniesBySearchTermAsync(query.Term, query.Count, ct);
        return Result.Success(companies);
    }
}

// ── ETeam members ──────────────────────────────────────────────────────────

public sealed record GetETeamMembersQuery
    : IRequest<Result<IReadOnlyList<ETeamMember>>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(60);
    public TimeSpan? LocalCacheDuration => TimeSpan.FromMinutes(10);
    public IReadOnlyList<string> Tags => ["eteam-members"];
}

public sealed class GetETeamMembersQueryHandler(IContactRepository repository)
    : IRequestHandler<GetETeamMembersQuery, Result<IReadOnlyList<ETeamMember>>>
{
    public async Task<Result<IReadOnlyList<ETeamMember>>> Handle(GetETeamMembersQuery query, CancellationToken ct)
    {
        var members = await repository.GetETeamMembersAsync(ct);
        return Result.Success(members);
    }
}

// ── GTS consultants ────────────────────────────────────────────────────────

public sealed record GetGtsConsultantsQuery
    : IRequest<Result<IReadOnlyList<ContactConsultant>>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(60);
    public TimeSpan? LocalCacheDuration => TimeSpan.FromMinutes(10);
    public IReadOnlyList<string> Tags => ["gts-consultants"];
}

public sealed class GetGtsConsultantsQueryHandler(IContactRepository repository)
    : IRequestHandler<GetGtsConsultantsQuery, Result<IReadOnlyList<ContactConsultant>>>
{
    public async Task<Result<IReadOnlyList<ContactConsultant>>> Handle(GetGtsConsultantsQuery query, CancellationToken ct)
    {
        var consultants = await repository.GetGtsConsultantsAsync(ct);
        return Result.Success(consultants);
    }
}

// ── Widgets stats ──────────────────────────────────────────────────────────

public sealed record GetWidgetsStatsQuery(int IdAppUser)
    : IRequest<Result<WidgetsStats?>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(5);
    public TimeSpan? LocalCacheDuration => null;
    public IReadOnlyList<string> Tags => [$"widgets-stats:{IdAppUser}"];
}

public sealed class GetWidgetsStatsQueryHandler(IContactRepository repository)
    : IRequestHandler<GetWidgetsStatsQuery, Result<WidgetsStats?>>
{
    public async Task<Result<WidgetsStats?>> Handle(GetWidgetsStatsQuery query, CancellationToken ct)
    {
        var stats = await repository.GetWidgetsStatsAsync(query.IdAppUser, ct);
        return Result.Success(stats);
    }
}

// ── Activity questions ─────────────────────────────────────────────────────

public sealed record GetActivityQuestionsQuery(int ActivityType)
    : IRequest<Result<IReadOnlyList<ActivityQuestion>>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromHours(24);
    public TimeSpan? LocalCacheDuration => TimeSpan.FromHours(1);
    public IReadOnlyList<string> Tags => [$"activity-questions:{ActivityType}"];
}

public sealed class GetActivityQuestionsQueryHandler(IContactRepository repository)
    : IRequestHandler<GetActivityQuestionsQuery, Result<IReadOnlyList<ActivityQuestion>>>
{
    public async Task<Result<IReadOnlyList<ActivityQuestion>>> Handle(GetActivityQuestionsQuery query, CancellationToken ct)
    {
        var questions = await repository.GetActivityQuestionsAsync(query.ActivityType, ct);
        return Result.Success(questions);
    }
}
