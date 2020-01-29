using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.BusinessLayer.Saml
{
	[Intercept(InterceptorService.Security)]
	public interface IIdentityProviderLoggerBL
	{
		void LogLoginRequest(int idAppUser, int identityProviderId);
	}
}
