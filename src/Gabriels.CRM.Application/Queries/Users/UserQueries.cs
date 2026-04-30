using Gabriels.CRM.Domain.Entities.Account;
using Gabriels.CRM.Domain.Entities.AgentWebsite;
using Gabriels.CRM.Domain.Entities.Teams;
using Gabriels.CRM.Domain.Entities.Users;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Users;

// â”€â”€ Own profile â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record GetApplicationUserQuery(int IdAppUser) : IRequest<Result<ApplicationUser?>>;

internal sealed class GetApplicationUserHandler(IUsersRepository repo)
    : IRequestHandler<GetApplicationUserQuery, Result<ApplicationUser?>>
{
    public async Task<Result<ApplicationUser?>> Handle(GetApplicationUserQuery req, CancellationToken ct)
        => Result<ApplicationUser?>.Success(await repo.GetApplicationUserAsync(req.IdAppUser, ct));
}

// â”€â”€ Context â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record GetContextDataQuery(int IdAppUser) : IRequest<Result<Context?>>;

internal sealed class GetContextDataHandler(IUsersRepository repo)
    : IRequestHandler<GetContextDataQuery, Result<Context?>>
{
    public async Task<Result<Context?>> Handle(GetContextDataQuery req, CancellationToken ct)
        => Result<Context?>.Success(await repo.GetContextDataAsync(req.IdAppUser, ct));
}

public sealed record GetAgentContactInfoQuery(int IdAppUser) : IRequest<Result<AppUser?>>;

internal sealed class GetAgentContactInfoHandler(IUsersRepository repo)
    : IRequestHandler<GetAgentContactInfoQuery, Result<AppUser?>>
{
    public async Task<Result<AppUser?>> Handle(GetAgentContactInfoQuery req, CancellationToken ct)
        => Result<AppUser?>.Success(await repo.GetAgentContactInfoAsync(req.IdAppUser, ct));
}

public sealed record GetUtilityServiceContextQuery(int IdWebsite) : IRequest<Result<UtilityServiceContext?>>;

internal sealed class GetUtilityServiceContextHandler(IUsersRepository repo)
    : IRequestHandler<GetUtilityServiceContextQuery, Result<UtilityServiceContext?>>
{
    public async Task<Result<UtilityServiceContext?>> Handle(GetUtilityServiceContextQuery req, CancellationToken ct)
        => Result<UtilityServiceContext?>.Success(await repo.GetUtilityServiceContextAsync(req.IdWebsite, ct));
}

// â”€â”€ Pipeline â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record GetSalesPipelineInfoQuery(int IdAppUser) : IRequest<Result<SalesPipeline?>>;

internal sealed class GetSalesPipelineInfoHandler(IUsersRepository repo)
    : IRequestHandler<GetSalesPipelineInfoQuery, Result<SalesPipeline?>>
{
    public async Task<Result<SalesPipeline?>> Handle(GetSalesPipelineInfoQuery req, CancellationToken ct)
        => Result<SalesPipeline?>.Success(await repo.GetSalesPipelineInfoAsync(req.IdAppUser, ct));
}

public sealed record GetRentalsPipelineInfoQuery(int IdAppUser) : IRequest<Result<RentalsPipeline?>>;

internal sealed class GetRentalsPipelineInfoHandler(IUsersRepository repo)
    : IRequestHandler<GetRentalsPipelineInfoQuery, Result<RentalsPipeline?>>
{
    public async Task<Result<RentalsPipeline?>> Handle(GetRentalsPipelineInfoQuery req, CancellationToken ct)
        => Result<RentalsPipeline?>.Success(await repo.GetRentalsPipelineInfoAsync(req.IdAppUser, ct));
}

// â”€â”€ Subscriptions â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record GetMyActiveSubscriptionsQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<UserSubscription>>>;

