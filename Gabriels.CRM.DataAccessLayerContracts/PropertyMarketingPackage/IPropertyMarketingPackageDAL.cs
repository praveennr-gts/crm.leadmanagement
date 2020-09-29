using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.DataAccessLayerContracts.PropertyMarketingPackage
{
	[Intercept(InterceptorService.Security)]
	public interface IPropertyMarketingPackageDAL
	{
		Task<bool> CheckIfListingHasAcceptedPackageRequest(string idListing, int idAppUserContext);
	}
}
