using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.DataAccessLayerContracts.Saml
{
	[Intercept(InterceptorService.Security)]
	public interface IIdentityProviderLoggerDAL 
	{
		void LogLoginRequest(int idAppUser, int identityProviderId);
	}
}