using Gabriels.CRM.DataAccessLayerContracts.Listings;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Listings.ListingsES;
using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Listings
{
	public class ListingsDataBL : BaseBL, IListingsDataBL
	{
		private readonly IListingsDataDAL _listingsDataDAL;

		public ListingsDataBL(IListingsDataDAL listingsDataDAL)
		{
			_listingsDataDAL = listingsDataDAL;
		}

		public async Task<ListingData> GetListingInfoAsync(string accountHierarchy, string idListing)
		{
			var result = await _listingsDataDAL.GetListingInfoAsync(accountHierarchy, idListing);

			return Mapper.Map<ListingData>(result);
		}

		public async Task<IEnumerable<ListingDataMultimedia>> GetListingMultimediaAsync(string accountHierarchy, string idListing)
		{
			var result = await _listingsDataDAL.GetListingMultimediaAsync(accountHierarchy, idListing);

			return Mapper.Map<IEnumerable<ListingDataMultimedia>>(result);
		}
	}
}
