using Gabriels.CRM.BusinessLayer.Entities.Campaigns;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Campaigns
{
	public interface ICampaignBL
	{
		Task<bool> UpdateCampaignScheduledDateTimeAsync(int idCampaign, DateTime scheduledDateTime);

		Task<IEnumerable<ListingSearchCampaign>> GetListingSearchCampaignsByIdLeadAsync(int idLead);

		Task<IEnumerable<DripMarketingCampaign>> GetDripMarketingCampaignsByIdLeadAsync(int idLead);

		Task<IEnumerable<DripMarketingCampaign>> GetDripMarketingCampaignsByIdListingAsync(string idListing);
	}
}