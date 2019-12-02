using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing;

namespace Gabriels.CRM.DataAccessLayerContracts.Listings
{
	[Intercept(InterceptorService.Security)]
	public interface IListingsDataDAL
	{
		Task<ListingDataInfo> GetListingInfoAsync(string accountHierarchy, string idListing);

		Task<IEnumerable<ListingDataMultimediaInfo>> GetListingMultimediaAsync(string accountHierarchy, string idListing);
	}
}