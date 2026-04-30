using Gabriels.CRM.Domain.Entities.Configuration;
using Gabriels.CRM.Domain.Entities.Contacts;
using Gabriels.CRM.Domain.Entities.Leads;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Configuration;

public sealed record GetValidatorConfigurationQuery(int IdWebsite) : IRequest<Result<string?>>;
public sealed class GetValidatorConfigurationQueryHandler(IConfigurationRepository r) : IRequestHandler<GetValidatorConfigurationQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetValidatorConfigurationQuery q, CancellationToken ct) => Result.Success(await r.GetValidatorConfigurationAsync(q.IdWebsite, ct));
}

public sealed record GetDocuSignConfigurationQuery(int IdWebsite) : IRequest<Result<string?>>;
public sealed class GetDocuSignConfigurationQueryHandler(IConfigurationRepository r) : IRequestHandler<GetDocuSignConfigurationQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetDocuSignConfigurationQuery q, CancellationToken ct) => Result.Success(await r.GetDocuSignConfigurationAsync(q.IdWebsite, ct));
}

public sealed record GetMenuLinksQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<ConfigurationItem>>>;
public sealed class GetMenuLinksQueryHandler(IConfigurationRepository r) : IRequestHandler<GetMenuLinksQuery, Result<IReadOnlyList<ConfigurationItem>>>
{
    public async Task<Result<IReadOnlyList<ConfigurationItem>>> Handle(GetMenuLinksQuery q, CancellationToken ct) => Result.Success(await r.GetMenuLinksAsync(q.IdWebsite, ct));
}

public sealed record GetCampaignEmailLimitsQuery(int IdWebsite) : IRequest<Result<string?>>;
public sealed class GetCampaignEmailLimitsQueryHandler(IConfigurationRepository r) : IRequestHandler<GetCampaignEmailLimitsQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetCampaignEmailLimitsQuery q, CancellationToken ct) => Result.Success(await r.GetCampaignEmailLimitsAsync(q.IdWebsite, ct));
}

public sealed record GetListingEnhancementConfigurationQuery(int IdWebsite) : IRequest<Result<string?>>;
public sealed class GetListingEnhancementConfigurationQueryHandler(IConfigurationRepository r) : IRequestHandler<GetListingEnhancementConfigurationQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetListingEnhancementConfigurationQuery q, CancellationToken ct) => Result.Success(await r.GetListingEnhancementConfigurationAsync(q.IdWebsite, ct));
}

public sealed record GetDashboardWidgetsConfigurationQuery(int IdWebsite) : IRequest<Result<string?>>;
public sealed class GetDashboardWidgetsConfigurationQueryHandler(IConfigurationRepository r) : IRequestHandler<GetDashboardWidgetsConfigurationQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetDashboardWidgetsConfigurationQuery q, CancellationToken ct) => Result.Success(await r.GetDashboardWidgetsConfigurationAsync(q.IdWebsite, ct));
}

public sealed record GetLeadSummaryConfigurationQuery(int IdWebsite) : IRequest<Result<string?>>;
public sealed class GetLeadSummaryConfigurationQueryHandler(IConfigurationRepository r) : IRequestHandler<GetLeadSummaryConfigurationQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetLeadSummaryConfigurationQuery q, CancellationToken ct) => Result.Success(await r.GetLeadSummaryConfigurationAsync(q.IdWebsite, ct));
}

public sealed record GetWidgetsStatsConfigurationQuery(int IdWebsite) : IRequest<Result<string?>>;
public sealed class GetWidgetsStatsConfigurationQueryHandler(IConfigurationRepository r) : IRequestHandler<GetWidgetsStatsConfigurationQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetWidgetsStatsConfigurationQuery q, CancellationToken ct) => Result.Success(await r.GetWidgetsStatsConfigurationAsync(q.IdWebsite, ct));
}

