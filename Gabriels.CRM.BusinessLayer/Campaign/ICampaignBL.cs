using Gabriels.CRM.BusinessLayer.Entities.Campaigns;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.Common.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Campaigns
{
	public interface ICampaignBL
	{
		Task<bool> UpdateCampaignScheduledDateTimeAsync(int idCampaign, DateTime scheduledDateTime);

		Task<IEnumerable<ListingSearchCampaign>> GetListingSearchCampaignsByIdContactAsync(int idContact);

		Task<IEnumerable<DripMarketingCampaign>> GetDripMarketingCampaignsByIdContactAsync(int idContact);

		Task<IEnumerable<DripMarketingCampaign>> GetDripMarketingCampaignsByIdListingAsync(string idListing);

		Task<int> GetCampaignEmailCountSentTodayByUserAsync();

		Task<QueueDripEmailPending> GetQueueDripEmailPendingAsync(int idCampaign);

		Task<bool> UpdateQueueDripEmailAsync(int idDripEmail, string subject, string body);

		Task<bool> UpdateDripEmailStatusAsync(int idDripEmail, int processStatus);

		Task<bool> UpdateCampaignStatusAsync(int idCampaign, bool status);

		Task<IEnumerable<ListingSearchCampaign>> GetListingSearchesAsync();

		Task<Tuple<IEnumerable<MassEmailCampaign>, int>> GetMassEmailCampaignAsync(int recordsFrom, int recordsTo, string showActive, string searchTerm, string orderBy, bool orderAscending);

		Task<IEnumerable<DripMarketingCampaign>> GetDripMarketingCampaignsAsync();

		Task<ListingSearchCampaign> GetListingSearchByIdAsync(int id);

		Task<IEnumerable<CampaignEmail>> GetCampaignEmailsAsync(int idCampaign, int idContact);

		Task<IEnumerable<CampaignEmailImpression>> GetCampaignEmailImpressionsAsync(int idCampaign, int idContact);		
		
		Task<bool> UpdateDripMarketingCampaignAsync(int idDripEmail, string subject, string body,
			string processStatus);

		Task<bool> AddDripMarketingCampaignAsync(int idContact, int idDripMarketingWorkflow, string startDate, string idListing, int idCampaignType);

		Task<int> AddMassEmailCampaignAsync(string campaignName, int idEmailTemplate, string previewEmailHtml,
			string previewEmailSubject, bool postToYapmo = false);

		Task<CampaignReciepientGroups> GetMassEmailRecipientGroupsAsync(int idCampaign);
	}
}