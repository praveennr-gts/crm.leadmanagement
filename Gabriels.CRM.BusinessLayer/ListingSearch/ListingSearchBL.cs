using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.ListingSearch;

namespace Gabriels.CRM.BusinessLayer.ListingSearch
{
	public class ListingSearchBL : IListingSearchBL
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
	}
}