public sealed record GetDuplicatedContactsWidgetConfigurationQuery(int IdWebsite) : IRequest<Result<string?>>;
public sealed class GetDuplicatedContactsWidgetConfigurationQueryHandler(IConfigurationRepository r) : IRequestHandler<GetDuplicatedContactsWidgetConfigurationQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetDuplicatedContactsWidgetConfigurationQuery q, CancellationToken ct) => Result.Success(await r.GetDuplicatedContactsWidgetConfigurationAsync(q.IdWebsite, ct));
}

public sealed record GetDuplicatedContactsNotificationWidgetConfigurationQuery(int IdWebsite) : IRequest<Result<string?>>;
public sealed class GetDuplicatedContactsNotificationWidgetConfigurationQueryHandler(IConfigurationRepository r) : IRequestHandler<GetDuplicatedContactsNotificationWidgetConfigurationQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetDuplicatedContactsNotificationWidgetConfigurationQuery q, CancellationToken ct) => Result.Success(await r.GetDuplicatedContactsNotificationWidgetConfigurationAsync(q.IdWebsite, ct));
}

public sealed record GetRecentInquiriesWidgetConfigurationQuery(int IdWebsite) : IRequest<Result<string?>>;
public sealed class GetRecentInquiriesWidgetConfigurationQueryHandler(IConfigurationRepository r) : IRequestHandler<GetRecentInquiriesWidgetConfigurationQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetRecentInquiriesWidgetConfigurationQuery q, CancellationToken ct) => Result.Success(await r.GetRecentInquiriesWidgetConfigurationAsync(q.IdWebsite, ct));
}

public sealed record GetSalesPipelineWidgetConfigurationQuery(int IdWebsite) : IRequest<Result<string?>>;
public sealed class GetSalesPipelineWidgetConfigurationQueryHandler(IConfigurationRepository r) : IRequestHandler<GetSalesPipelineWidgetConfigurationQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetSalesPipelineWidgetConfigurationQuery q, CancellationToken ct) => Result.Success(await r.GetSalesPipelineWidgetConfigurationAsync(q.IdWebsite, ct));
}

public sealed record GetCalendarEventsWidgetConfigurationQuery(int IdWebsite) : IRequest<Result<string?>>;
public sealed class GetCalendarEventsWidgetConfigurationQueryHandler(IConfigurationRepository r) : IRequestHandler<GetCalendarEventsWidgetConfigurationQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetCalendarEventsWidgetConfigurationQuery q, CancellationToken ct) => Result.Success(await r.GetCalendarEventsWidgetConfigurationAsync(q.IdWebsite, ct));
}

public sealed record GetNewListingsWidgetConfigurationQuery(int IdWebsite) : IRequest<Result<string?>>;
public sealed class GetNewListingsWidgetConfigurationQueryHandler(IConfigurationRepository r) : IRequestHandler<GetNewListingsWidgetConfigurationQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetNewListingsWidgetConfigurationQuery q, CancellationToken ct) => Result.Success(await r.GetNewListingsWidgetConfigurationAsync(q.IdWebsite, ct));
}

public sealed record GetMarketPulseWidgetConfigurationQuery(int IdWebsite) : IRequest<Result<string?>>;
public sealed class GetMarketPulseWidgetConfigurationQueryHandler(IConfigurationRepository r) : IRequestHandler<GetMarketPulseWidgetConfigurationQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetMarketPulseWidgetConfigurationQuery q, CancellationToken ct) => Result.Success(await r.GetMarketPulseWidgetConfigurationAsync(q.IdWebsite, ct));
}

public sealed record GetNewsWidgetConfigurationQuery(int IdWebsite) : IRequest<Result<string?>>;
public sealed class GetNewsWidgetConfigurationQueryHandler(IConfigurationRepository r) : IRequestHandler<GetNewsWidgetConfigurationQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetNewsWidgetConfigurationQuery q, CancellationToken ct) => Result.Success(await r.GetNewsWidgetConfigurationAsync(q.IdWebsite, ct));
}

