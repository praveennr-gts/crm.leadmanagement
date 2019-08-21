using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing;

namespace Gabriels.CRM.DataAccessLayerContracts.Listings
{
	[Intercept(InterceptorService.Security)]
	public interface IListingsDataDAL
	{
		Task<TypeListingInfo> GetListingInfoAsync(int idWebsite, string idListing);

		Task<TypeListingInfo> GetListingExtraInfoAsync(int idAccountGroup, int idAccount, string idListing);

		Task<TypeListingInfo> GetListingMultimediaAsync(int idWebsite, string idListing);
	}
}