internal sealed class GetMyActiveSubscriptionsHandler(IUsersRepository repo)
    : IRequestHandler<GetMyActiveSubscriptionsQuery, Result<IReadOnlyList<UserSubscription>>>
{
    public async Task<Result<IReadOnlyList<UserSubscription>>> Handle(GetMyActiveSubscriptionsQuery req, CancellationToken ct)
        => Result<IReadOnlyList<UserSubscription>>.Success(await repo.GetActiveSubscriptionsAsync(req.IdWebsite, ct));
}

public sealed record GetRecurringPaymentsQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<RecurringPayment>>>;

internal sealed class GetRecurringPaymentsHandler(IUsersRepository repo)
    : IRequestHandler<GetRecurringPaymentsQuery, Result<IReadOnlyList<RecurringPayment>>>
{
    public async Task<Result<IReadOnlyList<RecurringPayment>>> Handle(GetRecurringPaymentsQuery req, CancellationToken ct)
        => Result<IReadOnlyList<RecurringPayment>>.Success(await repo.GetRecurringPaymentsAsync(req.IdWebsite, ct));
}

// â”€â”€ Domain management â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record GetAgentDomainNameQuery(int IdWebsite) : IRequest<Result<AgentDomain?>>;

internal sealed class GetAgentDomainNameHandler(IUsersRepository repo)
    : IRequestHandler<GetAgentDomainNameQuery, Result<AgentDomain?>>
{
    public async Task<Result<AgentDomain?>> Handle(GetAgentDomainNameQuery req, CancellationToken ct)
        => Result<AgentDomain?>.Success(await repo.GetDomainNameAsync(req.IdWebsite, ct));
}

public sealed record GetAgentDomainStatusQuery(int IdWebsite) : IRequest<Result<DomainStatus?>>;

internal sealed class GetAgentDomainStatusHandler(IUsersRepository repo)
    : IRequestHandler<GetAgentDomainStatusQuery, Result<DomainStatus?>>
{
    public async Task<Result<DomainStatus?>> Handle(GetAgentDomainStatusQuery req, CancellationToken ct)
        => Result<DomainStatus?>.Success(await repo.GetDomainStatusAsync(req.IdWebsite, ct));
}

// â”€â”€ Feedback â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record IsFeedbackDisplayedQuery(int IdAppUser, string Product) : IRequest<Result<bool>>;

internal sealed class IsFeedbackDisplayedHandler(IUsersRepository repo)
    : IRequestHandler<IsFeedbackDisplayedQuery, Result<bool>>
{
    public async Task<Result<bool>> Handle(IsFeedbackDisplayedQuery req, CancellationToken ct)
        => Result<bool>.Success(await repo.IsFeedbackDisplayedAsync(req.IdAppUser, req.Product, ct));
}

// â”€â”€ Data link â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record IsDataLinkCompletedQuery(int IdAppUser) : IRequest<Result<bool>>;

internal sealed class IsDataLinkCompletedHandler(IUsersRepository repo)
    : IRequestHandler<IsDataLinkCompletedQuery, Result<bool>>
{
    public async Task<Result<bool>> Handle(IsDataLinkCompletedQuery req, CancellationToken ct)
        => Result<bool>.Success(await repo.IsDataLinkCompletedAsync(req.IdAppUser, ct));
}

// â”€â”€ SSO / CMS â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record GetSsoRedirectUrlQuery(int IdWebsite, string Provider) : IRequest<Result<string?>>;

internal sealed class GetSsoRedirectUrlHandler(IUsersRepository repo)
    : IRequestHandler<GetSsoRedirectUrlQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetSsoRedirectUrlQuery req, CancellationToken ct)
        => Result<string?>.Success(await repo.GetSsoRedirectUrlAsync(req.IdWebsite, req.Provider, ct));
}

public sealed record GetCmsWebsiteRedirectUrlQuery(int IdWebsite) : IRequest<Result<string?>>;

internal sealed class GetCmsWebsiteRedirectUrlHandler(IUsersRepository repo)
    : IRequestHandler<GetCmsWebsiteRedirectUrlQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetCmsWebsiteRedirectUrlQuery req, CancellationToken ct)
        => Result<string?>.Success(await repo.GetCmsWebsiteRedirectUrlAsync(req.IdWebsite, ct));
}

