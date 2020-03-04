using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.ListingSearch
{
	public interface IListingSearchBL
	{

		Task<bool> UpdateListingSearchFiltersAsync(int idCampaign, string serializedSearchParameters);
		Task<bool> UpdateListingSearchStatusAsync(int idCampaign, bool status);
		Task<bool> ResetListingSearchAsync(int idCampaign, bool reset);
	}
}
