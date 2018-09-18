using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Saml.Dotloop;

namespace Gabriels.CRM.DataAccessLayerContracts.Saml.Dotloop
{
	[Intercept(InterceptorService.Security)]
	public interface IDotloopServiceProviderDAL
	{
		Task<DotloopServiceProviderInfo> GetServiceProviderInfoByIdWebsiteAsync(int idWebsite);
	}
}