// â”€â”€ Messages â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record GetAllMessagesQuery(int IdAppUser) : IRequest<Result<IReadOnlyList<UserMessage>>>;

internal sealed class GetAllMessagesHandler(IUsersRepository repo)
    : IRequestHandler<GetAllMessagesQuery, Result<IReadOnlyList<UserMessage>>>
{
    public async Task<Result<IReadOnlyList<UserMessage>>> Handle(GetAllMessagesQuery req, CancellationToken ct)
        => Result<IReadOnlyList<UserMessage>>.Success(await repo.GetMessagesAsync(req.IdAppUser, ct));
}

// â”€â”€ Agent lookups â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record GetAgentsBySearchTermQuery(int IdWebsite, string? SearchTerm) : IRequest<Result<IReadOnlyList<AppUser>>>;

internal sealed class GetAgentsBySearchTermHandler(IUsersRepository repo)
    : IRequestHandler<GetAgentsBySearchTermQuery, Result<IReadOnlyList<AppUser>>>
{
    public async Task<Result<IReadOnlyList<AppUser>>> Handle(GetAgentsBySearchTermQuery req, CancellationToken ct)
        => Result<IReadOnlyList<AppUser>>.Success(await repo.GetAgentsBySearchTermAsync(req.IdWebsite, req.SearchTerm, ct));
}

public sealed record GetCompanyAgentsBySearchTermQuery(int IdWebsite, string? SearchTerm) : IRequest<Result<IReadOnlyList<AppUser>>>;

internal sealed class GetCompanyAgentsBySearchTermHandler(IUsersRepository repo)
    : IRequestHandler<GetCompanyAgentsBySearchTermQuery, Result<IReadOnlyList<AppUser>>>
{
    public async Task<Result<IReadOnlyList<AppUser>>> Handle(GetCompanyAgentsBySearchTermQuery req, CancellationToken ct)
        => Result<IReadOnlyList<AppUser>>.Success(await repo.GetCompanyAgentsBySearchTermAsync(req.IdWebsite, req.SearchTerm, ct));
}

public sealed record GetAgentsByTeamQuery(int IdWebsite, int IdTeam) : IRequest<Result<IReadOnlyList<AppUser>>>;

internal sealed class GetAgentsByTeamHandler(IUsersRepository repo)
    : IRequestHandler<GetAgentsByTeamQuery, Result<IReadOnlyList<AppUser>>>
{
    public async Task<Result<IReadOnlyList<AppUser>>> Handle(GetAgentsByTeamQuery req, CancellationToken ct)
        => Result<IReadOnlyList<AppUser>>.Success(await repo.GetAgentsByTeamAsync(req.IdWebsite, req.IdTeam, ct));
}

public sealed record GetAgentsByTeamLeaderQuery(int IdWebsite, int IdLeader) : IRequest<Result<IReadOnlyList<AppUser>>>;

internal sealed class GetAgentsByTeamLeaderHandler(IUsersRepository repo)
    : IRequestHandler<GetAgentsByTeamLeaderQuery, Result<IReadOnlyList<AppUser>>>
{
    public async Task<Result<IReadOnlyList<AppUser>>> Handle(GetAgentsByTeamLeaderQuery req, CancellationToken ct)
        => Result<IReadOnlyList<AppUser>>.Success(await repo.GetAgentsByTeamLeaderAsync(req.IdWebsite, req.IdLeader, ct));
}

public sealed record GetAgentsByAccountDataQuery(int IdWebsite, string? Term, int? IdRegion, int? IdOffice, int? IdRole) : IRequest<Result<IReadOnlyList<AppUser>>>;

