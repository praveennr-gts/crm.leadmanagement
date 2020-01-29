using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Saml
{
	[Intercept(InterceptorService.Security)]
	public interface IIdentityProviderLoggerBL
	{
		Task LogLoginRequest(int idAppUser, int identityProviderId);
	}
}
