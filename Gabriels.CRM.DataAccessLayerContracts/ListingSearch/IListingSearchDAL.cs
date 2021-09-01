using Gabriels.CRM.DataAccessLayer.Entities.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.ListingSearch
{
	public interface IListingSearchDAL
	{
		Task<int> UpdateListingSearchFiltersAsync(int idAppUserContext, int idCampaign, string serializedSearchParameters);
		Task<int> UpdateListingSearchStatusAsync(int idAppUserContext, int idCampaign, bool status);
		Task<int> ResetListingSearchAsync(int idAppUserContext, int idCampaign, bool reset);
		Task<int> UpdateListingSearchCampaignAsync(int idAppUser, int idAccountGroup, int idCampaign,
			string idAgent, string name, IEnumerable<IntValueInfo> idContacts, int? frequency, int? idAlertType, int? idTemplate);
		Task<int> DeleteListingSearchCampaignAsync(int idAppUserContext, int idCampaign, string idAgent);
		Task<int> AddLeadCampaignAsync(int idAppUserContext,
			int idAccountGroup,
			string createdBy,
			string name,
			IEnumerable<IntValueInfo> idContacts,
			int frequency,
			int idTemplate,
			int idAlertType,
			string serializedSearchParameters,
			bool? active
		);
	}
}
