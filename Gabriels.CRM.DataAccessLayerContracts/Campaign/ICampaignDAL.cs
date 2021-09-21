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

		Task<int> UpdateCampaignStatusAsync(int idCampaign, int idAppUserContext, string active);

		Task<IEnumerable<ListingSearchCampaignInfo>> GetListingSearchesAsync(int idAppUserContext, int idCampaignType);

		Task<Tuple<IEnumerable<MassEmailCampaignInfo>, int>> GetMassEmailCampaignAsync(int idAppUserContext, int idCampaignType, int recordsFrom, int recordsTo, string showActive, string searchTerm, string orderBy, bool orderAscending);

		Task<IEnumerable<DripMarketingCampaignInfo>> GetDripMarketingCampaignsAsync(int idAppUserContext, int idCampaignType);

		Task<ListingSearchCampaignInfo> GetListingSearchByIdAsync(int idAppUserContext, int idCampaign);

		Task<IEnumerable<CampaignEmailInfo>> GetCampaignEmailsAsync(int idCampaign, int idContact);

		Task<IEnumerable<CampaignEmailImpressionInfo>> GetCampaignEmailImpressionsAsync(int idCampaign, int idContact);

		Task<int> UpdateDripMarketingCampaignAsync(int idDripEmail, string subject, string body,
			string processStatus);

		Task<int> AddDripMarketingCampaignAsync(int idAppUserContext, int idContact, int idDripMarketingWorkflow, string createdby, DateTime startDate, string idListing, int idCampaignType, string idAgent);

		Task<int> AddMassEmailCampaignAsync(int idAppUserContext, string campaignName, string createdby, int idAccountGroup, int idEmailTemplate, string previewEmailHtml, string previewEmailSubject, int postToYapmo);

		Task<CampaignReciepientGroupsInfo> GetMassEmailRecipientGroupsAsync(int idAppUserContext, int idCampaign);
	}
}
