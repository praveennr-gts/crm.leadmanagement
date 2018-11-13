using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.BusinessLayer.PropertyMarketingPackage
{
	[Intercept(InterceptorService.Security)]
	public interface IPropertyMarketingPackageBL
	{
		Task<bool> CheckIfListingHasAcceptedPackageRequest(string idListing);
	}
}