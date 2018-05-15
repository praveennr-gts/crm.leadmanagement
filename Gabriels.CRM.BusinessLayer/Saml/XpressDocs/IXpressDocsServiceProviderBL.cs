using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Saml.XpressDocs;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.Common.SAML;

namespace Gabriels.CRM.BusinessLayer.Saml.XpressDocs
{
	[Intercept(InterceptorService.Security)]
	public interface IXpressDocsServiceProviderBL
	{
		Task<XpressDocsServiceProvider> GetServiceProviderByIssuerIdAsync(string issuerId);

		Task<XpressDocsServiceProvider> GetServiceProviderByIdWebsiteAsync(int idWebsite);

		Task<string> GetSessionIdForAuthenticationRequestAsync(XpressDocsServiceProvider xpressDocsServiceProvider, ApplicationUser applicationUser, AuthnRequestType samlAuthenticationRequest, string relayState);
	}
}
