using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Listings.ListingsES;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.BusinessLayer.Listings
{
	[Intercept(InterceptorService.Security)]
	public interface IListingsDataBL
	{
		Task<ListingData> GetListingInfoAsync(string accountHierarchy, string idListing);

		Task<IEnumerable<ListingDataMultimedia>> GetListingMultimediaAsync(string accountHierarchy, string idListing);
	}
}