internal sealed class GetAgentsByAccountDataHandler(IUsersRepository repo)
    : IRequestHandler<GetAgentsByAccountDataQuery, Result<IReadOnlyList<AppUser>>>
{
    public async Task<Result<IReadOnlyList<AppUser>>> Handle(GetAgentsByAccountDataQuery req, CancellationToken ct)
        => Result<IReadOnlyList<AppUser>>.Success(await repo.GetAgentsByAccountDataAsync(req.IdWebsite, req.Term, req.IdRegion, req.IdOffice, req.IdRole, ct));
}

public sealed record GetAgentsByRegionQuery(int IdWebsite, int IdRegion) : IRequest<Result<IReadOnlyList<AppUser>>>;

internal sealed class GetAgentsByRegionHandler(IUsersRepository repo)
    : IRequestHandler<GetAgentsByRegionQuery, Result<IReadOnlyList<AppUser>>>
{
    public async Task<Result<IReadOnlyList<AppUser>>> Handle(GetAgentsByRegionQuery req, CancellationToken ct)
        => Result<IReadOnlyList<AppUser>>.Success(await repo.GetAgentsByRegionAsync(req.IdWebsite, req.IdRegion, ct));
}

public sealed record GetAgentsByRoleQuery(int IdWebsite, int IdRole) : IRequest<Result<IReadOnlyList<AppUser>>>;

internal sealed class GetAgentsByRoleHandler(IUsersRepository repo)
    : IRequestHandler<GetAgentsByRoleQuery, Result<IReadOnlyList<AppUser>>>
{
    public async Task<Result<IReadOnlyList<AppUser>>> Handle(GetAgentsByRoleQuery req, CancellationToken ct)
        => Result<IReadOnlyList<AppUser>>.Success(await repo.GetAgentsByRoleAsync(req.IdWebsite, req.IdRole, ct));
}

public sealed record GetAgentsForReportFilterQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<AppUser>>>;

internal sealed class GetAgentsForReportFilterHandler(IUsersRepository repo)
    : IRequestHandler<GetAgentsForReportFilterQuery, Result<IReadOnlyList<AppUser>>>
{
    public async Task<Result<IReadOnlyList<AppUser>>> Handle(GetAgentsForReportFilterQuery req, CancellationToken ct)
        => Result<IReadOnlyList<AppUser>>.Success(await repo.GetAgentsForReportFilterAsync(req.IdWebsite, ct));
}

public sealed record GetAgentByMlsOrEmailQuery(int IdWebsite, string Query) : IRequest<Result<AppUser?>>;

internal sealed class GetAgentByMlsOrEmailHandler(IUsersRepository repo)
    : IRequestHandler<GetAgentByMlsOrEmailQuery, Result<AppUser?>>
{
    public async Task<Result<AppUser?>> Handle(GetAgentByMlsOrEmailQuery req, CancellationToken ct)
        => Result<AppUser?>.Success(await repo.GetAgentByMlsOrEmailAsync(req.IdWebsite, req.Query, ct));
}

public sealed record GetAgentsByIdsQuery(int IdWebsite, int[] IdUsers) : IRequest<Result<IReadOnlyList<AppUser>>>;

internal sealed class GetAgentsByIdsHandler(IUsersRepository repo)
    : IRequestHandler<GetAgentsByIdsQuery, Result<IReadOnlyList<AppUser>>>
{
    public async Task<Result<IReadOnlyList<AppUser>>> Handle(GetAgentsByIdsQuery req, CancellationToken ct)
        => Result<IReadOnlyList<AppUser>>.Success(await repo.GetAgentsByIdsAsync(req.IdWebsite, req.IdUsers, ct));
}

public sealed record GetAgentsWithOrWithoutAccountsQuery(int IdWebsite, string? Term, int? IdRegion, int? IdOffice, int? IdRole) : IRequest<Result<IReadOnlyList<AppUser>>>;

