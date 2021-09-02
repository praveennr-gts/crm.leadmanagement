using Gabriels.CRM.BusinessLayer.Entities.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.ListingSearch
{
	public interface IListingSearchBL
	{
		Task<bool> UpdateListingSearchFiltersAsync(int idCampaign, string serializedSearchParameters);
		Task<bool> UpdateListingSearchStatusAsync(int idCampaign, bool status);
		Task<bool> ResetListingSearchAsync(int idCampaign, bool reset);
		Task<bool> UpdateListingSearchCampaignAsync(int idAppUser, int idAccountGroup, int idCampaign,
			string idAgent, string name, IEnumerable<IntValue> idContacts, int? frequency, int? idAlertType, int? idTemplate);
		Task<bool> DeleteListingSearchCampaignAsync(int idAppUserContext, int idCampaign, string idAgent);
		Task<int> AddLeadCampaignAsync(int idAppUserContext,
			int idAccountGroup,
			string createdBy,
			string name,
			IEnumerable<IntValue> idContacts,
			int frequency,
			int idTemplate,
			int idAlertType,
			string serializedSearchParameters,
			bool? active
		);
	}
}
