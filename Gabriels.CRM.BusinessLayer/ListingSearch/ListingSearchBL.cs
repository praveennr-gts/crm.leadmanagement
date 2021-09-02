using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayerContracts.ListingSearch;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.ListingSearch
{
	public class ListingSearchBL : BaseBL, IListingSearchBL
	{

		private readonly IListingSearchDAL _listingSearchDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;

		public ListingSearchBL(IApplicationUserProvider applicationUserProvider, IListingSearchDAL listingSearchDAL)
		{
			_applicationUserProvider = applicationUserProvider;
			_listingSearchDAL = listingSearchDAL;
		}
		public async Task<bool> ResetListingSearchAsync(int idCampaign, bool reset)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			return (await _listingSearchDAL.ResetListingSearchAsync(user.CurrentContext.IdAppUserContext, idCampaign, reset) > 0);
		}

		public async Task<bool> UpdateListingSearchFiltersAsync(int idCampaign, string serializedSearchParameters)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			return (await _listingSearchDAL.UpdateListingSearchFiltersAsync(user.CurrentContext.IdAppUserContext, idCampaign, serializedSearchParameters) > 0);
		}

		public async Task<bool> UpdateListingSearchStatusAsync(int idCampaign, bool status)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			return (await _listingSearchDAL.UpdateListingSearchStatusAsync(user.CurrentContext.IdAppUserContext, idCampaign, status) > 0);
		}
		public async Task<bool> UpdateListingSearchCampaignAsync(int idAppUser, int idAccountGroup, int idCampaign, string idAgent, string name, IEnumerable<IntValue> idContacts, int? frequency, int? idAlertType, int? idTemplate)
		{
			var result = await _listingSearchDAL.UpdateListingSearchCampaignAsync(idAppUser, idAccountGroup, idCampaign, idAgent, name, Mapper.Map<IEnumerable<IntValueInfo>>(idContacts), frequency, idAlertType, idTemplate);
			return result > 0;
		}
		public async Task<bool> DeleteListingSearchCampaignAsync(int idAppUserContext, int idCampaign, string idAgent)
		{
			var result = await _listingSearchDAL.DeleteListingSearchCampaignAsync(idAppUserContext, idCampaign, idAgent);
			return result > 0;
		}
		public async Task<int> AddLeadCampaignAsync(int idAppUserContext, int idAccountGroup, string createdBy, string name, IEnumerable<IntValue> idContacts, int frequency, int idTemplate, int idAlertType, string serializedSearchParameters, bool? active)
		{
			return await _listingSearchDAL.AddLeadCampaignAsync(idAppUserContext, idAccountGroup, createdBy, name, Mapper.Map<IEnumerable<IntValueInfo>>(idContacts), frequency, idTemplate, idAlertType, serializedSearchParameters, active);
		}
	}
}