internal sealed class GetAgentsWithOrWithoutAccountsHandler(IUsersRepository repo)
    : IRequestHandler<GetAgentsWithOrWithoutAccountsQuery, Result<IReadOnlyList<AppUser>>>
{
    public async Task<Result<IReadOnlyList<AppUser>>> Handle(GetAgentsWithOrWithoutAccountsQuery req, CancellationToken ct)
        => Result<IReadOnlyList<AppUser>>.Success(await repo.GetAgentsWithOrWithoutAccountsAsync(req.IdWebsite, req.Term, req.IdRegion, req.IdOffice, req.IdRole, ct));
}

public sealed record GetBrokerAgentsWithOrWithoutAccountsQuery(int IdWebsite, string? Term, int? IdRegion, int? IdOffice, int? IdRole) : IRequest<Result<IReadOnlyList<AppUser>>>;

internal sealed class GetBrokerAgentsWithOrWithoutAccountsHandler(IUsersRepository repo)
    : IRequestHandler<GetBrokerAgentsWithOrWithoutAccountsQuery, Result<IReadOnlyList<AppUser>>>
{
    public async Task<Result<IReadOnlyList<AppUser>>> Handle(GetBrokerAgentsWithOrWithoutAccountsQuery req, CancellationToken ct)
        => Result<IReadOnlyList<AppUser>>.Success(await repo.GetBrokerAgentsWithOrWithoutAccountsAsync(req.IdWebsite, req.Term, req.IdRegion, req.IdOffice, req.IdRole, ct));
}

public sealed record GetDEClearingCenterUsersQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<AppUser>>>;

internal sealed class GetDEClearingCenterUsersHandler(IUsersRepository repo)
    : IRequestHandler<GetDEClearingCenterUsersQuery, Result<IReadOnlyList<AppUser>>>
{
    public async Task<Result<IReadOnlyList<AppUser>>> Handle(GetDEClearingCenterUsersQuery req, CancellationToken ct)
        => Result<IReadOnlyList<AppUser>>.Success(await repo.GetDEClearingCenterUsersAsync(req.IdWebsite, ct));
}

public sealed record GetDECityRealtyUsersQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<AppUser>>>;

internal sealed class GetDECityRealtyUsersHandler(IUsersRepository repo)
    : IRequestHandler<GetDECityRealtyUsersQuery, Result<IReadOnlyList<AppUser>>>
{
    public async Task<Result<IReadOnlyList<AppUser>>> Handle(GetDECityRealtyUsersQuery req, CancellationToken ct)
        => Result<IReadOnlyList<AppUser>>.Success(await repo.GetDECityRealtyUsersAsync(req.IdWebsite, ct));
}

public sealed record GetDEAllUsersQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<AppUser>>>;

internal sealed class GetDEAllUsersHandler(IUsersRepository repo)
    : IRequestHandler<GetDEAllUsersQuery, Result<IReadOnlyList<AppUser>>>
{
    public async Task<Result<IReadOnlyList<AppUser>>> Handle(GetDEAllUsersQuery req, CancellationToken ct)
        => Result<IReadOnlyList<AppUser>>.Success(await repo.GetDEAllUsersAsync(req.IdWebsite, ct));
}

// â”€â”€ Teams â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record GetTeamsQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<Team>>>;

internal sealed class GetTeamsHandler(IUsersRepository repo)
    : IRequestHandler<GetTeamsQuery, Result<IReadOnlyList<Team>>>
{
    public async Task<Result<IReadOnlyList<Team>>> Handle(GetTeamsQuery req, CancellationToken ct)
        => Result<IReadOnlyList<Team>>.Success(await repo.GetTeamsAsync(req.IdWebsite, ct));
}

public sealed record GetTeamAgentsQuery(int IdWebsite, int IdTeam) : IRequest<Result<IReadOnlyList<TeamAgent>>>;

internal sealed class GetTeamAgentsHandler(IUsersRepository repo)
    : IRequestHandler<GetTeamAgentsQuery, Result<IReadOnlyList<TeamAgent>>>
{
    public async Task<Result<IReadOnlyList<TeamAgent>>> Handle(GetTeamAgentsQuery req, CancellationToken ct)
        => Result<IReadOnlyList<TeamAgent>>.Success(await repo.GetTeamAgentsAsync(req.IdWebsite, req.IdTeam, ct));
}

