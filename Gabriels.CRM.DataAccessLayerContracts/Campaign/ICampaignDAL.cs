using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Campaigns;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.Campaigns
{
	[Intercept(InterceptorService.Security)]
	public interface ICampaignDAL
	{
		Task<int> UpdateCampaignScheduledDateTimeAsync(int idCampaign, DateTime scheduledDateTime, int idAppUserContext);

		Task<IEnumerable<ListingSearchCampaignInfo>> GetListingSearchCampaignsByIdContactAsync(int idContact, int idAppUserContext);

		Task<IEnumerable<DripMarketingCampaignInfo>> GetDripMarketingCampaignsByIdContactAsync(int idContact, int idAppUserContext);

		Task<IEnumerable<DripMarketingCampaignInfo>> GetDripMarketingCampaignsByIdListingAsync(string idListing, int idAppUserContext);

		Task<int> GetCampaignEmailCountSentTodayByUserAsync(int idAppUserContext);

		Task<QueueDripEmailPendingInfo> GetQueueDripEmailPendingAsync(int idCampaign);

		Task<int> UpdateQueueDripEmailAsync(int idDripEmail, string subject, string body);

		Task<int> UpdateDripEmailStatusAsync(int idDripEmail, int processStatus);

		Task<int> UpdateCampaignStatusAsync(int idCampaign, string status, int idAppUserContext);

		Task<IEnumerable<ListingSearchCampaignInfo>> GetListingSearchesAsync(int idAppUserContext, int idCampaignType);

		Task<Tuple<IEnumerable<MassEmailCampaignInfo>, int>> GetMassEmailCampaignAsync(int recordsFrom, int recordsTo, string showActive, string searchTerm, string orderBy, bool orderAscending, int idAppUserContext, int idCampaignType);

		Task<IEnumerable<DripMarketingCampaignInfo>> GetDripMarketingCampaignsAsync(int idAppUserContext, int idCampaignType);

		Task<ListingSearchCampaignInfo> GetListingSearchByIdAsync(int idCampaign, int idAppUserContext);

		Task<IEnumerable<CampaignEmailInfo>> GetCampaignEmailsAsync(int idCampaign, int idContact);

		Task<IEnumerable<CampaignEmailImpressionInfo>> GetCampaignEmailImpressionsAsync(int idCampaign, int idContact);

		Task<int> UpdateDripMarketingCampaignAsync(int idDripEmail, string subject, string body,
			string processStatus);

		Task<int> AddDripMarketingCampaignAsync(int idContact, int idDripMarketingWorkflow, DateTime? startDate, string idListing, int idCampaignType, string idAgent, int idAppUserContext, string createdby);

		Task<int> AddMassEmailCampaignAsync(string campaignName, int idEmailTemplate, string previewEmailHtml, string previewEmailSubject, bool postToYapmo, int idAppUserContext, string createdby, int idAccountGroup);

		Task<CampaignReciepientGroupsInfo> GetMassEmailRecipientGroupsAsync(int idCampaign, int idAppUserContext);
	}
}
