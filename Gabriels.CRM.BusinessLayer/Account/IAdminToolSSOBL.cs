using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Account
{
	[Intercept(InterceptorService.Security)]
	public interface IAdminToolSSOBL
	{
		Task<string> GetSSORedirectUrlForHomepageCarouselAsync(string adminV4SSOUrl);
		Task<string> GetSSORedirectUrlForRealestateListingsAsync(string adminV4SSOUrl);
	}
}