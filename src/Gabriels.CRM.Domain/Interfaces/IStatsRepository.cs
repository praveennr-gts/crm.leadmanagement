using Gabriels.CRM.Domain.Entities.Contacts;
using Gabriels.CRM.Domain.Entities.Leads;

namespace Gabriels.CRM.Domain.Interfaces;

public interface IStatsRepository
{
    Task<LatestLeadMessage?> GetLatestLeadMessageAsync(int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<LatestLeadCount>> GetLatestLeadCountAsync(int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<ContactStatus>> GetContactStatusCountAsync(int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<TagCount>> GetTagCountAsync(int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<TagCount>> GetPredefinedTagValuesAsync(int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<ActivityType>> GetActivityTypesAsync(int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<ActivitySummary>> GetAgentActivitySummaryAsync(int idWebsite, DateOnly? from, DateOnly? to, string groupBy, CancellationToken ct = default);
    Task<IReadOnlyList<ActivityTicker>> GetActivityTickerCountsAsync(int idWebsite, CancellationToken ct = default);
    Task<MassEmailStats?> GetMassEmailStatsAsync(int idCampaign, CancellationToken ct = default);
    Task<IReadOnlyList<MassEmailClickStats>> GetMassEmailClickThroughStatsAsync(int idCampaign, CancellationToken ct = default);
    Task<IReadOnlyList<MassEmailContactStats>> GetMassEmailContactStatsAsync(int idCampaign, CancellationToken ct = default);
    Task<IReadOnlyList<Gabriels.CRM.Domain.Entities.Leads.LaunchStatus>> GetLaunchAllStatusAsync(int idWebsite, CancellationToken ct = default);
    Task<Gabriels.CRM.Domain.Entities.Leads.LaunchStatus?> GetLaunchStatusByIdAsync(int idStatus, CancellationToken ct = default);
    Task UpdateLaunchStatusAsync(int idStatus, int status, string? notes, CancellationToken ct = default);
    Task<AeProjectConfig?> GetAeProjectConfigAsync(int idWebsite, CancellationToken ct = default);
    Task AppendAeProjectLogAsync(int idProject, string logEntry, CancellationToken ct = default);
    Task<IReadOnlyList<LocationSuggestItem>> GetLocationSuggestAsync(string term, int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<RegionWithCount>> GetRegionsByNameWithCountAsync(string? term, int idWebsite, CancellationToken ct = default);
}