public sealed record GetContactManagerColumnsConfigurationQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<ContactManagerColumn>>>;
public sealed class GetContactManagerColumnsConfigurationQueryHandler(IConfigurationRepository r) : IRequestHandler<GetContactManagerColumnsConfigurationQuery, Result<IReadOnlyList<ContactManagerColumn>>>
{
    public async Task<Result<IReadOnlyList<ContactManagerColumn>>> Handle(GetContactManagerColumnsConfigurationQuery q, CancellationToken ct) => Result.Success(await r.GetContactManagerColumnsConfigurationAsync(q.IdWebsite, ct));
}

public sealed record GetPropertyTypesQuery : IRequest<Result<IReadOnlyList<Lookup>>>;
public sealed class GetPropertyTypesQueryHandler(IConfigurationRepository r) : IRequestHandler<GetPropertyTypesQuery, Result<IReadOnlyList<Lookup>>>
{
    public async Task<Result<IReadOnlyList<Lookup>>> Handle(GetPropertyTypesQuery _, CancellationToken ct) => Result.Success(await r.GetPropertyTypesAsync(ct));
}

public sealed record GetLifeStylesQuery : IRequest<Result<IReadOnlyList<Lookup>>>;
public sealed class GetLifeStylesQueryHandler(IConfigurationRepository r) : IRequestHandler<GetLifeStylesQuery, Result<IReadOnlyList<Lookup>>>
{
    public async Task<Result<IReadOnlyList<Lookup>>> Handle(GetLifeStylesQuery _, CancellationToken ct) => Result.Success(await r.GetLifeStylesAsync(ct));
}

public sealed record GetChannelsQuery : IRequest<Result<IReadOnlyList<Lookup>>>;
public sealed class GetChannelsQueryHandler(IConfigurationRepository r) : IRequestHandler<GetChannelsQuery, Result<IReadOnlyList<Lookup>>>
{
    public async Task<Result<IReadOnlyList<Lookup>>> Handle(GetChannelsQuery _, CancellationToken ct) => Result.Success(await r.GetChannelsAsync(ct));
}

public sealed record GetClientCustomerTypesQuery : IRequest<Result<IReadOnlyList<Lookup>>>;
public sealed class GetClientCustomerTypesQueryHandler(IConfigurationRepository r) : IRequestHandler<GetClientCustomerTypesQuery, Result<IReadOnlyList<Lookup>>>
{
    public async Task<Result<IReadOnlyList<Lookup>>> Handle(GetClientCustomerTypesQuery _, CancellationToken ct) => Result.Success(await r.GetClientCustomerTypesAsync(ct));
}

public sealed record GetPropertyDescriptionTypesQuery : IRequest<Result<IReadOnlyList<Lookup>>>;
public sealed class GetPropertyDescriptionTypesQueryHandler(IConfigurationRepository r) : IRequestHandler<GetPropertyDescriptionTypesQuery, Result<IReadOnlyList<Lookup>>>
{
    public async Task<Result<IReadOnlyList<Lookup>>> Handle(GetPropertyDescriptionTypesQuery _, CancellationToken ct) => Result.Success(await r.GetPropertyDescriptionTypesAsync(ct));
}

public sealed record GetContactSecondaryOwnerConfigurationQuery(int IdWebsite) : IRequest<Result<string?>>;
public sealed class GetContactSecondaryOwnerConfigurationQueryHandler(IConfigurationRepository r) : IRequestHandler<GetContactSecondaryOwnerConfigurationQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetContactSecondaryOwnerConfigurationQuery q, CancellationToken ct) => Result.Success(await r.GetContactSecondaryOwnerConfigurationAsync(q.IdWebsite, ct));
}

