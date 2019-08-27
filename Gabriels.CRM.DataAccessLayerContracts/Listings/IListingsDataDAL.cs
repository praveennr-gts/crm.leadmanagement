using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing;

namespace Gabriels.CRM.DataAccessLayerContracts.Listings
{
	[Intercept(InterceptorService.Security)]
	public interface IListingsDataDAL
	{
		Task<ListingDataInfo> GetListingInfoAsync(int idWebsite, string idListing);

		Task<IEnumerable<ListingDataMultimediaInfo>> GetListingMultimediaAsync(int idWebsite, string idListing);
	}
}