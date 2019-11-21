using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.Common.Configuration
{
	[Intercept(InterceptorService.Security)]
	[Intercept(InterceptorService.Caching)]
	public interface IApplicationConfigurationProvider
	{
		int GetSamlSkewMinutes();
	}
}
