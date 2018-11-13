using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.BusinessLayer.Security
{
	[Intercept(InterceptorService.Security)]
	public interface IMD5Hasher
	{
		string GetHash(string input);
	}
}