public sealed record GetFollowUpLeadConfigurationQuery(int IdWebsite) : IRequest<Result<string?>>;
public sealed class GetFollowUpLeadConfigurationQueryHandler(IConfigurationRepository r) : IRequestHandler<GetFollowUpLeadConfigurationQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetFollowUpLeadConfigurationQuery q, CancellationToken ct) => Result.Success(await r.GetFollowUpLeadConfigurationAsync(q.IdWebsite, ct));
}

public sealed record GetContactStatusesQuery : IRequest<Result<IReadOnlyList<ContactStatus>>>;
public sealed class GetContactStatusesQueryHandler(IConfigurationRepository r) : IRequestHandler<GetContactStatusesQuery, Result<IReadOnlyList<ContactStatus>>>
{
    public async Task<Result<IReadOnlyList<ContactStatus>>> Handle(GetContactStatusesQuery _, CancellationToken ct) => Result.Success(await r.GetContactStatusesAsync(ct));
}

public sealed record GetPropertyPurposesQuery : IRequest<Result<IReadOnlyList<Lookup>>>;
public sealed class GetPropertyPurposesQueryHandler(IConfigurationRepository r) : IRequestHandler<GetPropertyPurposesQuery, Result<IReadOnlyList<Lookup>>>
{
    public async Task<Result<IReadOnlyList<Lookup>>> Handle(GetPropertyPurposesQuery _, CancellationToken ct) => Result.Success(await r.GetPropertyPurposesAsync(ct));
}

public sealed record GetContactTitlesQuery : IRequest<Result<IReadOnlyList<Lookup>>>;
public sealed class GetContactTitlesQueryHandler(IConfigurationRepository r) : IRequestHandler<GetContactTitlesQuery, Result<IReadOnlyList<Lookup>>>
{
    public async Task<Result<IReadOnlyList<Lookup>>> Handle(GetContactTitlesQuery _, CancellationToken ct) => Result.Success(await r.GetContactTitlesAsync(ct));
}

public sealed record GetUserStatusesQuery : IRequest<Result<IReadOnlyList<Lookup>>>;
public sealed class GetUserStatusesQueryHandler(IConfigurationRepository r) : IRequestHandler<GetUserStatusesQuery, Result<IReadOnlyList<Lookup>>>
{
    public async Task<Result<IReadOnlyList<Lookup>>> Handle(GetUserStatusesQuery _, CancellationToken ct) => Result.Success(await r.GetUserStatusesAsync(ct));
}

public sealed record GetBuyerTypesQuery : IRequest<Result<IReadOnlyList<Lookup>>>;
public sealed class GetBuyerTypesQueryHandler(IConfigurationRepository r) : IRequestHandler<GetBuyerTypesQuery, Result<IReadOnlyList<Lookup>>>
{
    public async Task<Result<IReadOnlyList<Lookup>>> Handle(GetBuyerTypesQuery _, CancellationToken ct) => Result.Success(await r.GetBuyerTypesAsync(ct));
}

public sealed record GetListingEntryTypesQuery : IRequest<Result<IReadOnlyList<Lookup>>>;
public sealed class GetListingEntryTypesQueryHandler(IConfigurationRepository r) : IRequestHandler<GetListingEntryTypesQuery, Result<IReadOnlyList<Lookup>>>
{
    public async Task<Result<IReadOnlyList<Lookup>>> Handle(GetListingEntryTypesQuery _, CancellationToken ct) => Result.Success(await r.GetListingEntryTypesAsync(ct));
}

public sealed record GetAlertTypesQuery : IRequest<Result<IReadOnlyList<Lookup>>>;
public sealed class GetAlertTypesQueryHandler(IConfigurationRepository r) : IRequestHandler<GetAlertTypesQuery, Result<IReadOnlyList<Lookup>>>
{
    public async Task<Result<IReadOnlyList<Lookup>>> Handle(GetAlertTypesQuery _, CancellationToken ct) => Result.Success(await r.GetAlertTypesAsync(ct));
}

