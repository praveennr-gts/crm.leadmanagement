using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Saml;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.Saml
{
	[Intercept(InterceptorService.Security)]
	public interface IIdentityProviderDAL
	{
		Task<IdentityProviderInfo> GetIdentityProviderInfoAsync(string issuerId);

		Task<IdentityProviderInfo> GetIdentityProviderInfoByIdWebsiteAsync(int idWebsite);
	}
}
