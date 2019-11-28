using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Saml;
using Gabriels.CRM.Common.Interceptors.Setup;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Saml
{
	[Intercept(InterceptorService.Security)]
	public interface IIdentityProviderBL
	{
		Task<IdentityProvider> GetIdentityProviderInfoByIdWebsiteAsync(int idWebsite);
	}
}