public sealed record GetLevelOfInterestQuery : IRequest<Result<IReadOnlyList<LevelOfInterest>>>;
public sealed class GetLevelOfInterestQueryHandler(IConfigurationRepository r) : IRequestHandler<GetLevelOfInterestQuery, Result<IReadOnlyList<LevelOfInterest>>>
{
    public async Task<Result<IReadOnlyList<LevelOfInterest>>> Handle(GetLevelOfInterestQuery _, CancellationToken ct) => Result.Success(await r.GetLevelOfInterestAsync(ct));
}

public sealed record GetLeadTypeByContextQuery(int IdWebsite, int ContextId) : IRequest<Result<IReadOnlyList<LeadType>>>;
public sealed class GetLeadTypeByContextQueryHandler(IConfigurationRepository r) : IRequestHandler<GetLeadTypeByContextQuery, Result<IReadOnlyList<LeadType>>>
{
    public async Task<Result<IReadOnlyList<LeadType>>> Handle(GetLeadTypeByContextQuery q, CancellationToken ct) => Result.Success(await r.GetLeadTypeByContextAsync(q.IdWebsite, q.ContextId, ct));
}

public sealed record GetPhoneTypesQuery : IRequest<Result<IReadOnlyList<Lookup>>>;
public sealed class GetPhoneTypesQueryHandler(IConfigurationRepository r) : IRequestHandler<GetPhoneTypesQuery, Result<IReadOnlyList<Lookup>>>
{
    public async Task<Result<IReadOnlyList<Lookup>>> Handle(GetPhoneTypesQuery _, CancellationToken ct) => Result.Success(await r.GetPhoneTypesAsync(ct));
}

public sealed record GetSSLTicketStatusTypesQuery : IRequest<Result<IReadOnlyList<Lookup>>>;
public sealed class GetSSLTicketStatusTypesQueryHandler(IConfigurationRepository r) : IRequestHandler<GetSSLTicketStatusTypesQuery, Result<IReadOnlyList<Lookup>>>
{
    public async Task<Result<IReadOnlyList<Lookup>>> Handle(GetSSLTicketStatusTypesQuery _, CancellationToken ct) => Result.Success(await r.GetSSLTicketStatusTypesAsync(ct));
}

public sealed record GetHomePageTemplateCategoriesQuery : IRequest<Result<IReadOnlyList<Lookup>>>;
public sealed class GetHomePageTemplateCategoriesQueryHandler(IConfigurationRepository r) : IRequestHandler<GetHomePageTemplateCategoriesQuery, Result<IReadOnlyList<Lookup>>>
{
    public async Task<Result<IReadOnlyList<Lookup>>> Handle(GetHomePageTemplateCategoriesQuery _, CancellationToken ct) => Result.Success(await r.GetHomePageTemplateCategoriesAsync(ct));
}

public sealed record GetRegisterUserCitiesQuery : IRequest<Result<IReadOnlyList<Lookup>>>;
public sealed class GetRegisterUserCitiesQueryHandler(IConfigurationRepository r) : IRequestHandler<GetRegisterUserCitiesQuery, Result<IReadOnlyList<Lookup>>>
{
    public async Task<Result<IReadOnlyList<Lookup>>> Handle(GetRegisterUserCitiesQuery _, CancellationToken ct) => Result.Success(await r.GetRegisterUserCitiesAsync(ct));
}

public sealed record GetPaymentTypesQuery : IRequest<Result<IReadOnlyList<Lookup>>>;
public sealed class GetPaymentTypesQueryHandler(IConfigurationRepository r) : IRequestHandler<GetPaymentTypesQuery, Result<IReadOnlyList<Lookup>>>
{
    public async Task<Result<IReadOnlyList<Lookup>>> Handle(GetPaymentTypesQuery _, CancellationToken ct) => Result.Success(await r.GetPaymentTypesAsync(ct));
}