// â”€â”€ Regions / offices / roles â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record GetRegionsQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<Region>>>;

internal sealed class GetRegionsHandler(IUsersRepository repo)
    : IRequestHandler<GetRegionsQuery, Result<IReadOnlyList<Region>>>
{
    public async Task<Result<IReadOnlyList<Region>>> Handle(GetRegionsQuery req, CancellationToken ct)
        => Result<IReadOnlyList<Region>>.Success(await repo.GetRegionsAsync(req.IdWebsite, ct));
}

public sealed record GetRegionsByTermQuery(int IdWebsite, string Term) : IRequest<Result<IReadOnlyList<Region>>>;

internal sealed class GetRegionsByTermHandler(IUsersRepository repo)
    : IRequestHandler<GetRegionsByTermQuery, Result<IReadOnlyList<Region>>>
{
    public async Task<Result<IReadOnlyList<Region>>> Handle(GetRegionsByTermQuery req, CancellationToken ct)
        => Result<IReadOnlyList<Region>>.Success(await repo.GetRegionsByTermAsync(req.IdWebsite, req.Term, ct));
}

public sealed record GetOfficesQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<Office>>>;

internal sealed class GetOfficesHandler(IUsersRepository repo)
    : IRequestHandler<GetOfficesQuery, Result<IReadOnlyList<Office>>>
{
    public async Task<Result<IReadOnlyList<Office>>> Handle(GetOfficesQuery req, CancellationToken ct)
        => Result<IReadOnlyList<Office>>.Success(await repo.GetOfficesAsync(req.IdWebsite, ct));
}

public sealed record GetOfficesByTermQuery(int IdWebsite, string Term) : IRequest<Result<IReadOnlyList<Office>>>;

internal sealed class GetOfficesByTermHandler(IUsersRepository repo)
    : IRequestHandler<GetOfficesByTermQuery, Result<IReadOnlyList<Office>>>
{
    public async Task<Result<IReadOnlyList<Office>>> Handle(GetOfficesByTermQuery req, CancellationToken ct)
        => Result<IReadOnlyList<Office>>.Success(await repo.GetOfficesByTermAsync(req.IdWebsite, req.Term, ct));
}

public sealed record GetRolesByTermQuery(int IdWebsite, string Term) : IRequest<Result<IReadOnlyList<UserRole>>>;

internal sealed class GetRolesByTermHandler(IUsersRepository repo)
    : IRequestHandler<GetRolesByTermQuery, Result<IReadOnlyList<UserRole>>>
{
    public async Task<Result<IReadOnlyList<UserRole>>> Handle(GetRolesByTermQuery req, CancellationToken ct)
        => Result<IReadOnlyList<UserRole>>.Success(await repo.GetRolesByTermAsync(req.IdWebsite, req.Term, ct));
}

// â”€â”€ Admin â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record SearchUsersQuery(int Page, int PageSize) : IRequest<Result<PagedResult<User>>>;

internal sealed class SearchUsersHandler(IUsersRepository repo)
    : IRequestHandler<SearchUsersQuery, Result<PagedResult<User>>>
{
    public async Task<Result<PagedResult<User>>> Handle(SearchUsersQuery req, CancellationToken ct)
        => Result<PagedResult<User>>.Success(await repo.GetAllUsersAsync(req.Page, req.PageSize, ct));
}

public sealed record GetUserQuery(int IdUser) : IRequest<Result<User?>>;

internal sealed class GetUserHandler(IUsersRepository repo)
    : IRequestHandler<GetUserQuery, Result<User?>>
{
    public async Task<Result<User?>> Handle(GetUserQuery req, CancellationToken ct)
        => Result<User?>.Success(await repo.GetUserByIdAsync(req.IdUser, ct));
}

public sealed record GetUserRolesQuery : IRequest<Result<IReadOnlyList<UserRole>>>;

