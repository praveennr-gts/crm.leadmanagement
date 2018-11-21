using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Saml.Dotloop;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.BusinessLayer.Saml.Dotloop
{
	[Intercept(InterceptorService.Security)]
	public interface IDotloopServiceProviderBL
	{
		Task<DotloopServiceProvider> GetServiceProviderByIdWebsiteAsync(int idWebsite);
	}
}
