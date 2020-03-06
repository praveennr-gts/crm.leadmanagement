using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.ListingSearch
{
	public interface IListingSearchDAL
	{
		Task<int> UpdateListingSearchFiltersAsync(int idAppUserContext, int idCampaign, string serializedSearchParameters);
		Task<int> UpdateListingSearchStatusAsync(int idAppUserContext, int idCampaign, bool status);
		Task<int> ResetListingSearchAsync(int idAppUserContext, int idCampaign, bool reset);
	}
}
