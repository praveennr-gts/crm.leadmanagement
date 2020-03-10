using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Account
{
	[Intercept(InterceptorService.Security)]
	public interface IWelcomeCardsBL
	{
		Task SendWelcomeCardAsync(string adminV4SSOUrl, string imageUrl);
	}
}