using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Campaigns;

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

	}
}
