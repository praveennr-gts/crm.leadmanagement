using Gabriels.CRM.Domain.Entities.Campaigns;
using Gabriels.CRM.Domain.Entities.Contacts;

namespace Gabriels.CRM.Domain.Interfaces;

public interface ICampaignRepository
{
    Task<IReadOnlyList<Campaign>> GetCampaignsAsync(string? type, int idWebsite, CancellationToken ct = default);
    Task<Campaign?> GetCampaignByIdAsync(int idCampaign, CancellationToken ct = default);
    Task<IReadOnlyList<CampaignEmail>> GetCampaignEmailsAsync(int idCampaign, CancellationToken ct = default);
    Task<IReadOnlyList<Contact>> GetCampaignContactsAsync(int idCampaign, CancellationToken ct = default);
    Task<int> GetCampaignEmailCountSentTodayAsync(int idWebsite, CancellationToken ct = default);
    Task<int> AddLeadCampaignAsync(int idContact, string searchFiltersJson, string? campaignName, int idWebsite, CancellationToken ct = default);
    Task UpdateListingSearchCampaignAsync(int idCampaign, string requestJson, CancellationToken ct = default);
    Task UpdateListingSearchStatusAsync(int idCampaign, int status, CancellationToken ct = default);
    Task UpdateListingSearchFiltersAsync(int idCampaign, string filtersJson, CancellationToken ct = default);
    Task ResetListingSearchAsync(int idCampaign, CancellationToken ct = default);
    Task DeleteListingSearchCampaignAsync(int idCampaign, CancellationToken ct = default);
    Task<IReadOnlyList<ListingSearchTemplate>> GetListingSearchTemplatesAsync(int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<Campaign>> GetListingSearchCampaignsByContactAsync(int idContact, CancellationToken ct = default);
    Task<IReadOnlyList<string>> GetMassEmailRecipientGroupsAsync(int idWebsite, CancellationToken ct = default);
    Task<int> AddDripCampaignAsync(string campaignJson, int idWebsite, CancellationToken ct = default);
    Task UpdateDripCampaignAsync(int idCampaign, string campaignJson, CancellationToken ct = default);
    Task AddDripCampaignRecipientsAsync(int idCampaign, string recipientsJson, CancellationToken ct = default);
    Task<IReadOnlyList<DripCampaign>> GetPendingDripEmailsAsync(int idWebsite, CancellationToken ct = default);
    Task UpdateCampaignStatusAsync(int idCampaign, int status, CancellationToken ct = default);
    Task UpdateCampaignScheduledTimeAsync(int idCampaign, DateTimeOffset scheduledDateTime, CancellationToken ct = default);
    Task UpdateDripEmailStatusAsync(int idCampaign, int status, CancellationToken ct = default);
}
