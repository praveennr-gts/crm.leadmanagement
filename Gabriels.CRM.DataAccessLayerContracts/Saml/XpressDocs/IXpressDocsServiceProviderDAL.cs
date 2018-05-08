using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Saml.XpressDocs;

namespace Gabriels.CRM.DataAccessLayerContracts.Saml.XpressDocs
{
	[Intercept(InterceptorService.Security)]
	public interface IXpressDocsServiceProviderDAL
	{
		Task<XpressDocsServiceProviderInfo> GetServiceProviderInfoByIssuerIdAsync(string issuerId);

		Task<XpressDocsServiceProviderInfo> GetServiceProviderInfoByIdWebsiteAsync(int idWebsite);

		Task<XpressDocsServiceProviderUserInfo> GetServiceProviderUserInfoAsync(int idServiceProvider, int idAppUserContext);
	}
}
