using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.BusinessLayer.Account
{
	[Intercept(InterceptorService.Security)]
	public interface IAccountUrlBL
	{
		string GetLoginPingUrl();

		string GetLoginAuthenticateUrl();

		string GetLogoutUrl();
	}
}