internal sealed class GetUserRolesHandler(IUsersRepository repo)
    : IRequestHandler<GetUserRolesQuery, Result<IReadOnlyList<UserRole>>>
{
    public async Task<Result<IReadOnlyList<UserRole>>> Handle(GetUserRolesQuery req, CancellationToken ct)
        => Result<IReadOnlyList<UserRole>>.Success(await repo.GetUserRolesAsync(ct));
}

public sealed record CanLoginAsQuery(int IdAppUser, int IdTargetUser) : IRequest<Result<bool>>;

internal sealed class CanLoginAsHandler(IUsersRepository repo)
    : IRequestHandler<CanLoginAsQuery, Result<bool>>
{
    public async Task<Result<bool>> Handle(CanLoginAsQuery req, CancellationToken ct)
        => Result<bool>.Success(await repo.CanLoginAsAsync(req.IdAppUser, req.IdTargetUser, ct));
}

public sealed record AllowSiteSetupQuery(int IdLead, int IdWebsite) : IRequest<Result<bool>>;

internal sealed class AllowSiteSetupHandler(IUsersRepository repo)
    : IRequestHandler<AllowSiteSetupQuery, Result<bool>>
{
    public async Task<Result<bool>> Handle(AllowSiteSetupQuery req, CancellationToken ct)
        => Result<bool>.Success(await repo.AllowSiteSetupAsync(req.IdLead, req.IdWebsite, ct));
}

// â”€â”€ Auth tokens â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record GetTempAuthTokenQuery(int IdAppUser) : IRequest<Result<TempAuthToken?>>;

internal sealed class GetTempAuthTokenHandler(IUsersRepository repo)
    : IRequestHandler<GetTempAuthTokenQuery, Result<TempAuthToken?>>
{
    public async Task<Result<TempAuthToken?>> Handle(GetTempAuthTokenQuery req, CancellationToken ct)
        => Result<TempAuthToken?>.Success(await repo.GetTempAuthTokenAsync(req.IdAppUser, ct));
}

public sealed record IsValidExchangeAccountQuery(string Email) : IRequest<Result<bool>>;

internal sealed class IsValidExchangeAccountHandler(IUsersRepository repo)
    : IRequestHandler<IsValidExchangeAccountQuery, Result<bool>>
{
    public async Task<Result<bool>> Handle(IsValidExchangeAccountQuery req, CancellationToken ct)
        => Result<bool>.Success(await repo.IsValidExchangeAccountAsync(req.Email, ct));
}

// â”€â”€ Static / registration â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record GetStaticPageQuery(string? Page) : IRequest<Result<string?>>;

internal sealed class GetStaticPageHandler(IUsersRepository repo)
    : IRequestHandler<GetStaticPageQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetStaticPageQuery req, CancellationToken ct)
        => Result<string?>.Success(await repo.GetStaticPageAsync(req.Page, ct));
}

public sealed record GetCustomerDocumentTypesQuery : IRequest<Result<IReadOnlyList<CustomerDocumentType>>>;

internal sealed class GetCustomerDocumentTypesHandler(IUsersRepository repo)
    : IRequestHandler<GetCustomerDocumentTypesQuery, Result<IReadOnlyList<CustomerDocumentType>>>
{
    public async Task<Result<IReadOnlyList<CustomerDocumentType>>> Handle(GetCustomerDocumentTypesQuery req, CancellationToken ct)
        => Result<IReadOnlyList<CustomerDocumentType>>.Success(await repo.GetCustomerDocumentTypesAsync(ct));
}

// â”€â”€ Password reset â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record ValidateResetTokenQuery(string Token) : IRequest<Result<bool>>;

internal sealed class ValidateResetTokenHandler(IUsersRepository repo)
    : IRequestHandler<ValidateResetTokenQuery, Result<bool>>
{
    public async Task<Result<bool>> Handle(ValidateResetTokenQuery req, CancellationToken ct)
        => Result<bool>.Success(await repo.ValidateResetTokenAsync(req.Token, ct));
}

