using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using System.Threading.Tasks;
using Gabriels.CRM.Common.Interceptors;

namespace Gabriels.CRM.BusinessLayer.Account
{
	[Intercept(InterceptorService.Security)]
	[Intercept(InterceptorService.Tracing)]
	public interface IAdminToolSSOBL
	{
		Task<string> GetSSORedirectUrlForHomepageCarouselAsync(string adminV4SSOUrl);
		Task<string> GetSSORedirectUrlForRealEstateListingsAsync(string adminV4SSOUrl);
	}
}