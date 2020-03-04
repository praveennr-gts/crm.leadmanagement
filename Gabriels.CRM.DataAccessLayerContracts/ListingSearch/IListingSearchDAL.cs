using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.ListingSearch
{
	public interface IListingSearchDAL
	{
		Task<bool> UpdateListingSearchFiltersAsync(int idAppUserContext, int idCampaign, string serializedSearchParameters);
		Task<bool> UpdateListingSearchStatusAsync(int idAppUserContext, int idCampaign, bool status);
		Task<bool> ResetListingSearchAsync(int idAppUserContext, int idCampaign, bool reset);
	}
}
